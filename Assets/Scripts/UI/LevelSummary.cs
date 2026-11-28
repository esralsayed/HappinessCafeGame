// =====================================================================
// LevelSummary.cs
// ---------------------------------------------------------------------
// The "Day complete" screen on the LevelSummary prefab (in UI/OrderCanvas).
// Waits for LevelManager.OnLevelComplete (fired after the torn-page lines),
// fills in the results, freezes the game and shows the panel.
//   Continue -> next day.   Home -> main menu.
// Both go through SceneLoader, which also removes the freeze.
// Skipped on the last level (Day 3 has its own ending).
//
// All UI is built in the prefab; Continue() / Home() are wired from the
// buttons' On Click inside the prefab.
// =====================================================================
using TMPro;
using UnityEngine;

public class LevelSummary : MonoBehaviour
{
    [Header("Screen (inside this prefab)")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text resultsText;
    [SerializeField] private TMP_Text rewardText;

    [Header("Texts ({0} = value)")]
    [SerializeField] private string titleFormat = "Day {0} complete!";
    [SerializeField] private string servedFormat = "Customers served: {0}";
    [SerializeField] private string starsFormat = "Stars: {0} / 3";
    [SerializeField] private string rewardFormat = "Recipe restored: {0}";

    [Tooltip("This level and later ones do not show the screen (they have their own ending).")]
    [SerializeField] private int endingLevel = 3;

    private LevelManager level;

    private void Awake()
    {
        panel.SetActive(false);
    }

    private void Start()
    {
        level = LevelManager.Instance;
        if (level != null) level.OnLevelComplete += Show;
    }

    private void OnDestroy()
    {
        if (level != null) level.OnLevelComplete -= Show;
    }

    private void Show(int stars)
    {
        if (level.levelNumber >= endingLevel) return;

        titleText.text = string.Format(titleFormat, level.levelNumber);
        resultsText.text = string.Format(servedFormat, level.RatedServed) + "\n" + string.Format(starsFormat, stars);
        rewardText.text = level.bonusRecipe != null ? string.Format(rewardFormat, level.bonusRecipe.displayName) : "";

        panel.SetActive(true);
        Time.timeScale = 0f;
        PlayerController.SetUIOpen(true);   // frees the cursor; also stops Esc opening the pause menu
    }

    /// <summary>Continue button: loads the next day (level index 0 = Day 1).</summary>
    public void Continue()
    {
        var loader = FindAnyObjectByType<SceneLoader>();   // lives in the HomeMenu prefab
        if (loader != null && loader.LoadLevel(level.levelNumber)) panel.SetActive(false);
    }

    /// <summary>Home button: back to the main menu.</summary>
    public void Home()
    {
        var loader = FindAnyObjectByType<SceneLoader>();
        if (loader == null) return;
        panel.SetActive(false);
        loader.LoadMainMenu();
    }
}
