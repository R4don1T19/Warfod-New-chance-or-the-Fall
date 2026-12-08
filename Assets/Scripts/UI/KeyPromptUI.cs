using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class KeyPromptUI : MonoBehaviour
{
    public static KeyPromptUI Instance;
    [SerializeField] private Image keyImage;
    [SerializeField] private float fadeDuration = 0.2f;

    private class ActiveZone
    {
        public string ZoneID;
        public string IconType;
        public float LastPing; // Время последнего сигнала от зоны
    }

    private List<ActiveZone> _activeZones = new List<ActiveZone>();
    private Coroutine _fadeCoroutine;
    private string _currentVisualState = "";
    private string _currentZoneID = "";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
            return;
        }
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        if (keyImage != null)
        {
            keyImage.color = new Color(keyImage.color.r, keyImage.color.g, keyImage.color.b, 0f);
            keyImage.enabled = false;
        }
        IconsUIEventTrigger.GetIconUI -= OnIconChanged;
        IconsUIEventTrigger.GetIconUI += OnIconChanged;
    }

    private void OnEnable()
    {
        IconsUIEventTrigger.GetIconUI -= OnIconChanged;
        IconsUIEventTrigger.GetIconUI += OnIconChanged;
    }

    private void OnDisable()
    {
        IconsUIEventTrigger.GetIconUI -= OnIconChanged;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // ПРИНУДИТЕЛЬНАЯ ОЧИСТКА ПРИ СМЕНЕ СЦЕНЫ
        _activeZones.Clear();
        UpdateVisual();
    }

    private void OnIconChanged(string zoneID, string iconType)
    {
        if (zoneID == "MainIconUI") return;

        if (iconType == "Empty")
        {
            _activeZones.RemoveAll(z => z.ZoneID == zoneID);
        }
        else
        {
            var zone = _activeZones.Find(z => z.ZoneID == zoneID);
            if (zone != null)
            {
                zone.IconType = iconType;
                zone.LastPing = Time.time; // Обновляем таймер
            }
            else
            {
                _activeZones.Add(new ActiveZone { ZoneID = zoneID, IconType = iconType, LastPing = Time.time });
            }
        }

        UpdateVisual();
    }

    private void Update()
    {
        // Если игрок ушел из зоны, а триггер не успел выключиться (или сцена перезагрузилась)
        bool removed = _activeZones.RemoveAll(z => Time.time - z.LastPing > 0.15f) > 0;
        if (removed)
        {
            UpdateVisual();
        }
    }

    private void UpdateVisual()
    {
        string targetState = "Empty";

        if (_activeZones.Count > 0)
        {
            // Берем последнюю затронутую зону
            targetState = _activeZones[_activeZones.Count - 1].IconType;
        }

        // Если состояние не изменилось, ничего не делаем
        if (_currentVisualState == targetState) return;
        _currentVisualState = targetState;

        // 1. Управляем клавишей У
        bool shouldShow = targetState != "Empty";
        if (_fadeCoroutine != null) StopCoroutine(_fadeCoroutine);
        _fadeCoroutine = StartCoroutine(FadeKey(shouldShow));

        // 2. Отправляем команду иконке UI
        IconsUIEventTrigger.OnChangeIconUI("MainIconUI", targetState);
    }

    private IEnumerator FadeKey(bool show)
    {
        if (keyImage == null) yield break;

        if (show) keyImage.enabled = true;

        float startAlpha = keyImage.color.a;
        float targetAlpha = show ? 1f : 0f;
        float t = 0f;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, targetAlpha, t / fadeDuration);
            keyImage.color = new Color(keyImage.color.r, keyImage.color.g, keyImage.color.b, alpha);
            yield return null;
        }

        keyImage.color = new Color(keyImage.color.r, keyImage.color.g, keyImage.color.b, targetAlpha);
        if (!show) keyImage.enabled = false;
        _fadeCoroutine = null;
    }
}