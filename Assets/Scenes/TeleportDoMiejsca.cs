using UnityEngine;

public class TeleportDoMiejsca : Interactive
{
    public Transform gracz;   // Player
    public Transform cel;     // pusty obiekt: pozycja i kierunek patrzenia

    public new void Interact()
    {
        if (gracz == null || cel == null) return;

        var cc = gracz.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        // najpierw obrót, potem kompensacja przesunięcia kamery względem gracza
        gracz.rotation = Quaternion.Euler(0f, cel.eulerAngles.y, 0f);
        Vector3 przesuniecie = Camera.main.transform.position - gracz.position;
        przesuniecie.y = 0f;
        Vector3 poz = cel.position - przesuniecie;
        poz.y = gracz.position.y;
        gracz.position = poz;

        if (cc != null) cc.enabled = true;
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