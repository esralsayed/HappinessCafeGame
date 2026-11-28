// =====================================================================
// ReadableNote.cs
// ---------------------------------------------------------------------
// A note in the room that the player can click to read.
//
//   - Shown only on the level set in showOnLevel (hidden on the others).
//   - Click (or E): plays the dialogue file in the dialogue box. The
//     file's "flag on end" is saved when the text is closed
//     (the till note saves luluNoteRead, which unlocks it in Notes).
//   - It lights up while the pointer is on it.
//   - While Grandma's lesson instruction is on screen, reading is
//     refused so the instruction is not lost; the prompt says so.
//
// Sits on the same object as an Interactable and a collider. It creates
// no UI. Reuse it for other notes with another dialogue file.
// =====================================================================
using UnityEngine;

[RequireComponent(typeof(Interactable))]
public class ReadableNote : MonoBehaviour
{
    [Tooltip("The day (1-3) this note appears on.")]
    [Range(1, 3)] public int showOnLevel = 2;
    [Tooltip("The text shown when read. Its 'flag on end' is saved.")]
    public DialogueData note;

    [Header("Look")]
    [Tooltip("The model that lights up under the pointer.")]
    public Renderer paper;
    public Color glowColor = new Color(0.45f, 0.2f, 0.25f);

    private Interactable interactable;
    private Interactor interactor;
    private Material paperMaterial;

    private bool LessonLineOnScreen => DialogueManager.Instance != null && DialogueManager.Instance.IsSaying;

    /// <summary>Text for the pointer prompt (read by AimPrompt).</summary>
    public string PromptText => LessonLineOnScreen ? "Read after the lesson" : "Click: Read note";

    private void Awake()
    {
        interactable = GetComponent<Interactable>();
        if (interactable.onInteract == null) interactable.onInteract = new UnityEngine.Events.UnityEvent();
        interactable.onInteract.AddListener(Read);
    }

    /// <summary>Hides the note on every other level.</summary>
    private void Start()
    {
        var level = LevelManager.Instance;
        if (level == null || level.levelNumber != showOnLevel) { gameObject.SetActive(false); return; }

        interactor = FindAnyObjectByType<Interactor>();
        if (paper != null)
        {
            paperMaterial = paper.material;   // own copy: the shared material stays untouched
            paperMaterial.EnableKeyword("_EMISSION");
        }
    }

    /// <summary>Lights the paper while it is the pointer's target.</summary>
    private void Update()
    {
        if (paperMaterial == null) return;
        bool aimed = interactor != null && interactor.CurrentTarget == interactable;
        paperMaterial.SetColor("_EmissionColor", aimed ? glowColor : Color.black);
    }

    private void OnDestroy()
    {
        if (interactable != null && interactable.onInteract != null) interactable.onInteract.RemoveListener(Read);
        if (paperMaterial != null) Destroy(paperMaterial);
    }

    /// <summary>Shows the note in the dialogue box.</summary>
    public void Read()
    {
        var dialogue = DialogueManager.Instance;
        if (dialogue == null || dialogue.IsPlaying || LessonLineOnScreen) return;
        dialogue.Play(note);
        AudioManager.Play(Sfx.MenuOpen);
    }
}
