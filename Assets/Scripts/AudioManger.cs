using UnityEngine;
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    
    public AudioSource musicSource;
    public AudioSource sfxSource;
    
    public AudioClip backgroundMusic;
    public AudioClip coinSound;
    public AudioClip jumpSound;
    public AudioClip damageSound;
    
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    void Start()
    {
        if (backgroundMusic != null) PlayMusic(backgroundMusic);

        // This is the "Safety Hook"
        if (GameManager.Instance != null)
        {
            // Always unsubscribe first to prevent "Double Sounds" 
            // if OnEnable actually DID work.
            GameManager.Instance.onScoreChanged -= OnScoreChanged;
            GameManager.Instance.onScoreChanged += OnScoreChanged;

            GameManager.Instance.onHealthChanged -= OnHealthChanged;
            GameManager.Instance.onHealthChanged += OnHealthChanged;
            
            Debug.Log("AudioManager: Events successfully hooked in Start.");
        }
    }
    
    public void PlayMusic(AudioClip clip)
    {
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }
    
    public void PlaySoundEffect(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }
    void OnEnable()
    {
        // Use a null check to prevent the crash if GameManager isn't awake yet
        if (GameManager.Instance != null)
        {
            GameManager.Instance.onScoreChanged += OnScoreChanged;
            GameManager.Instance.onHealthChanged += OnHealthChanged;
        }
    }

    void OnDisable()
    {
        // Always check for null on Disable too, especially when closing the game
        if (GameManager.Instance != null)
        {
            GameManager.Instance.onScoreChanged -= OnScoreChanged;
            GameManager.Instance.onHealthChanged -= OnHealthChanged;
        }
    }
    void OnScoreChanged(int newScore)
    {
        // Logic: Only play if we actually have points (ignores the initial 0)
        if (newScore > 0)
        {
            PlaySoundEffect(coinSound);
        }
    }

    void OnHealthChanged(int newHealth)
    {
        // Logic: Only play if we are below max health (ignores the initial 100)
        // This also prevents the "Hurt" sound when you move from 0 back to 100 on a Reset.
        if (newHealth < 100 && newHealth > 0)
        {
            PlaySoundEffect(damageSound);
        }
    }
}