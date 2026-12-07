using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class AIHelperRobot : MonoBehaviour
{
    [Header("References")]
    public Transform robotModel;
    public Transform interactionStation;
    public Camera playerCamera;
    public TMP_FontAsset gameFont;

    [Header("Robot Settings")]
    public float robotHeight = 0.4f;
    public float movementSpeed = 2.5f;
    public float hoverAmplitude = 0.035f;
    public float hoverSpeed = 2.5f;
    public float modelRotationY = 0f;

    [Header("Position Settings")]
    public float idleSideOffset = -1f;
    public float approachSideOffset = -0.95f;
    public float approachDistance = 1.1f;
    public float heightBelowEyes = 0.1f;

    [Header("Speech Panel")]
    public float speechWidth = 0.42f;
    public float speechHeight = 0.27f;
    public float speechGap = 0.04f;

    [Header("Welcome Tutorial")]
    public bool showWelcome = true;
    public float welcomePageDuration = 5f;

    [Header("Obstacle Avoidance")]
    public bool avoidObstacles = true;
    public LayerMask obstacleLayers = ~0;

    [Header("Optional Audio")]
    public AudioClip approachSound;
    public AudioClip hintSound;
    public AudioClip successSound;

    private AudioSource audioSource;
    private GameObject speechBubble;
    private TextMeshProUGUI speechText;
    private TextMeshProUGUI headingText;

    private Vector3 modelBasePosition;

    private bool helping;
    private bool celebrating;
    private bool initialized;
    private bool welcoming;
    private bool welcomeStarted;

    private int mathAttempts;
    private int parityAttempts;

    private Coroutine celebrationRoutine;
    private Coroutine welcomeRoutine;

    private Sprite roundedSprite;
    private Texture2D roundedTexture;

    private readonly Color wood =
        new Color32(184, 126, 65, 255);

    private readonly Color darkWood =
        new Color32(105, 65, 32, 255);

    private readonly Color cream =
        new Color32(255, 225, 165, 255);

    private readonly Color brown =
        new Color32(83, 48, 25, 255);

    private readonly Color green =
        new Color32(45, 163, 94, 255);

    private IEnumerator Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;

        if (robotModel == null && transform.childCount > 0)
            robotModel = transform.GetChild(0);

        if (interactionStation == null)
        {
            GameObject station =
                GameObject.Find("InteractionStation");

            if (station != null)
                interactionStation = station.transform;
        }

        if (robotModel == null ||
            playerCamera == null ||
            interactionStation == null)
        {
            Debug.LogError("AI Helper references missing.");
            enabled = false;
            yield break;
        }

        ResizeRobot();

        modelBasePosition = robotModel.localPosition;

        foreach (Collider c in
            robotModel.GetComponentsInChildren<Collider>())
        {
            c.enabled = false;
        }

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0.5f;
        audioSource.volume = 0.5f;

        CreateRoundedSprite();
        CreateSpeechBubble();

        transform.position = GetIdlePosition();

        initialized = true;

        Debug.Log("Rolly Island Adventure tutor ready!");

        yield return new WaitForSeconds(1.5f);

        if (showWelcome && !welcomeStarted && !helping)
        {
            welcomeStarted = true;
            welcomeRoutine = StartCoroutine(WelcomeRoutine());
        }
    }

    private void ResizeRobot()
    {
        Renderer[] renderers =
            robotModel.GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
            return;

        Bounds bounds = renderers[0].bounds;

        foreach (Renderer r in renderers)
            bounds.Encapsulate(r.bounds);

        if (bounds.size.y > 0.0001f)
            robotModel.localScale *= robotHeight / bounds.size.y;

        bounds = renderers[0].bounds;

        foreach (Renderer r in renderers)
            bounds.Encapsulate(r.bounds);

        robotModel.position += transform.position - bounds.center;
    }

    private Vector3 GetIdlePosition()
    {
        return interactionStation.position
            + interactionStation.right * idleSideOffset
            + interactionStation.forward * 0.25f
            + Vector3.up * 1.35f;
    }

    private Vector3 GetHelpingPosition()
    {
        Vector3 forward = playerCamera.transform.forward;

        forward.y = 0f;

        if (forward.sqrMagnitude < 0.01f)
            forward = interactionStation.forward;

        forward.Normalize();

        Vector3 right =
            Vector3.Cross(Vector3.up, forward).normalized;

        Vector3 eyes = playerCamera.transform.position;

        Vector3 preferred = eyes
            + forward * approachDistance
            + right * approachSideOffset
            - Vector3.up * heightBelowEyes;

        if (!avoidObstacles)
            return preferred;

        Vector3[] candidates =
        {
            preferred,

            preferred + Vector3.up * 0.25f,

            preferred - forward * 0.25f,

            preferred + Vector3.up * 0.4f
                      - forward * 0.2f,

            eyes + forward * 0.8f
                 + right * -0.7f
                 + Vector3.up * 0.3f
        };

        foreach (Vector3 candidate in candidates)
        {
            if (PositionIsClear(candidate))
                return candidate;
        }

        return eyes
            + forward * 0.75f
            + right * -0.7f
            + Vector3.up * 0.25f;
    }

    private bool PositionIsClear(Vector3 candidate)
    {
        Vector3 eyes = playerCamera.transform.position;

        Vector3 bubbleCenter = candidate
            + Vector3.up *
            (robotHeight / 2f + speechGap + speechHeight / 2f);

        Vector3 right = playerCamera.transform.right;

        Vector3[] points =
        {
            candidate,
            bubbleCenter,
            bubbleCenter + right * speechWidth * 0.45f,
            bubbleCenter - right * speechWidth * 0.45f
        };

        foreach (Vector3 point in points)
        {
            Vector3 direction = point - eyes;
            float distance = direction.magnitude;

            if (distance < 0.01f)
                continue;

            RaycastHit[] hits = Physics.RaycastAll(
                eyes,
                direction.normalized,
                distance,
                obstacleLayers,
                QueryTriggerInteraction.Ignore);

            foreach (RaycastHit hit in hits)
            {
                Transform t = hit.collider.transform;

                if (t.IsChildOf(transform))
                    continue;

                if (t.IsChildOf(playerCamera.transform.root))
                    continue;

                return false;
            }
        }

        return true;
    }

    private void LateUpdate()
    {
        if (!initialized)
            return;

        Vector3 target = helping
            ? GetHelpingPosition()
            : GetIdlePosition();

        if (Vector3.Distance(transform.position, target) > 4f)
        {
            transform.position = target;
        }
        else
        {
            transform.position = Vector3.Lerp(
                transform.position,
                target,
                1f - Mathf.Exp(
                    -movementSpeed * Time.deltaTime));
        }

        Vector3 direction =
            playerCamera.transform.position - transform.position;

        direction.y = 0;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion rotation =
                Quaternion.LookRotation(direction)
                * Quaternion.Euler(0, modelRotationY, 0);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rotation,
                Time.deltaTime * 6f);
        }

        float hover =
            Mathf.Sin(Time.time * hoverSpeed) * hoverAmplitude;

        if (celebrating)
        {
            hover += Mathf.Abs(
                Mathf.Sin(Time.time * 9f)) * 0.12f;
        }

        robotModel.localPosition =
            modelBasePosition + Vector3.up * hover;

        if (speechBubble.activeSelf)
        {
            speechBubble.transform.position =
                transform.position
                + Vector3.up *
                (robotHeight / 2f
                + speechGap
                + speechHeight / 2f);

            Vector3 away =
                speechBubble.transform.position
                - playerCamera.transform.position;

            if (away.sqrMagnitude > 0.001f)
            {
                speechBubble.transform.rotation =
                    Quaternion.LookRotation(away, Vector3.up);
            }
        }
    }

    private void CreateRoundedSprite()
    {
        const int size = 128;

        roundedTexture = new Texture2D(
            size, size, TextureFormat.RGBA32, false);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Max(
                    Mathf.Abs(x - 63.5f) - 43f, 0);

                float dy = Mathf.Max(
                    Mathf.Abs(y - 63.5f) - 43f, 0);

                float alpha = Mathf.Clamp01(
                    20.5f - Mathf.Sqrt(dx * dx + dy * dy));

                roundedTexture.SetPixel(
                    x, y, new Color(1, 1, 1, alpha));
            }
        }

        roundedTexture.Apply();

        roundedSprite = Sprite.Create(
            roundedTexture,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            100,
            0,
            SpriteMeshType.FullRect,
            new Vector4(24, 24, 24, 24));
    }

    private RectTransform MakeRect(
        Transform parent,
        string objectName,
        Vector2 position,
        Vector2 size)
    {
        GameObject obj = new GameObject(
            objectName, typeof(RectTransform));

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.SetParent(parent, false);

        rect.anchorMin =
            rect.anchorMax =
            rect.pivot =
            new Vector2(0.5f, 0.5f);

        rect.sizeDelta = size;
        rect.anchoredPosition = position;

        return rect;
    }

    private Image MakeImage(
        Transform parent,
        string objectName,
        Vector2 position,
        Vector2 size,
        Color color)
    {
        RectTransform rect = MakeRect(
            parent, objectName, position, size);

        Image image =
            rect.gameObject.AddComponent<Image>();

        image.sprite = roundedSprite;
        image.type = Image.Type.Sliced;
        image.color = color;
        image.raycastTarget = false;

        return image;
    }

    private TextMeshProUGUI MakeText(
        Transform parent,
        string objectName,
        string message,
        Vector2 position,
        Vector2 size,
        float fontSize,
        Color color)
    {
        RectTransform rect = MakeRect(
            parent, objectName, position, size);

        TextMeshProUGUI text =
            rect.gameObject.AddComponent<TextMeshProUGUI>();

        if (gameFont != null)
            text.font = gameFont;

        text.text = message;
        text.color = color;
        text.fontSize = fontSize;
        text.enableAutoSizing = true;
        text.fontSizeMin = 18;
        text.fontSizeMax = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        text.richText = true;

        return text;
    }

    private void CreateSpeechBubble()
    {
        speechBubble = new GameObject(
            "RollyIslandSpeech",
            typeof(RectTransform),
            typeof(Canvas));

        speechBubble.transform.SetParent(transform, false);

        Canvas canvas = speechBubble.GetComponent<Canvas>();

        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = playerCamera;

        RectTransform rect =
            speechBubble.GetComponent<RectTransform>();

        rect.sizeDelta = new Vector2(600, 380);

        rect.localScale = new Vector3(
            speechWidth / 600f,
            speechHeight / 380f,
            speechWidth / 600f);

        MakeImage(
            rect, "Shadow",
            new Vector2(0, -10),
            new Vector2(600, 380),
            darkWood);

        MakeImage(
            rect, "WoodFrame",
            Vector2.zero,
            new Vector2(600, 380),
            wood);

        MakeImage(
            rect, "CreamSurface",
            Vector2.zero,
            new Vector2(570, 350),
            cream);

        MakeImage(
            rect, "TitleBanner",
            new Vector2(0, 125),
            new Vector2(540, 70),
            green);

        headingText = MakeText(
            rect, "Heading",
            "ROLLY - MATH BUDDY",
            new Vector2(0, 125),
            new Vector2(520, 60),
            32, Color.white);

        speechText = MakeText(
            rect, "Message",
            "",
            new Vector2(0, -30),
            new Vector2(510, 235),
            36, brown);

        speechBubble.SetActive(false);
    }

    private IEnumerator WelcomeRoutine()
    {
        welcoming = true;
        helping = true;

        PlaySound(approachSound);

        string[] headings =
        {
            "WELCOME, EXPLORER!",
            "ROLL AND SPIN",
            "SOLVE AND EXPLORE",
            "LET'S GO!"
        };

        string[] messages =
        {
            "Welcome to Island Adventure! I'm Rolly, your math adventure buddy.",

            "Roll both dice. Then spin the wheel to discover whether to add or subtract.",

            "Solve the problem! Odd answers move you one space. Even answers move you two spaces.",

            "Make a mistake? I'll help you learn. Let's reach the finish together!"
        };

        for (int i = 0; i < messages.Length; i++)
        {
            headingText.text = headings[i];
            speechText.text = messages[i];

            speechBubble.SetActive(true);

            PlaySound(hintSound);

            yield return new WaitForSeconds(
                welcomePageDuration);
        }

        welcoming = false;
        helping = false;

        speechBubble.SetActive(false);

        welcomeRoutine = null;
    }

    private void StopWelcome()
    {
        if (welcomeRoutine != null)
        {
            StopCoroutine(welcomeRoutine);
            welcomeRoutine = null;
        }

        welcoming = false;
        welcomeStarted = true;
    }

    private void Speak(string message)
    {
        if (!initialized)
            return;

        StopWelcome();

        if (celebrationRoutine != null)
        {
            StopCoroutine(celebrationRoutine);
            celebrationRoutine = null;
        }

        celebrating = false;

        if (!helping)
            PlaySound(approachSound);

        helping = true;

        headingText.text = "ROLLY - MATH BUDDY";
        speechText.text = message;

        speechBubble.SetActive(true);

        PlaySound(hintSound);
    }

    public void HelpWithMath(
        int a, int b, string operation, int selectedAnswer)
    {
        mathAttempts++;

        Speak(AdaptiveMathTutor.MathHint(
            a, b, operation,
            selectedAnswer, mathAttempts));
    }

    public void HelpWithParity(int number)
    {
        parityAttempts++;

        Speak(AdaptiveMathTutor.ParityHint(
            number, parityAttempts));
    }

    public void Celebrate()
    {
        if (!initialized || !helping)
            return;

        StopWelcome();

        if (celebrationRoutine != null)
            StopCoroutine(celebrationRoutine);

        celebrationRoutine =
            StartCoroutine(CelebrateRoutine());
    }

    private IEnumerator CelebrateRoutine()
    {
        celebrating = true;

        headingText.text = "AMAZING WORK!";

        speechText.text =
            "You figured it out yourself! Keep exploring!";

        speechBubble.SetActive(true);

        PlaySound(successSound);

        yield return new WaitForSeconds(2f);

        celebrating = false;
        helping = false;

        speechBubble.SetActive(false);

        celebrationRoutine = null;
    }

    public void ResetTutor()
    {
        mathAttempts = 0;
        parityAttempts = 0;

        if (welcoming)
            StopWelcome();

        if (celebrationRoutine != null)
        {
            StopCoroutine(celebrationRoutine);
            celebrationRoutine = null;
        }

        helping = false;
        celebrating = false;

        if (speechBubble != null)
            speechBubble.SetActive(false);

        if (initialized)
            transform.position = GetIdlePosition();
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
            audioSource.PlayOneShot(clip);
    }

    [ContextMenu("Test Welcome")]
    public void TestWelcome()
    {
        if (!Application.isPlaying || !initialized)
            return;

        ResetTutor();

        welcomeStarted = true;
        welcomeRoutine = StartCoroutine(WelcomeRoutine());
    }

    [ContextMenu("Test Addition Hint")]
    public void TestAddition()
    {
        HelpWithMath(5, 3, "+", 6);
    }

    [ContextMenu("Test Subtraction Hint")]
    public void TestSubtraction()
    {
        HelpWithMath(5, 3, "-", 4);
    }

    [ContextMenu("Test Odd Even Hint")]
    public void TestParity()
    {
        HelpWithParity(7);
    }

    [ContextMenu("Test Celebration")]
    public void TestCelebration()
    {
        Celebrate();
    }

    private void OnDestroy()
    {
        if (roundedSprite != null)
            Destroy(roundedSprite);

        if (roundedTexture != null)
            Destroy(roundedTexture);
    }
}