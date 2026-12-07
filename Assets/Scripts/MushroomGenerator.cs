
using UnityEngine;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class MushroomGenerator : MonoBehaviour
{
    [Header("Scene References")]
    public Transform grassIsland;
    public Transform boardGenerator;
    public Transform treesParent;
    public Transform bushesParent;
    public Transform flowersParent;

    [Header("Mushroom Models")]
    public GameObject[] mushroomPrefabs;

    [Header("Mushroom Placement")]
    public int mushroomCount = 24;
    public int randomSeed = 215;
    public float edgePadding = 1f;
    public float minimumSpacing = 0.6f;
    public float boardClearance = 2.5f;
    public float treeClearance = 0.8f;
    public float bushClearance = 0.9f;
    public float flowerClearance = 0.5f;

    [Header("Tree Clusters")]
    [Range(0f, 1f)]
    public float clusterChance = 0.75f;
    public float clusterRadius = 2.5f;

    [Header("Mushroom Height")]
    public float minimumHeight = 0.3f;
    public float maximumHeight = 0.7f;

    [Header("Placement Adjustment")]
    public float groundOffset = 0f;

    private const string ContainerName =
        "Generated_Mushrooms";

    [ContextMenu("Generate Mushrooms")]
    public void GenerateMushrooms()
    {
        if (grassIsland == null ||
            boardGenerator == null ||
            mushroomPrefabs == null)
        {
            Debug.LogWarning(
                "Assign island, board and mushroom models."
            );
            return;
        }

        List<GameObject> validPrefabs =
            new List<GameObject>();

        foreach (GameObject prefab in mushroomPrefabs)
        {
            if (prefab != null)
                validPrefabs.Add(prefab);
        }

        if (validPrefabs.Count == 0)
        {
            Debug.LogWarning(
                "Mushroom prefab slots are empty."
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

        ClearMushrooms();

        GameObject container =
            new GameObject(ContainerName);

        container.transform.SetParent(transform, false);

        System.Random random =
            new System.Random(randomSeed);

        List<Vector3> placedMushrooms =
            new List<Vector3>();

        List<Vector3> boardObstacles =
            new List<Vector3>();

        List<Vector3> treeObstacles =
            GetPositions(treesParent, "Tree_");

        List<Vector3> bushObstacles =
            GetPositions(bushesParent, "Bush_");

        List<Vector3> flowerObstacles =
            GetPositions(flowersParent, "Flower_");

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

        int attempts = 0;
        int maxAttempts = mushroomCount * 350;

        while (placedMushrooms.Count < mushroomCount &&
               attempts < maxAttempts)
        {
            attempts++;

            float angle =
                (float)random.NextDouble() *
                Mathf.PI * 2f;

            Vector3 position;

            // Create natural mushroom clusters near trees.
            if (treeObstacles.Count > 0 &&
                random.NextDouble() < clusterChance)
            {
                Vector3 treePosition =
                    treeObstacles[
                        random.Next(treeObstacles.Count)
                    ];

                float distance = Mathf.Lerp(
                    treeClearance,
                    Mathf.Max(treeClearance, clusterRadius),
                    (float)random.NextDouble()
                );

                position = new Vector3(
                    treePosition.x +
                    Mathf.Cos(angle) * distance,

                    groundY,

                    treePosition.z +
                    Mathf.Sin(angle) * distance
                );
            }
            else
            {
                // Scatter some mushrooms across the grass.
                float distance = Mathf.Sqrt(
                    (float)random.NextDouble()
                );

                position = new Vector3(
                    center.x + Mathf.Cos(angle) *
                    radiusX * distance,

                    groundY,

                    center.z + Mathf.Sin(angle) *
                    radiusZ * distance
                );
            }

            // Prevent mushrooms from spawning outside grass.
            float normalizedX =
                (position.x - center.x) / radiusX;

            float normalizedZ =
                (position.z - center.z) / radiusZ;

            if (normalizedX * normalizedX +
                normalizedZ * normalizedZ > 1f)
                continue;

            // Avoid board objects.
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

            // Avoid bushes.
            if (IsTooClose(
                position,
                bushObstacles,
                bushClearance))
                continue;

            // Avoid flowers.
            if (IsTooClose(
                position,
                flowerObstacles,
                flowerClearance))
                continue;

            // Avoid overlapping mushrooms.
            if (IsTooClose(
                position,
                placedMushrooms,
                minimumSpacing))
                continue;

            GameObject prefab =
                validPrefabs[random.Next(validPrefabs.Count)];

            GameObject mushroom;

#if UNITY_EDITOR
            if (!Application.isPlaying &&
                PrefabUtility.IsPartOfPrefabAsset(prefab))
            {
                mushroom = (GameObject)
                    PrefabUtility.InstantiatePrefab(
                        prefab,
                        container.transform
                    );
            }
            else
#endif
            {
                mushroom = Instantiate(
                    prefab,
                    container.transform
                );
            }

            mushroom.name =
                "Mushroom_" +
                (placedMushrooms.Count + 1).ToString("00");

            mushroom.transform.position = position;

            // Random rotation.
            mushroom.transform.rotation =
                Quaternion.Euler(
                    0f,
                    (float)random.NextDouble() * 360f,
                    0f
                );

            // Normalize and randomize mushroom height.
            Bounds mushroomBounds =
                GetModelBounds(mushroom);

            float targetHeight = Mathf.Lerp(
                minimumHeight,
                maximumHeight,
                (float)random.NextDouble()
            );

            if (mushroomBounds.size.y > 0.001f)
            {
                float scale =
                    targetHeight / mushroomBounds.size.y;

                mushroom.transform.localScale *= scale;
            }

            // Align mushroom base with the grass.
            mushroomBounds = GetModelBounds(mushroom);

            mushroom.transform.position += Vector3.up *
                (groundY - mushroomBounds.min.y);

            placedMushrooms.Add(position);
        }

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            Undo.RegisterCreatedObjectUndo(
                container,
                "Generate Mushrooms"
            );

            UnityEditor.SceneManagement.EditorSceneManager
                .MarkSceneDirty(gameObject.scene);
        }
#endif

        Debug.Log(
            "Generated " + placedMushrooms.Count +
            " out of " + mushroomCount + " mushrooms."
        );
    }

    List<Vector3> GetPositions(
        Transform parent,
        string prefix)
    {
        List<Vector3> positions =
            new List<Vector3>();

        if (parent == null)
            return positions;

        foreach (Transform item in
            parent.GetComponentsInChildren<Transform>())
        {
            if (item.name.StartsWith(prefix))
                positions.Add(item.position);
        }

        return positions;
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
        {
            bounds.Encapsulate(item.bounds);
        }

        return bounds;
    }

    [ContextMenu("Clear Mushrooms")]
    public void ClearMushrooms()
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
