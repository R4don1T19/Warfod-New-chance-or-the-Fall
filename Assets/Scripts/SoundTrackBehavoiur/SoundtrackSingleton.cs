using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundtrackSingleton : MonoBehaviour
{
    public static SoundtrackSingleton Instance { get; private set; }
    [System.Serializable]
    public class SceneMusicGroup
    {
        public string groupName;           // Например: "День 1", "День 2"
        public AudioClip musicClip;        // Трек для этой группы сцен
        public List<string> sceneNames;    // Точные названия сцен, входящих в этот день
    }
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private float fadeDuration = 1.5f;
    [SerializeField] private List<SceneMusicGroup> musicGroups;
    private Coroutine fadeCoroutine;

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

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AudioClip targetClip = GetClipForScene(scene.name);

        // Если для сцены не задан трек — плавно выключаем музыку
        if (targetClip == null)
        {
            SwitchMusic(null);
            return;
        }

        // Если нужный трек УЖЕ играет — ничего не делаем, он продолжит играть бесшовно!
        if (musicSource.clip == targetClip && musicSource.isPlaying)
        {
            return;
        }

        // Иначе плавно меняем трек на новый
        SwitchMusic(targetClip);
    }
    private AudioClip GetClipForScene(string sceneName)
    {
        foreach (var group in musicGroups)
        {
            if (group.sceneNames.Contains(sceneName))
            {
                return group.musicClip;
            }
        }
        return null;
    }

    public void SwitchMusic(AudioClip newClip)
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }
        fadeCoroutine = StartCoroutine(CrossfadeRoutine(newClip));
    }

    private IEnumerator CrossfadeRoutine(AudioClip newClip)
    {
        float targetVolume = 0.046f; // Или ваша сохранённая громкость из настроек

        // 1. Плавно затухаем текущий трек, если он играет
        if (musicSource.isPlaying)
        {
            float startVolume = musicSource.volume;
            float time = 0f;

            while (time < fadeDuration)
            {
                time += Time.deltaTime;
                musicSource.volume = Mathf.Lerp(startVolume, 0f, time / fadeDuration);
                yield return null;
            }
            musicSource.Stop();
        }

        musicSource.clip = newClip;

        // 2. Если есть новый трек — запускаем и плавно наращиваем громкость
        if (newClip != null)
        {
            musicSource.volume = 0f;
            musicSource.Play();

            float time = 0f;
            while (time < fadeDuration)
            {
                time += Time.deltaTime;
                musicSource.volume = Mathf.Lerp(0f, targetVolume, time / fadeDuration);
                yield return null;
            }
            musicSource.volume = targetVolume;
        }
    }
}
