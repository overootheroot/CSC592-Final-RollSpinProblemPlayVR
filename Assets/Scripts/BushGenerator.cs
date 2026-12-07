
using UnityEngine;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class BushGenerator : MonoBehaviour
{
    [Header("Scene References")]
    public Transform grassIsland;
    public Transform boardGenerator;
    public Transform treesParent;

    [Header("Bush Models")]
    public GameObject[] bushPrefabs;

    [Header("Bush Placement")]
    public int bushCount = 18;
    public int randomSeed = 78;
    public float edgePadding = 1.5f;
    public float minimumSpacing = 1.8f;
    public float boardClearance = 2.5f;
    public float treeClearance = 1.5f;

    [Header("Bush Height")]
    public float minimumHeight = 0.6f;
    public float maximumHeight = 1.2f;

    [Header("Placement Adjustment")]
    public float groundOffset = 0f;

    private const string ContainerName = "Generated_Bushes";

    [ContextMenu("Generate Bushes")]
    public void GenerateBushes()
    {
        if (grassIsland == null ||
            boardGenerator == null ||
            bushPrefabs == null ||
            bushPrefabs.Length == 0)
        {
            Debug.LogWarning(
                "Assign the island, board and bush models."
            );
            return;
        }

        List<GameObject> validPrefabs =
            new List<GameObject>();

        foreach (GameObject prefab in bushPrefabs)
        {
            if (prefab != null)
                validPrefabs.Add(prefab);
        }

        if (validPrefabs.Count == 0)
        {
            Debug.LogWarning(
                "Bush prefab slots are empty."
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

        ClearBushes();

        GameObject container =
            new GameObject(ContainerName);

        container.transform.SetParent(transform, false);

        System.Random random =
            new System.Random(randomSeed);

        List<Vector3> placedBushes =
            new List<Vector3>();

        List<Vector3> boardObstacles =
            new List<Vector3>();

        List<Vector3> treeObstacles =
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

        // Locate existing generated trees.
        if (treesParent != null)
        {
            foreach (Transform item in
                treesParent.GetComponentsInChildren<Transform>())
            {
                if (item.name.StartsWith("Tree_"))
                {
                    treeObstacles.Add(item.position);
                }
            }
        }

        int attempts = 0;
        int maxAttempts = bushCount * 250;

        while (placedBushes.Count < bushCount &&
               attempts < maxAttempts)
        {
            attempts++;

            float angle =
                (float)random.NextDouble() *
                Mathf.PI * 2f;

            // Spread bushes around the outer grass area.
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

            bool valid = true;

            // Avoid board objects.
            foreach (Vector3 obstacle in boardObstacles)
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

            // Avoid existing trees.
            foreach (Vector3 tree in treeObstacles)
            {
                if (HorizontalDistance(
                    position, tree) < treeClearance)
                {
                    valid = false;
                    break;
                }
            }

            if (!valid)
                continue;

            // Prevent bushes from overlapping.
            foreach (Vector3 bush in placedBushes)
            {
                if (HorizontalDistance(
                    position, bush) < minimumSpacing)
                {
                    valid = false;
                    break;
                }
            }

            if (!valid)
                continue;

            GameObject prefab =
                validPrefabs[random.Next(validPrefabs.Count)];

            GameObject newBush;

#if UNITY_EDITOR
            if (!Application.isPlaying &&
                PrefabUtility.IsPartOfPrefabAsset(prefab))
            {
                newBush = (GameObject)
                    PrefabUtility.InstantiatePrefab(
                        prefab,
                        container.transform
                    );
            }
            else
#endif
            {
                newBush = Instantiate(
                    prefab,
                    container.transform
                );
            }

            newBush.name =
                "Bush_" +
                (placedBushes.Count + 1).ToString("00");

            newBush.transform.position = position;

            // Random rotation.
            newBush.transform.rotation =
                Quaternion.Euler(
                    0f,
                    (float)random.NextDouble() * 360f,
                    0f
                );

            // Randomize and normalize bush height.
            Bounds bushBounds = GetModelBounds(newBush);

            float targetHeight = Mathf.Lerp(
                minimumHeight,
                maximumHeight,
                (float)random.NextDouble()
            );

            if (bushBounds.size.y > 0.001f)
            {
                float scale =
                    targetHeight / bushBounds.size.y;

                newBush.transform.localScale *= scale;
            }

            // Align the bottom of the bush with the grass.
            bushBounds = GetModelBounds(newBush);

            newBush.transform.position += Vector3.up *
                (groundY - bushBounds.min.y);

            placedBushes.Add(position);
        }

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            Undo.RegisterCreatedObjectUndo(
                container,
                "Generate Bushes"
            );

            UnityEditor.SceneManagement.EditorSceneManager
                .MarkSceneDirty(gameObject.scene);
        }
#endif

        Debug.Log(
            "Generated " + placedBushes.Count +
            " out of " + bushCount + " bushes."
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

    [ContextMenu("Clear Bushes")]
    public void ClearBushes()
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
