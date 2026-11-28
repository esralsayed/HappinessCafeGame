// =====================================================================
// HudButtons.cs
// ---------------------------------------------------------------------
// The "Recipes" and "Notes" buttons shown during a level.
//
//   - OpenRecipes() / OpenNotes(): open the Recipe Book or Grandma's
//     Notes and freeze game time (the order timer stops too).
//   - When that panel is closed (X or Esc), time runs again.
//   - Esc closes a Recipe Book opened from here (the notes chat handles
//     its own Esc).
//   - The buttons are hidden while someone is talking or any menu or
//     panel is open.
//
// All UI is built in HudButtons.prefab; On Click is wired inside it. The
// book and notes references are set on the copy inside UI.prefab. This
// script creates no UI and changes no saved progress.
// =====================================================================
using UnityEngine;

public class HudButtons : MonoBehaviour
{
    [Tooltip("Child that holds both buttons (hidden when they shouldn't show).")]
    public GameObject buttons;
    public RecipeBook recipeBook;
    public NotesPanel notesPanel;

    private bool frozen;   // true while a panel opened from here is on screen

    private bool PanelOpen => (recipeBook != null && recipeBook.IsOpen) ||
                              (notesPanel != null && notesPanel.IsOpen);

    /// <summary>Unfreezes after our panel closes, and shows / hides the buttons.</summary>
    private void Update()
    {
        if (frozen && !PanelOpen) Unfreeze();

        bool show = !frozen && !PlayerController.UIOpen && !PlayerController.Paused && Time.timeScale > 0f;
        if (buttons != null && buttons.activeSelf != show) buttons.SetActive(show);
    }

    /// <summary>
    /// Esc closes the Recipe Book. LateUpdate on purpose: the pause menu reads Esc in
    /// Update while the book still owns the cursor, so the same press never also pauses.
    /// </summary>
    private void LateUpdate()
    {
        if (frozen && recipeBook != null && recipeBook.IsOpen && Input.GetKeyDown(KeyCode.Escape))
            recipeBook.Close();
    }

    /// <summary>Recipes button.</summary>
    public void OpenRecipes()
    {
        if (!CanOpen() || recipeBook == null) return;
        recipeBook.Open();
        if (recipeBook.IsOpen) Freeze();
    }

    /// <summary>Notes button.</summary>
    public void OpenNotes()
    {
        if (!CanOpen() || notesPanel == null) return;
        notesPanel.Open();
        if (notesPanel.IsOpen) Freeze();
    }

    private bool CanOpen() => !frozen && !PlayerController.UIOpen && !PlayerController.Paused && Time.timeScale > 0f;

    private void Freeze()
    {
        frozen = true;
        Time.timeScale = 0f;
        AudioManager.Play(Sfx.MenuOpen);
        if (buttons != null) buttons.SetActive(false);
    }

    private void Unfreeze()
    {
        frozen = false;
        Time.timeScale = 1f;
    }

    private void OnDisable()
    {
        if (frozen) Unfreeze();   // never leave the game frozen (e.g. stopping Play while open)
    }
}
