using System.Collections;
using TMPro;
using UnityEngine;

public class LittleTextSpeechManager : MonoBehaviour
{
    public static LittleTextSpeechManager Instance;
    [SerializeField] private TMP_Text textField;
    [SerializeField] private GameObject textFieldGameObject;
    [SerializeField] private LittleTextSpeechDetector LTSd;
    private Coroutine TypeCoroutine;
    private bool isReady = false;

    private void Awake()
    {
        // ВАЖНО: этот компонент висит на постоянном хабе (Tech/Singleton).
        // При загрузке новой сцены появляется второй такой объект, и другие
        // синглтоны на нём уничтожают дубликат. Если здесь перезаписать Instance,
        // то после уничтожения дубликата в OnDestroy он станет null, и вызов
        // LittleTextSpeechManager.Instance.StartLTS из мини-игры упадёт.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        textFieldGameObject.SetActive(false);
    }

    private void Update()
    {
        if (LTSd == null) return;

        if (Input.GetKeyDown(KeyCode.E) && LTSd.IsReady && TypeCoroutine == null)
            TypeCoroutine = StartCoroutine(StartLTS(LTSd.LTS, LTSd.LTSObject));
    }

    public IEnumerator StartLTS(LittleTextSpeechGraph LTSlocal, GameObject LTSObject = null, bool isReaction = false)
    {
        if (LTSlocal == null || LTSlocal.Graph == null)
        {
            TypeCoroutine = null;
            yield break;
        }

        textFieldGameObject.SetActive(true);
        if (!isReaction)
            PlayerBaseMovement.Instance.enabled = false;
        try
        {
            int index = 0;
            foreach (LittleTextSpeechLine node in LTSlocal.Graph)
            {
                if (!isReaction && LTSObject == null)
                    break;

                string speech = Loc.Get(LTSlocal.name + "_" + index, node.Speech);
                index++;

                yield return StartCoroutine(TypeTextLine(speech));
                if (isReady == true)
                    yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.E));
            }
        }
        finally
        {
            isReady = false;
            if (!isReaction)
            {
                if (PlayerBaseMovement.Instance != null)
                    PlayerBaseMovement.Instance.enabled = true;

                if (LTSObject != null)
                    LTSObject.SetActive(false);
            }

            if (textFieldGameObject != null)
                textFieldGameObject.SetActive(false);

            TypeCoroutine = null;
        }
    }

    private IEnumerator TypeTextLine(string line)
    {
        textField.text = "";
        foreach (char c in line)
        {
            textField.text += c;
            TypingSfx.Tick(c);
            yield return new WaitForSeconds(0.03f);
        }
        isReady = true;
        yield return new WaitUntil(() => Input.GetKeyUp(KeyCode.E));
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
