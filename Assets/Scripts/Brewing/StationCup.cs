// =====================================================================
// StationCup.cs
// ---------------------------------------------------------------------
// Shows the cup the player is using at the station where the drink is
// being made. Put this on the "Station Cup" object in the Room prefab.
//
//   Choose a cup           -> that size appears under the coffee machine.
//   Choose a temperature   -> the same cup moves to the milk steamer.
//   Serve / Trash / cancel / new drink -> the cup disappears.
// Other moves leave it where it is.
//
// It only shows and moves the cup (no judging, no UI). The display cups
// have no colliders, so they never block the aiming dot.
// =====================================================================
using UnityEngine;

public class StationCup : MonoBehaviour
{
    [Header("Display cups (children of this object)")]
    public GameObject smallCup;
    public GameObject mediumCup;
    public GameObject largeCup;

    [Header("Where the cup's base stands (move these to adjust)")]
    public Transform machineSpot;
    public Transform steamerSpot;

    private BrewingSession session;
    private GameObject current;   // the cup on screen, or null

    /// <summary>Starts with no cup showing.</summary>
    private void Awake()
    {
        Hide();
    }

    /// <summary>Listens to the level's BrewingSession.</summary>
    private void Start()
    {
        session = BrewingSession.Instance;
        if (session != null) session.OnMove += HandleMove;
    }

    private void OnDestroy()
    {
        if (session != null) session.OnMove -= HandleMove;
    }

    /// <summary>
    /// No drink, or a drink with no moves yet (served, trashed, cancelled
    /// or just started) means there is no cup.
    /// </summary>
    private void Update()
    {
        if (current != null && (session == null || !session.IsBrewing || session.Moves.Count == 0))
            Hide();
    }

    /// <summary>Reacts to an accepted move.</summary>
    private void HandleMove(PlayerMove move)
    {
        if (move.action == StepAction.Cup) ShowAtMachine((CupSize)move.choice);
        else if (move.action == StepAction.Steam) MoveTo(steamerSpot);
        else if (move.action == StepAction.Serve) Hide();
    }

    /// <summary>Shows the chosen size under the coffee machine.</summary>
    private void ShowAtMachine(CupSize size)
    {
        Hide();
        current = size == CupSize.Large ? largeCup
                : size == CupSize.Medium ? mediumCup
                : smallCup;
        if (current == null) return;
        MoveTo(machineSpot);
        current.SetActive(true);
    }

    /// <summary>Puts the current cup on a spot (does nothing if there is no cup).</summary>
    private void MoveTo(Transform spot)
    {
        if (current != null && spot != null) current.transform.position = spot.position;
    }

    /// <summary>Hides all display cups.</summary>
    private void Hide()
    {
        current = null;
        if (smallCup != null) smallCup.SetActive(false);
        if (mediumCup != null) mediumCup.SetActive(false);
        if (largeCup != null) largeCup.SetActive(false);
    }
}
