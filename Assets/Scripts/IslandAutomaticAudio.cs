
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
            ReadInt(movement, "currentTile", 0);

        previousRolling =
            ReadBool(diceController, "IsRolling");

        previousMoving =
            ReadBool(gameUI, "moving");

        initialized = true;

        Debug.Log("Island automatic audio ready.");
    }

    private void LateUpdate()
    {
        if (!initialized)
            return;

        // Dice rolling sound.
        bool rolling =
            ReadBool(diceController, "IsRolling");

        if (rolling && !previousRolling)
        {
            Play(diceRoll, diceVolume);
        }

        previousRolling = rolling;

        int tile =
            ReadInt(movement, "currentTile", previousTile);

        bool moving =
            ReadBool(gameUI, "moving");

        int stage =
            ReadInt(gameUI, "stage", -1);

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
            ReadInt(movement, "totalTiles", 20);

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
