
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class DiceRollController : MonoBehaviour
{
    [Header("References")]
    public Transform dice1;
    public Transform dice2;
    public Transform woodenTable;

    [Header("Rolling Animation")]
    public float rollDuration = 2.4f;
    public float bounceHeight = 0.22f;
    public float travelDistance = 0.06f;

    [Range(1, 5)]
    public int minimumTurns = 2;

    [Range(2, 6)]
    public int maximumTurns = 3;

    [Header("Face Calibration")]
    public Vector3[] faceDirections =
    {
        Vector3.up,
        Vector3.forward,
        Vector3.right,
        Vector3.left,
        Vector3.back,
        Vector3.down
    };

    [Header("Dice Results")]
    public int dice1Result;
    public int dice2Result;

    [Header("Optional Audio")]
    public AudioClip rollSound;
    public AudioClip finishSound;

    [Header("Events")]
    public UnityEvent onRollCompleted;

    public bool IsRolling { get; private set; }
    public bool HasRolled { get; private set; }

    private XRSimpleInteractable interactable1;
    private XRSimpleInteractable interactable2;

    private Renderer[] tableRenderers;
    private AudioSource audioSource;

    private Bounds bounds1;
    private Bounds bounds2;

    private Vector3 home1;
    private Vector3 home2;

    private bool ready;

    private IEnumerator Start()
    {
        yield return null;

        if (woodenTable == null && transform.parent != null)
            woodenTable = transform.parent.Find("WoodenTable");

        if (dice1 == null || dice2 == null ||
            woodenTable == null)
        {
            Debug.LogError("Assign both dice and WoodenTable.");
            yield break;
        }

        tableRenderers =
            woodenTable.GetComponentsInChildren<Renderer>();

        if (tableRenderers.Length == 0)
        {
            Debug.LogError("Table renderer missing.");
            yield break;
        }

        if (!PrepareDie(dice1, out bounds1) ||
            !PrepareDie(dice2, out bounds2))
            yield break;

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0.5f;
        audioSource.volume = 0.5f;

        AlignToTable(dice1, bounds1, 0f);
        AlignToTable(dice2, bounds2, 0f);

        home1 = dice1.localPosition;
        home2 = dice2.localPosition;

        interactable1 =
            dice1.GetComponent<XRSimpleInteractable>();

        interactable2 =
            dice2.GetComponent<XRSimpleInteractable>();

        if (interactable1 != null)
            interactable1.selectEntered.AddListener(OnDiceSelected);

        if (interactable2 != null)
            interactable2.selectEntered.AddListener(OnDiceSelected);

        ready = true;

        Debug.Log("Smooth dice rolling system ready!");
    }

    private bool PrepareDie(Transform die, out Bounds bounds)
    {
        bounds = new Bounds();

        Rigidbody body = die.GetComponent<Rigidbody>();

        if (body != null)
        {
            if (!body.isKinematic)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }

            body.useGravity = false;
            body.isKinematic = true;
        }

        MeshFilter mesh = die.GetComponent<MeshFilter>();

        if (mesh == null || mesh.sharedMesh == null)
        {
            Debug.LogError(die.name + " has no valid mesh.");
            return false;
        }

        bounds = mesh.sharedMesh.bounds;

        BoxCollider box = die.GetComponent<BoxCollider>();

        if (box == null)
            box = die.gameObject.AddComponent<BoxCollider>();

        box.enabled = true;
        box.center = bounds.center;
        box.size = bounds.size;
        box.isTrigger = false;

        foreach (BoxCollider other in
                 die.GetComponents<BoxCollider>())
        {
            if (other != box)
                other.enabled = false;
        }

        return true;
    }

    private float GetTableHeight()
    {
        float height = float.NegativeInfinity;

        foreach (Renderer renderer in tableRenderers)
            height = Mathf.Max(height, renderer.bounds.max.y);

        return height;
    }

    private void AlignToTable(
        Transform die,
        Bounds bounds,
        float lift)
    {
        Vector3 center = bounds.center;
        Vector3 extents = bounds.extents;

        float lowestPoint = float.PositiveInfinity;

        for (int x = -1; x <= 1; x += 2)
        {
            for (int y = -1; y <= 1; y += 2)
            {
                for (int z = -1; z <= 1; z += 2)
                {
                    Vector3 corner = center + new Vector3(
                        extents.x * x,
                        extents.y * y,
                        extents.z * z);

                    float worldY =
                        die.TransformPoint(corner).y;

                    lowestPoint =
                        Mathf.Min(lowestPoint, worldY);
                }
            }
        }

        float correction =
            GetTableHeight() - lowestPoint + lift + 0.002f;

        die.position += Vector3.up * correction;
    }

    private void OnDiceSelected(SelectEnterEventArgs args)
    {
        RollDice();
    }

    [ContextMenu("Test Roll Dice")]
    public void RollDice()
    {
        if (!Application.isPlaying || !ready)
            return;

        if (IsRolling || HasRolled)
            return;

        if (faceDirections == null ||
            faceDirections.Length != 6)
        {
            Debug.LogError("Dice face mapping missing.");
            return;
        }

        StartCoroutine(RollRoutine());
    }

    private IEnumerator RollRoutine()
    {
        IsRolling = true;

        dice1Result = 0;
        dice2Result = 0;

        int number1 = Random.Range(1, 7);
        int number2 = Random.Range(1, 7);

        Quaternion start1 = dice1.localRotation;
        Quaternion start2 = dice2.localRotation;

        Quaternion target1 = GetLandingRotation(number1);
        Quaternion target2 = GetLandingRotation(number2);

        // Calculate a continuous rotation path
        // from the current face to the final face.

        Quaternion difference1 =
            target1 * Quaternion.Inverse(start1);

        Quaternion difference2 =
            target2 * Quaternion.Inverse(start2);

        difference1.ToAngleAxis(
            out float angle1, out Vector3 axis1);

        difference2.ToAngleAxis(
            out float angle2, out Vector3 axis2);

        if (angle1 > 180f)
        {
            angle1 = 360f - angle1;
            axis1 = -axis1;
        }

        if (angle2 > 180f)
        {
            angle2 = 360f - angle2;
            axis2 = -axis2;
        }

        if (angle1 < 0.001f || axis1.sqrMagnitude < 0.001f)
            axis1 = new Vector3(1f, 0.4f, 0.7f).normalized;

        if (angle2 < 0.001f || axis2.sqrMagnitude < 0.001f)
            axis2 = new Vector3(-0.5f, 0.8f, 1f).normalized;

        int turns1 = Random.Range(
            minimumTurns,
            Mathf.Max(minimumTurns, maximumTurns) + 1);

        int turns2 = Random.Range(
            minimumTurns,
            Mathf.Max(minimumTurns, maximumTurns) + 1);

        float totalAngle1 = angle1 + turns1 * 360f;
        float totalAngle2 = angle2 + turns2 * 360f;

        Vector3 direction1 =
            new Vector3(-0.8f, 0f, 0.4f).normalized;

        Vector3 direction2 =
            new Vector3(0.8f, 0f, 0.3f).normalized;

        Vector3 startPosition1 = dice1.localPosition;
        Vector3 startPosition2 = dice2.localPosition;

        if (rollSound != null)
            audioSource.PlayOneShot(rollSound);

        float duration = Mathf.Max(0.5f, rollDuration);
        float elapsed = 0f;

        // One continuous animation.
        // No separate final face-changing phase.

        while (elapsed < duration)
        {
            elapsed = Mathf.Min(
                elapsed + Time.deltaTime, duration);

            float t = elapsed / duration;

            // Fast initial rolling, gradually slowing
            // to zero angular speed at the end.
            float progress =
                1f - Mathf.Pow(1f - t, 2.8f);

            dice1.localRotation =
                Quaternion.AngleAxis(
                    totalAngle1 * progress, axis1)
                * start1;

            dice2.localRotation =
                Quaternion.AngleAxis(
                    totalAngle2 * progress, axis2)
                * start2;

            float bounce1 =
                CalculateBounce(t, bounceHeight);

            float bounce2 =
                CalculateBounce(t, bounceHeight * 0.85f);

            dice1.localPosition =
                startPosition1 +
                direction1 * travelDistance * progress;

            dice2.localPosition =
                startPosition2 +
                direction2 * travelDistance * progress;

            AlignToTable(dice1, bounds1, bounce1);
            AlignToTable(dice2, bounds2, bounce2);

            yield return null;
        }

        // The animation has already reached its final
        // orientation. Do not rotate the dice again.

        Physics.SyncTransforms();

        dice1Result = ReadTopFace(dice1);
        dice2Result = ReadTopFace(dice2);

        IsRolling = false;
        HasRolled = true;

        if (finishSound != null)
            audioSource.PlayOneShot(finishSound);

        Debug.Log(
            $"Dice Results: {dice1Result} and {dice2Result}");

        onRollCompleted?.Invoke();
    }

    private float CalculateBounce(float t, float height)
    {
        float start;
        float end;
        float amplitude;

        // Each successive bounce is shorter and smaller.

        if (t < 0.40f)
        {
            start = 0f;
            end = 0.40f;
            amplitude = height;
        }
        else if (t < 0.68f)
        {
            start = 0.40f;
            end = 0.68f;
            amplitude = height * 0.42f;
        }
        else if (t < 0.88f)
        {
            start = 0.68f;
            end = 0.88f;
            amplitude = height * 0.16f;
        }
        else
        {
            start = 0.88f;
            end = 1f;
            amplitude = height * 0.035f;
        }

        float p = Mathf.InverseLerp(start, end, t);

        return 4f * amplitude * p * (1f - p);
    }

    private Quaternion GetLandingRotation(int number)
    {
        Vector3 direction =
            faceDirections[number - 1].normalized;

        Vector3 localUp =
            transform.InverseTransformDirection(Vector3.up);

        Quaternion flatRotation =
            Quaternion.FromToRotation(direction, localUp);

        float yaw = Random.Range(0f, 360f);

        return Quaternion.AngleAxis(yaw, localUp)
            * flatRotation;
    }

    private int ReadTopFace(Transform die)
    {
        int result = 1;
        float bestDot = float.NegativeInfinity;

        for (int i = 0; i < 6; i++)
        {
            Vector3 worldDirection =
                die.TransformDirection(
                    faceDirections[i].normalized);

            float dot =
                Vector3.Dot(worldDirection, Vector3.up);

            if (dot > bestDot)
            {
                bestDot = dot;
                result = i + 1;
            }
        }

        return result;
    }

    [ContextMenu("Reset Dice")]
    public void ResetDice()
    {
        if (!ready || IsRolling)
            return;

        HasRolled = false;

        dice1Result = 0;
        dice2Result = 0;

        dice1.localPosition = home1;
        dice2.localPosition = home2;

        AlignToTable(dice1, bounds1, 0f);
        AlignToTable(dice2, bounds2, 0f);

        Physics.SyncTransforms();

        Debug.Log("Ready for next roll.");
    }

    [ContextMenu("Check Visible Results")]
    private void CheckVisibleResults()
    {
        if (dice1 == null || dice2 == null)
            return;

        Debug.Log(
            $"Visible faces: {ReadTopFace(dice1)} and " +
            $"{ReadTopFace(dice2)}");
    }

    private void OnDestroy()
    {
        if (interactable1 != null)
            interactable1.selectEntered.RemoveListener(
                OnDiceSelected);

        if (interactable2 != null)
            interactable2.selectEntered.RemoveListener(
                OnDiceSelected);
    }
}
