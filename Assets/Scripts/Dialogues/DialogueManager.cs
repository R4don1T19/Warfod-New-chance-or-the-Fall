using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.Build.Player;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;
    public bool IsPlaying { get; private set; }
    public bool TimeToEndDialogue { get { return timeToEndDialogue; } }
    [SerializeField] private GameObject DialogueBoxUI;
    [SerializeField] private TMP_Text SpeakerName;
    [SerializeField] private TMP_Text SpeakerSpeech;
    [SerializeField] private Image FrolanImage;
    [SerializeField] private Image OpponentImage;
    [SerializeField] private TMP_FontAsset Simple;
    [SerializeField] private TMP_FontAsset Official;
    private bool timeToEndDialogue = false;
    private int NodeCount = 0;
    private int LineCount = 0;
    internal Coroutine TypeCoroutine;
    private string PreviousSpeakerName;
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
        DialogueBoxUI.SetActive(false);
    }
    public IEnumerator PlayDialogue(DialoguesGraph dialogue)
    {
        DialogueBoxUI.SetActive(true);
        PreviousSpeakerName = null;

        for (int n = 0; n < dialogue.Nodes.Count; n++)
        {
            DialoguesNode node = dialogue.Nodes[n];
            for (int l = 0; l < node.Lines.Count; l++)
            {
                DialoguesLine line = node.Lines[l];
                IsPlaying = true;

                string speaker = GetSpeaker(line);
                string text = GetText(dialogue, n, l, line);

                SpeakerName.text = speaker;
                OpponentImage.sprite = line.OpponentSprite;
                FrolanImage.sprite = line.FrolanSprite;

                if (line.IsSpecialFontUsed)
                    yield return TypeTextLine(text, line.FirstLine, Official);
                else
                    yield return TypeTextLine(text, line.FirstLine, Simple);

                PreviousSpeakerName = speaker;     
                yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.E));
            }
        }
        DialogueBoxUI.SetActive(false);
        IsPlaying = false;
    }
    public void StartDialogue(DialoguesGraph dialogue)
    {
        CameraBehavior.Instance.CameraBindedToDialogue = true;
        PlayerBaseMovement.Instance.enabled = false;
        DialogueBoxUI.SetActive(true);

        DialoguesNode Node = dialogue.Nodes[NodeCount];
        DialoguesLine Line = Node.Lines[LineCount];

        string speaker = GetSpeaker(Line);
        string text = GetText(dialogue, NodeCount, LineCount, Line);

        SpeakerName.text = speaker;                      // было Line.name
        OpponentImage.sprite = Line.OpponentSprite;
        FrolanImage.sprite = Line.FrolanSprite;

        bool firstLine = Line.FirstLine;

        if (TypeCoroutine != null)
            StopCoroutine(TypeCoroutine);
        TypeCoroutine = StartCoroutine(TypeTextLine(text, firstLine, Simple));   // было Line.line

        PreviousSpeakerName = speaker;                   // было SpeakerName.text

        LineCount++;
        if (LineCount >= Node.Lines.Count)
        {
            LineCount = 0;
            NodeCount++;
            if (NodeCount >= dialogue.Nodes.Count)
            {
                timeToEndDialogue = true;
            }
        }
    }
    private IEnumerator TypeTextLine(string line, bool FirstLine, TMP_FontAsset localFont)
    {
        SpeakerName.font = localFont;
        SpeakerSpeech.font = localFont;

        if (PreviousSpeakerName == SpeakerName.text && !FirstLine)
            SpeakerSpeech.text += " ";
        else
            SpeakerSpeech.text = "";

        foreach (char c in line)
        {
            SpeakerSpeech.text += c;
            TypingSfx.Tick(c);
            yield return new WaitForSeconds(0.03f);
        }

        TypeCoroutine = null; //лучше временно убрать(по подсказке)
    }
    private string GetSpeaker(DialoguesLine line)
    {
        string raw = line.name == null ? "" : line.name.Trim();
        return Loc.Get("name_" + raw, line.name);
    }

    private string GetText(DialoguesGraph dialogue, int nodeIndex, int lineIndex, DialoguesLine line)
    {
        return Loc.Get(dialogue.name + "_" + nodeIndex + "_" + lineIndex, line.line);
    }
    public void EndDialogue(GameObject objectToDestroy)
    {
        LineCount = 0;
        NodeCount = 0;
        DialogueBoxUI.SetActive(false);
        timeToEndDialogue = false;

        PlayerBaseMovement.Instance.enabled = true;
        CameraBehavior.Instance.CameraBindedToDialogue = false;
        Destroy(objectToDestroy);
    }
}
