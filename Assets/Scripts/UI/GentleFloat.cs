// =====================================================================
// GentleFloat.cs
// ---------------------------------------------------------------------
// Makes a UI image float softly: a slow drift of a few pixels and a very
// small tilt, so it does not look stuck on top of a moving background.
// It is also enlarged a little so no gap shows at the screen edges.
// Add it to any UI object; works while the game is frozen.
// =====================================================================
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class GentleFloat : MonoBehaviour
{
    [Tooltip("How far it drifts sideways and up/down, in UI pixels.")]
    [SerializeField] private Vector2 distance = new Vector2(10f, 6f);
    [Tooltip("How far it tilts, in degrees.")]
    [SerializeField] private float tiltAngle = 0.25f;
    [Tooltip("Seconds for one full side-to-side drift.")]
    [SerializeField] private float secondsPerCycle = 7f;
    [Tooltip("Extra size so the edges never show (1 = normal).")]
    [SerializeField] private float enlarge = 1.03f;

    private RectTransform rect;
    private Vector2 startPosition;
    private float time;

    private void Awake()
    {
        rect = (RectTransform)transform;
        startPosition = rect.anchoredPosition;
        rect.localScale *= enlarge;
    }

    private void Update()
    {
        time += Time.unscaledDeltaTime;
        float phase = time / secondsPerCycle * Mathf.PI * 2f;

        // different speeds for the two directions, so the movement never looks like a simple loop
        rect.anchoredPosition = startPosition + new Vector2(Mathf.Sin(phase) * distance.x,
                                                            Mathf.Sin(phase * 1.6f) * distance.y);
        rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(phase * 0.8f) * tiltAngle);
    }
}
