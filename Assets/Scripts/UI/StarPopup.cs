// =====================================================================
// StarPopup.cs
// ---------------------------------------------------------------------
// Status indicator: after each rated drink, a small card shows 1-3 stars.
//
//   - Listens to OrderManager.OnOrderServed (after the reaction lines;
//     not fired for lessons or for Mrs. Lulu's remakes).
//   - Earned stars are filled and glow (gently pulsing); the rest stay
//     empty outlines, so the score doesn't rely on colour.
//   - Fades in, stays, fades out. Uses unscaled time and never pauses the
//     game or blocks clicks.
//
// All UI is built in StarPopup.prefab. This script creates no UI and
// changes no score or saved progress.
// Test: in Play mode, right-click the component title > Test 1 / 2 / 3.
// =====================================================================
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class StarPopup : MonoBehaviour
{
    [Header("Objects in the prefab")]
    [Tooltip("The card (its CanvasGroup fades in and out).")]
    public CanvasGroup card;
    [Tooltip("The three star images, left to right.")]
    public Image[] stars = new Image[3];
    [Tooltip("The glow behind each star, same order.")]
    public Image[] glows = new Image[3];

    [Header("Art")]
    public Sprite filledStar;
    public Sprite emptyStar;

    [Header("Timing (seconds)")]
    public float fadeSeconds = 0.3f;
    public float staySeconds = 3f;
    [Tooltip("Glow pulses per second.")]
    public float pulseSpeed = 1.2f;

    private OrderManager orders;
    private Coroutine showing;

    private void Awake()
    {
        Hide();
    }

    private void Start()
    {
        orders = OrderManager.Instance;
        if (orders != null) orders.OnOrderServed += HandleServed;
    }

    private void OnDestroy()
    {
        if (orders != null) orders.OnOrderServed -= HandleServed;
    }

    private void HandleServed(RecipeData recipe, int earned, DrinkResult result)
    {
        Show(earned);
    }

    /// <summary>Shows the card with this many filled stars (1-3). Replaces a card already showing.</summary>
    public void Show(int earned)
    {
        for (int i = 0; i < stars.Length; i++)
        {
            bool filled = i < earned;
            stars[i].sprite = filled ? filledStar : emptyStar;
            glows[i].enabled = filled;
        }
        if (showing != null) StopCoroutine(showing);
        showing = StartCoroutine(ShowRoutine());
    }

    private IEnumerator ShowRoutine()
    {
        card.gameObject.SetActive(true);
        float total = fadeSeconds * 2f + staySeconds;
        for (float t = 0f; t < total; t += Time.unscaledDeltaTime)
        {
            card.alpha = Mathf.Clamp01(Mathf.Min(t, total - t) / Mathf.Max(0.01f, fadeSeconds));
            float pulse = (Mathf.Sin(t * pulseSpeed * Mathf.PI * 2f) + 1f) * 0.5f;   // 0..1
            foreach (var glow in glows)
            {
                var c = glow.color;
                c.a = Mathf.Lerp(0.55f, 1f, pulse);
                glow.color = c;
                glow.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.95f, 1.1f, pulse);
            }
            yield return null;
        }
        Hide();
    }

    private void Hide()
    {
        showing = null;
        if (card != null) card.gameObject.SetActive(false);
    }

    [ContextMenu("Test 1 star")] private void Test1() { if (Application.isPlaying) Show(1); }
    [ContextMenu("Test 2 stars")] private void Test2() { if (Application.isPlaying) Show(2); }
    [ContextMenu("Test 3 stars")] private void Test3() { if (Application.isPlaying) Show(3); }
}
