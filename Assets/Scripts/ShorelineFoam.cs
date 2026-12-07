
using UnityEngine;
using UnityEngine.Rendering;

public class ShorelineFoam : MonoBehaviour
{
    [Header("Island and Water")]
    public Transform sandIsland;
    public Transform ocean;

    [Header("Foam Appearance")]
    public Material foamMaterial;
    public int segments = 256;
    public float foamWidth = 0.65f;
    public float foamSpread = 1.6f;

    [Header("Wave Animation")]
    public float waveSpeed = 0.75f;
    public float waveAmount = 0.30f;
    public float irregularity = 0.40f;

    [Header("Foam Bubbles")]
    public int bubbleCount = 120;
    public float bubbleSize = 0.15f;

    private const int LayerCount = 4;

    private LineRenderer[] layers;
    private LineRenderer[] bubbles;

    private Material runtimeMaterial;

    private float[] bubbleAngles;
    private float[] bubbleOffsets;
    private float[] bubblePhases;

    void Start()
    {
        // Automatically locate the sandy island.
        if (sandIsland == null)
        {
            GameObject sand = GameObject.Find("Island_Sand");

            if (sand != null)
                sandIsland = sand.transform;
        }

        // Automatically locate the ocean.
        if (ocean == null)
        {
            GameObject water = GameObject.Find("Ocean");

            if (water != null)
                ocean = water.transform;
        }

        if (sandIsland == null || ocean == null)
        {
            Debug.LogError(
                "Assign Island_Sand and Ocean to ShorelineFoam."
            );

            enabled = false;
            return;
        }

        segments = Mathf.Max(32, segments);
        bubbleCount = Mathf.Max(0, bubbleCount);

        // Disable the original white outline.
        LineRenderer oldLine = GetComponent<LineRenderer>();

        if (oldLine != null)
            oldLine.enabled = false;

        // Create a transparent foam material.
        Shader shader = Shader.Find(
            "Universal Render Pipeline/Particles/Unlit"
        );

        if (shader == null)
        {
            Debug.LogError("URP particle shader not found.");
            enabled = false;
            return;
        }

        runtimeMaterial = new Material(shader);

        runtimeMaterial.SetColor("_BaseColor", Color.white);
        runtimeMaterial.SetFloat("_Surface", 1);
        runtimeMaterial.SetFloat("_Blend", 0);
        runtimeMaterial.SetFloat("_SrcBlend", 5);
        runtimeMaterial.SetFloat("_DstBlend", 10);
        runtimeMaterial.SetFloat("_ZWrite", 0);
        runtimeMaterial.SetFloat("_Cull", 0);

        runtimeMaterial.SetOverrideTag(
            "RenderType", "Transparent"
        );

        runtimeMaterial.EnableKeyword(
            "_SURFACE_TYPE_TRANSPARENT"
        );

        runtimeMaterial.renderQueue = 3000;

        // Generate multiple foam layers.
        layers = new LineRenderer[LayerCount];

        for (int i = 0; i < LayerCount; i++)
        {
            layers[i] = CreateLine(
                "Foam_Layer_" + i,
                segments,
                true
            );
        }

        CreateBubbles();
    }

    LineRenderer CreateLine(
        string objectName,
        int pointCount,
        bool loop
    )
    {
        GameObject obj = new GameObject(objectName);

        obj.transform.SetParent(transform, false);

        obj.transform.rotation =
            Quaternion.Euler(90f, 0f, 0f);

        LineRenderer line =
            obj.AddComponent<LineRenderer>();

        line.sharedMaterial = runtimeMaterial;
        line.useWorldSpace = true;
        line.loop = loop;
        line.positionCount = pointCount;

        line.alignment = LineAlignment.TransformZ;

        line.shadowCastingMode =
            ShadowCastingMode.Off;

        line.receiveShadows = false;
        line.numCornerVertices = 2;

        return line;
    }

    void CreateBubbles()
    {
        bubbles = new LineRenderer[bubbleCount];

        bubbleAngles = new float[bubbleCount];
        bubbleOffsets = new float[bubbleCount];
        bubblePhases = new float[bubbleCount];

        System.Random random = new System.Random(42);

        for (int i = 0; i < bubbleCount; i++)
        {
            bubbleAngles[i] =
                (float)random.NextDouble() *
                Mathf.PI * 2f;

            bubbleOffsets[i] =
                (float)random.NextDouble() *
                foamSpread;

            bubblePhases[i] =
                (float)random.NextDouble() *
                Mathf.PI * 2f;

            bubbles[i] = CreateLine(
                "Foam_Bubble_" + i,
                8,
                true
            );
        }
    }

    void Update()
    {
        if (layers == null)
            return;

        float time = Time.time * waveSpeed;

        Vector3 center = sandIsland.position;

        float radiusX =
            Mathf.Abs(sandIsland.lossyScale.x) * 0.5f;

        float radiusZ =
            Mathf.Abs(sandIsland.lossyScale.z) * 0.5f;

        // All foam stays at ocean level.
        float waterY = ocean.position.y + 0.035f;

        for (int layer = 0; layer < LayerCount; layer++)
        {
            float layerOffset =
                layer * foamSpread / LayerCount;

            float phase = time - layer * 0.7f;

            float wave =
                Mathf.Sin(phase) * waveAmount;

            // Softer, more transparent foam.
            float alpha = Mathf.Lerp(
                0.65f,
                0.08f,
                layer / (float)(LayerCount - 1)
            );

            alpha *= 0.8f +
                Mathf.Sin(phase) * 0.2f;

            Color foamColor = new Color(
                0.94f, 1f, 1f, alpha
            );

            LineRenderer line = layers[layer];

            line.startColor = foamColor;
            line.endColor = foamColor;

            line.widthMultiplier =
                foamWidth / (1f + layer * 0.55f);

            for (int i = 0; i < segments; i++)
            {
                float angle =
                    i * Mathf.PI * 2f / segments;

                float noise = Mathf.PerlinNoise(
                    Mathf.Cos(angle) * 5f + 10f,
                    Mathf.Sin(angle) * 5f + time * 0.3f
                );

                float ripple =
                    (noise - 0.5f) *
                    irregularity * 2f;

                ripple += Mathf.Sin(
                    angle * 24f + phase
                ) * 0.08f;

                float offset =
                    layerOffset + wave + ripple;

                // Inner foam hugs the island at water level.
                // No white line on top of the sand.
                if (layer == 0)
                {
                    offset = 0.12f + ripple * 0.4f;
                }
                else
                {
                    offset = Mathf.Max(0.12f, offset);
                }

                float x = center.x +
                    Mathf.Cos(angle) *
                    (radiusX + offset);

                float z = center.z +
                    Mathf.Sin(angle) *
                    (radiusZ + offset);

                // Slight height separation prevents flickering.
                float y = waterY + layer * 0.004f;

                if (layer == 0)
                    y = waterY + 0.005f;

                line.SetPosition(
                    i,
                    new Vector3(x, y, z)
                );
            }
        }

        UpdateBubbles(
            center,
            radiusX,
            radiusZ,
            waterY,
            time
        );
    }

    void UpdateBubbles(
        Vector3 center,
        float radiusX,
        float radiusZ,
        float waterY,
        float time
    )
    {
        for (int i = 0; i < bubbles.Length; i++)
        {
            float angle = bubbleAngles[i];

            float pulse = Mathf.Sin(
                time * 1.5f + bubblePhases[i]
            );

            float offset = Mathf.Max(
                0.15f,
                bubbleOffsets[i] + pulse * 0.2f
            );

            Vector3 position = new Vector3(
                center.x + Mathf.Cos(angle) *
                (radiusX + offset),

                waterY + 0.025f,

                center.z + Mathf.Sin(angle) *
                (radiusZ + offset)
            );

            float size = bubbleSize *
                (0.6f + (pulse + 1f) * 0.35f);

            float alpha = (pulse + 1f) * 0.35f;

            Color color = new Color(
                1f, 1f, 1f, alpha
            );

            LineRenderer bubble = bubbles[i];

            bubble.startColor = color;
            bubble.endColor = color;

            bubble.widthMultiplier = size * 0.35f;

            for (int j = 0; j < 8; j++)
            {
                float a = j * Mathf.PI * 2f / 8f;

                bubble.SetPosition(
                    j,
                    position + new Vector3(
                        Mathf.Cos(a) * size,
                        0f,
                        Mathf.Sin(a) * size
                    )
                );
            }
        }
    }

    void OnDestroy()
    {
        if (runtimeMaterial != null)
            Destroy(runtimeMaterial);
    }
}
