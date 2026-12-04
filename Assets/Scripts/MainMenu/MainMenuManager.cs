using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private string startScene;
    [SerializeField] private MenuST SoundTrack;
    [SerializeField] private float FadeDuration = 5f;
    public void OnExit()
    {
        Application.Quit();
    }
    public void OnStartGame()
    {
        StartCoroutine(StartGame());
    }
    private IEnumerator StartGame()
    {
        Coroutine FadeCamera = StartCoroutine(MainMenuFadeEffect.Instance.FadeEffect(1f, FadeDuration));
        Coroutine FadeMusic = StartCoroutine(SoundTrack.FadeMusic(FadeDuration));

        yield return FadeCamera;
        yield return FadeMusic;

        SceneManager.LoadScene(startScene);
    }
}
