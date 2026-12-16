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
#if UNITY_EDITOR
        // В редакторе Application.Quit() ничего не делает — кнопка «молчит»
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void OnStartGame()
    {
        StartCoroutine(StartGame());
    }

    private IEnumerator StartGame()
    {
        Coroutine FadeCamera = StartCoroutine(MainMenuFadeEffect.Instance.FadeEffect(1f, FadeDuration));
        Coroutine FadeMusic = null;
        if (SoundTrack != null)
            FadeMusic = StartCoroutine(SoundTrack.FadeMusic(FadeDuration));

        yield return FadeCamera;
        if (FadeMusic != null)
            yield return FadeMusic;

        SceneManager.LoadScene(startScene);
    }
}
