using UnityEngine;

// A flag button: look at it and press to switch the language.
// Make two of them: one with "Finnish" ticked (Finnish flag), one with it off (British flag).
// Needs the LocalizationManager and the "Lang_Code" entry (right-click HintManager > "Add texts to LocalizationManager").
public class FlagButton : Interactive
{
    [Tooltip("Tick for the Finnish flag, leave off for the British (English) flag.")]
    public bool finnish;

    public new void Interact()
    {
        var lm = LocalizationManager.Instance;
        if (lm == null) return;
        GameSounds.Click();
        if (Loc.IsFinnish != finnish) lm.ToggleLanguage();   // only switches when this flag is not the current language
    }

#if UNITY_EDITOR
    // Editor testing only: click the flag with the mouse in the Game view.
    void Update()
    {
        var mouse = UnityEngine.InputSystem.Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame || Camera.main == null) return;
        Ray ray = Camera.main.ScreenPointToRay(mouse.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit) && hit.collider.gameObject == gameObject)
            Interact();
    }
#endif
}