// =====================================================================
// ObjectiveTracker.cs
// ---------------------------------------------------------------------
// The "current goal" box (top-left, under the Pause button). Lives on the
// ObjectiveTracker prefab inside UI > OrderCanvas, so every Day has it.
//
// The goal follows what is happening in the level:
//   level starts        -> Grandma's lesson: {drink}
//   lesson finished     -> Serve customers: 0/total
//   rated drink served  -> the count goes up
//   special order taken -> Make Mrs. Lulu's special order (kept on remakes)
//   level complete      -> Level complete!
//
// No level in the scene (main menu) = the box stays hidden.
// Texts are edited in the Inspector. No UI is created here.
// =====================================================================
using TMPro;
using UnityEngine;

public class ObjectiveTracker : MonoBehaviour
{
    [Header("UI")]
    public GameObject panel;
    public TMP_Text label;

    [Header("Texts")]
    [Tooltip("{0} = the drink taught in this level.")]
    public string lessonText = "Grandma's lesson: {0}";
    [Tooltip("{0} = rated drinks served, {1} = rated customers in this level.")]
    public string serveText = "Serve customers: {0}/{1}";
    [Tooltip("{0} = the story customer's name.")]
    public string specialText = "Make {0}'s special order";
    public string completeText = "Level complete!";

    [Header("Story customer")]
    [Tooltip("Mrs. Lulu's special order file. Her goal shows when she orders.")]
    public SpecialOrder specialOrder;

    private LevelManager level;
    private TutorialController tutorial;
    private OrderManager orders;
    private CustomerSpawner spawner;
    private int served;

    /// <summary>Finds the level's controllers, listens to them and shows the first goal.</summary>
    private void Start()
    {
        level = FindAnyObjectByType<LevelManager>();
        if (level == null) { panel.SetActive(false); return; }

        tutorial = FindAnyObjectByType<TutorialController>();
        orders = FindAnyObjectByType<OrderManager>();
        spawner = FindAnyObjectByType<CustomerSpawner>();

        if (tutorial != null) tutorial.OnTutorialFinished += ShowServeGoal;
        if (orders != null)
        {
            orders.OnOrderTaken += HandleOrderTaken;
            orders.OnOrderServed += HandleOrderServed;
        }
        level.OnLevelComplete += HandleLevelComplete;

        if (tutorial != null && tutorial.recipe != null) Show(string.Format(lessonText, tutorial.recipe.displayName));
        else ShowServeGoal();
    }

    private void OnDestroy()
    {
        if (tutorial != null) tutorial.OnTutorialFinished -= ShowServeGoal;
        if (orders != null)
        {
            orders.OnOrderTaken -= HandleOrderTaken;
            orders.OnOrderServed -= HandleOrderServed;
        }
        if (level != null) level.OnLevelComplete -= HandleLevelComplete;
    }

    private int Total => spawner != null ? spawner.RatedVisitCount : 0;

    private void ShowServeGoal()
    {
        Show(string.Format(serveText, served, Total));
    }

    /// <summary>Switches to the story customer's goal when their drink is ordered.</summary>
    private void HandleOrderTaken(string customerName, RecipeData recipe)
    {
        if (specialOrder != null && customerName == specialOrder.customerName)
            Show(string.Format(specialText, customerName));
        else
            ShowServeGoal();
    }

    /// <summary>Counts a rated drink. The last one completes the goal.</summary>
    private void HandleOrderServed(RecipeData recipe, int stars, DrinkResult result)
    {
        served++;
        if (Total > 0 && served >= Total) Show(completeText);
        else ShowServeGoal();
    }

    private void HandleLevelComplete(int stars)
    {
        Show(completeText);
    }

    private void Show(string text)
    {
        panel.SetActive(true);
        label.text = text;
    }
}
