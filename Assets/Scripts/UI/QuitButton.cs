// =====================================================================
// QuitButton.cs
// ---------------------------------------------------------------------
// The main menu's "Quit" button. Its On Click calls Quit().
// In a built game it closes the game; in the Unity editor it stops Play
// mode (Application.Quit does nothing there).
// =====================================================================
using UnityEngine;

public class QuitButton : MonoBehaviour
{
    /// <summary>Closes the game (stops Play mode in the editor).</summary>
    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
