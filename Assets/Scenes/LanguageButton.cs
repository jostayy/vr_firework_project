using UnityEngine;

public class LanguageButton : Interactive
{
    public new void Interact()
    {
        if (LocalizationManager.Instance != null)
        {
            LocalizationManager.Instance.ToggleLanguage();
        }
    }
}