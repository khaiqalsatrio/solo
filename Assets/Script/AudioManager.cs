using UnityEngine;
public enum Sfx { Pick, Place, Clear, Invalid, GameOver, Win }
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    [SerializeField] AudioClip music, pick, place, clear, invalid, gameOver, win;
    AudioSource musicSource, sfxSource;
    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        musicSource = gameObject.AddComponent<AudioSource>();
        sfxSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.volume = 0.4f;
        if (music != null)
        {
            musicSource.clip = music;
            musicSource.Play();
        }
    }
    public static void Play(Sfx sfx)
    {
        if (Instance == null) return;
        AudioClip clip = sfx switch
        {
            Sfx.Pick => Instance.pick,
            Sfx.Place => Instance.place,
            Sfx.Clear => Instance.clear,
            Sfx.Invalid => Instance.invalid,
            Sfx.GameOver => Instance.gameOver,
            Sfx.Win => Instance.win,
            _ => null
        };
        if (clip != null) Instance.sfxSource.PlayOneShot(clip);
    }
}
