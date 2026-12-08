using UnityEngine;
using UnityEngine.UI;

public class IconUICutScene : MonoBehaviour
{
    [SerializeField] private Image iconImage;

    private void Awake()
    {
        if (iconImage != null)
        {
            iconImage.color = new Color(iconImage.color.r, iconImage.color.g, iconImage.color.b, 0f);
            iconImage.enabled = false;
        }
    }

    public void ShowCutsceneIcon(bool show)
    {
        if (iconImage == null) return;

        iconImage.enabled = show;
        iconImage.color = new Color(iconImage.color.r, iconImage.color.g, iconImage.color.b, show ? 1f : 0f);
    }
}