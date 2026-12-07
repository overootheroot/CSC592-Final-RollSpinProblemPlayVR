
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class AutomaticDiceCalibration : MonoBehaviour
{
    public DiceRollController diceController;

    private readonly Vector3[] directions =
    {
        Vector3.right,
        Vector3.left,
        Vector3.up,
        Vector3.down,
        Vector3.forward,
        Vector3.back
    };

    private void Awake()
    {
        Calibrate();
    }

    [ContextMenu("Automatically Detect Dice Faces")]
    public void Calibrate()
    {
        if (diceController == null)
            diceController = GetComponent<DiceRollController>();

        if (diceController == null ||
            diceController.dice1 == null)
        {
            Debug.LogError("Dice controller or Dice_1 missing.");
            return;
        }

        MeshFilter filter =
            diceController.dice1.GetComponent<MeshFilter>();

        MeshRenderer renderer =
            diceController.dice1.GetComponent<MeshRenderer>();

        if (filter == null || renderer == null)
        {
            Debug.LogError("Dice mesh or renderer missing.");
            return;
        }

        Mesh mesh = filter.sharedMesh;

        if (mesh == null || !mesh.isReadable)
        {
            Debug.LogError(
                "Enable Read/Write in dice model import settings.");
            return;
        }

        Material[] materials = renderer.sharedMaterials;

        int dotSubmesh = -1;

        for (int i = 0; i < materials.Length; i++)
        {
            if (materials[i] != null &&
                materials[i].name.ToLowerInvariant()
                    .Contains("dots"))
            {
                dotSubmesh = i;
                break;
            }
        }

        if (dotSubmesh < 0 ||
            dotSubmesh >= mesh.subMeshCount)
        {
            Debug.LogError("Dots material not found.");
            return;
        }

        Vector3[] vertices = mesh.vertices;
        int[] triangles = mesh.GetTriangles(dotSubmesh);

        float tolerance =
            mesh.bounds.size.magnitude * 0.00001f;

        tolerance = Mathf.Max(tolerance, 0.00000001f);

        // Weld matching vertices to handle imported seams.
        Dictionary<Vector3Int, int> lookup =
            new Dictionary<Vector3Int, int>();

        List<Vector3> points = new List<Vector3>();
        List<int> parents = new List<int>();

        int[] welded = new int[vertices.Length];

        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 v = vertices[i];

            Vector3Int key = new Vector3Int(
                Mathf.RoundToInt(v.x / tolerance),
                Mathf.RoundToInt(v.y / tolerance),
                Mathf.RoundToInt(v.z / tolerance));

            if (!lookup.TryGetValue(key, out int id))
            {
                id = points.Count;
                lookup.Add(key, id);
                points.Add(v);
                parents.Add(id);
            }

            welded[i] = id;
        }

        HashSet<int> used = new HashSet<int>();

        // Connect triangles belonging to each dot.
        for (int i = 0; i < triangles.Length; i += 3)
        {
            int a = welded[triangles[i]];
            int b = welded[triangles[i + 1]];
            int c = welded[triangles[i + 2]];

            Union(parents, a, b);
            Union(parents, b, c);

            used.Add(a);
            used.Add(b);
            used.Add(c);
        }

        Dictionary<int, List<Vector3>> groups =
            new Dictionary<int, List<Vector3>>();

        foreach (int id in used)
        {
            int root = Find(parents, id);

            if (!groups.ContainsKey(root))
                groups[root] = new List<Vector3>();

            groups[root].Add(points[id]);
        }

        int[] counts = new int[6];

        Vector3 meshCenter = mesh.bounds.center;

        // Determine which face contains each dot.
        foreach (List<Vector3> group in groups.Values)
        {
            Vector3 center = Vector3.zero;

            foreach (Vector3 point in group)
                center += point;

            center /= group.Count;

            Vector3 offset = center - meshCenter;

            int bestFace = 0;
            float bestDot = float.NegativeInfinity;

            for (int i = 0; i < 6; i++)
            {
                float dot =
                    Vector3.Dot(offset, directions[i]);

                if (dot > bestDot)
                {
                    bestDot = dot;
                    bestFace = i;
                }
            }

            counts[bestFace]++;
        }

        Vector3[] detectedFaces = new Vector3[6];
        bool[] found = new bool[6];

        if (groups.Count != 21)
        {
            Debug.LogError(
                "Expected 21 dots, detected " + groups.Count);

            return;
        }

        for (int i = 0; i < 6; i++)
        {
            int number = counts[i];

            if (number < 1 || number > 6 ||
                found[number - 1])
            {
                Debug.LogError(
                    "Automatic face detection failed.");

                return;
            }

            found[number - 1] = true;

            detectedFaces[number - 1] = directions[i];
        }

        // Replace the guessed mapping with actual mesh data.
        diceController.faceDirections = detectedFaces;

        Debug.Log(
            "SUCCESS: All 21 dice dots detected!");

        for (int i = 0; i < 6; i++)
        {
            Debug.Log(
                $"Face {i + 1}: {detectedFaces[i]}");
        }

        Debug.Log(
            "Automatic dice calibration complete.");
    }

    private int Find(List<int> parents, int x)
    {
        while (parents[x] != x)
        {
            parents[x] = parents[parents[x]];
            x = parents[x];
        }

        return x;
    }

    private void Union(List<int> parents, int a, int b)
    {
        int rootA = Find(parents, a);
        int rootB = Find(parents, b);

        if (rootA != rootB)
            parents[rootB] = rootA;
    }
}
