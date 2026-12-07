
using System.Collections;
using UnityEngine;
using Unity.XR.CoreUtils;

public class BoardPlayerMovement : MonoBehaviour
{
    [Header("References")]
    public XROrigin xrOrigin;
    public Transform boardGenerator;
    public IslandTeleportEffect teleportEffect;

    [Header("Board Settings")]
    public int totalTiles = 20;
    public int currentTile = 0;

    public bool faceNextTile = false;
    public bool faceNextTileAtStart = true;

    private CharacterController characterController;

    public bool IsMoving { get; private set; }

    private void Start()
    {
        if (xrOrigin == null || boardGenerator == null)
        {
            Debug.LogError("Assign player references.");
            return;
        }

        characterController =
            xrOrigin.GetComponent<CharacterController>();

        PlacePlayer(0, faceNextTileAtStart);
    }

    private Transform GetDestination(int index)
    {
        Transform tile = boardGenerator.Find(
            $"Tile_{index:00}");

        return tile != null
            ? tile.Find("Destination")
            : null;
    }

    private void PlacePlayer(int index, bool rotate)
    {
        Transform destination = GetDestination(index);

        if (destination == null)
        {
            Debug.LogError(
                "Destination missing for tile " + index);

            return;
        }

        bool controllerEnabled =
            characterController != null &&
            characterController.enabled;

        if (controllerEnabled)
            characterController.enabled = false;

        if (rotate && index < totalTiles - 1)
        {
            Transform next = GetDestination(index + 1);

            if (next != null)
            {
                Vector3 direction =
                    next.position - destination.position;

                direction.y = 0;

                if (direction.sqrMagnitude > 0.001f)
                {
                    xrOrigin.MatchOriginUpCameraForward(
                        Vector3.up, direction.normalized);
                }
            }
        }

        Vector3 offset =
            xrOrigin.Camera.transform.position -
            xrOrigin.transform.position;

        offset.y = 0;

        xrOrigin.transform.position =
            destination.position - offset;

        Physics.SyncTransforms();

        if (controllerEnabled)
            characterController.enabled = true;

        currentTile = index;

        Debug.Log("Player arrived at Tile " + currentTile);
    }

    public void MoveToTile(int index)
    {
        if (IsMoving || xrOrigin == null ||
            boardGenerator == null)
            return;

        index = Mathf.Clamp(index, 0, totalTiles - 1);

        if (index == currentTile)
            return;

        if (GetDestination(index) == null)
        {
            Debug.LogError("Invalid destination.");
            return;
        }

        StartCoroutine(TeleportRoutine(index));
    }

    private IEnumerator TeleportRoutine(int index)
    {
        IsMoving = true;

        Vector3 departure =
            GetDestination(currentTile).position;

        if (teleportEffect != null)
        {
            yield return teleportEffect.PlayTeleport(
                departure,
                () => PlacePlayer(index, faceNextTile),
                () => GetDestination(currentTile).position
            );
        }
        else
        {
            PlacePlayer(index, faceNextTile);
        }

        IsMoving = false;
    }

    public void MoveForward(int spaces)
    {
        MoveToTile(currentTile + spaces);
    }

    [ContextMenu("Test Move One Space")]
    public void TestMoveOne()
    {
        if (Application.isPlaying)
            MoveForward(1);
    }

    [ContextMenu("Test Move Two Spaces")]
    public void TestMoveTwo()
    {
        if (Application.isPlaying)
            MoveForward(2);
    }

    [ContextMenu("Return To Start")]
    public void ReturnToStart()
    {
        if (Application.isPlaying)
            MoveToTile(0);
    }
}
