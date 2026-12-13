using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// Озвучка печати текста — «щёлчки пишущей машинки» на каждый N-й символ.
///
/// Ставится на отдельный объект-менеджер (рядом с DialogueManager или на общий
/// AudioManager), не на объект с музыкой: у него свой пул AudioSource.
///
/// Интеграция — одна строка в цикле посимвольной печати:
///     TypingSfx.Tick(c);
/// Метод статический и сам проверяет, есть ли менеджер в сцене, так что
/// вставлять его можно в любой текст, не боясь NullReference.
/// </summary>
[DisallowMultipleComponent]
public class TypingSfx : MonoBehaviour
{
    public static TypingSfx Instance { get; private set; }

    [Header("Клипы: 2–4 варианта одного стиля (wav/type_crisp_*.wav)")]
    [SerializeField] private AudioClip[] clips;

    [Header("Ритм")]
    [Tooltip("Звук на каждый N-й символ. При 0.03 с на символ: 2 ≈ 15 щелчков в секунду.")]
    [Range(1, 6)]
    [SerializeField] private int charsPerBlip = 2;

    [Tooltip("Не щёлкать на пробелах — так ритм ближе к живой печати.")]
    [SerializeField] private bool skipSpaces = true;

    [Header("Разброс, чтобы не звучало механически")]
    [SerializeField] private Vector2 pitchRange = new Vector2(0.92f, 1.08f);
    [SerializeField] private Vector2 volumeRange = new Vector2(0.7f, 1f);

    [Header("Микс")]
    [Range(0f, 1f)]
    [SerializeField] private float volume = 0.35f;

    [Tooltip("Шина SFX в AudioMixer, если она есть (иначе звук идёт прямо в Master).")]
    [SerializeField] private AudioMixerGroup output;

    private AudioSource[] pool;
    private int next;
    private int counter;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        BuildPool();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void BuildPool()
    {
        // Пул нужен из-за высоты тона: AudioSource.pitch — свойство источника,
        // и один источник не может играть два щелчка с разной высотой одновременно.
        int count = (clips != null && clips.Length > 0) ? clips.Length : 1;
        count = Mathf.Clamp(count, 2, 4);

        pool = new AudioSource[count];
        for (int i = 0; i < count; i++)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 0f;      // 2D-звук: слышен одинаково по всей сцене
            source.outputAudioMixerGroup = output;
            pool[i] = source;
        }
    }

    /// <summary>Вызывать на каждый напечатанный символ: внутри решается, играть ли звук.</summary>
    public void OnCharacter(char c)
    {
        if (c == '\n' || c == '\r' || c == '\t') return;
        if (skipSpaces && char.IsWhiteSpace(c)) return;

        if (++counter < charsPerBlip) return;
        counter = 0;
        PlayBlip();
    }

    /// <summary>Один щелчок вне печати (например, нажатие кнопки в меню).</summary>
    public void PlayBlip()
    {
        if (pool == null || clips == null || clips.Length == 0) return;

        AudioClip clip = clips[Random.Range(0, clips.Length)];
        if (clip == null) return;

        AudioSource source = pool[next];
        next = (next + 1) % pool.Length;

        source.pitch = Random.Range(pitchRange.x, pitchRange.y);
        source.PlayOneShot(clip, volume * Random.Range(volumeRange.x, volumeRange.y));
    }

    /// <summary>Оборвать звук и сбросить счётчик — например, если диалог закрыли досрочно.</summary>
    public void Hush()
    {
        counter = 0;
        if (pool == null) return;

        for (int i = 0; i < pool.Length; i++)
            pool[i].Stop();
    }

    public static bool Ready => Instance != null;

    /// <summary>Безопасная точка входа для кода печати текста.</summary>
    public static void Tick(char c)
    {
        if (Instance != null) Instance.OnCharacter(c);
    }
}
