// =====================================================================
// EndingController.cs
// ---------------------------------------------------------------------
// The Level 3 ending. Lives on the Ending prefab root (always active);
// the visible screen is the child "Panel", built in Unity.
//
//   LevelManager finishes level 3 (after the torn-page message)
//     -> player frozen, background dims
//     -> envelope slides up from below, then zooms in a bit
//     -> envelope darkens while the letter zooms in from its card, then shakes
//     -> letter text types out (a click shows it all)
//     -> the two choice buttons pop out
//     -> chosen reply plays in the DialogueBox (the asset sets the flag)
//     -> final card -> Start Menu
//
// On Click (wired inside the prefab): ChooseAccept(), ChooseOneMoreWeek(),
// GoToStartMenu(). No UI is created here.
// =====================================================================
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndingController : MonoBehaviour
{
    [Header("When")]
    [Tooltip("The ending plays when this level is completed.")]
    public int endingLevel = 3;

    [Header("Parts (inside this prefab)")]
    public GameObject panel;
    public CanvasGroup dim;
    public Image envelope;
    public RectTransform letterPaper;
    public TMP_Text letterText;
    public GameObject choiceButtonsRoot;
    [Tooltip("Pop out in this order.")]
    public RectTransform[] choiceButtons = new RectTransform[2];
    public GameObject finalCard;
    public TMP_Text finalCardText;

    [Header("Replies")]
    public DialogueData acceptReply;
    public DialogueData oneMoreWeekReply;
    [TextArea] public string acceptCardText = "Happiness Cafe has a new owner.";
    [TextArea] public string oneMoreWeekCardText = "Some places take time to feel like home.";

    [Header("1. Envelope slides up")]
    public float slideSeconds = 1f;
    [Tooltip("How far below the centre it starts.")]
    public float slideDistance = 1100f;

    [Header("2. Envelope zooms in a bit")]
    public float envelopeZoom = 1.15f;
    public float envelopeZoomSeconds = 0.6f;
    [Tooltip("Short rest before the letter comes forward.")]
    public float holdSeconds = 0.35f;

    [Header("3. Letter comes forward")]
    public float letterZoomSeconds = 0.25f;
    public float letterStartScale = 0.4f;
    [Tooltip("Position of the 'From Grandma' card, measured from the envelope's centre.")]
    public Vector2 cardPosition = new Vector2(-30f, 60f);
    public Color envelopeDarkColor = new Color(0.35f, 0.35f, 0.35f, 1f);

    [Header("4. Shake")]
    public float shakeSeconds = 0.3f;
    public float shakeDistance = 14f;
    public float shakeDegrees = 2.5f;

    [Header("5. Typing and buttons")]
    public float charsPerSecond = 30f;
    public float popSeconds = 0.35f;
    public float secondButtonDelay = 0.15f;

    private LevelManager level;
    private Vector2 envelopeHome;
    private Vector2 letterHome;
    private bool canChoose;
    private bool leaving;

    private void Awake()
    {
        envelopeHome = envelope.rectTransform.anchoredPosition;
        letterHome = letterPaper.anchoredPosition;
        panel.SetActive(false);
    }

    /// <summary>Listens for the end of the level.</summary>
    private void Start()
    {
        level = LevelManager.Instance != null ? LevelManager.Instance : FindAnyObjectByType<LevelManager>();
        if (level != null) level.OnLevelComplete += HandleLevelComplete;
    }

    private void OnDestroy()
    {
        if (level != null) level.OnLevelComplete -= HandleLevelComplete;
    }

    private void HandleLevelComplete(int stars)
    {
        if (level.levelNumber == endingLevel) StartCoroutine(PlayEnding());
    }

    /// <summary>
    /// Testing only: in Play mode, right-click the component's title in the Inspector and
    /// choose "Test Ending". Stops the customers and the lesson, closes any conversation
    /// and plays the ending. Never runs by itself.
    /// </summary>
    [ContextMenu("Test Ending")]
    public void TestEnding()
    {
        if (!Application.isPlaying || !gameObject.scene.IsValid() || level == null)
        {
            Debug.LogWarning("[Ending] Press Play in a level, then use Test Ending on UI > OrderCanvas > Ending.", this);
            return;
        }
        StopAllCoroutines();
        if (level.spawner != null)
        {
            level.spawner.StopAllCoroutines();
            level.spawner.gameObject.SetActive(false);
        }
        var tutorial = FindAnyObjectByType<TutorialController>();
        if (tutorial != null) { tutorial.StopAllCoroutines(); tutorial.enabled = false; }
        var dialogue = DialogueManager.Instance;
        if (dialogue != null)
        {
            // closing one conversation can start the next one, so try a few times
            for (int i = 0; i < 5 && dialogue.IsPlaying; i++) dialogue.SendMessage("End");
            dialogue.Hide();
        }
        StartCoroutine(PlayEnding());
    }

    /// <summary>Everything up to the two choice buttons.</summary>
    private IEnumerator PlayEnding()
    {
        PlayerController.SetUIOpen(true);   // frozen player, Esc menu refused
        ResetScreen();
        panel.SetActive(true);

        // 1. dim + envelope slides up, slowing down
        Vector2 below = envelopeHome + Vector2.down * slideDistance;
        yield return Animate(slideSeconds, t =>
        {
            dim.alpha = t;
            envelope.rectTransform.anchoredPosition = Vector2.LerpUnclamped(below, envelopeHome, EaseOut(t));
        });

        // 2. zoom in a bit
        yield return Animate(envelopeZoomSeconds, t =>
            envelope.rectTransform.localScale = Vector3.one * Mathf.Lerp(1f, envelopeZoom, Mathf.SmoothStep(0f, 1f, t)));
        yield return new WaitForSecondsRealtime(holdSeconds);

        // 3. the envelope stays and darkens; the letter comes forward from the card
        Vector2 from = envelopeHome + cardPosition * envelopeZoom;
        letterPaper.anchoredPosition = from;
        letterPaper.localScale = Vector3.one * letterStartScale;
        letterPaper.gameObject.SetActive(true);
        yield return Animate(letterZoomSeconds, t =>
        {
            float e = EaseOut(t);
            letterPaper.anchoredPosition = Vector2.LerpUnclamped(from, letterHome, e);
            letterPaper.localScale = Vector3.one * Mathf.Lerp(letterStartScale, 1f, e);
            envelope.color = Color.Lerp(Color.white, envelopeDarkColor, t);
        });

        // 4. little shake that dies out
        yield return Animate(shakeSeconds, t =>
        {
            float wave = Mathf.Sin(t * Mathf.PI * 6f) * (1f - t);
            letterPaper.anchoredPosition = letterHome + Vector2.right * (wave * shakeDistance);
            letterPaper.localRotation = Quaternion.Euler(0f, 0f, wave * shakeDegrees);
        });
        letterPaper.anchoredPosition = letterHome;
        letterPaper.localRotation = Quaternion.identity;

        // 5. typewriter (a click shows the whole letter), then the buttons pop out
        yield return TypeLetter();

        foreach (var button in choiceButtons) button.localScale = Vector3.zero;
        choiceButtonsRoot.SetActive(true);
        for (int i = 0; i < choiceButtons.Length; i++)
        {
            StartCoroutine(Pop(choiceButtons[i]));
            if (i < choiceButtons.Length - 1) yield return new WaitForSecondsRealtime(secondButtonDelay);
        }
        yield return new WaitForSecondsRealtime(popSeconds);
        canChoose = true;
    }

    /// <summary>Hides everything that appears later.</summary>
    private void ResetScreen()
    {
        canChoose = false;
        dim.alpha = 0f;
        envelope.gameObject.SetActive(true);
        envelope.color = Color.white;
        envelope.rectTransform.anchoredPosition = envelopeHome + Vector2.down * slideDistance;
        envelope.rectTransform.localScale = Vector3.one;
        letterPaper.gameObject.SetActive(false);
        letterText.maxVisibleCharacters = 0;
        choiceButtonsRoot.SetActive(false);
        finalCard.SetActive(false);
    }

    private IEnumerator TypeLetter()
    {
        letterText.ForceMeshUpdate();
        int total = letterText.textInfo.characterCount;
        float shown = 0f;
        while (shown < total)
        {
            if (PointerInput.Clicked) break;
            shown += charsPerSecond * Step();
            letterText.maxVisibleCharacters = Mathf.Min(total, Mathf.FloorToInt(shown));
            yield return null;
        }
        letterText.maxVisibleCharacters = int.MaxValue;
    }

    /// <summary>On Click of AcceptButton.</summary>
    public void ChooseAccept() => Choose(acceptReply, acceptCardText);

    /// <summary>On Click of OneMoreWeekButton.</summary>
    public void ChooseOneMoreWeek() => Choose(oneMoreWeekReply, oneMoreWeekCardText);

    /// <summary>Hides the letter, plays the reply in the DialogueBox, then the final card.</summary>
    private void Choose(DialogueData reply, string cardText)
    {
        if (!canChoose) return;
        canChoose = false;
        choiceButtonsRoot.SetActive(false);
        letterPaper.gameObject.SetActive(false);
        envelope.gameObject.SetActive(false);

        // The DialogueBox ignores input while UI is open, so hand control to it.
        PlayerController.SetUIOpen(false);
        var dialogue = DialogueManager.Instance;
        if (dialogue == null || !dialogue.Play(reply, null, null, () => ShowFinalCard(cardText)))
            ShowFinalCard(cardText);
    }

    private void ShowFinalCard(string text)
    {
        PlayerController.SetUIOpen(true);
        finalCardText.text = text;
        finalCard.SetActive(true);
        StartCoroutine(Pop((RectTransform)finalCard.transform));
    }

    /// <summary>On Click of the final card's Start Menu button.</summary>
    public void GoToStartMenu()
    {
        if (leaving) return;
        var loader = FindAnyObjectByType<SceneLoader>(FindObjectsInactive.Include);
        if (loader == null)
        {
            Debug.LogWarning("[Ending] No SceneLoader in the scene.", this);
            return;
        }
        leaving = true;
        loader.LoadMainMenu();
    }

    // -----------------------------------------------------------------
    // Animation helpers
    // -----------------------------------------------------------------

    /// <summary>Grows from nothing, slightly past full size, then settles.</summary>
    private IEnumerator Pop(RectTransform target)
    {
        yield return Animate(popSeconds, t =>
        {
            float u = t - 1f;
            float overshoot = 1f + u * u * (2.70158f * u + 1.70158f);   // "ease out back"
            target.localScale = Vector3.one * overshoot;
        });
        target.localScale = Vector3.one;
    }

    /// <summary>Calls apply with 0..1 over the given time (always ends on exactly 1).</summary>
    private IEnumerator Animate(float seconds, Action<float> apply)
    {
        for (float time = 0f; time < seconds; time += Step())
        {
            apply(time / seconds);
            yield return null;
        }
        apply(1f);
    }

    /// <summary>Frame time that ignores timeScale; capped so a lag spike never skips an animation.</summary>
    private static float Step() => Mathf.Min(Time.unscaledDeltaTime, 0.05f);

    private static float EaseOut(float t) => 1f - (1f - t) * (1f - t) * (1f - t);
}
