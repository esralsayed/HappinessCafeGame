// =====================================================================
// PrologueController.cs
// ---------------------------------------------------------------------
// Runs the prologue on the Prologue prefab (MainMenu only):
//   city video + lines > fade > village video + lines > name box > Day 1.
// Skip jumps to the name box. Confirm creates and saves a new profile,
// sets the 'prologueSeen' flag and loads the first level.
// Quitting before Confirm saves nothing.
//
// All UI is built in the prefab; Skip and Confirm call Skip() / Confirm()
// from their On Click inside the prefab. Begin() starts the prologue.
// =====================================================================
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Video;

public class PrologueController : MonoBehaviour
{
    [Header("Screens (inside this prefab)")]
    [SerializeField] private GameObject panel;
    [SerializeField] private VideoPlayer cityVideo;
    [SerializeField] private VideoPlayer villageVideo;
    [SerializeField] private CanvasGroup villageGroup;
    [SerializeField] private DialogueManager dialogue;
    [SerializeField] private GameObject skipButton;
    [SerializeField] private GameObject nameBox;
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private TMP_Text errorText;

    [Header("Story")]
    [SerializeField] private DialogueData cityDialogue;
    [SerializeField] private DialogueData villageDialogue;
    [SerializeField] private string seenFlag = "prologueSeen";

    [Header("Settings")]
    [SerializeField] private float fadeSeconds = 1.5f;
    [SerializeField] private string defaultName = "Nour";
    [SerializeField] private string emptyNameMessage = "Please type a name.";
    [SerializeField] private string takenNameMessage = "That name is taken.";

    private bool finished;   // true once Confirm succeeded (stops a double load)

    /// <summary>True while the prologue is on screen.</summary>
    public bool IsRunning => panel && panel.activeSelf;

    /// <summary>Opens the prologue: city video and its lines.</summary>
    public void Begin()
    {
        if (IsRunning) return;
        finished = false;
        panel.SetActive(true);
        nameBox.SetActive(false);
        skipButton.SetActive(true);
        villageGroup.alpha = 0f;
        ClearScreen(cityVideo);
        ClearScreen(villageVideo);
        cityVideo.Play();
        AudioManager.SetAmbience(Ambience.City);
        villageVideo.Prepare();   // ready before the fade
        dialogue.Play(cityDialogue, null, null, () => StartCoroutine(FadeToVillage()));
    }

    /// <summary>Skip button: stops the story and shows the name box.</summary>
    public void Skip()
    {
        if (!IsRunning || nameBox.activeSelf) return;
        StopAllCoroutines();
        dialogue.Cancel();
        cityVideo.Stop();
        villageGroup.alpha = 1f;
        if (!villageVideo.isPlaying) villageVideo.Play();
        AudioManager.SetAmbience(Ambience.Village);
        ShowNameBox();
    }

    /// <summary>Confirm button (and Enter in the name field).</summary>
    public void Confirm()
    {
        var story = StoryStateManager.Instance;
        var loader = FindAnyObjectByType<SceneLoader>();   // lives in the HomeMenu prefab
        if (finished || !nameBox.activeSelf || story == null || loader == null) return;

        string playerName = nameInput.text.Trim();
        if (playerName.Length == 0) { errorText.text = emptyNameMessage; return; }
        if (story.ProfileExists(playerName)) { errorText.text = takenNameMessage; return; }

        story.BeginNewProfile();   // empty profile first, so no old progress is copied
        if (story.ConfirmProfileName(playerName) != NameResult.Ok) return;
        story.SetFlag(seenFlag);

        finished = true;
        cityVideo.Stop();
        villageVideo.Stop();
        panel.SetActive(false);    // the loading screen sits under this canvas
        AudioManager.SetAmbience(Ambience.None);
        loader.LoadLevel(0);
    }

    private IEnumerator FadeToVillage()
    {
        villageVideo.Play();
        AudioManager.SetAmbience(Ambience.Village, fadeSeconds);
        for (float t = 0f; t < fadeSeconds; t += Time.unscaledDeltaTime)
        {
            villageGroup.alpha = t / fadeSeconds;
            yield return null;
        }
        villageGroup.alpha = 1f;
        cityVideo.Stop();
        dialogue.Play(villageDialogue, null, null, ShowNameBox);
    }

    private void ShowNameBox()
    {
        skipButton.SetActive(false);
        nameBox.SetActive(true);
        nameInput.text = defaultName;
        errorText.text = "";
        nameInput.ActivateInputField();
    }

    /// <summary>Blacks out a video's texture so an old frame never flashes.</summary>
    private static void ClearScreen(VideoPlayer video)
    {
        if (video.targetTexture) video.targetTexture.Release();
    }
}
