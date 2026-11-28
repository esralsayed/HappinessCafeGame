// =====================================================================
// AimPrompt.cs
// ---------------------------------------------------------------------
// The contextual prompt beside the mouse pointer ("Click: Grind", "Click:
// Small cup", ...). Lives on the Crosshair object in the UI prefab; the box
// and label are built in Unity. The old centre dot is kept but hidden.
//
//   - Pointer on a usable thing within reach: the prompt shows the station's
//     PromptText (BrewingStation) or "Click: Use", below-right of the pointer
//     and kept inside the screen.
//   - Otherwise (nothing there, dragging, someone talking, a menu): hidden.
// Reads Interactor.CurrentTarget; creates no UI.
// =====================================================================
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AimPrompt : MonoBehaviour
{
    [Header("Parts (inside this prefab)")]
    public Image dot;
    public TMP_Text promptLabel;
    [Tooltip("Background box around the prompt; shown only when there is text.")]
    public GameObject promptBox;

    [Header("Position")]
    [Tooltip("Where the prompt's top-left corner sits relative to the pointer (canvas units).")]
    public Vector2 pointerOffset = new Vector2(24f, -28f);

    [Header("Scene")]
    [Tooltip("Empty = found automatically.")]
    public Interactor interactor;

    private RectTransform boxRect;
    private Canvas canvas;

    private void Start()
    {
        if (interactor == null) interactor = FindAnyObjectByType<Interactor>();
        if (dot) dot.enabled = false;   // the mouse pointer replaces the centre dot
        if (promptBox) boxRect = (RectTransform)promptBox.transform;
        canvas = GetComponentInParent<Canvas>();
    }

    /// <summary>Every frame: shows and places the prompt for what the pointer is on.</summary>
    private void LateUpdate()
    {
        var target = interactor != null && !PlayerController.InputBlocked ? interactor.CurrentTarget : null;
        bool show = target != null;
        if (promptLabel) promptLabel.text = show ? PromptFor(target) : "";
        if (promptBox) promptBox.SetActive(show);
        if (show) FollowPointer();
    }

    /// <summary>Puts the box next to the pointer; near an edge it is pushed back inside the screen.</summary>
    private void FollowPointer()
    {
        if (boxRect == null || canvas == null) return;
        LayoutRebuilder.ForceRebuildLayoutImmediate(boxRect);   // size for the new text
        float scale = canvas.scaleFactor;
        Vector2 size = boxRect.rect.size * scale;
        Vector2 pos = (Vector2)Input.mousePosition + pointerOffset * scale;   // top-left corner
        pos.x = Mathf.Clamp(pos.x, 0f, Mathf.Max(0f, Screen.width - size.x));
        pos.y = Mathf.Clamp(pos.y, Mathf.Min(size.y, Screen.height), Screen.height);
        boxRect.position = new Vector3(pos.x + size.x * boxRect.pivot.x, pos.y - size.y * (1f - boxRect.pivot.y), 0f);
    }

    /// <summary>The station's own prompt, or a generic one.</summary>
    private static string PromptFor(Interactable target)
    {
        var note = target.GetComponent<ReadableNote>();
        if (note != null) return note.PromptText;
        var station = target.GetComponent<BrewingStation>();
        return station != null ? station.PromptText : "Click: Use";
    }
}
