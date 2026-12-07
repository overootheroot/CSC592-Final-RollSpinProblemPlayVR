
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class IslandTeleportEffect : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;

    [Header("Transition Settings")]
    public Color fadeColor =
        new Color(0.22f, 0.78f, 0.83f, 1f);

    public float departureTime = 0.4f;
    public float fadeInTime = 0.6f;
    public float hiddenTime = 0.2f;
    public float fadeOutTime = 0.7f;
    public float arrivalTime = 0.4f;

    [Header("Bubble Settings")]
    [Range(10, 60)]
    public int bubbleCount = 40;

    public float bubbleMinSize = 100f;
    public float bubbleMaxSize = 350f;

    [Header("Sparkle Settings")]
    public int sparkleCount = 25;
    public float sparkleSize = 85f;

    [Header("Optional Audio")]
    public AudioClip departureSound;
    public AudioClip arrivalSound;

    public bool IsPlaying { get; private set; }

    private CanvasGroup fadeGroup;
    private RectTransform canvasRect;
    private Image background;

    private Sprite bubbleSprite;
    private Sprite starSprite;

    private Image[] bubbles;
    private Image[] stars;

    private Vector2[] bubblePositions;
    private Vector2[] starPositions;

    private float[] bubbleSizes;
    private float[] bubbleSpeeds;

    private AudioSource audioSource;

    private const float CanvasSize = 1200f;

    private Color[] palette =
    {
        new Color(0.45f, 0.95f, 1f),
        new Color(1f, 0.55f, 0.82f),
        new Color(1f, 0.90f, 0.35f),
        new Color(0.75f, 0.60f, 1f),
        new Color(0.45f, 1f, 0.72f)
    };

    private void Awake()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.volume = 0.35f;
    }

    private void CreateCanvas()
    {
        if (fadeGroup != null)
            return;

        GameObject root = new GameObject(
            "IslandBubbleTransition",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasGroup));

        root.transform.SetParent(
            playerCamera.transform, false);

        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = playerCamera;
        canvas.overrideSorting = true;
        canvas.sortingOrder = 32760;

        canvasRect = root.GetComponent<RectTransform>();
        canvasRect.localRotation = Quaternion.identity;

        UpdateCanvasSize();

        fadeGroup = root.GetComponent<CanvasGroup>();
        fadeGroup.alpha = 0f;
        fadeGroup.interactable = false;
        fadeGroup.blocksRaycasts = false;

        background = CreateImage(
            "OceanFade", canvasRect, null);

        RectTransform bg = background.rectTransform;

        bg.anchorMin = Vector2.zero;
        bg.anchorMax = Vector2.one;
        bg.offsetMin = Vector2.zero;
        bg.offsetMax = Vector2.zero;

        background.color = Color.clear;

        bubbleSprite = GenerateBubbleSprite();
        starSprite = GenerateStarSprite();

        bubbles = new Image[bubbleCount];
        bubblePositions = new Vector2[bubbleCount];
        bubbleSizes = new float[bubbleCount];
        bubbleSpeeds = new float[bubbleCount];

        for (int i = 0; i < bubbleCount; i++)
        {
            bubbles[i] = CreateImage(
                "Bubble_" + i,
                canvasRect,
                bubbleSprite);

            bubblePositions[i] = new Vector2(
                UnityEngine.Random.Range(-0.43f, 0.43f),
                UnityEngine.Random.Range(-0.43f, 0.43f));

            bubbleSizes[i] = UnityEngine.Random.Range(
                bubbleMinSize, bubbleMaxSize);

            bubbleSpeeds[i] =
                UnityEngine.Random.Range(0.7f, 1.5f);
        }

        stars = new Image[sparkleCount];
        starPositions = new Vector2[sparkleCount];

        for (int i = 0; i < sparkleCount; i++)
        {
            stars[i] = CreateImage(
                "GoldenSparkle_" + i,
                canvasRect,
                starSprite);

            starPositions[i] = new Vector2(
                UnityEngine.Random.Range(-0.42f, 0.42f),
                UnityEngine.Random.Range(-0.42f, 0.42f));
        }

        root.SetActive(false);
    }

    private void UpdateCanvasSize()
    {
        float distance =
            Mathf.Max(playerCamera.nearClipPlane + 0.2f, 0.5f);

        float viewHeight = 2f * distance *
            Mathf.Tan(playerCamera.fieldOfView *
            0.5f * Mathf.Deg2Rad);

        float viewWidth =
            viewHeight * playerCamera.aspect;

        // Extra coverage for stereo VR rendering.
        float coverage = playerCamera.stereoEnabled
            ? 1.65f : 1.15f;

        canvasRect.localPosition =
            new Vector3(0f, 0f, distance);

        canvasRect.sizeDelta = new Vector2(
            CanvasSize * playerCamera.aspect,
            CanvasSize);

        canvasRect.localScale =
            Vector3.one *
            (viewHeight / CanvasSize) *
            coverage;
    }

    private Image CreateImage(
        string objectName,
        Transform parent,
        Sprite sprite)
    {
        GameObject obj = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Image));

        obj.transform.SetParent(parent, false);

        Image image = obj.GetComponent<Image>();

        image.sprite = sprite;
        image.raycastTarget = false;

        RectTransform rect = image.rectTransform;

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        return image;
    }

    private Sprite GenerateBubbleSprite()
    {
        const int resolution = 128;

        Texture2D texture = new Texture2D(
            resolution,
            resolution,
            TextureFormat.RGBA32,
            false);

        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        Color32[] pixels =
            new Color32[resolution * resolution];

        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                Vector2 p = new Vector2(
                    (x + 0.5f) / resolution * 2f - 1f,
                    (y + 0.5f) / resolution * 2f - 1f);

                float r = p.magnitude;

                float edge = 1f -
                    Mathf.SmoothStep(
                        0f, 1f,
                        Mathf.InverseLerp(0.96f, 1f, r));

                float rim = Mathf.SmoothStep(
                    0f, 1f,
                    Mathf.InverseLerp(0.65f, 0.94f, r));

                float shine = Mathf.Exp(
                    -(p - new Vector2(-0.32f, 0.38f))
                    .sqrMagnitude * 30f);

                float smallShine = Mathf.Exp(
                    -(p - new Vector2(0.35f, -0.3f))
                    .sqrMagnitude * 65f);

                float alpha = Mathf.Clamp01(
                    0.22f +
                    rim * 0.85f +
                    shine +
                    smallShine * 0.8f) * edge;

                pixels[y * resolution + x] =
                    new Color(1f, 1f, 1f, alpha);
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply(false, true);

        return Sprite.Create(
            texture,
            new Rect(0, 0, resolution, resolution),
            new Vector2(0.5f, 0.5f));
    }

    private Sprite GenerateStarSprite()
    {
        const int resolution = 64;

        Texture2D texture = new Texture2D(
            resolution,
            resolution,
            TextureFormat.RGBA32,
            false);

        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        Color32[] pixels =
            new Color32[resolution * resolution];

        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                float px = Mathf.Abs(
                    (x + 0.5f) / resolution * 2f - 1f);

                float py = Mathf.Abs(
                    (y + 0.5f) / resolution * 2f - 1f);

                float shape =
                    Mathf.Sqrt(px) + Mathf.Sqrt(py);

                float alpha = 1f -
                    Mathf.SmoothStep(
                        0f, 1f,
                        Mathf.InverseLerp(0.85f, 1f, shape));

                pixels[y * resolution + x] =
                    new Color(1f, 1f, 1f, alpha);
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply(false, true);

        return Sprite.Create(
            texture,
            new Rect(0, 0, resolution, resolution),
            new Vector2(0.5f, 0.5f));
    }

    public IEnumerator PlayTeleport(
        Vector3 departurePosition,
        Action teleportAction,
        Func<Vector3> arrivalPosition)
    {
        if (IsPlaying)
            yield break;

        if (playerCamera == null)
            playerCamera = Camera.main;

        if (playerCamera == null)
        {
            Debug.LogError(
                "Assign the XR Main Camera to TeleportEffects.");

            yield break;
        }

        IsPlaying = true;

        CreateCanvas();
        UpdateCanvasSize();

        fadeGroup.gameObject.SetActive(true);
        fadeGroup.alpha = 1f;

        SetBackground(0f);
        AnimateBubbles(0f, 0f);

        if (departureSound != null)
            audioSource.PlayOneShot(departureSound);

        // Bubbles appear before the screen fades.
        yield return AnimatePhase(
            departureTime,
            0f, 0.08f,
            0f, 0.75f);

        // Colorful bubble splash.
        yield return AnimatePhase(
            fadeInTime,
            0.08f, 1f,
            0.75f, 1f);

        SetBackground(1f);
        AnimateBubbles(1f, Time.unscaledTime);

        // Render the covered view before moving.
        yield return new WaitForEndOfFrame();

        // Instant teleport. No camera flying.
        teleportAction?.Invoke();

        float elapsed = 0f;

        while (elapsed < hiddenTime)
        {
            elapsed += Time.unscaledDeltaTime;

            AnimateBubbles(
                1f, Time.unscaledTime);

            yield return null;
        }

        if (arrivalSound != null)
            audioSource.PlayOneShot(arrivalSound);

        // Reveal the destination behind the bubbles.
        yield return AnimatePhase(
            fadeOutTime,
            1f, 0f,
            1f, 0.65f);

        // Final magical bubble and sparkle fade.
        yield return AnimatePhase(
            arrivalTime,
            0f, 0f,
            0.65f, 0f);

        fadeGroup.alpha = 0f;
        fadeGroup.gameObject.SetActive(false);

        IsPlaying = false;
    }

    private IEnumerator AnimatePhase(
        float duration,
        float backgroundFrom,
        float backgroundTo,
        float bubbleFrom,
        float bubbleTo)
    {
        duration = Mathf.Max(0.01f, duration);

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.SmoothStep(
                0f, 1f,
                Mathf.Clamp01(elapsed / duration));

            SetBackground(
                Mathf.Lerp(
                    backgroundFrom,
                    backgroundTo,
                    t));

            AnimateBubbles(
                Mathf.Lerp(bubbleFrom, bubbleTo, t),
                Time.unscaledTime);

            yield return null;
        }

        SetBackground(backgroundTo);

        AnimateBubbles(
            bubbleTo, Time.unscaledTime);
    }

    private void SetBackground(float alpha)
    {
        background.color = new Color(
            fadeColor.r,
            fadeColor.g,
            fadeColor.b,
            alpha);
    }

    private void AnimateBubbles(
        float amount,
        float time)
    {
        Vector2 dimensions = canvasRect.sizeDelta;

        for (int i = 0; i < bubbles.Length; i++)
        {
            RectTransform rect =
                bubbles[i].rectTransform;

            Vector2 position = Vector2.Scale(
                bubblePositions[i], dimensions);

            float wobble =
                Mathf.Sin(time * 1.5f + i) * 25f;

            float rise =
                Mathf.Sin(time * bubbleSpeeds[i] + i)
                * 65f;

            rect.anchoredPosition =
                position + new Vector2(wobble, rise);

            float pulse = 1f +
                Mathf.Sin(time * 2f + i) * 0.08f;

            float size = bubbleSizes[i] *
                Mathf.Lerp(0.2f, 1.45f, amount) *
                pulse;

            rect.sizeDelta = Vector2.one * size;

            Color color = palette[i % palette.Length];

            color.a = Mathf.Clamp01(amount * 1.5f);

            bubbles[i].color = color;
        }

        for (int i = 0; i < stars.Length; i++)
        {
            RectTransform rect =
                stars[i].rectTransform;

            rect.anchoredPosition = Vector2.Scale(
                starPositions[i], dimensions);

            float pulse = 0.8f +
                Mathf.Sin(time * 2f + i) * 0.2f;

            float size =
                sparkleSize * pulse * amount;

            rect.sizeDelta = Vector2.one * size;

            rect.localRotation =
                Quaternion.Euler(
                    0f, 0f,
                    i * 17f + time * 12f);

            stars[i].color = new Color(
                1f, 0.94f, 0.45f,
                Mathf.Clamp01(amount * 1.4f));
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        if (fadeGroup != null)
            fadeGroup.gameObject.SetActive(false);

        IsPlaying = false;
    }

    private void OnDestroy()
    {
        if (fadeGroup != null)
            Destroy(fadeGroup.gameObject);

        if (bubbleSprite != null)
        {
            Destroy(bubbleSprite.texture);
            Destroy(bubbleSprite);
        }

        if (starSprite != null)
        {
            Destroy(starSprite.texture);
            Destroy(starSprite);
        }
    }
}
