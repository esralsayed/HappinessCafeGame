// =====================================================================
// SpecialOrder.cs
// ---------------------------------------------------------------------
// The settings of a story customer's order (Mrs. Lulu), stored as a data
// file you edit in the Inspector. Create one with:
//   Project window > Right-click > Create > Happiness Cafe > Special Order
//
// A special order has a fixed drink and its own lines:
//   - the opening order line,
//   - a missed or wrong step: the customer's line + Grandma's (then a remake),
//   - 2 stars and 3 stars: the customer's line + Grandma's,
//   - the story flag set once the drink is served correctly.
// {step} = the first missed step, {name} = player, {drink} = recipe name.
//
// Data only: it does not take, judge or serve orders.
// =====================================================================
using UnityEngine;

[CreateAssetMenu(fileName = "NewSpecialOrder", menuName = "Happiness Cafe/Special Order")]
public class SpecialOrder : ScriptableObject
{
    [Header("Order")]
    public string customerName = "Mrs. Lulu";
    [Tooltip("The drink this customer always orders.")]
    public RecipeData recipe;
    [TextArea(2, 4)] public string orderLine = "";

    [Header("Missed or wrong step (the drink is remade)")]
    [TextArea(2, 4)] public string mistakeLine = "";
    [TextArea(2, 4)] public string mistakeGrandmaLine = "";

    [Header("2 stars: correct but slow")]
    [TextArea(2, 4)] public string twoStarsLine = "";
    [TextArea(2, 4)] public string twoStarsGrandmaLine = "";

    [Header("3 stars: correct and fast")]
    [TextArea(2, 4)] public string threeStarsLine = "";
    [TextArea(2, 4)] public string threeStarsGrandmaLine = "";

    [Header("Story")]
    [Tooltip("Set when the drink is served correctly (2 or 3 stars).")]
    public string servedFlag = "luluServed";

    /// <summary>Inspector check: a special order needs a drink and an opening line.</summary>
    private void OnValidate()
    {
        if (recipe == null || string.IsNullOrWhiteSpace(orderLine))
            Debug.LogWarning("[Orders] Special order '" + name + "' needs a recipe and an order line.", this);
    }
}
