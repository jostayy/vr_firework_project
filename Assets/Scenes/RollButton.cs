using UnityEngine;
using UnityEngine.Serialization;

public class RollButton : Interactive
{
    [FormerlySerializedAs("skladanie")] public RocketAssembly assembly;

    public new void Interact()
    {
        if (assembly != null) assembly.Roll();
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