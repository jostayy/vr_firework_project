using UnityEngine;

// Button next to the rack: carries the finished rockets to the safe launch site.
public class TransportButton : Interactive
{
    public RocketAssembly assembly;

    public new void Interact()
    {
        GameSounds.Click();
        if (assembly != null) assembly.Transport();
    }

#if UNITY_EDITOR
    // Editor testing only: click the button with the mouse in the Game view.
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