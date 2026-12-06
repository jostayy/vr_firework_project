using UnityEngine;
using TMPro;

public class LocalizedText : MonoBehaviour
{
    public string translationKey; // Must match a key in LocalizationManager
    public TMP_Text textComponent;

    void Awake()
    {
        if (textComponent == null) textComponent = GetComponent<TMP_Text>();
    }
}