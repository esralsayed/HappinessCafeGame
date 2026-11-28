// =====================================================================
// AudioManager.cs
// ---------------------------------------------------------------------
// Plays all game sound. Lives on the Audio prefab inside HomeMenu, so
// every scene has one. Clips and volumes are set in the Inspector.
//
//   Music    : loops in the main menu and the levels. Silent during the
//              prologue; quieter while Grandma's voice plays.
//   Ambience : city / village loops for the prologue, with a crossfade.
//   Effects  : AudioManager.Play(Sfx.MenuOpen) from any script.
//              Does nothing if there is no AudioManager.
//
// Customer entered, drink served and level complete are picked up from
// the game's own events, so those scripts need no sound code.
// =====================================================================
using System.Collections;
using UnityEngine;

public enum Sfx { DoorBell, DoorOpen, DoorClose, MenuOpen, DrinkServed, NewRecipe, LevelStart, DayComplete, GreatJob, TryAgain }

public enum Ambience { None, City, Village }

public class AudioManager : MonoBehaviour
{
    /// <summary>The AudioManager in the current scene.</summary>
    public static AudioManager Instance { get; private set; }

    [Header("Sources (inside this prefab)")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource citySource;
    [SerializeField] private AudioSource villageSource;
    [SerializeField] private AudioSource effectsSource;

    [Header("Loops")]
    [SerializeField] private AudioClip levelMusic;
    [SerializeField] private AudioClip cityAmbience;
    [SerializeField] private AudioClip villageAmbience;

    [Header("Effects")]
    [SerializeField] private AudioClip doorBell;
    [SerializeField] private AudioClip doorOpen;
    [SerializeField] private AudioClip doorClose;
    [SerializeField] private AudioClip menuOpen;
    [SerializeField] private AudioClip drinkServed;
    [SerializeField] private AudioClip newRecipe;
    [SerializeField] private AudioClip levelStart;
    [SerializeField] private AudioClip dayComplete;

    [Header("Grandma's voice")]
    [SerializeField] private AudioClip greatJob;
    [SerializeField] private AudioClip tryAgain;

    [Header("Volumes")]
    [Range(0f, 1f)] [SerializeField] private float musicVolume = 0.1f;
    [Tooltip("Music volume while Grandma's voice plays.")]
    [Range(0f, 1f)] [SerializeField] private float musicUnderVoiceVolume = 0.04f;
    [Tooltip("How fast the music volume changes (volume per second).")]
    [SerializeField] private float musicFadeSpeed = 0.3f;
    [Range(0f, 1f)] [SerializeField] private float ambienceVolume = 0.4f;
    [Range(0f, 1f)] [SerializeField] private float effectsVolume = 0.7f;

    private Coroutine fade;
    private Ambience currentAmbience = Ambience.None;
    private float voiceEndsAt;
    private CustomerSpawner spawner;
    private OrderManager orders;
    private LevelManager level;

    private void Awake()
    {
        Instance = this;
    }

    /// <summary>Starts the music; in a Day scene also listens to the level's events.</summary>
    private void Start()
    {
        PlayLoop(musicSource, levelMusic, musicVolume);

        level = LevelManager.Instance;
        if (level == null) return;   // main menu: no level events

        level.OnLevelComplete += HandleLevelComplete;
        orders = OrderManager.Instance;
        if (orders != null) orders.OnOrderServed += HandleOrderServed;
        spawner = FindAnyObjectByType<CustomerSpawner>();
        if (spawner != null) spawner.OnCustomerEntered += HandleCustomerEntered;
    }

    /// <summary>Moves the music towards the volume it should have now (also while paused).</summary>
    private void Update()
    {
        float target = currentAmbience != Ambience.None ? 0f
                     : Time.unscaledTime < voiceEndsAt ? musicUnderVoiceVolume
                     : musicVolume;
        musicSource.volume = Mathf.MoveTowards(musicSource.volume, target, musicFadeSpeed * Time.unscaledDeltaTime);
    }

    private void OnDestroy()
    {
        if (level != null) level.OnLevelComplete -= HandleLevelComplete;
        if (orders != null) orders.OnOrderServed -= HandleOrderServed;
        if (spawner != null) spawner.OnCustomerEntered -= HandleCustomerEntered;
        if (Instance == this) Instance = null;
    }

    /// <summary>Plays one sound effect (safe to call from anywhere).</summary>
    public static void Play(Sfx sound)
    {
        if (Instance == null) return;
        AudioClip clip = Instance.ClipFor(sound);
        if (clip == null) return;
        if (sound == Sfx.GreatJob || sound == Sfx.TryAgain) Instance.voiceEndsAt = Time.unscaledTime + clip.length;
        Instance.effectsSource.PlayOneShot(clip, Instance.effectsVolume);
    }

    /// <summary>Crossfades to the city or village sound (None fades both out).</summary>
    public static void SetAmbience(Ambience ambience, float fadeSeconds = 1f)
    {
        if (Instance == null) return;
        Instance.currentAmbience = ambience;
        if (Instance.fade != null) Instance.StopCoroutine(Instance.fade);
        Instance.fade = Instance.StartCoroutine(Instance.FadeAmbience(ambience, fadeSeconds));
    }

    private IEnumerator FadeAmbience(Ambience ambience, float seconds)
    {
        float cityTarget = ambience == Ambience.City ? ambienceVolume : 0f;
        float villageTarget = ambience == Ambience.Village ? ambienceVolume : 0f;
        if (cityTarget > 0f && !citySource.isPlaying) PlayLoop(citySource, cityAmbience, 0f);
        if (villageTarget > 0f && !villageSource.isPlaying) PlayLoop(villageSource, villageAmbience, 0f);

        float cityFrom = citySource.volume;
        float villageFrom = villageSource.volume;
        for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
        {
            citySource.volume = Mathf.Lerp(cityFrom, cityTarget, t / seconds);
            villageSource.volume = Mathf.Lerp(villageFrom, villageTarget, t / seconds);
            yield return null;
        }
        citySource.volume = cityTarget;
        villageSource.volume = villageTarget;
        if (cityTarget <= 0f) citySource.Stop();
        if (villageTarget <= 0f) villageSource.Stop();
        fade = null;
    }

    private static void PlayLoop(AudioSource source, AudioClip clip, float volume)
    {
        if (source == null || clip == null) return;
        source.clip = clip;
        source.loop = true;
        source.volume = volume;
        source.Play();
    }

    private AudioClip ClipFor(Sfx sound)
    {
        switch (sound)
        {
            case Sfx.DoorBell: return doorBell;
            case Sfx.DoorOpen: return doorOpen;
            case Sfx.DoorClose: return doorClose;
            case Sfx.MenuOpen: return menuOpen;
            case Sfx.DrinkServed: return drinkServed;
            case Sfx.NewRecipe: return newRecipe;
            case Sfx.LevelStart: return levelStart;
            case Sfx.DayComplete: return dayComplete;
            case Sfx.GreatJob: return greatJob;
            case Sfx.TryAgain: return tryAgain;
            default: return null;
        }
    }

    private void HandleCustomerEntered(Customer customer, VisitKind kind) => Play(Sfx.DoorBell);

    private void HandleOrderServed(RecipeData recipe, int stars, DrinkResult result) => Play(Sfx.DrinkServed);

    private void HandleLevelComplete(int stars) => Play(Sfx.DayComplete);
}
