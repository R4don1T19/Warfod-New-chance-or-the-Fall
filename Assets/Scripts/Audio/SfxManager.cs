using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// Общий проигрыватель одноразовых 2D-звуков: шаги, двери, страницы, стук.
///
/// Ставится один раз на постоянный объект (например, префаб Tech/Singleton) и живёт
/// между сценами — поэтому звук катсцены не обрывается в момент SceneManager.LoadScene.
///
/// Вызов откуда угодно, без проверок на null:
///     SfxManager.PlayClip(clip, volume, pitch);
///     SfxManager.PlayRandomClip(clips, volume, new Vector2(0.95f, 1.05f));
/// Если менеджера в сцене нет — просто ничего не произойдёт.
/// </summary>
[AddComponentMenu("Warfod/Sfx Manager")]
public class SfxManager : MonoBehaviour
{
    public static SfxManager Instance { get; private set; }

    [Header("Маршрутизация")]
    [Tooltip("Шина SFX в AudioMixer. Пусто — звук пойдёт в Master.")]
    [SerializeField] private AudioMixerGroup output;

    [Header("Пул источников")]
    [Tooltip("Сколько звуков может звучать одновременно")]
    [Range(2, 24)]
    [SerializeField] private int voices = 10;

    [Range(0f, 1f)]
    [SerializeField] private float masterVolume = 1f;

    private AudioSource[] pool;
    private int next;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // DontDestroyOnLoad работает только для корневых объектов
        if (transform.parent == null)
            DontDestroyOnLoad(gameObject);

        BuildPool();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void BuildPool()
    {
        voices = Mathf.Clamp(voices, 2, 24);
        pool = new AudioSource[voices];

        for (int i = 0; i < voices; i++)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 0f;               // игра 2D: звук одинаков по всей сцене
            source.outputAudioMixerGroup = output;
            pool[i] = source;
        }
    }

    /// <summary>Проиграть клип. volume 0…1 умножается на общую громкость менеджера.</summary>
    public void Play(AudioClip clip, float volume = 1f, float pitch = 1f)
    {
        if (clip == null || pool == null) return;

        AudioSource source = pool[next];
        next = (next + 1) % pool.Length;

        // ВАЖНО: pitch — свойство источника, поэтому пул нужен: иначе новый звук
        // с другой высотой тона «дёргает» ещё звучащий предыдущий на том же источнике.
        source.pitch = Mathf.Clamp(pitch, 0.1f, 3f);
        source.PlayOneShot(clip, Mathf.Clamp01(masterVolume * volume));
    }

    /// <summary>Случайный клип из набора, со случайной высотой тона.</summary>
    public void PlayRandom(AudioClip[] clips, float volume = 1f, Vector2 pitchRange = default)
    {
        if (clips == null || clips.Length == 0) return;

        AudioClip clip = clips[Random.Range(0, clips.Length)];
        if (clip == null) return;

        float pitch = (pitchRange == Vector2.zero)
            ? 1f
            : Random.Range(pitchRange.x, pitchRange.y);

        Play(clip, volume, pitch);
    }

    /// <summary>Оборвать все звуки (например, при выходе в меню).</summary>
    public void StopAll()
    {
        if (pool == null) return;

        for (int i = 0; i < pool.Length; i++)
            pool[i].Stop();
    }

    // --- статические обёртки для вызова из любых систем ---

    public static void PlayClip(AudioClip clip, float volume = 1f, float pitch = 1f)
    {
        if (Instance != null) Instance.Play(clip, volume, pitch);
    }

    public static void PlayRandomClip(AudioClip[] clips, float volume = 1f)
    {
        if (Instance != null) Instance.PlayRandom(clips, volume);
    }

    public static void PlayRandomClip(AudioClip[] clips, float volume, Vector2 pitchRange)
    {
        if (Instance != null) Instance.PlayRandom(clips, volume, pitchRange);
    }
}
