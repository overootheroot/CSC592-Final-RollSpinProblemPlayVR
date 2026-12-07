
using UnityEngine;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class StoneGenerator : MonoBehaviour
{
    [Header("Scene References")]
    public Transform grassIsland;
    public Transform boardGenerator;
    public Transform treesParent;
    public Transform bushesParent;
    public Transform flowersParent;
    public Transform mushroomsParent;

    [Header("Stone Models")]
    public GameObject[] stonePrefabs;

    [Header("Stone Placement")]
    public int stoneCount = 18;
    public int randomSeed = 315;
    public float edgePadding = 1.5f;
    public float minimumSpacing = 1.5f;
    public float boardClearance = 3f;
    public float treeClearance = 1.2f;
    public float bushClearance = 1.2f;
    public float flowerClearance = 0.7f;
    public float mushroomClearance = 0.7f;

    [Header("Stone Height")]
    public float minimumHeight = 0.4f;
    public float maximumHeight = 1.1f;

    [Header("Placement Adjustment")]
    public float groundOffset = -0.05f;

    private const string ContainerName =
        "Generated_Stones";

    [ContextMenu("Generate Stones")]
    public void GenerateStones()
    {
        if (grassIsland == null ||
            boardGenerator == null ||
            stonePrefabs == null)
        {
            Debug.LogWarning(
                "Assign island, board and stone models."
            );
            return;
        }

        List<GameObject> validPrefabs =
            new List<GameObject>();

        foreach (GameObject prefab in stonePrefabs)
        {
            if (prefab != null)
                validPrefabs.Add(prefab);
        }

        if (validPrefabs.Count == 0)
        {
            Debug.LogWarning(
                "Stone prefab slots are empty."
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

        ClearStones();

        GameObject container =
            new GameObject(ContainerName);

        container.transform.SetParent(transform, false);

        System.Random random =
            new System.Random(randomSeed);

        List<Vector3> placedStones =
            new List<Vector3>();

        List<Vector3> boardObstacles =
            new List<Vector3>();

        List<Vector3> treeObstacles =
            GetPositions(treesParent, "Tree_");

        List<Vector3> bushObstacles =
            GetPositions(bushesParent, "Bush_");

        List<Vector3> flowerObstacles =
            GetPositions(flowersParent, "Flower_");

        List<Vector3> mushroomObstacles =
            GetPositions(mushroomsParent, "Mushroom_");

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
        int maxAttempts = stoneCount * 400;

        while (placedStones.Count < stoneCount &&
               attempts < maxAttempts)
        {
            attempts++;

            float angle =
                (float)random.NextDouble() *
                Mathf.PI * 2f;

            // Prefer the outer areas of the island.
            float distance = Mathf.Lerp(
                0.55f,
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

            // Avoid board tiles and signs.
            if (IsTooClose(
                position,
                boardObstacles,
                boardClearance))
                continue;

            // Avoid trees.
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

            // Avoid mushrooms.
            if (IsTooClose(
                position,
                mushroomObstacles,
                mushroomClearance))
                continue;

            // Prevent stones from overlapping.
            if (IsTooClose(
                position,
                placedStones,
                minimumSpacing))
                continue;

            GameObject prefab =
                validPrefabs[random.Next(validPrefabs.Count)];

            GameObject stone;

#if UNITY_EDITOR
            if (!Application.isPlaying &&
                PrefabUtility.IsPartOfPrefabAsset(prefab))
            {
                stone = (GameObject)
                    PrefabUtility.InstantiatePrefab(
                        prefab,
                        container.transform
                    );
            }
            else
#endif
            {
                stone = Instantiate(
                    prefab,
                    container.transform
                );
            }

            stone.name =
                "Stone_" +
                (placedStones.Count + 1).ToString("00");

            stone.transform.position = position;

            // Random rotation and slight natural tilt.
            stone.transform.rotation =
                Quaternion.Euler(
                    Mathf.Lerp(
                        -8f, 8f,
                        (float)random.NextDouble()
                    ),

                    (float)random.NextDouble() * 360f,

                    Mathf.Lerp(
                        -8f, 8f,
                        (float)random.NextDouble()
                    )
                );

            // Normalize and randomize stone height.
            Bounds stoneBounds =
                GetModelBounds(stone);

            float targetHeight = Mathf.Lerp(
                minimumHeight,
                maximumHeight,
                (float)random.NextDouble()
            );

            if (stoneBounds.size.y > 0.001f)
            {
                float scale =
                    targetHeight / stoneBounds.size.y;

                stone.transform.localScale *= scale;
            }

            // Slightly embed the stone into the grass.
            stoneBounds = GetModelBounds(stone);

            stone.transform.position += Vector3.up *
                (groundY - stoneBounds.min.y);

            placedStones.Add(position);
        }

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            Undo.RegisterCreatedObjectUndo(
                container,
                "Generate Stones"
            );

            UnityEditor.SceneManagement.EditorSceneManager
                .MarkSceneDirty(gameObject.scene);
        }
#endif

        Debug.Log(
            "Generated " + placedStones.Count +
            " out of " + stoneCount + " stones."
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
            bounds.Encapsulate(item.bounds);

        return bounds;
    }

    [ContextMenu("Clear Stones")]
    public void ClearStones()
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
