using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedLabel : MonoBehaviour
{
    [SerializeField] private string key;
    private TMP_Text label;
    private string russian;

    private void Awake()
    {
        label = GetComponent<TMP_Text>();
        russian = label.text;            // русский текст, который ты написал в сцене
    }
    private void OnEnable()
    {
        Loc.OnLanguageChanged += Apply;
        Apply();
    }
    private void OnDisable() { Loc.OnLanguageChanged -= Apply; }

    private void Apply() { label.text = Loc.Get(key, russian); }
}