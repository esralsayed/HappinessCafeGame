// =====================================================================
// Interactor.cs
// ---------------------------------------------------------------------
// Lets the player USE things by pointing at them with the mouse.
//   - A quick click (PointerInput.Clicked, on release) or E on an Interactable
//     runs its onInteract event (BrewingStation hooks itself onto that event).
//   - Dragging (looking around) never uses or highlights anything.
//   - Nothing is picked while the pointer is on a screen button or outside the
//     game, or while someone is talking or a menu is open (InputBlocked).
//   - CurrentTarget always holds the Interactable under the pointer (or null)
//     and OnTargetChanged fires when it changes: used by the tutorial, the
//     contextual prompt ("Click: Grind") and the guide.
// =====================================================================
using System;
using UnityEngine;

public class Interactor : MonoBehaviour
{
    [Tooltip("How far away (metres) the player can use things.")]
    public float reach = 3f;

    [Tooltip("Left mouse button uses things (E always works as a backup).")]
    public bool allowClick = true;

    /// <summary>The Interactable under the pointer right now, or null.</summary>
    public Interactable CurrentTarget { get; private set; }

    /// <summary>Fired when CurrentTarget changes (passes the new target, possibly null).</summary>
    public event Action<Interactable> OnTargetChanged;

    private Camera cam;

    /// <summary>Finds the player's camera (child camera first, otherwise the main camera).</summary>
    void Start()
    {
        cam = GetComponentInChildren<Camera>();
        if (cam == null) cam = Camera.main;
    }

    /// <summary>Each frame: update what is pointed at, then use it on click / E.</summary>
    void Update()
    {
        if (cam == null) { cam = Camera.main; if (cam == null) return; }

        // 1. What is under the pointer?
        Interactable aimed = null;
        Vector3 mouse = Input.mousePosition;
        if (!PlayerController.InputBlocked && !PointerInput.IsDragging &&
            cam.pixelRect.Contains(mouse) && !PointerInput.IsOverControl(mouse))
        {
            Ray ray = cam.ScreenPointToRay(mouse);
            if (Physics.Raycast(ray, out RaycastHit hit, reach))
                aimed = hit.collider.GetComponentInParent<Interactable>();
        }
        SetTarget(aimed);

        // 2. Use it.
        if (aimed == null) return;
        bool pressedE = Input.GetKeyDown(KeyCode.E);
        bool clicked = allowClick && PointerInput.Clicked;
        if (pressedE || clicked) aimed.onInteract.Invoke();
    }

    /// <summary>Stores the new target and fires OnTargetChanged only when it actually changes.</summary>
    void SetTarget(Interactable target)
    {
        if (target == CurrentTarget) return;
        CurrentTarget = target;
        OnTargetChanged?.Invoke(target);
    }
}
