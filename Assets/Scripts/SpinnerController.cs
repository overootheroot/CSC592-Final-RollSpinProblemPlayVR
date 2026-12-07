
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class SpinnerController : MonoBehaviour
{
    [Header("References")]
    public Transform spinnerBase;
    public Transform spinnerPointer;
    public Transform woodenTable;
    public Material spinnerFaceMaterial;
    public DiceRollController diceController;

    [Header("Table Placement")]
    public float spinnerDiameter = 0.35f;
    public float offsetX = 0.35f;
    public float offsetZ = 0.15f;
    public float surfaceGap = 0.003f;

    [Header("Spin Settings")]
    public float spinDuration = 3f;
    public int minimumTurns = 4;
    public int maximumTurns = 6;

    [Header("Pointer Calibration")]
    public float pointerAngleOffset = 0f;
    public bool reverseSections = false;

    [Header("Result")]
    public string operation = "";
    public bool requireDiceRoll = true;

    [Header("Optional Audio")]
    public AudioClip spinSound;
    public AudioClip finishSound;

    [Header("Events")]
    public UnityEvent onSpinCompleted;

    public bool IsSpinning { get; private set; }
    public bool HasSpun { get; private set; }

    private XRSimpleInteractable interactable;
    private AudioSource audioSource;

    private Quaternion initialPointerRotation;
    private float currentAngle;
    private bool ready;

    private IEnumerator Start()
    {
        yield return null;

        if (spinnerBase == null)
            spinnerBase = transform.Find("SpinnerBase");

        if (spinnerPointer == null)
            spinnerPointer = transform.Find("SpinnerPointer");

        if (woodenTable == null && transform.parent != null)
            woodenTable = transform.parent.Find("WoodenTable");

        if (diceController == null && transform.parent != null)
            diceController = transform.parent
                .GetComponentInChildren<DiceRollController>();

        if (spinnerBase == null ||
            spinnerPointer == null ||
            woodenTable == null)
        {
            Debug.LogError("Spinner references missing.");
            yield break;
        }

        ApplyFaceMaterial();

        SetupSize();
        PositionOnTable();

        initialPointerRotation =
            spinnerPointer.localRotation;

        SetupInteraction();
        SetupAudio();

        ready = true;

        Debug.Log("Math spinner ready!");
    }

    private Bounds GetBounds(Transform target)
    {
        Renderer[] renderers =
            target.GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
            return new Bounds(target.position, Vector3.zero);

        Bounds bounds = renderers[0].bounds;

        foreach (Renderer r in renderers)
            bounds.Encapsulate(r.bounds);

        return bounds;
    }

    private void ApplyFaceMaterial()
    {
        if (spinnerFaceMaterial == null)
        {
            Debug.LogWarning("Assign Mat_SpinnerFace.");
            return;
        }

        Renderer[] renderers =
            spinnerBase.GetComponentsInChildren<Renderer>();

        foreach (Renderer r in renderers)
        {
            Material[] materials = r.sharedMaterials;

            for (int i = 0; i < materials.Length; i++)
            {
                if (materials[i] != null &&
                    materials[i].name.ToLower().Contains("face"))
                {
                    materials[i] = spinnerFaceMaterial;
                }
            }

            r.sharedMaterials = materials;
        }
    }

    private void SetupSize()
    {
        Bounds bounds = GetBounds(spinnerBase);

        float diameter =
            Mathf.Max(bounds.size.x, bounds.size.z);

        if (diameter > 0.0001f)
        {
            float factor = spinnerDiameter / diameter;
            transform.localScale *= factor;
        }
    }

    private void PositionOnTable()
    {
        Bounds tableBounds = GetBounds(woodenTable);

        Vector3 offset =
            woodenTable.right * offsetX +
            woodenTable.forward * offsetZ;

        Vector3 target = tableBounds.center + offset;

        target.y = tableBounds.max.y;

        transform.position = target;

        Bounds baseBounds = GetBounds(spinnerBase);

        Vector3 correction = new Vector3(
            target.x - baseBounds.center.x,
            tableBounds.max.y - baseBounds.min.y + surfaceGap,
            target.z - baseBounds.center.z
        );

        transform.position += correction;

        Physics.SyncTransforms();
    }

    private void SetupInteraction()
    {
        BoxCollider box = GetComponent<BoxCollider>();

        if (box == null)
            box = gameObject.AddComponent<BoxCollider>();

        Bounds bounds = GetBounds(spinnerBase);

        box.center =
            transform.InverseTransformPoint(bounds.center);

        float localDiameter =
            spinnerDiameter /
            Mathf.Max(0.0001f, Mathf.Abs(transform.lossyScale.x));

        box.size = new Vector3(
            localDiameter,
            localDiameter * 0.25f,
            localDiameter
        );

        box.isTrigger = false;

        interactable = GetComponent<XRSimpleInteractable>();

        if (interactable == null)
            interactable = gameObject
                .AddComponent<XRSimpleInteractable>();

        interactable.colliders.Clear();
        interactable.colliders.Add(box);

        interactable.selectEntered.AddListener(OnSelected);
    }

    private void SetupAudio()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0.5f;
        audioSource.volume = 0.5f;
    }

    private void OnSelected(SelectEnterEventArgs args)
    {
        Spin();
    }

    [ContextMenu("Test Spin")]
    public void Spin()
    {
        if (!Application.isPlaying || !ready)
            return;

        if (IsSpinning || HasSpun)
            return;

        if (requireDiceRoll &&
            (diceController == null ||
             !diceController.HasRolled))
        {
            Debug.Log("Roll the dice first!");
            return;
        }

        StartCoroutine(SpinRoutine());
    }

    private IEnumerator SpinRoutine()
    {
        IsSpinning = true;
        operation = "";

        bool addition = Random.value < 0.5f;

        bool leftSection =
            reverseSections ? !addition : addition;

        // Assumes the pointer initially faces local +Z.
        // Negative Y rotation points toward the left half.
        float landingAngle = leftSection
            ? Random.Range(210f, 330f)
            : Random.Range(30f, 150f);

        landingAngle += pointerAngleOffset;

        int turns = Random.Range(
            minimumTurns,
            Mathf.Max(minimumTurns, maximumTurns) + 1
        );

        float startAngle = currentAngle;

        float remaining = Mathf.Repeat(
            landingAngle - startAngle, 360f
        );

        float endAngle =
            startAngle + turns * 360f + remaining;

        if (spinSound != null)
            audioSource.PlayOneShot(spinSound);

        float elapsed = 0f;
        float duration = Mathf.Max(0.5f, spinDuration);

        while (elapsed < duration)
        {
            elapsed = Mathf.Min(
                elapsed + Time.deltaTime, duration
            );

            float t = elapsed / duration;

            // Gradual deceleration.
            float progress =
                1f - Mathf.Pow(1f - t, 3f);

            currentAngle = Mathf.Lerp(
                startAngle, endAngle, progress
            );

            spinnerPointer.localRotation =
                Quaternion.AngleAxis(
                    currentAngle, Vector3.up
                ) * initialPointerRotation;

            yield return null;
        }

        // No additional rotation after stopping.
        currentAngle = Mathf.Repeat(currentAngle, 360f);

        operation = addition ? "+" : "-";

        IsSpinning = false;
        HasSpun = true;

        if (finishSound != null)
            audioSource.PlayOneShot(finishSound);

        Debug.Log(
            "Spinner Result: " +
            (addition ? "ADDITION (+)" : "SUBTRACTION (-)")
        );

        if (diceController != null &&
            diceController.HasRolled)
        {
            int a = diceController.dice1Result;
            int b = diceController.dice2Result;

            if (addition)
            {
                Debug.Log($"Math Question: {a} + {b} = ?");
            }
            else
            {
                int larger = Mathf.Max(a, b);
                int smaller = Mathf.Min(a, b);

                Debug.Log(
                    $"Math Question: {larger} - {smaller} = ?"
                );
            }
        }

        onSpinCompleted?.Invoke();
    }

    [ContextMenu("Reset Spinner")]
    public void ResetSpinner()
    {
        if (IsSpinning)
            return;

        HasSpun = false;
        operation = "";

        // Keep the last visible orientation.
        Debug.Log("Spinner ready for next turn.");
    }

    private void OnDestroy()
    {
        if (interactable != null)
            interactable.selectEntered.RemoveListener(OnSelected);
    }
}
