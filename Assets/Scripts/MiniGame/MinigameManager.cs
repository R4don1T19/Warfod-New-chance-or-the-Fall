using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class MinigameManager : MonoBehaviour
{
    [SerializeField] private GameObject MiniGameUIObject;
    [SerializeField] private TMP_Text header;
    [SerializeField] private TMP_Text textField;
    [SerializeField] private TMP_Text bottom;
    [SerializeField] private float pauseBeforeReaction;
    [SerializeField] private Image UIPaper;
    [SerializeField] private Sprite[] PaperType;

    // --- ДОБАВЛЕНО: шелест страницы ---
    [Header("Звук страницы")]
    [SerializeField] private AudioClip[] pageTurnClips;
    [Range(0f, 1f)]
    [SerializeField] private float pageTurnVolume = 0.6f;
    [Tooltip("Играть шелест и на первой газете (когда её достают)")]
    [SerializeField] private bool playOnFirstPaper = false;

    public static MinigameManager Instance;
    private bool IsRunning = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            return;
        }
        Destroy(gameObject);
    }

    private void Start()
    {
        MiniGameUIObject.SetActive(false);
    }

    public IEnumerator StartMiniGame(MinigameNewsPaper newspaper, GameObject CutSceneToOn, GameObject minigamePing)
    {
        if (IsRunning || newspaper == null) yield break;
        minigamePing.SetActive(false);
        IsRunning = true;
        PlayerBaseMovement.Instance.enabled = false;
        Debug.Log("IS WORKING");
        MiniGameUIObject.SetActive(true);
        try
        {
            // было foreach — нужен индекс, чтобы не шелестеть на первом листе
            var papers = newspaper.newspaper;
            for (int i = 0; i < papers.Count; i++)
            {
                if (i > 0 || playOnFirstPaper)
                    SfxManager.PlayRandomClip(pageTurnClips, pageTurnVolume, new Vector2(0.97f, 1.03f));

                MinigameSample news = papers[i];

                UIPaper.sprite = PaperType[(int)news.paperType];
                header.text = Loc.Get(news.name + "_header", news.header);   // было news.header
                textField.text = Loc.Get(news.name + "_text", news.text);    // было news.text
                bottom.text = Loc.Get(news.name + "_bottom", news.bottom);   // было news.bottom

                yield return null;
                yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.E));

                if (news.LTS != null)
                {
                    yield return new WaitForSeconds(pauseBeforeReaction);  // реакция не «выскакивает»
                    yield return LittleTextSpeechManager.Instance.StartLTS(news.LTS, isReaction: true);
                }
            }
        }
        finally
        {
            PlayerBaseMovement.Instance.enabled = true;
            ClearLines();
            IsRunning = false;
            MiniGameUIObject.SetActive(false);
            CutSceneToOn.SetActive(true);
        }
    }

    private void ClearLines()
    {
        header.text = null;
        textField.text = null;
        bottom.text = null;
    }
}
