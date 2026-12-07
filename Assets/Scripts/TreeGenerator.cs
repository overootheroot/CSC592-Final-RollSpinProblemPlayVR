
using UnityEngine;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class TreeGenerator : MonoBehaviour
{
    [Header("Scene References")]
    public Transform grassIsland;
    public Transform boardGenerator;

    [Header("Tree Models")]
    public GameObject[] treePrefabs;

    [Header("Tree Placement")]
    public int treeCount = 15;
    public int randomSeed = 42;
    public float edgePadding = 2.5f;
    public float minimumSpacing = 3.5f;
    public float boardClearance = 3f;

    [Header("Tree Height")]
    public float minimumHeight = 3f;
    public float maximumHeight = 5f;

    [Header("Placement Adjustment")]
    public float groundOffset = 0f;

    private const string ContainerName = "Generated_Trees";

    [ContextMenu("Generate Trees")]
    public void GenerateTrees()
    {
        if (grassIsland == null ||
            boardGenerator == null ||
            treePrefabs == null ||
            treePrefabs.Length == 0)
        {
            Debug.LogWarning(
                "Assign the island, board and tree models."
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

        ClearTrees();

        GameObject container =
            new GameObject(ContainerName);

        container.transform.SetParent(transform, false);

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

        System.Random random =
            new System.Random(randomSeed);

        List<Vector3> placedTrees =
            new List<Vector3>();

        List<Vector3> obstacles =
            new List<Vector3>();

        // Find tiles, arrows and signs.
        foreach (Transform item in
            boardGenerator.GetComponentsInChildren<Transform>())
        {
            if (item.name.StartsWith("Tile_") ||
                item.name.StartsWith("DirectionArrow_") ||
                item.name.Contains("START_Sign") ||
                item.name.Contains("FINISH_Sign"))
            {
                obstacles.Add(item.position);
            }
        }

        int attempts = 0;
        int maxAttempts = treeCount * 150;

        while (placedTrees.Count < treeCount &&
               attempts < maxAttempts)
        {
            attempts++;

            float angle =
                (float)random.NextDouble() *
                Mathf.PI * 2f;

            // Keep most trees near the perimeter.
            float distance = Mathf.Lerp(
                0.78f,
                1f,
                (float)random.NextDouble()
            );

            Vector3 position = new Vector3(
                center.x + Mathf.Cos(angle) *
                radiusX * distance,

                groundY,

                center.z + Mathf.Sin(angle) *
                radiusZ * distance
            );

            bool valid = true;

            // Avoid board tiles and signs.
            foreach (Vector3 obstacle in obstacles)
            {
                if (HorizontalDistance(
                    position, obstacle) < boardClearance)
                {
                    valid = false;
                    break;
                }
            }

            if (!valid)
                continue;

            // Avoid overlapping tree positions.
            foreach (Vector3 treePosition in placedTrees)
            {
                if (HorizontalDistance(
                    position, treePosition) < minimumSpacing)
                {
                    valid = false;
                    break;
                }
            }

            if (!valid)
                continue;

            int modelIndex =
                random.Next(treePrefabs.Length);

            GameObject prefab = treePrefabs[modelIndex];

            if (prefab == null)
                continue;

            GameObject tree;

#if UNITY_EDITOR
            if (!Application.isPlaying &&
                PrefabUtility.IsPartOfPrefabAsset(prefab))
            {
                tree = (GameObject)
                    PrefabUtility.InstantiatePrefab(
                        prefab,
                        container.transform
                    );
            }
            else
#endif
            {
                tree = Instantiate(
                    prefab,
                    container.transform
                );
            }

            tree.name =
                "Tree_" +
                (placedTrees.Count + 1).ToString("00");

            tree.transform.position = position;

            tree.transform.rotation = Quaternion.Euler(
                0f,
                (float)random.NextDouble() * 360f,
                0f
            );

            // Normalize different model heights.
            Bounds treeBounds = GetModelBounds(tree);

            float targetHeight = Mathf.Lerp(
                minimumHeight,
                maximumHeight,
                (float)random.NextDouble()
            );

            if (treeBounds.size.y > 0.001f)
            {
                float scale =
                    targetHeight / treeBounds.size.y;

                tree.transform.localScale *= scale;
            }

            // Align the bottom of the model with the grass.
            treeBounds = GetModelBounds(tree);

            tree.transform.position += Vector3.up *
                (groundY - treeBounds.min.y);

            placedTrees.Add(position);
        }

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            Undo.RegisterCreatedObjectUndo(
                container,
                "Generate Trees"
            );

            UnityEditor.SceneManagement.EditorSceneManager
                .MarkSceneDirty(gameObject.scene);
        }
#endif

        Debug.Log(
            "Generated " + placedTrees.Count +
            " out of " + treeCount + " trees."
        );
    }

    float HorizontalDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;

        return Vector3.Distance(a, b);
    }

    Bounds GetModelBounds(GameObject model)
    {
        Renderer[] renderers =
            model.GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
            return new Bounds(
                model.transform.position,
                Vector3.zero
            );

        Bounds bounds = renderers[0].bounds;

        foreach (Renderer item in renderers)
            bounds.Encapsulate(item.bounds);

        return bounds;
    }

    [ContextMenu("Clear Trees")]
    public void ClearTrees()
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
