
using UnityEngine;

public class InteractionStationFollower : MonoBehaviour
{
    [Header("References")]
    public BoardPlayerMovement playerMovement;
    public Transform boardGenerator;
    public Transform woodenTable;
    public Camera playerCamera;

    [Header("Table Dimensions")]
    public Vector3 tableDimensions =
        new Vector3(1.6f, 0.85f, 0.8f);

    [Header("Station Placement")]
    public float distanceFromPlayer = 0.95f;

    private int lastTile = -1;

    private void Start()
    {
        ResizeTable();
        UpdateStation();
    }

    private void LateUpdate()
    {
        if (playerMovement == null)
            return;

        if (lastTile != playerMovement.currentTile)
            UpdateStation();
    }

    [ContextMenu("Resize Imported Table")]
    public void ResizeTable()
    {
        if (woodenTable == null)
            return;

        MeshFilter meshFilter =
            woodenTable.GetComponent<MeshFilter>();

        if (meshFilter == null ||
            meshFilter.sharedMesh == null)
            return;

        Bounds bounds = meshFilter.sharedMesh.bounds;
        Vector3 size = bounds.size;

        if (size.x <= 0 || size.y <= 0 || size.z <= 0)
            return;

        woodenTable.localRotation = Quaternion.identity;

        Vector3 scale = new Vector3(
            tableDimensions.x / size.x,
            tableDimensions.y / size.y,
            tableDimensions.z / size.z
        );

        woodenTable.localScale = scale;

        woodenTable.localPosition = new Vector3(
            -bounds.center.x * scale.x,
            -bounds.min.y * scale.y,
            -bounds.center.z * scale.z
        );
    }

    private void UpdateStation()
    {
        if (playerMovement == null ||
            boardGenerator == null ||
            playerCamera == null)
            return;

        int tile = playerMovement.currentTile;

        Transform destination = boardGenerator.Find(
            $"Tile_{tile:00}/Destination"
        );

        if (destination == null)
            return;

        Vector3 forward = playerCamera.transform.forward;
        forward.y = 0f;

        if (forward.sqrMagnitude < 0.001f)
            forward = transform.forward;

        forward.Normalize();

        Vector3 position =
            destination.position +
            forward * distanceFromPlayer;

        transform.SetPositionAndRotation(
            position,
            Quaternion.LookRotation(forward, Vector3.up)
        );

        lastTile = tile;
    }
}
