
using UnityEngine;
using TMPro;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

public class BoardGenerator : MonoBehaviour
{
    [Header("Board Settings")]
    public GameObject tilePrefab;
    public int totalTiles = 20;
    public int columns = 5;
    public float spacing = 3.5f;
    public bool windingLayout = true;

    [Header("Tile Geometry")]
    public float tileWidth = 3f;
    public float tileDepth = 3f;
    public float tileHeight = 0.4f;
    public float cornerRadius = 0.32f;
    public float bevelSize = 0.08f;

    [Range(3, 12)]
    public int cornerSegments = 6;

    [Header("Existing Materials")]
    public Material startMaterial;
    public Material pathMaterial;
    public Material movementMaterial;
    public Material conversationMaterial;
    public Material mathMaterial;
    public Material rewardMaterial;
    public Material finishMaterial;

    [Header("Playful Tile Labels")]
    public TMP_FontAsset tileFont;
    public float numberSize = 8f;
    public float specialNumberSize = 7f;
    public float titleSize = 6f;
    public float activitySize = 2.5f;

    public Color labelColor = Color.white;
    public Color outlineColor =
        new Color32(38, 50, 56, 255);

    [Range(0f, 0.5f)]
    public float outlineWidth = 0.15f;

    [Header("Decorations")]
    public bool showBorders = true;
    public bool showActivityIcons = true;
    public bool showDirectionArrows = true;
    public bool showWoodenSigns = true;

    [Header("Player Destinations")]
    public Transform[] tilePositions;

    private Material whiteMaterial;
    private Material goldMaterial;
    private Material darkGoldMaterial;
    private Material woodMaterial;
    private Material darkWoodMaterial;
    private Material borderMaterial;

    private Dictionary<Material, Material> sideMaterials =
        new Dictionary<Material, Material>();

    // MAIN BOARD GENERATION

    [ContextMenu("Generate Board")]
    public void GenerateBoard()
    {
        if (tileFont == null)
        {
            Debug.LogError("Assign the Lilita One font!");
            return;
        }

        if (startMaterial == null ||
            pathMaterial == null ||
            movementMaterial == null ||
            conversationMaterial == null ||
            mathMaterial == null ||
            rewardMaterial == null ||
            finishMaterial == null)
        {
            Debug.LogError("Assign all seven tile materials!");
            return;
        }

        if (totalTiles < 2 || columns < 1)
        {
            Debug.LogError("Invalid board settings!");
            return;
        }

        ClearBoard();
        sideMaterials.Clear();
        CreateDecorationMaterials();

        tilePositions = new Transform[totalTiles];

        Vector3[] positions = new Vector3[totalTiles];

        for (int i = 0; i < totalTiles; i++)
        {
            positions[i] = GetTilePosition(i);
        }

        for (int i = 0; i < totalTiles; i++)
        {
            CreateTile(i, positions[i]);
        }

        if (showDirectionArrows)
        {
            for (int i = 0; i < totalTiles - 1; i++)
            {
                CreateDirectionArrow(
                    positions[i],
                    positions[i + 1],
                    i
                );
            }
        }

        if (showWoodenSigns)
        {
            CreateSign(
                "START",
                positions[0] + new Vector3(-2.5f, 0, 0)
            );

            CreateSign(
                "FINISH",
                positions[totalTiles - 1] +
                new Vector3(-2.5f, 0, 0)
            );
        }

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(gameObject.scene);
        }
#endif

        Debug.Log(
            "Adventure board generated successfully: " +
            totalTiles + " tiles!"
        );
    }

    // WINDING BOARD LAYOUT

    Vector3 GetTilePosition(int index)
    {
        if (windingLayout && totalTiles == 20)
        {
            Vector2[] layout =
            {
                new Vector2(0, 0),
                new Vector2(1, 0),
                new Vector2(2, 0.1f),
                new Vector2(3, 0.35f),
                new Vector2(4, 0.8f),

                new Vector2(4.7f, 1.7f),
                new Vector2(4.2f, 2.6f),
                new Vector2(3.2f, 2.9f),
                new Vector2(2.2f, 2.8f),
                new Vector2(1.2f, 2.6f),

                new Vector2(0.2f, 2.8f),
                new Vector2(-0.5f, 3.6f),
                new Vector2(-0.2f, 4.6f),
                new Vector2(0.8f, 5.1f),
                new Vector2(1.8f, 5.2f),

                new Vector2(2.8f, 5.2f),
                new Vector2(3.8f, 5.4f),
                new Vector2(4.5f, 6.2f),
                new Vector2(3.9f, 7.1f),
                new Vector2(2.9f, 7.4f)
            };

            return new Vector3(
                layout[index].x * spacing,
                0,
                layout[index].y * spacing
            );
        }

        int row = index / columns;
        int col = index % columns;

        if (row % 2 != 0)
            col = columns - 1 - col;

        return new Vector3(
            col * spacing,
            0,
            row * spacing
        );
    }

    // CREATE INDIVIDUAL TILE

    void CreateTile(int index, Vector3 position)
    {
        GameObject root = new GameObject(
            "Tile_" + index.ToString("00")
        );

        root.transform.SetParent(transform, false);
        root.transform.localPosition = position;

        Material topMaterial = GetMaterial(index);
        Material sideMaterial = GetSideMaterial(topMaterial);

        GameObject tile = new GameObject("TileMesh");
        tile.transform.SetParent(root.transform, false);

        MeshFilter filter = tile.AddComponent<MeshFilter>();
        MeshRenderer renderer = tile.AddComponent<MeshRenderer>();

        Mesh tileMesh = CreateRoundedTileMesh();

        filter.sharedMesh = SaveGeneratedMesh(
            tileMesh, "RoundedTile"
        );

        renderer.sharedMaterials = new Material[]
        {
            topMaterial,
            sideMaterial
        };

        BoxCollider collider = tile.AddComponent<BoxCollider>();

        collider.center =
            new Vector3(0, tileHeight / 2f, 0);

        collider.size =
            new Vector3(tileWidth, tileHeight, tileDepth);

        if (showBorders)
        {
            CreateBorder(root.transform);
        }

        CreateTileLabels(root.transform, index);

        if (showActivityIcons)
        {
            CreateActivityIcon(root.transform, index);
        }

        GameObject destination =
            new GameObject("Destination");

        destination.transform.SetParent(
            root.transform, false
        );

        destination.transform.localPosition =
            new Vector3(0, tileHeight + 0.02f, 0);

        tilePositions[index] = destination.transform;
    }

    // MATERIAL SELECTION

    Material GetMaterial(int index)
    {
        if (index == 0)
            return startMaterial;

        if (index == totalTiles - 1)
            return finishMaterial;

        switch (index)
        {
            case 3:
            case 10:
            case 16:
                return movementMaterial;

            case 5:
            case 12:
            case 17:
                return conversationMaterial;

            case 7:
            case 14:
                return mathMaterial;

            case 9:
            case 18:
                return rewardMaterial;

            default:
                return pathMaterial;
        }
    }

    string GetActivity(int index)
    {
        if (index == 0)
            return "LET'S GO!";

        if (index == totalTiles - 1)
            return "YOU DID IT!";

        switch (index)
        {
            case 3:
            case 10:
            case 16:
                return "MOVE!";

            case 5:
            case 12:
            case 17:
                return "LET'S TALK";

            case 7:
            case 14:
                return "MATH TIME";

            case 9:
            case 18:
                return "STAR BONUS";

            default:
                return "";
        }
    }

    // ROUNDED TILE OUTLINE

    List<Vector3> RoundedOutline(
        float width,
        float depth,
        float radius,
        float height)
    {
        List<Vector3> points = new List<Vector3>();

        float halfW = width / 2f;
        float halfD = depth / 2f;

        radius = Mathf.Clamp(
            radius, 0.01f,
            Mathf.Min(halfW, halfD)
        );

        Vector2[] centers =
        {
            new Vector2(halfW - radius, halfD - radius),
            new Vector2(-halfW + radius, halfD - radius),
            new Vector2(-halfW + radius, -halfD + radius),
            new Vector2(halfW - radius, -halfD + radius)
        };

        for (int corner = 0; corner < 4; corner++)
        {
            for (int step = 0; step <= cornerSegments; step++)
            {
                float angle =
                    (corner * 90f +
                    step * 90f / cornerSegments)
                    * Mathf.Deg2Rad;

                points.Add(new Vector3(
                    centers[corner].x +
                    Mathf.Cos(angle) * radius,
                    height,
                    centers[corner].y +
                    Mathf.Sin(angle) * radius
                ));
            }
        }

        return points;
    }

    // PROCEDURAL BEVELED MESH

    Mesh CreateRoundedTileMesh()
    {
        List<Vector3> vertices = new List<Vector3>();
        List<Vector2> uv = new List<Vector2>();

        List<int> topTriangles = new List<int>();
        List<int> sideTriangles = new List<int>();

        float bevel = Mathf.Clamp(
            bevelSize, 0.01f, tileHeight * 0.4f
        );

        List<Vector3>[] rings =
        {
            RoundedOutline(
                tileWidth - bevel * 2,
                tileDepth - bevel * 2,
                cornerRadius - bevel,
                0
            ),

            RoundedOutline(
                tileWidth,
                tileDepth,
                cornerRadius,
                bevel
            ),

            RoundedOutline(
                tileWidth,
                tileDepth,
                cornerRadius,
                tileHeight - bevel
            ),

            RoundedOutline(
                tileWidth - bevel * 2,
                tileDepth - bevel * 2,
                cornerRadius - bevel,
                tileHeight
            )
        };

        int count = rings[0].Count;

        foreach (List<Vector3> ring in rings)
        {
            foreach (Vector3 p in ring)
            {
                vertices.Add(p);

                uv.Add(new Vector2(
                    p.x / tileWidth + 0.5f,
                    p.z / tileDepth + 0.5f
                ));
            }
        }

        for (int ring = 0; ring < 3; ring++)
        {
            for (int i = 0; i < count; i++)
            {
                int next = (i + 1) % count;

                int a = ring * count + i;
                int b = ring * count + next;
                int c = (ring + 1) * count + i;
                int d = (ring + 1) * count + next;

                List<int> triangles =
                    ring == 2 ? topTriangles : sideTriangles;

                triangles.Add(a);
                triangles.Add(c);
                triangles.Add(b);

                triangles.Add(b);
                triangles.Add(c);
                triangles.Add(d);
            }
        }

        // Top surface
        int center = vertices.Count;

        vertices.Add(
            new Vector3(0, tileHeight, 0)
        );

        uv.Add(new Vector2(0.5f, 0.5f));

        int topRing = count * 3;

        for (int i = 0; i < count; i++)
        {
            int next = (i + 1) % count;

            topTriangles.Add(center);
            topTriangles.Add(topRing + next);
            topTriangles.Add(topRing + i);
        }

        // Bottom surface
        int bottomCenter = vertices.Count;
        vertices.Add(Vector3.zero);
        uv.Add(new Vector2(0.5f, 0.5f));

        for (int i = 0; i < count; i++)
        {
            sideTriangles.Add(bottomCenter);
            sideTriangles.Add(i);
            sideTriangles.Add((i + 1) % count);
        }

        Mesh mesh = new Mesh();
        mesh.name = "RoundedAdventureTile";

        mesh.SetVertices(vertices);
        mesh.SetUVs(0, uv);

        mesh.subMeshCount = 2;

        mesh.SetTriangles(topTriangles, 0);
        mesh.SetTriangles(sideTriangles, 1);

        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();

        return mesh;
    }

    // DECORATIVE TILE BORDER

    void CreateBorder(Transform parent)
    {
        GameObject border = new GameObject("DecorativeBorder");

        border.transform.SetParent(parent, false);

        LineRenderer line = border.AddComponent<LineRenderer>();

        List<Vector3> points = RoundedOutline(
            tileWidth - 0.32f,
            tileDepth - 0.32f,
            cornerRadius,
            tileHeight + 0.012f
        );

        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = points.Count;
        line.SetPositions(points.ToArray());

        line.startWidth = 0.055f;
        line.endWidth = 0.055f;

        line.numCornerVertices = 4;
        line.numCapVertices = 4;

        line.alignment = LineAlignment.TransformZ;

        // Rotate the line's facing plane upward.
        border.transform.localRotation =
            Quaternion.Euler(90, 0, 0);

        for (int i = 0; i < points.Count; i++)
        {
            Vector3 p = points[i];

            line.SetPosition(i, new Vector3(
                p.x, p.z, -p.y
            ));
        }

        line.sharedMaterial = borderMaterial;

        line.shadowCastingMode =
            UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    // TILE NUMBERS AND LABELS

    void CreateTileLabels(Transform parent, int index)
    {
        string activity = GetActivity(index);

        bool endpoint =
            index == 0 || index == totalTiles - 1;

        string number =
            index == 0 ? "START" :
            index == totalTiles - 1 ? "FINISH" :
            index.ToString();

        bool hasIcon =
            activity != "" &&
            !endpoint &&
            showActivityIcons;

        CreateFlatText(
            parent,
            "TileLabel",
            number,
            new Vector3(
                0,
                tileHeight + 0.025f,
                hasIcon ? 0.85f : 0.15f
            ),
            endpoint ? titleSize :
            hasIcon ? specialNumberSize : numberSize,
            new Vector2(2.6f, 1.1f),
            labelColor
        );

        if (activity != "")
        {
            CreateFlatText(
                parent,
                "ActivityLabel",
                activity,
                new Vector3(
                    0,
                    tileHeight + 0.025f,
                    -1.0f
                ),
                activitySize,
                new Vector2(2.5f, 0.5f),
                labelColor
            );
        }
    }

    void CreateFlatText(
        Transform parent,
        string objectName,
        string content,
        Vector3 position,
        float size,
        Vector2 area,
        Color color)
    {
        GameObject obj = new GameObject(objectName);

        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;

        obj.transform.localRotation =
            Quaternion.Euler(90, 0, 0);

        TextMeshPro text = obj.AddComponent<TextMeshPro>();

        text.font = tileFont;
        text.text = content;
        text.fontSize = size;
        text.color = color;

        text.alignment = TextAlignmentOptions.Center;
        text.textWrappingMode = TextWrappingModes.NoWrap;

        text.rectTransform.sizeDelta = area;

        text.enableAutoSizing = true;
        text.fontSizeMin = 1f;
        text.fontSizeMax = size;

        text.outlineColor = outlineColor;
        text.outlineWidth = outlineWidth;
    }

    // ACTIVITY SYMBOLS

    void CreateActivityIcon(Transform parent, int index)
    {
        if (index == 0 || index == totalTiles - 1)
            return;

        Material mat = GetMaterial(index);

        GameObject icon = new GameObject("ActivityIcon");

        icon.transform.SetParent(parent, false);

        icon.transform.localPosition =
            new Vector3(0, tileHeight + 0.045f, -0.12f);

        if (mat == movementMaterial)
        {
            CreateRunningIcon(icon.transform);
        }
        else if (mat == conversationMaterial)
        {
            CreateConversationIcon(icon.transform);
        }
        else if (mat == rewardMaterial)
        {
            CreateStarIcon(icon.transform);
        }
        else if (mat == mathMaterial)
        {
            CreateFlatText(
                icon.transform,
                "QuestionMark",
                "?",
                Vector3.zero,
                12f,
                new Vector2(1.5f, 1.3f),
                Color.white
            );
        }
        else
        {
            RemoveObject(icon);
        }
    }

    // BLUE CONVERSATION SYMBOL

    void CreateConversationIcon(Transform parent)
    {
        CreateShape(
            parent,
            "SpeechBubble",
            PrimitiveType.Sphere,
            Vector3.zero,
            new Vector3(1.45f, 0.075f, 0.95f),
            whiteMaterial
        );

        Vector2[] tail =
        {
            new Vector2(-0.5f, -0.2f),
            new Vector2(-0.65f, -0.65f),
            new Vector2(-0.05f, -0.35f)
        };

        CreatePolygon(
            parent,
            "BubbleTail",
            tail,
            0.035f,
            whiteMaterial
        );

        for (int i = 0; i < 3; i++)
        {
            CreateShape(
                parent,
                "BubbleDot_" + i,
                PrimitiveType.Sphere,
                new Vector3(
                    -0.32f + i * 0.32f,
                    0.05f,
                    0
                ),
                new Vector3(0.15f, 0.035f, 0.15f),
                conversationMaterial
            );
        }
    }

    // YELLOW STAR SYMBOL

    void CreateStarIcon(Transform parent)
    {
        Vector2[] points = new Vector2[10];

        for (int i = 0; i < 10; i++)
        {
            float angle =
                (90f + i * 36f) * Mathf.Deg2Rad;

            float radius =
                i % 2 == 0 ? 0.7f : 0.33f;

            points[i] = new Vector2(
                Mathf.Cos(angle) * radius,
                Mathf.Sin(angle) * radius
            );
        }

        CreatePolygon(
            parent,
            "StarOutline",
            points,
            0,
            darkGoldMaterial
        );

        Vector2[] inner = new Vector2[10];

        for (int i = 0; i < 10; i++)
            inner[i] = points[i] * 0.86f;

        CreatePolygon(
            parent,
            "GoldenStar",
            inner,
            0.015f,
            whiteMaterial
        );
    }

    // RED RUNNING PERSON SYMBOL

    void CreateRunningIcon(Transform parent)
    {
        CreateShape(
            parent,
            "Head",
            PrimitiveType.Sphere,
            new Vector3(0.25f, 0.02f, 0.55f),
            new Vector3(0.29f, 0.09f, 0.29f),
            whiteMaterial
        );

        Vector3 shoulder =
            new Vector3(0.08f, 0, 0.32f);

        Vector3 hip =
            new Vector3(-0.13f, 0, -0.12f);

        CreateLimb(parent, shoulder, hip, 0.19f);

        // Front arm
        Vector3 elbow =
            new Vector3(0.42f, 0, 0.08f);

        CreateLimb(parent, shoulder, elbow, 0.14f);

        CreateLimb(
            parent,
            elbow,
            new Vector3(0.65f, 0, 0.32f),
            0.14f
        );

        // Rear arm
        Vector3 rearElbow =
            new Vector3(-0.35f, 0, 0.4f);

        CreateLimb(parent, shoulder, rearElbow, 0.14f);

        CreateLimb(
            parent,
            rearElbow,
            new Vector3(-0.58f, 0, 0.1f),
            0.14f
        );

        // Front leg
        Vector3 knee =
            new Vector3(0.3f, 0, -0.28f);

        CreateLimb(parent, hip, knee, 0.17f);

        CreateLimb(
            parent,
            knee,
            new Vector3(0.08f, 0, -0.67f),
            0.17f
        );

        // Rear leg
        CreateLimb(
            parent,
            hip,
            new Vector3(-0.65f, 0, -0.55f),
            0.17f
        );
    }

    void CreateLimb(
        Transform parent,
        Vector3 start,
        Vector3 end,
        float thickness)
    {
        Vector3 direction = end - start;

        GameObject limb = CreateShape(
            parent,
            "Limb",
            PrimitiveType.Capsule,
            (start + end) / 2f,
            new Vector3(
                thickness,
                direction.magnitude / 2f + thickness / 2f,
                thickness
            ),
            whiteMaterial
        );

        limb.transform.localRotation =
            Quaternion.FromToRotation(
                Vector3.up,
                direction.normalized
            );
    }

    // FUNKY DIRECTIONAL ARROWS

    void CreateDirectionArrow(
        Vector3 from,
        Vector3 to,
        int index)
    {
        Vector3 direction = (to - from).normalized;

        GameObject arrow = new GameObject(
            "DirectionArrow_" + index.ToString("00")
        );

        arrow.transform.SetParent(transform, false);

        arrow.transform.localPosition =
            (from + to) / 2f +
            new Vector3(0, tileHeight + 0.05f, 0);

        arrow.transform.localRotation =
            Quaternion.LookRotation(direction, Vector3.up);

        Vector2[] points =
        {
            new Vector2(-0.14f, -0.40f),
            new Vector2(0.14f, -0.40f),
            new Vector2(0.14f, 0.02f),
            new Vector2(0.34f, 0.02f),
            new Vector2(0, 0.45f),
            new Vector2(-0.34f, 0.02f),
            new Vector2(-0.14f, 0.02f)
        };

        CreatePolygon(
            arrow.transform,
            "ArrowOutline",
            points,
            0,
            darkGoldMaterial
        );

        Vector2[] inner = new Vector2[points.Length];

        for (int i = 0; i < points.Length; i++)
            inner[i] = points[i] * 0.82f;

        CreatePolygon(
            arrow.transform,
            "GoldenArrow",
            inner,
            0.025f,
            goldMaterial
        );
    }

    // CUSTOM FLAT GRAPHIC MESH

    void CreatePolygon(
        Transform parent,
        string objectName,
        Vector2[] points,
        float height,
        Material material)
    {
        GameObject obj = new GameObject(objectName);

        obj.transform.SetParent(parent, false);

        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();

        vertices.Add(new Vector3(0, height, 0));

        foreach (Vector2 point in points)
        {
            vertices.Add(
                new Vector3(point.x, height, point.y)
            );
        }

        float area = 0;

        for (int i = 0; i < points.Length; i++)
        {
            Vector2 a = points[i];
            Vector2 b = points[(i + 1) % points.Length];

            area += a.x * b.y - b.x * a.y;
        }

        for (int i = 0; i < points.Length; i++)
        {
            int a = i + 1;
            int b = (i + 1) % points.Length + 1;

            triangles.Add(0);
            triangles.Add(area > 0 ? b : a);
            triangles.Add(area > 0 ? a : b);
        }

        Mesh mesh = new Mesh();
        mesh.name = objectName;

        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        MeshFilter filter = obj.AddComponent<MeshFilter>();

        filter.sharedMesh = SaveGeneratedMesh(
            mesh, objectName
        );

        MeshRenderer renderer =
            obj.AddComponent<MeshRenderer>();

        renderer.sharedMaterial = material;
    }

    // WOODEN START AND FINISH SIGNS

    void CreateSign(string title, Vector3 position)
    {
        GameObject sign = new GameObject(title + "_Sign");

        sign.transform.SetParent(transform, false);
        sign.transform.localPosition = position;

        CreateShape(
            sign.transform,
            "LeftPost",
            PrimitiveType.Cube,
            new Vector3(-0.85f, 1.1f, 0),
            new Vector3(0.18f, 2.2f, 0.18f),
            darkWoodMaterial
        );

        CreateShape(
            sign.transform,
            "RightPost",
            PrimitiveType.Cube,
            new Vector3(0.85f, 1.1f, 0),
            new Vector3(0.18f, 2.2f, 0.18f),
            darkWoodMaterial
        );

        CreateShape(
            sign.transform,
            "WoodenBoard",
            PrimitiveType.Cube,
            new Vector3(0, 2.0f, 0),
            new Vector3(2.8f, 0.9f, 0.22f),
            woodMaterial
        );

        for (int i = 0; i < 2; i++)
        {
            GameObject textObject =
                new GameObject("SignText_" + i);

            textObject.transform.SetParent(
                sign.transform, false
            );

            textObject.transform.localPosition =
                new Vector3(
                    0, 2.0f,
                    i == 0 ? -0.12f : 0.12f
                );

            textObject.transform.localRotation =
                Quaternion.Euler(
                    0, i == 0 ? 0 : 180, 0
                );

            TextMeshPro text =
                textObject.AddComponent<TextMeshPro>();

            text.font = tileFont;
            text.text = title;
            text.fontSize = 6f;

            text.color =
                new Color32(70, 38, 15, 255);

            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;

            text.rectTransform.sizeDelta =
                new Vector2(2.6f, 0.8f);

            text.enableAutoSizing = true;
            text.fontSizeMin = 1f;
            text.fontSizeMax = 6f;
        }

        // Decorative wooden plank lines
        for (int i = 0; i < 2; i++)
        {
            CreateShape(
                sign.transform,
                "WoodGrain_" + i,
                PrimitiveType.Cube,
                new Vector3(
                    0,
                    1.65f + i * 0.7f,
                    -0.115f
                ),
                new Vector3(2.5f, 0.025f, 0.015f),
                darkWoodMaterial
            );
        }
    }

    // BASIC DECORATIVE GEOMETRY

    GameObject CreateShape(
        Transform parent,
        string objectName,
        PrimitiveType type,
        Vector3 position,
        Vector3 scale,
        Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(type);

        obj.name = objectName;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;

        obj.GetComponent<Renderer>().sharedMaterial =
            material;

        Collider collider = obj.GetComponent<Collider>();

        if (collider != null)
        {
            collider.enabled = false;
            RemoveObject(collider);
        }

        return obj;
    }

    // GENERATED MATERIALS

    void CreateDecorationMaterials()
    {
        whiteMaterial = MakeMaterial(
            "Icon_White",
            new Color32(255, 250, 230, 255),
            0.35f
        );

        goldMaterial = MakeMaterial(
            "Arrow_Gold",
            new Color32(255, 207, 35, 255),
            0.5f
        );

        darkGoldMaterial = MakeMaterial(
            "Arrow_DarkGold",
            new Color32(159, 105, 12, 255),
            0.35f
        );

        woodMaterial = MakeMaterial(
            "Sign_Wood",
            new Color32(218, 155, 77, 255),
            0.25f
        );

        darkWoodMaterial = MakeMaterial(
            "Sign_DarkWood",
            new Color32(113, 67, 32, 255),
            0.2f
        );

        borderMaterial = MakeMaterial(
            "Tile_Border",
            new Color32(255, 239, 193, 255),
            0.55f
        );
    }

    Material GetSideMaterial(Material original)
    {
        if (sideMaterials.ContainsKey(original))
            return sideMaterials[original];

        Color baseColor = original.color;

        Color darker = new Color(
            baseColor.r * 0.55f,
            baseColor.g * 0.55f,
            baseColor.b * 0.55f,
            1f
        );

        Material side = MakeMaterial(
            original.name + "_Side",
            darker,
            0.3f
        );

        sideMaterials.Add(original, side);

        return side;
    }

    Material MakeMaterial(
        string materialName,
        Color color,
        float smoothness)
    {
        Shader shader =
            Shader.Find("Universal Render Pipeline/Lit");

        Material mat = new Material(shader);

        mat.name = materialName;
        mat.SetColor("_BaseColor", color);
        mat.SetFloat("_Metallic", 0);
        mat.SetFloat("_Smoothness", smoothness);

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            EnsureGeneratedFolder();

            string path =
                "Assets/GeneratedBoard/" +
                materialName + ".mat";

            Material existing =
                AssetDatabase.LoadAssetAtPath<Material>(path);

            if (existing != null)
            {
                existing.CopyPropertiesFromMaterial(mat);
                DestroyImmediate(mat);
                EditorUtility.SetDirty(existing);
                return existing;
            }

            AssetDatabase.CreateAsset(mat, path);
        }
#endif

        return mat;
    }

    // SAVE GENERATED MESH AS PROJECT ASSET

    Mesh SaveGeneratedMesh(Mesh mesh, string meshName)
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            EnsureGeneratedFolder();

            string path =
                "Assets/GeneratedBoard/" +
                meshName + ".asset";

            Mesh existing =
                AssetDatabase.LoadAssetAtPath<Mesh>(path);

            if (existing != null)
            {
                EditorUtility.CopySerialized(mesh, existing);
                DestroyImmediate(mesh);
                EditorUtility.SetDirty(existing);
                return existing;
            }

            AssetDatabase.CreateAsset(mesh, path);
        }
#endif

        return mesh;
    }

#if UNITY_EDITOR
    void EnsureGeneratedFolder()
    {
        if (!AssetDatabase.IsValidFolder(
            "Assets/GeneratedBoard"))
        {
            AssetDatabase.CreateFolder(
                "Assets", "GeneratedBoard"
            );
        }
    }
#endif

    // CLEAR OLD BOARD

    [ContextMenu("Clear Board")]
    public void ClearBoard()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            GameObject child =
                transform.GetChild(i).gameObject;

            child.SetActive(false);
            RemoveObject(child);
        }

        tilePositions = new Transform[0];
    }

    void RemoveObject(Object obj)
    {
        if (Application.isPlaying)
            Destroy(obj);
        else
            DestroyImmediate(obj);
    }
}
