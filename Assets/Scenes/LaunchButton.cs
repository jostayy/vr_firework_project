using UnityEngine;
using UnityEngine.Serialization;

public class LaunchButton : Interactive
{
    [FormerlySerializedAs("skladanie")] public RocketAssembly assembly;

    public new void Interact()
    {
        GameSounds.Click();
        if (assembly != null) assembly.Launch();
    }

#if UNITY_EDITOR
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