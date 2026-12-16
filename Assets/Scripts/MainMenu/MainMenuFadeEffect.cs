using UnityEngine;
using UnityEngine.UI;
using System.Collections;
public class MainMenuFadeEffect : MonoBehaviour
{
    public static MainMenuFadeEffect Instance { get; private set; }
    [SerializeField] private Image FadeImage;

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        if (FadeImage == null) return;
        FadeImage.gameObject.SetActive(true);
        StartCoroutine(FadeEffect(0f, 5));
    }

    public IEnumerator FadeEffect(float targetAlfa, float duration)
    {
        if (FadeImage == null) yield break;

        FadeImage.gameObject.SetActive(true);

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

        if (Mathf.Approximately(targetAlfa, 0f))
        {
            FadeImage.gameObject.SetActive(false);
        }
    }
}
