// =====================================================================
// HoverGrow.cs
// ---------------------------------------------------------------------
// Makes a clickable UI object grow a little while the pointer is on it,
// so it looks clickable. Add it to the object and set hoverScale
// (1.05 = 5% bigger). Works while the game is frozen (unscaled time)
// and goes back to its normal size when the object is hidden.
// =====================================================================
using UnityEngine;
using UnityEngine.EventSystems;

public class HoverGrow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Tooltip("Size while the pointer is on it (1 = normal).")]
    [SerializeField] private float hoverScale = 1.05f;
    [Tooltip("How fast it grows and shrinks.")]
    [SerializeField] private float speed = 12f;

    private float factor = 1f;   // how much this script has enlarged the object (1 = not at all)
    private bool hovered;

    public void OnPointerEnter(PointerEventData eventData) => hovered = true;

    public void OnPointerExit(PointerEventData eventData) => hovered = false;

    private void Update()
    {
        float target = hovered ? hoverScale : 1f;
        if (factor == target) return;   // idle: other animations keep full control of the size

        float next = Mathf.Lerp(factor, target, speed * Time.unscaledDeltaTime);
        if (Mathf.Abs(next - target) < 0.001f) next = target;
        SetFactor(next);
    }

    private void OnDisable()
    {
        hovered = false;
        SetFactor(1f);
    }

    /// <summary>Multiplies on top of the current size, so the object's own scale is kept.</summary>
    private void SetFactor(float next)
    {
        if (next == factor) return;
        transform.localScale *= next / factor;
        factor = next;
    }
}
