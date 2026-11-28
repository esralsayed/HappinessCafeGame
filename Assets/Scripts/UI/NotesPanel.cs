// =====================================================================
// NotesPanel.cs
// ---------------------------------------------------------------------
// "Grandma's Notes": a scrollable chat of the notes the player has
// unlocked so far.
//
//   - notes (Inspector): the messages, in story order. Each one shows
//     only if its saved flag is set in the player's profile.
//   - Open()  : rebuilds the chat from the NoteBubble prefab, fills in
//     {name}, scrolls to the newest note and stops player controls.
//   - Close() : the X button or Esc.
//   - Freezing the game is NOT done here (HudButtons does it).
//
// All UI is built in NotesPanel.prefab and NoteBubble.prefab. The only
// objects created while playing are copies of NoteBubble, because the
// number of notes changes. Nothing is saved or changed in the profile.
//
// Test: in Play mode, right-click the component title > Test Open.
// =====================================================================
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NotesPanel : MonoBehaviour
{
    /// <summary>One message and the saved flag that unlocks it.</summary>
    [Serializable]
    public class Note
    {
        [Tooltip("Saved flag that unlocks this note, e.g. luluWarned.")]
        public string requiredFlag;
        [Tooltip("The message. {name} = the player's name.")]
        [TextArea(2, 5)] public string text;
    }

    [Header("Objects in the prefab")]
    [Tooltip("The visible part (hidden until Open). Child 'Panel'.")]
    public GameObject panel;
    public ScrollRect scroll;
    [Tooltip("The object inside the scroll view that holds the bubbles.")]
    public RectTransform content;
    [Tooltip("Shown when no note is unlocked yet.")]
    public GameObject emptyText;
    [Tooltip("NoteBubble prefab. Its TMP text receives the message.")]
    public GameObject bubblePrefab;

    [Header("Messages, in story order")]
    public Note[] notes;

    private readonly List<GameObject> bubbles = new List<GameObject>();
    private bool lockedPlayer;   // true if Open() froze a player (so Close() must free it)

    /// <summary>True while the chat is on screen.</summary>
    public bool IsOpen { get; private set; }

    /// <summary>Hides the chat when the scene starts.</summary>
    private void Awake()
    {
        if (panel != null) panel.SetActive(false);
    }

    /// <summary>
    /// Esc closes the chat. LateUpdate on purpose: the pause menu reads Esc in Update, while
    /// the chat still owns the cursor, so the same press never also pauses the game.
    /// </summary>
    private void LateUpdate()
    {
        if (IsOpen && Input.GetKeyDown(KeyCode.Escape)) Close();
    }

    /// <summary>Shows the unlocked notes, newest at the bottom.</summary>
    public void Open()
    {
        if (IsOpen || panel == null) return;
        IsOpen = true;
        panel.SetActive(true);
        Fill();
        lockedPlayer = FindAnyObjectByType<PlayerController>() != null && !PlayerController.UIOpen;
        if (lockedPlayer) PlayerController.SetUIOpen(true);
    }

    /// <summary>X button / Esc: hides the chat and frees the player.</summary>
    public void Close()
    {
        if (!IsOpen) return;
        IsOpen = false;
        if (panel != null) panel.SetActive(false);
        if (lockedPlayer) PlayerController.SetUIOpen(false);
        lockedPlayer = false;
    }

    /// <summary>Replaces the old bubbles with one per unlocked note and scrolls to the end.</summary>
    private void Fill()
    {
        foreach (var bubble in bubbles)
        {
            bubble.SetActive(false);   // leaves the layout now; Destroy happens at the end of the frame
            Destroy(bubble);
        }
        bubbles.Clear();

        var story = StoryStateManager.Instance;
        if (story != null && notes != null)
        {
            foreach (var note in notes)
            {
                if (!story.HasFlag(note.requiredFlag)) continue;
                var bubble = Instantiate(bubblePrefab, content);
                var label = bubble.GetComponentInChildren<TMP_Text>();
                label.text = note.text.Replace("{name}", story.PlayerName);
                bubbles.Add(bubble);
            }
        }

        if (emptyText != null) emptyText.SetActive(bubbles.Count == 0);

        // Layout must be up to date before the scroll position can be set (0 = bottom).
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(content);
        scroll.verticalNormalizedPosition = 0f;
    }

    [ContextMenu("Test Open")]
    private void TestOpen()
    {
        if (Application.isPlaying) Open();
    }
}
