using UnityEngine;
using UnityEngine.Serialization;

public class FireworkButton : Interactive
{
    public enum ButtonType { Color, EffectCharcoal, EffectStrobe, EffectSparks }

    [Header("What this button does")]
    [FormerlySerializedAs("wyrzutnia")] public FireworkController launcher;   // the launcher (Raquet) from the scene
    [FormerlySerializedAs("typ")] public ButtonType type = ButtonType.Color;
    [FormerlySerializedAs("kolor")] public string color = "red";               // only for type Color: red, orange, green, blue

    public new void Interact()
    {
        if (launcher == null) return;

        switch (type)
        {
            case ButtonType.Color:          launcher.Launch(color); break;
            case ButtonType.EffectCharcoal: launcher.ToggleEffect(FireworkEffect.Charcoal); break;
            case ButtonType.EffectStrobe:   launcher.ToggleEffect(FireworkEffect.Strobe); break;
            case ButtonType.EffectSparks:   launcher.ToggleEffect(FireworkEffect.Sparks); break;
        }
    }

#if UNITY_EDITOR
    // Editor testing only: click the button with the mouse in the Game view.
    void Update()
    {
        var mouse = UnityEngine.InputSystem.Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame || Camera.main == null) return;

        Ray ray = Camera.main.ScreenPointToRay(mouse.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit) && hit.collider.gameObject == gameObject)
        {
            Interact();
        }
    }
#endif
}