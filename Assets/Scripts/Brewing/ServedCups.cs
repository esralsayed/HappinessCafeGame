// =====================================================================
// ServedCups.cs
// ---------------------------------------------------------------------
// The finished drinks that appear on the front counter. Put this on the
// "Served Cups" object in the Room prefab, so every level gets it with
// its cups already linked.
//
// These are NOT the cups the player clicks to choose a size.
//   Show(size) : shows only the served cup of that size.
//   Hide()     : clears the counter.
// ServeController calls both. No UI and no drink judging here.
// =====================================================================
using UnityEngine;

public class ServedCups : MonoBehaviour
{
    /// <summary>The served cups in the current level.</summary>
    public static ServedCups Instance { get; private set; }

    [Header("Served cups on the front counter")]
    public GameObject smallCup;
    public GameObject mediumCup;
    public GameObject largeCup;

    /// <summary>Registers itself and starts with an empty counter.</summary>
    private void Awake()
    {
        Instance = this;
        Hide();
    }

    /// <summary>Clears the static reference when the level unloads.</summary>
    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    /// <summary>Shows only the cup of this size.</summary>
    public void Show(CupSize size)
    {
        Hide();
        GameObject cup = size == CupSize.Large ? largeCup
                       : size == CupSize.Medium ? mediumCup
                       : smallCup;
        if (cup != null) cup.SetActive(true);
        else Debug.LogWarning("[Serve] The served cup for size " + size + " is not set.", this);
    }

    /// <summary>Hides all three served cups.</summary>
    public void Hide()
    {
        if (smallCup != null) smallCup.SetActive(false);
        if (mediumCup != null) mediumCup.SetActive(false);
        if (largeCup != null) largeCup.SetActive(false);
    }
}
