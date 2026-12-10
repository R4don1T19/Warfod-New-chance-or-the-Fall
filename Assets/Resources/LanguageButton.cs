using UnityEngine;

public class LanguageButton : MonoBehaviour
{
    public void Toggle()
    {
        Loc.SetLanguage(Loc.Language == "ru" ? "en" : "ru");
    }
}