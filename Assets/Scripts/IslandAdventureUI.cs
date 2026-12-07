using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class IslandAdventureUI : MonoBehaviour
{
    [Header("References")]
    public Transform woodenTable;
    public Transform boardGenerator;
    public DiceRollController diceController;
    public SpinnerController spinnerController;
    public BoardPlayerMovement movement;
    public Camera playerCamera;
    public TMP_FontAsset gameFont;
    public AIHelperRobot aiHelper;

    [Header("Interface Settings")]
    public float floatingHeight = 0.48f;
    public float uiScale = 1f;
    public float rearOffset = 0.18f;
    public float arrivalDelay = 2f;

    [Header("Live Map Settings")]
    public bool showMap = true;
    public float mapHorizontalOffset = 750f;
    public float mapVerticalOffset = 45f;
    public float mapScale = 1.10f;
    public int totalTiles = 20;

    [Header("Interaction Settings")]
    public bool buttonsOnly = true;

    [Header("AI Tutor Settings")]
    public bool enableAIHelper = true;
    public float tutorCelebrationDelay = 2f;

    [Header("Optional Audio")]
    public AudioClip correctSound;
    public AudioClip wrongSound;

    private RectTransform panel;
    private RectTransform mapRoot;
    private RectTransform playerMarker;

    private TextMeshProUGUI title;
    private TextMeshProUGUI progress;
    private TextMeshProUGUI feedback;
    private TextMeshProUGUI mapStatus;
    private TextMeshProUGUI mapRemaining;

    private Image progressFill;

    private Renderer[] tableRenderers;
    private AudioSource audioSource;

    private Sprite rounded;
    private Sprite circle;
    private Texture2D roundedTexture;
    private Texture2D circleTexture;

    private int stage = -1;
    private int answer;
    private int lastTile = -1;
    private int mathMistakes;
    private int parityMistakes;

    private string equation;

    private bool moving;
    private bool rebuildPending;
    private bool answerLocked;

    private int pendingStage;
    private int stars;
    private readonly Dictionary<string, List<int>> activityBags = new();
    private readonly Dictionary<string, int> lastActivity = new();

    private int NextActivity(string category, int count)
    {
        if (!activityBags.TryGetValue(category, out var bag))
        {
            bag = new List<int>();
            activityBags[category] = bag;
        }
        if (bag.Count == 0)
            for (int i = 0; i < count; i++) bag.Add(i);
        int pick = UnityEngine.Random.Range(0, bag.Count);
        if (bag.Count > 1 && lastActivity.TryGetValue(category, out int last)
            && bag[pick] == last)
            pick = (pick + 1) % bag.Count;
        int result = bag[pick];
        bag.RemoveAt(pick);
        lastActivity[category] = result;
        return result;
    }
    private int bonusA, bonusB, bonusAnswer, bonusMistakes;
    private string bonusOperation;
    private int activityTile = -1;
    private readonly Color movementRed = new Color32(220, 75, 65, 255);
    private readonly Color rewardGold = new Color32(255, 213, 79, 255);
    private Coroutine celebration;
    private readonly List<RectTransform> confetti = new();

    private readonly List<GameObject> controls = new();
    private readonly List<ButtonData> buttons = new();
    private readonly List<Vector2> mapPositions = new();
    private readonly List<Image> mapTiles = new();
    private readonly List<Color> mapColors = new();

    private readonly Color wood =
        new Color32(184, 126, 65, 255);

    private readonly Color darkWood =
        new Color32(105, 65, 32, 255);

    private readonly Color cream =
        new Color32(255, 225, 165, 255);

    private readonly Color brown =
        new Color32(83, 48, 25, 255);

    private readonly Color blue =
        new Color32(36, 137, 205, 255);

    private readonly Color green =
        new Color32(45, 163, 94, 255);

    private readonly Color purple =
        new Color32(151, 83, 190, 255);

    private readonly Color orange =
        new Color32(222, 139, 40, 255);

    private class ButtonData
    {
        public RectTransform visual;
        public Image frame;
        public Image face;
        public Color color;
        public bool available;
        public bool hovered;
        public float phase;
        public float press;
    }

    private bool TutorAvailable
    {
        get
        {
            return enableAIHelper &&
                   aiHelper != null &&
                   aiHelper.isActiveAndEnabled;
        }
    }

    private IEnumerator Start()
    {
        // Override previously serialized Inspector values.
        mapScale = 1.10f;
        mapHorizontalOffset = 750f;
        mapVerticalOffset = 45f;

        if (!woodenTable)
            woodenTable = transform.Find("WoodenTable");

        if (!boardGenerator)
        {
            GameObject board =
                GameObject.Find("BoardGenerator");

            if (board)
                boardGenerator = board.transform;
        }

        if (!diceController)
            diceController =
                GetComponentInChildren<DiceRollController>();

        if (!spinnerController)
            spinnerController =
                GetComponentInChildren<SpinnerController>();

        if (!movement)
            movement =
                FindFirstObjectByType<BoardPlayerMovement>();

        if (!playerCamera)
            playerCamera = Camera.main;

        if (!aiHelper)
            aiHelper =
                FindFirstObjectByType<AIHelperRobot>();

        if (!woodenTable ||
            !diceController ||
            !spinnerController ||
            !movement ||
            !playerCamera)
        {
            Debug.LogError(
                "Island UI: Missing references.");

            enabled = false;
            yield break;
        }

        yield return null;
        yield return null;

        tableRenderers =
            woodenTable.GetComponentsInChildren<Renderer>();

        audioSource =
            gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;

        CreateSprites();
        BuildInterface();

        if (showMap && boardGenerator)
            BuildMap();

        if (buttonsOnly)
            DisableManualInteractions();

        if (TutorAvailable)
        {
            aiHelper.ResetTutor();

            Debug.Log(
                "Rolly AI tutor connected successfully!");
        }
        else
        {
            Debug.LogWarning(
                "AI Helper unavailable. Normal gameplay will continue.");
        }

        ShowStage(0);

        Debug.Log(
            "Island Adventure UI and live map ready!");
    }

    private void DisableManualInteractions()
    {
        foreach (var item in
            diceController.GetComponentsInChildren
            <XRSimpleInteractable>(true))
        {
            item.enabled = false;
        }

        foreach (var item in
            spinnerController.GetComponentsInChildren
            <XRSimpleInteractable>(true))
        {
            item.enabled = false;
        }
    }

    private void CreateSprites()
    {
        const int n = 128;

        roundedTexture = new Texture2D(
            n, n, TextureFormat.RGBA32, false);

        circleTexture = new Texture2D(
            n, n, TextureFormat.RGBA32, false);

        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < n; x++)
            {
                float dx = Mathf.Max(
                    Mathf.Abs(x - 63.5f) - 43f, 0);

                float dy = Mathf.Max(
                    Mathf.Abs(y - 63.5f) - 43f, 0);

                float alpha = Mathf.Clamp01(
                    20.5f -
                    Mathf.Sqrt(dx * dx + dy * dy));

                roundedTexture.SetPixel(
                    x, y, new Color(1, 1, 1, alpha));

                float distance = Vector2.Distance(
                    new Vector2(x, y),
                    new Vector2(63.5f, 63.5f));

                circleTexture.SetPixel(
                    x, y,
                    new Color(
                        1, 1, 1,
                        Mathf.Clamp01(63f - distance)));
            }
        }

        roundedTexture.Apply();
        circleTexture.Apply();

        rounded = Sprite.Create(
            roundedTexture,
            new Rect(0, 0, n, n),
            new Vector2(.5f, .5f),
            100, 0,
            SpriteMeshType.FullRect,
            new Vector4(24, 24, 24, 24));

        circle = Sprite.Create(
            circleTexture,
            new Rect(0, 0, n, n),
            new Vector2(.5f, .5f));
    }

    private RectTransform MakeRect(
        Transform parent,
        string objectName,
        Vector2 position,
        Vector2 size)
    {
        GameObject obj = new GameObject(
            objectName, typeof(RectTransform));

        RectTransform r =
            obj.GetComponent<RectTransform>();

        r.SetParent(parent, false);

        r.anchorMin =
            r.anchorMax =
            r.pivot =
            new Vector2(.5f, .5f);

        r.sizeDelta = size;
        r.anchoredPosition = position;

        return r;
    }

    private Image MakeImage(
        Transform parent,
        string objectName,
        Vector2 position,
        Vector2 size,
        Color color,
        bool circular = false)
    {
        RectTransform r = MakeRect(
            parent, objectName, position, size);

        Image img = r.gameObject.AddComponent<Image>();

        img.sprite = circular ? circle : rounded;

        img.type = circular
            ? Image.Type.Simple
            : Image.Type.Sliced;

        img.color = color;
        img.raycastTarget = false;

        return img;
    }

    private TextMeshProUGUI MakeText(
        Transform parent,
        string objectName,
        string value,
        Vector2 position,
        Vector2 size,
        float fontSize,
        Color color)
    {
        RectTransform r = MakeRect(
            parent, objectName, position, size);

        TextMeshProUGUI t =
            r.gameObject.AddComponent<TextMeshProUGUI>();

        if (gameFont)
            t.font = gameFont;

        t.text = value;
        t.fontSize = fontSize;
        t.enableAutoSizing = true;
        t.fontSizeMin = 6;
        t.fontSizeMax = fontSize;
        t.alignment = TextAlignmentOptions.Center;
        t.color = color;
        t.raycastTarget = false;

        return t;
    }

    private void BuildInterface()
    {
        panel = MakeRect(
            transform,
            "IslandAdventureUI",
            Vector2.zero,
            new Vector2(900, 600));

        Canvas canvas =
            panel.gameObject.AddComponent<Canvas>();

        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = playerCamera;

        MakeImage(
            panel, "HeaderShadow",
            new Vector2(0, 177),
            new Vector2(850, 145),
            darkWood);

        MakeImage(
            panel, "HeaderFrame",
            new Vector2(0, 187),
            new Vector2(850, 145),
            wood);

        MakeImage(
            panel, "HeaderSurface",
            new Vector2(0, 187),
            new Vector2(826, 121),
            cream);

        title = MakeText(
            panel, "Instruction",
            "",
            new Vector2(0, 204),
            new Vector2(800, 70),
            48, brown);

        progress = MakeText(
            panel, "GameProgress",
            "",
            new Vector2(0, 151),
            new Vector2(800, 38),
            25, brown);

        MakeImage(
            panel, "FeedbackBackground",
            new Vector2(0, -170),
            new Vector2(820, 72),
            cream);

        feedback = MakeText(
            panel, "Feedback",
            "",
            new Vector2(0, -170),
            new Vector2(790, 64),
            32, brown);
    }

    private void DrawDice(
        Transform parent,
        Vector2 position,
        int number,
        float rotation)
    {
        Image die = MakeImage(
            parent, "DiceIcon",
            position,
            new Vector2(76, 76),
            new Color32(255, 248, 221, 255));

        die.rectTransform.localRotation =
            Quaternion.Euler(0, 0, rotation);

        Vector2[] dots;

        if (number == 5)
        {
            dots = new Vector2[]
            {
                new(-21, 21),
                new(21, 21),
                new(0, 0),
                new(-21, -21),
                new(21, -21)
            };
        }
        else
        {
            dots = new Vector2[]
            {
                new(-21, 21),
                new(0, 0),
                new(21, -21)
            };
        }

        foreach (Vector2 p in dots)
        {
            MakeImage(
                die.transform,
                "Pip",
                p,
                new Vector2(13, 13),
                new Color32(48, 58, 67, 255),
                true);
        }
    }

    private void DrawSpinner(Transform parent)
    {
        Image rim = MakeImage(
            parent, "SpinnerRim",
            new Vector2(0, 40),
            new Vector2(106, 106),
            cream, true);

        Image left = MakeImage(
            rim.transform, "Addition",
            Vector2.zero,
            new Vector2(90, 90),
            green, true);

        left.type = Image.Type.Filled;
        left.fillMethod = Image.FillMethod.Radial360;
        left.fillOrigin = 0;
        left.fillClockwise = true;
        left.fillAmount = .5f;

        Image right = MakeImage(
            rim.transform, "Subtraction",
            Vector2.zero,
            new Vector2(90, 90),
            new Color32(220, 75, 65, 255),
            true);

        right.type = Image.Type.Filled;
        right.fillMethod = Image.FillMethod.Radial360;
        right.fillOrigin = 0;
        right.fillClockwise = false;
        right.fillAmount = .5f;

        MakeText(
            rim.transform, "Plus", "+",
            new Vector2(-22, 0),
            new Vector2(40, 50),
            40, Color.white);

        MakeText(
            rim.transform, "Minus", "-",
            new Vector2(22, 0),
            new Vector2(40, 50),
            40, Color.white);

        Image pointer = MakeImage(
            rim.transform, "Pointer",
            new Vector2(9, 13),
            new Vector2(12, 55),
            new Color32(48, 58, 67, 255));

        pointer.rectTransform.localRotation =
            Quaternion.Euler(0, 0, -35);

        MakeImage(
            rim.transform, "Pivot",
            Vector2.zero,
            new Vector2(16, 16),
            cream, true);
    }

    private void DrawParityDots(
        Transform parent, bool even)
    {
        Vector2[] dots = even
            ? new Vector2[]
            {
                new(-35, 60), new(35, 60),
                new(-35, 20), new(35, 20)
            }
            : new Vector2[]
            {
                new(-35, 60), new(35, 60),
                new(0, 20)
            };

        foreach (Vector2 p in dots)
        {
            MakeImage(
                parent, "ParityDot",
                p,
                new Vector2(28, 28),
                cream, true);
        }
    }

    private void MakeButton(
        string label,
        string iconType,
        Vector2 position,
        Vector2 size,
        Color color,
        Action action,
        bool available = true)
    {
        RectTransform root = MakeRect(
            panel, label, position, size);

        root.gameObject.SetActive(false);

        controls.Add(root.gameObject);

        RectTransform visual = MakeRect(
            root, "AnimatedVisual",
            Vector2.zero, size);

        MakeImage(
            visual, "Shadow",
            new Vector2(0, -10),
            size, darkWood);

        Image frame = MakeImage(
            visual, "WoodFrame",
            Vector2.zero,
            size, wood);

        Image face = MakeImage(
            visual, "ColorSurface",
            Vector2.zero,
            size - new Vector2(24, 24),
            available ? color : Color.gray);

        if (iconType == "dice")
        {
            DrawDice(visual, new Vector2(-45, 40), 5, -10);
            DrawDice(visual, new Vector2(45, 40), 3, 10);
        }
        else if (iconType == "spinner")
        {
            DrawSpinner(visual);
        }
        else if (iconType == "odd")
        {
            DrawParityDots(visual, false);
        }
        else if (iconType == "even")
        {
            DrawParityDots(visual, true);
        }

        bool hasIcon = iconType != "";

        MakeText(
            visual, "Label",
            label,
            hasIcon
                ? new Vector2(0, -45)
                : Vector2.zero,
            hasIcon
                ? new Vector2(size.x - 30, 65)
                : size - new Vector2(30, 30),
            hasIcon ? 42 : 65,
            Color.white);

        if (iconType == "odd" || iconType == "even")
        {
            MakeText(
                visual, "MovementAmount",
                iconType == "odd" ? "1 SPACE" : "2 SPACES",
                new Vector2(0, -82),
                new Vector2(size.x - 30, 35),
                24, Color.white);
        }

        BoxCollider box =
            root.gameObject.AddComponent<BoxCollider>();

        box.size = new Vector3(size.x, size.y, 25);
        box.center = new Vector3(0, 0, -8);

        XRSimpleInteractable xr =
            root.gameObject
                .AddComponent<XRSimpleInteractable>();

        xr.colliders.Clear();
        xr.colliders.Add(box);

        ButtonData data = new ButtonData
        {
            visual = visual,
            frame = frame,
            face = face,
            color = color,
            available = available,
            phase = UnityEngine.Random.Range(0f, 6f)
        };

        buttons.Add(data);

        xr.hoverEntered.AddListener(
            _ => data.hovered = true);

        xr.hoverExited.AddListener(
            _ => data.hovered = false);

        xr.selectEntered.AddListener(_ =>
        {
            if (!data.available ||
                rebuildPending ||
                answerLocked ||
                moving ||
                !root.gameObject.activeInHierarchy)
                return;

            data.press = 1f;
            action();
        });

        xr.enabled = available;
        box.enabled = available;

        root.gameObject.SetActive(true);
    }

    private void ClearButtons()
    {
        foreach (GameObject obj in controls)
        {
            if (!obj)
                continue;

            obj.SetActive(false);
            Destroy(obj);
        }

        controls.Clear();
        buttons.Clear();
    }

    private void RequestStage(int next)
    {
        pendingStage = next;
        rebuildPending = true;
    }

    private void ShowStage(int next)
    {
        stage = next;
        if (celebration != null)
        {
            StopCoroutine(celebration);
            celebration = null;
        }
        ClearConfetti();
        ClearButtons();

        feedback.text = "";

        progress.text =
            "ROLL > SPIN > SOLVE > ODD / EVEN";

        Vector2 large = new Vector2(390, 225);

        if (next >= 0 && next <= 3)
        {
            title.text = next switch
            {
                0 => "Let's roll the dice!",
                1 => "Here we go!",
                2 => $"You rolled {diceController.dice1Result} " +
                     $"and {diceController.dice2Result}!",
                _ => "Round and round!"
            };

            feedback.text = next switch
            {
                0 => "Point and select ROLL DICE.",
                1 => "Watch your dice!",
                2 => "Spin to choose + or -.",
                _ => "Which operation will you get?"
            };

            MakeButton(
                "ROLL DICE", "dice",
                new Vector2(-210, -5),
                large, blue,
                () =>
                {
                    diceController.RollDice();

                    if (diceController.IsRolling ||
                        diceController.HasRolled)
                    {
                        RequestStage(1);
                    }
                },
                next == 0);

            MakeButton(
                "SPIN WHEEL", "spinner",
                new Vector2(210, -5),
                large, green,
                () =>
                {
                    spinnerController.Spin();

                    if (spinnerController.IsSpinning ||
                        spinnerController.HasSpun)
                    {
                        RequestStage(3);
                    }
                },
                next == 2);
        }

        else if (next == 4)
        {
            title.text = equation;
            progress.text = "STEP 3 / SOLVE THE PROBLEM";
            feedback.text = "Choose the correct answer.";

            List<int> choices = new() { answer };

            while (choices.Count < 4)
            {
                int n = UnityEngine.Random.Range(0, 13);

                if (!choices.Contains(n))
                    choices.Add(n);
            }

            for (int i = choices.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);

                int temp = choices[i];
                choices[i] = choices[j];
                choices[j] = temp;
            }

            for (int i = 0; i < 4; i++)
            {
                int value = choices[i];

                MakeButton(
                    value.ToString(), "",
                    new Vector2(-315 + i * 210, 0),
                    new Vector2(190, 155),
                    purple,
                    () => ChooseAnswer(value));
            }
        }

        else if (next == 5)
        {
            title.text = $"Is {answer} odd or even?";
            progress.text = "STEP 4 / ODD OR EVEN";
            feedback.text = "Correct! Now classify your answer.";

            MakeButton(
                "ODD", "odd",
                new Vector2(-210, -5),
                large, orange,
                () => ChooseParity(false));

            MakeButton(
                "EVEN", "even",
                new Vector2(210, -5),
                large, blue,
                () => ChooseParity(true));
        }

        else if (next == 6)
        {
            title.text = "Amazing work!";
            progress.text = "ADVENTURE CONTINUES";

            feedback.text =
                $"Moving {(answer % 2 == 0 ? 2 : 1)} space(s)...";
        }

        else if (next == 7)
        {
            title.text = "YOU DID IT!";
            progress.text = "ISLAND ADVENTURE COMPLETE";
            feedback.text = "Fantastic math explorer!";

            MakeButton("PLAY AGAIN", "", new Vector2(0, -45),
                new Vector2(420, 110), green, RestartAdventure);
            AddActivityText($"CONGRATULATIONS!  Stars: {stars}", 60);
            StartCelebration();
        }
    }

    // ==========================================
    // ADAPTIVE AI MATH TUTOR INTEGRATION
    // ==========================================

    private void ChooseAnswer(int value)
    {
        if (stage != 4 || answerLocked || moving)
            return;

        if (value != answer)
        {
            mathMistakes++;

            PlaySound(wrongSound);

            if (TutorAvailable)
            {
                feedback.text =
                    "Rolly is here to help!";

                aiHelper.HelpWithMath(
                    diceController.dice1Result,
                    diceController.dice2Result,
                    spinnerController.operation,
                    value);

                Debug.Log(
                    $"Rolly: Math hint attempt {mathMistakes}");
            }
            else
            {
                feedback.text =
                    "Almost! Try counting again.";
            }

            return;
        }

        answerLocked = true;

        PlaySound(correctSound);

        feedback.text =
            "Fantastic! You solved it!";

        StartCoroutine(CompleteMathAnswer());
    }

    private IEnumerator CompleteMathAnswer()
    {
        if (TutorAvailable && mathMistakes > 0)
        {
            aiHelper.Celebrate();

            yield return new WaitForSeconds(
                Mathf.Max(2f, tutorCelebrationDelay));

            aiHelper.ResetTutor();
        }
        else
        {
            yield return null;
        }

        answerLocked = false;

        RequestStage(5);
    }

    private void ChooseParity(bool even)
    {
        if (stage != 5 || moving || answerLocked)
            return;

        if (even != (answer % 2 == 0))
        {
            parityMistakes++;

            PlaySound(wrongSound);

            if (TutorAvailable)
            {
                feedback.text =
                    "Rolly can help you make pairs!";

                aiHelper.HelpWithParity(answer);

                Debug.Log(
                    $"Rolly: Odd/even hint attempt {parityMistakes}");
            }
            else
            {
                feedback.text =
                    "Try again! Can you make pairs?";
            }

            return;
        }

        moving = true;
        answerLocked = true;

        PlaySound(correctSound);

        feedback.text =
            "Excellent! You figured it out!";

        StartCoroutine(CompleteParityAnswer());
    }

    private IEnumerator CompleteParityAnswer()
    {
        if (TutorAvailable && parityMistakes > 0)
        {
            aiHelper.Celebrate();

            yield return new WaitForSeconds(
                Mathf.Max(2f, tutorCelebrationDelay));

            aiHelper.ResetTutor();
        }
        else
        {
            yield return null;
        }

        yield return StartCoroutine(AdvancePlayer());
    }

    private void ResetTutorForNextTurn()
    {
        mathMistakes = 0;
        parityMistakes = 0;

        if (TutorAvailable)
            aiHelper.ResetTutor();

        answerLocked = false;
    }

    // ==========================================
    // AUDIO AND PLAYER MOVEMENT
    // ==========================================

    private void PlaySound(AudioClip clip)
    {
        if (clip && audioSource)
            audioSource.PlayOneShot(clip);
    }

    private IEnumerator AdvancePlayer()
    {
        yield return null;

        ShowStage(6);

        yield return new WaitForSeconds(1f);

        int spaces = answer % 2 == 0 ? 2 : 1;

        int target = Mathf.Min(
            totalTiles - 1,
            movement.currentTile + spaces);

        movement.MoveForward(spaces);

        float timeout = Time.time + 20f;

        while (movement.currentTile != target &&
               Time.time < timeout)
        {
            yield return null;
        }

        if (movement.currentTile != target)
        {
            feedback.text =
                "Movement failed. Check Console.";

            Debug.LogError(
                "Island UI: Player did not reach target tile.");

            moving = false;
            answerLocked = false;

            yield break;
        }

        yield return new WaitForSeconds(arrivalDelay);

        ResetTutorForNextTurn();

        if (target == totalTiles - 1)
        {
            ShowStage(7);
        }
        else
        {
            moving = false;
            answerLocked = false;
            if (!ShowSpecialTile(target))
                BeginNextTurn();
        }

        moving = false;
        answerLocked = false;
    }

    private void BeginNextTurn()
    {
        ResetTutorForNextTurn();
        diceController.ResetDice();
        spinnerController.ResetSpinner();
        RequestStage(0);
    }

    private string DetectTile(int index)
    {
        if (!boardGenerator || index <= 0 || index >= totalTiles - 1)
            return "normal";
        Transform tile = boardGenerator.Find($"Tile_{index:00}");
        if (!tile) return "normal";
        Transform mesh = tile.Find("TileMesh");
        Renderer r = mesh ? mesh.GetComponentInChildren<Renderer>() : null;
        string material = r && r.sharedMaterial ? r.sharedMaterial.name.ToLowerInvariant() : "";
        string label = "";
        Transform activity = tile.Find("ActivityLabel");
        if (activity)
        {
            foreach (TMP_Text t in activity.GetComponentsInChildren<TMP_Text>(true))
                label += " " + t.text.ToLowerInvariant();
        }
        string[] kinds = { "conversation", "movement", "math", "reward" };
        foreach (string kind in kinds)
            if (material.Contains(kind)) return kind;
        foreach (string kind in kinds)
            if (label.Contains(kind)) return kind;
        // Color fallback for renamed materials.
        Color c = GetTileColor(tile, index);
        Color[] colors = { new Color32(66,165,245,255), new Color32(239,83,80,255),
            new Color32(171,71,188,255), new Color32(255,213,79,255) };
        for (int i = 0; i < colors.Length; i++)
        {
            Vector3 d = new Vector3(c.r-colors[i].r,c.g-colors[i].g,c.b-colors[i].b);
            if (d.magnitude < .12f) return kinds[i];
        }
        return "normal";
    }

    private void AddActivityText(string message, float y = 60)
    {
        Image background = MakeImage(panel, "ActivityCard", new Vector2(0,y),
            new Vector2(820, 110), cream);
        controls.Add(background.gameObject);
        MakeText(background.transform, "ActivityPrompt", message, Vector2.zero,
            new Vector2(780, 100), 40, brown);
    }

    private bool ShowSpecialTile(int index)
    {
        string kind = DetectTile(index);
        if (kind == "normal") return false;
        activityTile = index;
        ShowStage(8);
        progress.text = $"SPECIAL TILE | STARS: {stars}";
        Debug.Log($"Island activity: {kind} on Tile_{index:00}");
        switch (kind)
        {
            case "conversation":
                title.text = "CONVERSATION CHALLENGE";
                string[] questions = {
                    "Name three things you can count at home.",
                    "Where do you use math every day?",
                    "If you share four apples with a friend, how could you share fairly?",
                    "Tell a friend about a time you used numbers.",
                    "Name two things that come in pairs.",
                    "How many wheels do two bicycles have together?",
                    "Where can you see numbers in a grocery store?",
                    "How could you share six cookies equally with a friend?",
                    "Name something you can measure with a ruler.",
                    "Why do we count money?",
                    "Describe a game where you use numbers.",
                    "Name an even number and an odd number."
                };
                AddActivityText(questions[NextActivity("conversation", questions.Length)]);
                feedback.text = "Say your answer aloud, then select DONE.";
                MakeButton("DONE", "", new Vector2(0,-65), new Vector2(360,100), blue, FinishActivity);
                break;
            case "movement":
                title.text = "MOVEMENT CHALLENGE";
                string[] actions = {
                    "Gently raise and lower your hands three times.",
                    "Count to five while gently opening and closing your hands.",
                    "Gently move each hand up and down twice.",
                    "Count to four while gently tapping your fingers together.",
                    "Hold up two fingers, then three fingers.",
                    "Make a small circle with one hand twice.",
                    "Count to six while gently alternating your hands.",
                    "Show five fingers, then fold down two.",
                    "Gently open one hand four times.",
                    "Hold up one finger on each hand and count them.",
                    "Gently turn your palms up and down three times.",
                    "Show three fingers on one hand and two on the other."
                };
                AddActivityText(actions[NextActivity("movement", actions.Length)]);
                feedback.text = "Stay seated or still. Skip if uncomfortable.";
                MakeButton("DONE", "", new Vector2(-205,-65), new Vector2(380,100), movementRed, FinishActivity);
                MakeButton("SKIP", "", new Vector2(205,-65), new Vector2(380,100), blue, FinishActivity);
                break;
            case "math":
                title.text = "BONUS MATH CHALLENGE";
                // 42 unique equations, ignoring reversed addition operands.
                List<(int a, int b, string op)> problems = new();
                for (int a = 1; a <= 6; a++)
                    for (int b = 1; b <= a; b++)
                    {
                        problems.Add((a, b, "+"));
                        problems.Add((a, b, "-"));
                    }
                var problem = problems[NextActivity("math", problems.Count)];
                bonusA = problem.a;
                bonusB = problem.b;
                bonusOperation = problem.op;
                bonusAnswer = bonusOperation == "+" ? bonusA + bonusB : bonusA - bonusB;
                bonusMistakes = 0;
                AddActivityText($"{bonusA} {bonusOperation} {bonusB} = ?", 65);
                feedback.text = "Choose the correct answer. Rolly can help!";
                List<int> choices = new() { bonusAnswer };
                while (choices.Count < 4)
                {
                    int n = UnityEngine.Random.Range(0,13);
                    if (!choices.Contains(n)) choices.Add(n);
                }
                for (int i = choices.Count-1; i > 0; i--)
                {
                    int j = UnityEngine.Random.Range(0,i+1);
                    (choices[i], choices[j]) = (choices[j], choices[i]);
                }
                for (int i = 0; i < 4; i++)
                {
                    int value = choices[i];
                    MakeButton(value.ToString(), "", new Vector2(-315+i*210,-65),
                        new Vector2(190,100), purple, () => ChooseBonus(value));
                }
                break;
            case "reward":
                stars++;
                title.text = "GOLDEN STAR REWARD!";
                progress.text = $"REWARD TILE | STARS: {stars}";
                string[] rewards = {
                    "Treasure discovered! A golden star is yours.",
                    "Island explorer bonus! You found a shining star.",
                    "Math champion! Collect your lucky star.",
                    "Great exploring! A treasure star awaits.",
                    "You found a hidden island reward!",
                    "Fantastic teamwork with Rolly! Earn a star.",
                    "Adventure milestone! Another star for you.",
                    "Golden discovery! Keep up the great work."
                };
                AddActivityText(rewards[NextActivity("reward", rewards.Length)] + $" Total: {stars}");
                feedback.text = "Collect your reward and keep exploring!";
                PlaySound(correctSound);
                StartCelebration();
                MakeButton("COLLECT", "", new Vector2(0,-65), new Vector2(380,100), orange, FinishActivity);
                break;
        }
        return true;
    }

    private void ChooseBonus(int value)
    {
        if (stage != 8 || answerLocked || rebuildPending) return;
        if (value != bonusAnswer)
        {
            bonusMistakes++;
            PlaySound(wrongSound);
            feedback.text = "Almost! Try again.";
            if (TutorAvailable)
                aiHelper.HelpWithMath(bonusA, bonusB, bonusOperation, value);
            return;
        }
        answerLocked = true;
        PlaySound(correctSound);
        feedback.text = "Fantastic! Bonus problem solved!";
        StartCoroutine(CompleteBonus());
    }

    private IEnumerator CompleteBonus()
    {
        if (TutorAvailable && bonusMistakes > 0)
            aiHelper.Celebrate();
        yield return new WaitForSeconds(Mathf.Max(2f,tutorCelebrationDelay));
        answerLocked = false;
        FinishActivity();
    }

    private void FinishActivity()
    {
        if (stage != 8 || rebuildPending) return;
        activityTile = -1;
        BeginNextTurn();
    }

    private void RestartAdventure()
    {
        if (answerLocked) return;
        answerLocked = true;
        StartCoroutine(RestartRoutine());
    }

    private IEnumerator RestartRoutine()
    {
        yield return null;
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (scene.buildIndex >= 0)
            UnityEngine.SceneManagement.SceneManager.LoadScene(scene.buildIndex);
#if UNITY_EDITOR
        else if (!string.IsNullOrEmpty(scene.path))
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(scene.path,
                new UnityEngine.SceneManagement.LoadSceneParameters(UnityEngine.SceneManagement.LoadSceneMode.Single));
#endif
        else
        {
            feedback.text = "Add this scene to the Build Profile to restart.";
            answerLocked = false;
        }
    }

    private void StartCelebration()
    {
        if (celebration != null) StopCoroutine(celebration);
        ClearConfetti();
        celebration = StartCoroutine(ConfettiRoutine());
    }

    private void ClearConfetti()
    {
        foreach (RectTransform item in confetti)
            if (item) Destroy(item.gameObject);
        confetti.Clear();
    }

    private IEnumerator ConfettiRoutine()
    {
        Color[] palette = { rewardGold, blue, green, purple, movementRed };
        for (int i = 0; i < 36; i++)
        {
            Image piece = MakeImage(panel, "CelebrationConfetti",
                new Vector2(UnityEngine.Random.Range(-420f,420f),UnityEngine.Random.Range(250f,420f)),
                new Vector2(12,20), palette[i % palette.Length]);
            piece.rectTransform.SetAsFirstSibling();
            confetti.Add(piece.rectTransform);
        }
        float elapsed = 0;
        while (elapsed < 2.8f)
        {
            elapsed += Time.deltaTime;
            for (int i = 0; i < confetti.Count; i++)
            {
                RectTransform piece = confetti[i];
                if (!piece) continue;
                piece.anchoredPosition += new Vector2(Mathf.Sin(elapsed*3+i)*35,-180-i%5*15)*Time.deltaTime;
                piece.Rotate(0,0,Time.deltaTime*(90+i*7));
            }
            yield return null;
        }
        ClearConfetti();
        celebration = null;
    }

    [ContextMenu("Test Current Special Tile (Play Mode)")]
    private void TestCurrentSpecialTile()
    {
        if (!Application.isPlaying || !panel || moving || answerLocked || stage != 0) return;
        if (!ShowSpecialTile(movement.currentTile))
            Debug.Log("Current tile is not a special tile.");
    }

    private void Update()
    {
        if (stage < 0)
            return;

        AnimateButtons();

        if (rebuildPending)
        {
            rebuildPending = false;
            ShowStage(pendingStage);
        }

        if (moving || answerLocked)
            return;

        if (stage == 0 && !buttonsOnly)
        {
            if (diceController.IsRolling)
                ShowStage(1);
            else if (diceController.HasRolled)
                ShowStage(2);
        }

        if (stage == 1 &&
            diceController.HasRolled &&
            !diceController.IsRolling)
        {
            ShowStage(2);
        }

        if (stage == 2 && !buttonsOnly)
        {
            if (spinnerController.IsSpinning ||
                spinnerController.HasSpun)
            {
                ShowStage(3);
            }
        }

        if (stage == 3 &&
            spinnerController.HasSpun &&
            !spinnerController.IsSpinning)
        {
            int a = diceController.dice1Result;
            int b = diceController.dice2Result;

            bool add = spinnerController.operation == "+";

            answer = add
                ? a + b
                : Mathf.Abs(a - b);

            equation = add
                ? $"{a} + {b} = ?"
                : $"{Mathf.Max(a, b)} - {Mathf.Min(a, b)} = ?";

            mathMistakes = 0;
            parityMistakes = 0;

            if (TutorAvailable)
                aiHelper.ResetTutor();

            ShowStage(4);
        }
    }

    // ==========================================
    // BUTTON ANIMATIONS
    // ==========================================

    private void AnimateButtons()
    {
        foreach (ButtonData data in buttons)
        {
            if (!data.visual)
                continue;

            data.press = Mathf.MoveTowards(
                data.press, 0, Time.deltaTime * 5);

            float bob = Mathf.Sin(
                Time.time * 2 + data.phase) * 5f;

            data.visual.anchoredPosition =
                new Vector2(0, bob - data.press * 8);

            bool interactive =
                data.available &&
                !answerLocked &&
                !moving;

            float scale =
                interactive && data.hovered
                ? 1.06f : 1f;

            data.visual.localScale = Vector3.Lerp(
                data.visual.localScale,
                Vector3.one * scale,
                Time.deltaTime * 10);

            data.frame.color = Color.Lerp(
                data.frame.color,
                interactive && data.hovered
                    ? new Color32(255, 215, 65, 255)
                    : wood,
                Time.deltaTime * 10);

            Color target = !interactive
                ? Color.gray
                : data.hovered
                    ? Color.Lerp(data.color, Color.white, .18f)
                    : data.color;

            data.face.color = Color.Lerp(
                data.face.color,
                target,
                Time.deltaTime * 10);
        }
    }

    // ==========================================
    // LIVE ADVENTURE MAP
    // ==========================================

    private void BuildMap()
    {
        List<Transform> tiles = new();

        for (int i = 0; i < totalTiles; i++)
        {
            Transform tile =
                boardGenerator.Find($"Tile_{i:00}");

            if (!tile)
            {
                Debug.LogError(
                    $"Minimap: Tile_{i:00} missing.");

                return;
            }

            tiles.Add(tile);
        }

        mapRoot = MakeRect(
            panel, "LiveAdventureMap",
            new Vector2(
                mapHorizontalOffset,
                mapVerticalOffset),
            new Vector2(490, 580));

        mapRoot.localScale =
            Vector3.one * mapScale;

        MakeImage(
            mapRoot, "Shadow",
            new Vector2(0, -10),
            new Vector2(490, 580),
            darkWood);

        MakeImage(
            mapRoot, "WoodFrame",
            Vector2.zero,
            new Vector2(490, 580),
            wood);

        MakeImage(
            mapRoot, "MapSurface",
            Vector2.zero,
            new Vector2(466, 556),
            cream);

        MakeText(
            mapRoot, "MapTitle",
            "ADVENTURE MAP",
            new Vector2(0, 235),
            new Vector2(440, 65),
            42, brown);

        MakeImage(
            mapRoot, "Ocean",
            new Vector2(0, 20),
            new Vector2(440, 350),
            new Color32(85, 190, 215, 255));

        MakeImage(
            mapRoot, "Sand",
            new Vector2(0, 20),
            new Vector2(415, 325),
            new Color32(238, 210, 148, 255));

        MakeImage(
            mapRoot, "Grass",
            new Vector2(0, 20),
            new Vector2(390, 300),
            new Color32(139, 181, 80, 255));

        RectTransform mapArea = MakeRect(
            mapRoot, "BoardLayout",
            new Vector2(0, 20),
            new Vector2(350, 260));

        List<Vector3> positions = new();

        float minX = float.MaxValue;
        float maxX = float.MinValue;
        float minZ = float.MaxValue;
        float maxZ = float.MinValue;

        foreach (Transform tile in tiles)
        {
            Vector3 p =
                boardGenerator.InverseTransformPoint(
                    tile.position);

            positions.Add(p);

            minX = Mathf.Min(minX, p.x);
            maxX = Mathf.Max(maxX, p.x);
            minZ = Mathf.Min(minZ, p.z);
            maxZ = Mathf.Max(maxZ, p.z);
        }

        float cx = (minX + maxX) / 2f;
        float cz = (minZ + maxZ) / 2f;

        float scale = Mathf.Min(
            310f / Mathf.Max(maxX - minX, .01f),
            220f / Mathf.Max(maxZ - minZ, .01f));

        foreach (Vector3 p in positions)
        {
            mapPositions.Add(new Vector2(
                (p.x - cx) * scale,
                (p.z - cz) * scale));
        }

        for (int i = 0; i < totalTiles - 1; i++)
        {
            Vector2 a = mapPositions[i];
            Vector2 b = mapPositions[i + 1];
            Vector2 d = b - a;

            Image line = MakeImage(
                mapArea, "Path_" + i,
                (a + b) / 2f,
                new Vector2(d.magnitude, 9),
                new Color32(222, 199, 144, 255));

            line.rectTransform.localRotation =
                Quaternion.Euler(
                    0, 0,
                    Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
        }

        float nearest = float.MaxValue;

        for (int i = 0; i < totalTiles; i++)
        {
            for (int j = i + 1; j < totalTiles; j++)
            {
                nearest = Mathf.Min(
                    nearest,
                    Vector2.Distance(
                        mapPositions[i],
                        mapPositions[j]));
            }
        }

        float size =
            Mathf.Clamp(nearest * .8f, 12f, 43f);

        for (int i = 0; i < totalTiles; i++)
        {
            Color color = GetTileColor(tiles[i], i);

            mapColors.Add(color);

            RectTransform root = MakeRect(
                mapArea, $"MapTile_{i:00}",
                mapPositions[i],
                new Vector2(size, size));

            MakeImage(
                root, "Border",
                Vector2.zero,
                new Vector2(size, size),
                darkWood);

            Image face = MakeImage(
                root, "TileFace",
                Vector2.zero,
                new Vector2(size - 4, size - 4),
                color);

            mapTiles.Add(face);

            string label =
                i == 0 ? "S" :
                i == totalTiles - 1 ? "F" :
                (i + 1).ToString();

            MakeText(
                root, "TileNumber",
                label,
                Vector2.zero,
                new Vector2(size, size),
                Mathf.Min(20f, size * .55f),
                brown);
        }

        playerMarker = MakeRect(
            mapArea, "PlayerMarker",
            mapPositions[0],
            new Vector2(45, 60));

        MakeImage(
            playerMarker, "Outline",
            new Vector2(0, 20),
            new Vector2(39, 39),
            Color.white, true);

        MakeImage(
            playerMarker, "BlueMarker",
            new Vector2(0, 20),
            new Vector2(32, 32),
            blue, true);

        MakeText(
            playerMarker, "YouLabel",
            "YOU",
            new Vector2(0, 20),
            new Vector2(32, 28),
            13, Color.white);

        MakeText(
            playerMarker, "Pointer",
            "V",
            new Vector2(0, -2),
            new Vector2(25, 25),
            20, blue);

        mapStatus = MakeText(
            mapRoot, "CurrentTile",
            "",
            new Vector2(0, -185),
            new Vector2(440, 45),
            35, brown);

        MakeImage(
            mapRoot, "ProgressBackground",
            new Vector2(0, -220),
            new Vector2(400, 22),
            new Color32(203, 180, 133, 255));

        progressFill = MakeImage(
            mapRoot, "ProgressFill",
            new Vector2(0, -220),
            new Vector2(400, 22),
            green);

        progressFill.type = Image.Type.Filled;
        progressFill.fillMethod =
            Image.FillMethod.Horizontal;

        progressFill.fillOrigin = 0;

        mapRemaining = MakeText(
            mapRoot, "RemainingSpaces",
            "",
            new Vector2(0, -252),
            new Vector2(440, 38),
            25, brown);

        UpdateMap();
    }

    private Color GetTileColor(
        Transform tile, int index)
    {
        if (index == 0)
            return green;

        if (index == totalTiles - 1)
            return orange;

        Transform mesh = tile.Find("TileMesh");

        if (mesh)
        {
            Renderer r =
                mesh.GetComponentInChildren<Renderer>();

            if (r && r.sharedMaterial)
            {
                Material mat = r.sharedMaterial;

                if (mat.HasProperty("_BaseColor"))
                    return mat.GetColor("_BaseColor");

                if (mat.HasProperty("_Color"))
                    return mat.color;
            }
        }

        return new Color32(255, 244, 216, 255);
    }

    private void UpdateMap()
    {
        if (!mapRoot || !playerMarker)
            return;

        mapRoot.gameObject.SetActive(showMap);

        mapRoot.anchoredPosition =
            new Vector2(
                mapHorizontalOffset,
                mapVerticalOffset);

        mapRoot.localScale =
            Vector3.one * mapScale;

        int current = Mathf.Clamp(
            movement.currentTile,
            0,
            mapPositions.Count - 1);

        if (lastTile != current)
        {
            lastTile = current;

            float percentage =
                current /
                (float)Mathf.Max(1, totalTiles - 1);

            mapStatus.text =
                $"TILE {current + 1} / {totalTiles}";

            int remaining = totalTiles - 1 - current;

            mapRemaining.text = remaining == 0
                ? "ISLAND COMPLETE! 100%"
                : $"{remaining} spaces left | " +
                  $"{Mathf.RoundToInt(percentage * 100)}%";

            progressFill.fillAmount = percentage;

            for (int i = 0; i < mapTiles.Count; i++)
            {
                mapTiles[i].color =
                    i == current
                    ? new Color32(255, 230, 75, 255)
                    : mapColors[i];
            }
        }

        playerMarker.anchoredPosition =
            Vector2.Lerp(
                playerMarker.anchoredPosition,
                mapPositions[current],
                Time.deltaTime * 8f);

        float pulse =
            1f + Mathf.Sin(Time.time * 4f) * .09f;

        playerMarker.localScale =
            Vector3.one * pulse;
    }

    // ==========================================
    // FLOATING INTERFACE POSITIONING
    // ==========================================

    private void LateUpdate()
    {
        if (!panel ||
            tableRenderers == null ||
            tableRenderers.Length == 0)
            return;

        Bounds bounds = tableRenderers[0].bounds;

        foreach (Renderer r in tableRenderers)
            bounds.Encapsulate(r.bounds);

        Vector3 direction =
            bounds.center - playerCamera.transform.position;

        direction.y = 0;

        if (direction.sqrMagnitude < .001f)
            direction = transform.forward;

        direction.Normalize();

        panel.position = new Vector3(
            bounds.center.x,
            bounds.max.y + floatingHeight,
            bounds.center.z
        ) + direction * rearOffset;

        panel.rotation =
            Quaternion.LookRotation(
                direction, Vector3.up);

        panel.localScale =
            Vector3.one * (.001f * uiScale);

        UpdateMap();
    }

    private void OnDestroy()
    {
        if (panel)
            Destroy(panel.gameObject);

        if (rounded)
            Destroy(rounded);

        if (circle)
            Destroy(circle);

        if (roundedTexture)
            Destroy(roundedTexture);

        if (circleTexture)
            Destroy(circleTexture);
    }
}