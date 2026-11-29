using UnityEngine;

public class TeleportPunkt : Interactive
{
    [Header("Dokąd teleportować")]
    public Transform gracz;                 // obiekt Player
    public FireworkController wyrzutnia;    // Raquet ze sceny
    public float dystans = 30f;             // metry od wyrzutni (0 = pod fajerwerkiem)
    public float kierunekStopnie = 0f;      // z której strony (0 = od +Z, 90 = od +X ...)
    public bool patrzNaWyrzutnie = true;

    public new void Interact()
    {
        if (gracz == null || wyrzutnia == null) return;

        Vector3 cel = wyrzutnia.transform.position;
        Vector3 kierunek = Quaternion.Euler(0f, kierunekStopnie, 0f) * Vector3.forward;
        Vector3 poz = cel + kierunek * dystans;
        poz.y = gracz.position.y;           // wysokość oczu zostaje

        CharacterController cc = gracz.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false; // inaczej CharacterController cofa pozycję
        gracz.position = poz;
        if (cc != null) cc.enabled = true;

        if (patrzNaWyrzutnie && dystans > 0.5f)
        {
            Vector3 d = cel - poz; d.y = 0f;
            gracz.rotation = Quaternion.LookRotation(d);   // tylko obrót w poziomie
        }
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