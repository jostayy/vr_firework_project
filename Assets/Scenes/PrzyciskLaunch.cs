using UnityEngine;

public class PrzyciskLaunch : Interactive
{
    public RakietaSkladanie skladanie;

    public new void Interact()
    {
        if (skladanie != null) skladanie.Odpal();
    }

#if UNITY_EDITOR
    void Update()
    {
        var mysz = UnityEngine.InputSystem.Mouse.current;
        if (mysz == null || !mysz.leftButton.wasPressedThisFrame || Camera.main == null) return;
        Ray promien = Camera.main.ScreenPointToRay(mysz.position.ReadValue());
        if (Physics.Raycast(promien, out RaycastHit trafienie) && trafienie.collider.gameObject == gameObject)
            Interact();
    }
#endif
}