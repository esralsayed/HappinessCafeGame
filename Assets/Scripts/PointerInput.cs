// =====================================================================
// PointerInput.cs
// ---------------------------------------------------------------------
// Tells a mouse CLICK apart from a DRAG (grab and look). One per level,
// on the Barista prefab. PlayerController, Interactor and DialogueManager
// read it, so the check lives in one place.
//
//   Clicked    : true for one frame, when the left button is released
//                without having moved past the drag limit.
//   IsDragging : the button is held and has moved past the limit.
//   DragDelta  : how far the mouse moved this frame while dragging (pixels).
//
// A press that starts on a UI button (or inside a scroll list) is left to
// the UI: it is never a game click or a drag. Other UI, such as the
// dialogue box, does not block clicks or drags.
// Only reads the mouse: no camera, stations or keys here.
// =====================================================================
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DefaultExecutionOrder(-100)]   // runs before the scripts that read it
public class PointerInput : MonoBehaviour
{
    [Tooltip("Mouse movement (pixels on a 1080p screen, scaled for other sizes) that turns a press into a drag.")]
    public float dragThreshold = 8f;

    public static bool Clicked { get; private set; }
    public static bool IsDragging { get; private set; }
    public static Vector2 DragDelta { get; private set; }

    private bool pressed;      // a game press is being held
    private Vector2 pressPos;
    private Vector2 lastPos;

    private static readonly List<RaycastResult> hits = new List<RaycastResult>();

    private void Update()
    {
        Clicked = false;
        DragDelta = Vector2.zero;
        Vector2 pos = Input.mousePosition;

        if (Input.GetMouseButtonDown(0))
        {
            pressed = !IsOverControl(pos);
            IsDragging = false;
            pressPos = lastPos = pos;
        }

        if (!pressed) return;

        if (!IsDragging && (pos - pressPos).magnitude > dragThreshold * Screen.height / 1080f)
            IsDragging = true;   // the first DragDelta includes the movement so far (lastPos = pressPos)

        if (IsDragging)
        {
            DragDelta = pos - lastPos;
            lastPos = pos;
        }

        // Released (or the release was missed, e.g. the window lost focus).
        bool released = Input.GetMouseButtonUp(0);
        if (released || !Input.GetMouseButton(0))
        {
            Clicked = released && !IsDragging;
            pressed = false;
            IsDragging = false;
        }
    }

    private void OnDisable()
    {
        pressed = false;
        Clicked = false;
        IsDragging = false;
        DragDelta = Vector2.zero;
    }

    /// <summary>True if the top UI element under this screen point is a button or part of a scroll list.</summary>
    public static bool IsOverControl(Vector2 screenPos)
    {
        var events = EventSystem.current;
        if (events == null) return false;
        var data = new PointerEventData(events) { position = screenPos };
        hits.Clear();
        events.RaycastAll(data, hits);
        if (hits.Count == 0) return false;
        var top = hits[0].gameObject;
        return top.GetComponentInParent<Selectable>() != null || top.GetComponentInParent<ScrollRect>() != null;
    }
}
