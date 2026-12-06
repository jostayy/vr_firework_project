using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LocalizationManager : MonoBehaviour
{
    public static LocalizationManager Instance;

    [System.Serializable]
    public struct Translation
    {
        public string key; // e.g., "Title", "Instructions"
        public string english;
        public string finnish;
    }

    [Header("Translations")]
    public List<Translation> translations = new List<Translation>();

    [Header("UI Elements to Update")]
    // We use a custom script to link specific UI texts to specific keys
    public List<LocalizedText> localizedTexts = new List<LocalizedText>();

    private bool _isEnglish = true; // Default language

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateAllTexts();
    }

    public void ToggleLanguage()
    {
        _isEnglish = !_isEnglish;
        UpdateAllTexts();
        Debug.Log("Language switched to: " + (_isEnglish ? "English" : "Finnish"));
    }

    public void UpdateAllTexts()
    {
        foreach (var locText in localizedTexts)
        {
            if (locText == null || locText.textComponent == null) continue;

            string translated = GetTranslation(locText.translationKey);
            locText.textComponent.text = translated;
        }
    }

    public string GetTranslation(string key)
    {
        foreach (var t in translations)
        {
            if (t.key == key)
            {
                return _isEnglish ? t.english : t.finnish;
            }
        }
        return key; // If key is missing, return the key itself as a fallback
    }
}