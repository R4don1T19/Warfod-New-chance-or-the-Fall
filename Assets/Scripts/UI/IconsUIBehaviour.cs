using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class IconsUIBehaviour : MonoBehaviour
{
    [SerializeField] private Image image;

    [SerializeField] private Sprite DialogueIcon;
    [SerializeField] private Sprite LTSIcon;
    [SerializeField] private Sprite MinigameIcon;
    [SerializeField] private Sprite DoorIcon;
    [SerializeField] private Sprite Empty;

    private Coroutine CoroutineUI;
    private string _currentIcon = "";

    private void Start()
    {
        IconsUIEventTrigger.GetIconUI -= OnIconChanged;
        IconsUIEventTrigger.GetIconUI += OnIconChanged;
    }

    private void OnDestroy()
    {
        IconsUIEventTrigger.GetIconUI -= OnIconChanged;
    }

    private void OnIconChanged(string zoneID, string iconType)
    {
        // Слушаем только сигналы от нашего менеджера KeyPromptUI
        if (zoneID != "MainIconUI") return;
        if (this == null || image == null) return;

        // Если тип иконки не изменился, не запускаем корутину заново (нет мерцания)
        if (_currentIcon == iconType) return;
        _currentIcon = iconType;

        if (CoroutineUI != null) StopCoroutine(CoroutineUI);
        CoroutineUI = StartCoroutine(ChangeIcon(iconType));
    }

    private IEnumerator ChangeIcon(string iconType)
    {
        Sprite targetSprite = null;
        switch (iconType)
        {
            case "Door": targetSprite = DoorIcon; break;
            case "Dialogue": targetSprite = DialogueIcon; break;
            case "LTS": targetSprite = LTSIcon; break;
            case "Minigame": targetSprite = MinigameIcon; break;
            case "Empty": targetSprite = Empty; break;
        }

        if (targetSprite == null) yield break;

        float durationTime = 0.2f;
        float currentTime = 0f;
        image.color = new Color(image.color.r, image.color.g, image.color.b, 0f);
        image.sprite = targetSprite;

        while (durationTime > currentTime)
        {
            if (this == null || image == null) yield break;
            currentTime += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, currentTime / durationTime);
            image.color = new Color(image.color.r, image.color.g, image.color.b, alpha);
            yield return null;
        }
        CoroutineUI = null;
    }
}