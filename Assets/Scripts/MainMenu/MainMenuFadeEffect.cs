using UnityEngine;
using UnityEngine.UI;
using System.Collections;
public class MainMenuFadeEffect : MonoBehaviour
{
    public MainMenuFadeEffect Instance { get; private set; }
    [SerializeField] private Image FadeImage;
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
        FadeImage.gameObject.SetActive(true);
        StartCoroutine(FadeEffect(0f, 5));
    }
    public IEnumerator FadeEffect(float targetAlfa, float duration)
    {
        float startAlfa = FadeImage.color.a;
        float time = 0;
        while (time < duration)
        {
            time += Time.deltaTime;
            float localAlpha = Mathf.Lerp(startAlfa, targetAlfa, time / duration);
            FadeImage.color = new Color(0, 0, 0, localAlpha);
            yield return null;
        }
        FadeImage.color = new Color(0, 0, 0, targetAlfa);
        FadeImage.gameObject.SetActive(false);
    }
}
