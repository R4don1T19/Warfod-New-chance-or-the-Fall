using UnityEngine;
[CreateAssetMenu(fileName = "MinigameSample", menuName = "Create MGSample")]
public class MinigameSample : ScriptableObject
{
    public PaperType paperType;
    public string header;
    public string text;
    public string bottom;
    public LittleTextSpeechGraph LTS;
}