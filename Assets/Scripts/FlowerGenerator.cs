
using UnityEngine;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class FlowerGenerator : MonoBehaviour
{
    [Header("Scene References")]
    public Transform grassIsland;
    public Transform boardGenerator;
    public Transform treesParent;
    public Transform bushesParent;

    [Header("Flower Models")]
    public GameObject[] flowerPrefabs;

    [Header("Flower Placement")]
    public int flowerCount = 35;
    public int randomSeed = 125;
    public float edgePadding = 1f;
    public float minimumSpacing = 0.65f;
    public float boardClearance = 2.3f;
    public float treeClearance = 0.8f;
    public float bushClearance = 0.8f;

    [Header("Flower Height")]
    public float minimumHeight = 0.25f;
    public float maximumHeight = 0.55f;

    [Header("Placement Adjustment")]
    public float groundOffset = 0f;

    private const string ContainerName =
        "Generated_Flowers";

    [ContextMenu("Generate Flowers")]
    public void GenerateFlowers()
    {
        if (grassIsland == null ||
            boardGenerator == null ||
            flowerPrefabs == null)
        {
            Debug.LogWarning(
                "Assign island, board and flower models."
            );
            return;
        }

        List<GameObject> validPrefabs =
            new List<GameObject>();

        foreach (GameObject prefab in flowerPrefabs)
        {
            if (prefab != null)
                validPrefabs.Add(prefab);
        }

        if (validPrefabs.Count == 0)
        {
            Debug.LogWarning(
                "Assign flower models to the prefab slots."
            );
            return;
        }

        Renderer grassRenderer =
            grassIsland.GetComponent<Renderer>();

        if (grassRenderer == null)
        {
            Debug.LogWarning("Grass renderer not found.");
            return;
        }

        Bounds islandBounds = grassRenderer.bounds;

        Vector3 center = islandBounds.center;

        float radiusX =
            islandBounds.extents.x - edgePadding;

        float radiusZ =
            islandBounds.extents.z - edgePadding;

        float groundY =
            islandBounds.max.y + groundOffset;

        if (radiusX <= 0f || radiusZ <= 0f)
        {
            Debug.LogWarning("Island is too small.");
            return;
        }

        ClearFlowers();

        GameObject container =
            new GameObject(ContainerName);

        container.transform.SetParent(transform, false);

        System.Random random =
            new System.Random(randomSeed);

        List<Vector3> placedFlowers =
            new List<Vector3>();

        List<Vector3> boardObstacles =
            new List<Vector3>();

        List<Vector3> treeObstacles =
            new List<Vector3>();

        List<Vector3> bushObstacles =
            new List<Vector3>();

        // Locate board tiles, arrows and signs.
        foreach (Transform item in
            boardGenerator.GetComponentsInChildren<Transform>())
        {
            if (item.name.StartsWith("Tile_") ||
                item.name.StartsWith("DirectionArrow_") ||
                item.name.Contains("START_Sign") ||
                item.name.Contains("FINISH_Sign"))
            {
                boardObstacles.Add(item.position);
            }
        }

        // Locate existing trees.
        if (treesParent != null)
        {
            foreach (Transform item in
                treesParent.GetComponentsInChildren<Transform>())
            {
                if (item.name.StartsWith("Tree_"))
                    treeObstacles.Add(item.position);
            }
        }

        // Locate existing bushes.
        if (bushesParent != null)
        {
            foreach (Transform item in
                bushesParent.GetComponentsInChildren<Transform>())
            {
                if (item.name.StartsWith("Bush_"))
                    bushObstacles.Add(item.position);
            }
        }

        int attempts = 0;
        int maxAttempts = flowerCount * 300;

        while (placedFlowers.Count < flowerCount &&
               attempts < maxAttempts)
        {
            attempts++;

            float angle =
                (float)random.NextDouble() *
                Mathf.PI * 2f;

            // Allow flowers throughout open grassy areas.
            float distance = Mathf.Sqrt(
                (float)random.NextDouble()
            );

            Vector3 position = new Vector3(
                center.x + Mathf.Cos(angle) *
                radiusX * distance,

                groundY,

                center.z + Mathf.Sin(angle) *
                radiusZ * distance
            );

            // Avoid board tiles and signs.
            if (IsTooClose(
                position,
                boardObstacles,
                boardClearance))
                continue;

            // Avoid tree trunks.
            if (IsTooClose(
                position,
                treeObstacles,
                treeClearance))
                continue;

            // Avoid existing bushes.
            if (IsTooClose(
                position,
                bushObstacles,
                bushClearance))
                continue;

            // Avoid overlapping flowers.
            if (IsTooClose(
                position,
                placedFlowers,
                minimumSpacing))
                continue;

            GameObject prefab =
                validPrefabs[random.Next(validPrefabs.Count)];

            GameObject flower;

#if UNITY_EDITOR
            if (!Application.isPlaying &&
                PrefabUtility.IsPartOfPrefabAsset(prefab))
            {
                flower = (GameObject)
                    PrefabUtility.InstantiatePrefab(
                        prefab,
                        container.transform
                    );
            }
            else
#endif
            {
                flower = Instantiate(
                    prefab,
                    container.transform
                );
            }

            flower.name =
                "Flower_" +
                (placedFlowers.Count + 1).ToString("00");

            flower.transform.position = position;

            // Random rotation.
            flower.transform.rotation =
                Quaternion.Euler(
                    0f,
                    (float)random.NextDouble() * 360f,
                    0f
                );

            // Random flower height.
            Bounds flowerBounds =
                GetModelBounds(flower);

            float targetHeight = Mathf.Lerp(
                minimumHeight,
                maximumHeight,
                (float)random.NextDouble()
            );

            if (flowerBounds.size.y > 0.001f)
            {
                float scale =
                    targetHeight / flowerBounds.size.y;

                flower.transform.localScale *= scale;
            }

            // Align flowers with the grass surface.
            flowerBounds = GetModelBounds(flower);

            flower.transform.position += Vector3.up *
                (groundY - flowerBounds.min.y);

            placedFlowers.Add(position);
        }

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            Undo.RegisterCreatedObjectUndo(
                container,
                "Generate Flowers"
            );

            UnityEditor.SceneManagement.EditorSceneManager
                .MarkSceneDirty(gameObject.scene);
        }
#endif

        Debug.Log(
            "Generated " + placedFlowers.Count +
            " out of " + flowerCount + " flowers."
        );
    }

    bool IsTooClose(
        Vector3 position,
        List<Vector3> obstacles,
        float clearance)
    {
        foreach (Vector3 obstacle in obstacles)
        {
            Vector3 a = position;
            Vector3 b = obstacle;

            a.y = 0f;
            b.y = 0f;

            if (Vector3.Distance(a, b) < clearance)
                return true;
        }

        return false;
    }

    Bounds GetModelBounds(GameObject model)
    {
        Renderer[] renderers =
            model.GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
        {
            return new Bounds(
                model.transform.position,
                Vector3.zero
            );
        }

        Bounds bounds = renderers[0].bounds;

        foreach (Renderer item in renderers)
            bounds.Encapsulate(item.bounds);

        return bounds;
    }

    [ContextMenu("Clear Flowers")]
    public void ClearFlowers()
    {
        Transform container =
            transform.Find(ContainerName);

        if (container == null)
            return;

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            Undo.DestroyObjectImmediate(
                container.gameObject
            );
        }
        else
#endif
        {
            Destroy(container.gameObject);
        }
    }
}
