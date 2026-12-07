
#if UNITY_EDITOR

using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System;
using System.IO;
using System.Linq;

public static class IslandAudioSetup
{
    private const string AudioRoot = "Assets/Audio/Music";

    private const string RuntimePath =
        "Assets/Scripts/IslandAutomaticAudio.cs";

    [MenuItem("Island Adventure/Setup All Audio")]
    public static void Setup()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Exit Play mode first.");
            return;
        }

        // Automatically create the runtime audio script.
        if (!File.Exists(RuntimePath))
        {
            Directory.CreateDirectory("Assets/Scripts");

            File.WriteAllText(RuntimePath, RuntimeCode);

            AssetDatabase.Refresh();

            Debug.Log(
                "Audio controller created. Wait for compilation " +
                "and run Setup All Audio again."
            );

            return;
        }

        GameObject gameplay = GameObject.Find("Gameplay");

        if (gameplay == null)
        {
            Debug.LogError("Gameplay object not found.");
            return;
        }

        GameObject manager = GetChild(
            gameplay.transform, "AudioManager");

        GameObject music = GetChild(
            manager.transform, "Audio Source");

        GameObject ocean = GetChild(
            manager.transform, "OceanAmbience");

        // Background music.
        ConfigureLoop(
            music,
            FindClip("BackgroundMusic", "IslandAdventure"),
            0.20f
        );

        // Ocean ambience.
        ConfigureLoop(
            ocean,
            FindClip("Ambience", "GentleOcean"),
            0.15f
        );

        // Disable duplicate looping sources on AudioManager.
        foreach (AudioSource source in
            manager.GetComponents<AudioSource>())
        {
            if (source.loop && source.playOnAwake)
            {
                Undo.RecordObject(
                    source, "Disable duplicate audio");

                source.playOnAwake = false;
                source.enabled = false;

                EditorUtility.SetDirty(source);
            }
        }

        // Spinner sounds.
        Assign(
            "SpinnerController",
            "spinSound",
            FindClip("Gameplay", "Spinnerwheel")
        );

        Assign(
            "SpinnerController",
            "finishSound",
            FindClip("Gameplay", "CorrectAnswer")
        );

        // Correct and wrong answers.
        Assign(
            "IslandAdventureUI",
            "correctSound",
            FindClip("Gameplay", "CorrectAnswer")
        );

        Assign(
            "IslandAdventureUI",
            "wrongSound",
            FindClip("Gameplay", "WrongAnswer")
        );

        // Rolly robot sounds.
        Assign(
            "AIHelperRobot",
            "approachSound",
            FindClip("Robot", "RobotApproach")
        );

        Assign(
            "AIHelperRobot",
            "hintSound",
            FindClip("Robot", "RobotHint")
        );

        Assign(
            "AIHelperRobot",
            "successSound",
            FindClip("Robot", "RobotSuccess")
        );

        // Find automatically generated runtime script.
        Type runtimeType = TypeCache
            .GetTypesDerivedFrom<MonoBehaviour>()
            .FirstOrDefault(t =>
                t.Name == "IslandAutomaticAudio");

        if (runtimeType == null)
        {
            Debug.LogWarning(
                "Wait for compilation and run setup again.");

            return;
        }

        Component runtime =
            manager.GetComponent(runtimeType);

        if (runtime == null)
        {
            runtime = Undo.AddComponent(
                manager, runtimeType);
        }

        // Assign remaining sound effects.
        SetField(
            runtime,
            "diceRoll",
            FindClip("Gameplay", "DiceRolling")
        );

        SetField(
            runtime,
            "teleport",
            FindClip("Gameplay", "Teleportation")
        );

        SetField(
            runtime,
            "victory",
            FindClip("Gameplay", "Victory")
        );

        // Automatically connect gameplay scripts.
        SetField(
            runtime,
            "diceController",
            FindScript("DiceRollController")
        );

        SetField(
            runtime,
            "movement",
            FindScript("BoardPlayerMovement")
        );

        SetField(
            runtime,
            "gameUI",
            FindScript("IslandAdventureUI")
        );

        SetField(
            runtime,
            "backgroundMusic",
            music.GetComponent<AudioSource>()
        );

        EditorSceneManager.MarkSceneDirty(
            SceneManager.GetActiveScene());

        EditorSceneManager.SaveScene(
            SceneManager.GetActiveScene());

        Selection.activeGameObject = manager;

        Debug.Log(
            "ISLAND ADVENTURE AUDIO SETUP COMPLETE!"
        );

        EditorUtility.DisplayDialog(
            "Island Adventure Audio",
            "Automatic audio setup finished!\n\n" +
            "Scene saved successfully.\n" +
            "Check Console for warnings, then press Play.",
            "OK"
        );
    }

    private static GameObject GetChild(
        Transform parent,
        string objectName)
    {
        Transform existing = parent.Find(objectName);

        if (existing != null)
            return existing.gameObject;

        GameObject child = new GameObject(objectName);

        Undo.RegisterCreatedObjectUndo(
            child, "Create audio object");

        child.transform.SetParent(parent, false);

        return child;
    }

    private static AudioClip FindClip(
        string folder,
        string expectedName)
    {
        string path = AudioRoot + "/" + folder;

        if (!AssetDatabase.IsValidFolder(path))
        {
            Debug.LogWarning("Missing folder: " + path);
            return null;
        }

        AudioClip[] clips = AssetDatabase
            .FindAssets("t:AudioClip", new[] { path })
            .Select(guid =>
                AssetDatabase.LoadAssetAtPath<AudioClip>(
                    AssetDatabase.GUIDToAssetPath(guid)))
            .Where(clip => clip != null)
            .ToArray();

        AudioClip result = clips.FirstOrDefault(clip =>
            Normalize(clip.name) == Normalize(expectedName));

        if (result == null)
        {
            result = clips.FirstOrDefault(clip =>
                Normalize(clip.name).StartsWith(
                    Normalize(expectedName)));
        }

        // Automatically find the ocean ambience file.
        if (result == null &&
            folder == "Ambience" &&
            clips.Length == 1)
        {
            result = clips[0];
        }

        if (result == null)
        {
            Debug.LogWarning(
                "Missing audio: " + expectedName);
        }
        else
        {
            Debug.Log("Found audio: " + result.name);
        }

        return result;
    }

    private static string Normalize(string value)
    {
        return new string(
            value.Where(char.IsLetterOrDigit)
                .ToArray()).ToLowerInvariant();
    }

    private static void ConfigureLoop(
        GameObject target,
        AudioClip clip,
        float volume)
    {
        if (clip == null)
            return;

        AudioSource source =
            target.GetComponent<AudioSource>();

        if (source == null)
        {
            source =
                Undo.AddComponent<AudioSource>(target);
        }

        Undo.RecordObject(source, "Configure audio");

        source.enabled = true;
        source.clip = clip;
        source.playOnAwake = true;
        source.loop = true;
        source.volume = volume;
        source.pitch = 1f;
        source.spatialBlend = 0f;

        // Correct Unity AudioSource property.
        source.panStereo = 0f;

        source.reverbZoneMix = 0f;
        source.mute = false;

        EditorUtility.SetDirty(source);
    }

    private static MonoBehaviour FindScript(
        string className)
    {
        return UnityEngine.Object
            .FindObjectsByType<MonoBehaviour>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None)
            .FirstOrDefault(script =>
                script != null &&
                script.GetType().Name == className &&
                script.gameObject.scene ==
                    SceneManager.GetActiveScene());
    }

    private static void Assign(
        string className,
        string fieldName,
        AudioClip clip)
    {
        SetField(
            FindScript(className),
            fieldName,
            clip
        );
    }

    private static void SetField(
        Component component,
        string fieldName,
        UnityEngine.Object value)
    {
        if (component == null || value == null)
        {
            Debug.LogWarning(
                "Missing reference for " + fieldName);

            return;
        }

        SerializedObject serialized =
            new SerializedObject(component);

        SerializedProperty property =
            serialized.FindProperty(fieldName);

        if (property == null ||
            property.propertyType !=
                SerializedPropertyType.ObjectReference)
        {
            Debug.LogWarning(
                "Field not found: " +
                component.GetType().Name +
                "." + fieldName);

            return;
        }

        Undo.RecordObject(component, "Assign audio");

        property.objectReferenceValue = value;

        serialized.ApplyModifiedProperties();

        EditorUtility.SetDirty(component);

        PrefabUtility
            .RecordPrefabInstancePropertyModifications(
                component);

        Debug.Log(
            component.GetType().Name + "." +
            fieldName + " assigned: " + value.name);
    }

    private const string RuntimeCode = @"
using UnityEngine;
using System.Reflection;

public class IslandAutomaticAudio : MonoBehaviour
{
    public AudioClip diceRoll;
    public AudioClip teleport;
    public AudioClip victory;

    public MonoBehaviour diceController;
    public MonoBehaviour movement;
    public MonoBehaviour gameUI;

    public AudioSource backgroundMusic;

    [Range(0f, 1f)]
    public float diceVolume = 0.65f;

    [Range(0f, 1f)]
    public float teleportVolume = 0.55f;

    [Range(0f, 1f)]
    public float victoryVolume = 0.75f;

    private AudioSource effects;

    private bool previousRolling;
    private bool previousMoving;
    private bool victoryPlayed;
    private int previousTile;
    private bool initialized;

    private const BindingFlags Flags =
        BindingFlags.Instance |
        BindingFlags.Public |
        BindingFlags.NonPublic;

    private void Start()
    {
        effects = gameObject.AddComponent<AudioSource>();

        effects.playOnAwake = false;
        effects.loop = false;
        effects.spatialBlend = 0f;
        effects.panStereo = 0f;
        effects.volume = 1f;

        previousTile =
            ReadInt(movement, ""currentTile"", 0);

        previousRolling =
            ReadBool(diceController, ""IsRolling"");

        previousMoving =
            ReadBool(gameUI, ""moving"");

        initialized = true;

        Debug.Log(""Island automatic audio ready."");
    }

    private void LateUpdate()
    {
        if (!initialized)
            return;

        // Dice rolling sound.
        bool rolling =
            ReadBool(diceController, ""IsRolling"");

        if (rolling && !previousRolling)
        {
            Play(diceRoll, diceVolume);
        }

        previousRolling = rolling;

        int tile =
            ReadInt(movement, ""currentTile"", previousTile);

        bool moving =
            ReadBool(gameUI, ""moving"");

        int stage =
            ReadInt(gameUI, ""stage"", -1);

        // Teleportation sound.
        bool movementStarted =
            moving && !previousMoving;

        if (movementStarted ||
            (gameUI == null && tile != previousTile))
        {
            Play(teleport, teleportVolume);
        }

        if (tile != previousTile &&
            !moving &&
            !previousMoving &&
            gameUI != null)
        {
            Play(teleport, teleportVolume);
        }

        previousMoving = moving;

        // Victory sound.
        int totalTiles =
            ReadInt(movement, ""totalTiles"", 20);

        bool finished =
            stage == 7 ||
            (stage == -1 && tile >= totalTiles - 1);

        if (finished && !victoryPlayed)
        {
            victoryPlayed = true;

            if (backgroundMusic != null)
            {
                backgroundMusic.volume = 0.08f;
            }

            Play(victory, victoryVolume);
        }

        // Restore music when restarting.
        if (tile == 0 && previousTile != 0)
        {
            victoryPlayed = false;

            if (backgroundMusic != null)
            {
                backgroundMusic.volume = 0.20f;
            }
        }

        previousTile = tile;
    }

    private void Play(AudioClip clip, float volume)
    {
        if (clip != null && effects != null)
        {
            effects.PlayOneShot(clip, volume);
        }
    }

    private object ReadMember(
        MonoBehaviour target,
        string name)
    {
        if (target == null)
            return null;

        System.Type type = target.GetType();

        FieldInfo field = type.GetField(name, Flags);

        if (field != null)
            return field.GetValue(target);

        PropertyInfo property =
            type.GetProperty(name, Flags);

        if (property != null &&
            property.GetIndexParameters().Length == 0)
        {
            return property.GetValue(target);
        }

        return null;
    }

    private bool ReadBool(
        MonoBehaviour target,
        string name)
    {
        object value = ReadMember(target, name);

        return value is bool && (bool)value;
    }

    private int ReadInt(
        MonoBehaviour target,
        string name,
        int fallback)
    {
        object value = ReadMember(target, name);

        return value is int ? (int)value : fallback;
    }
}
";
}

#endif
