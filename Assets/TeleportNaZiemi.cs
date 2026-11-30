using UnityEngine;
#if UNITY_EDITOR
using UnityEngine.InputSystem;
#endif

// Teleport po kliknięciu/skręceniu w ziemię. Powieś na obiekcie ziemi (Plane) z jego własnym colliderem.
// Zabezpieczenia przed przypadkowym teleportem:
//  - minDystans: patrzenie pod własne stopy nic nie robi
//  - blokadaPoTeleporcie: po skoku przez chwilę nie można skoczyć znowu
//  - strefaZakazana: nie teleportuje blisko wyrzutni (Raquet)
public class TeleportNaZiemi : Interactive
{
    [Header("Odniesienia")]
    public Transform gracz;      // obiekt Player
    public Transform wyrzutnia;  // Raquet (opcjonalnie)

    [Header("Ograniczenia")]
    public float minDystans = 4f;            // minimalna odległość celu od gracza (m)
    public float maksDystans = 60f;          // maksymalna odległość celu (m)
    public float strefaZakazana = 0f;        // promień wokół wyrzutni, gdzie nie wolno (0 = wyłączone)
    public float blokadaPoTeleporcie = 2f;   // sekundy przerwy po teleporcie

    float ostatniTeleport = -100f;
    CharacterController cc;

    void Awake()
    {
        if (gracz != null) cc = gracz.GetComponent<CharacterController>();
    }

    public new void Interact()
    {
        Camera kam = Camera.main;
        if (kam == null || gracz == null) return;

        Ray promien = new Ray(kam.transform.position, kam.transform.forward);
        RaycastHit trafienie;
        if (Physics.Raycast(promien, out trafienie, 200f, ~0, QueryTriggerInteraction.Ignore)
            && trafienie.collider.gameObject == gameObject)
        {
            Teleportuj(trafienie.point);
        }
    }

    void Teleportuj(Vector3 cel)
    {
        Camera kam = Camera.main;
        if (kam == null || gracz == null) return;

        if (Time.time - ostatniTeleport < blokadaPoTeleporcie) return;

        // odległość pozioma od oczu gracza do celu
        Vector3 oczy = kam.transform.position;
        float dystans = Vector2.Distance(new Vector2(oczy.x, oczy.z), new Vector2(cel.x, cel.z));
        if (dystans < minDystans || dystans > maksDystans) return;

        if (wyrzutnia != null && strefaZakazana > 0f)
        {
            float doWyrzutni = Vector2.Distance(new Vector2(wyrzutnia.position.x, wyrzutnia.position.z),
                                                new Vector2(cel.x, cel.z));
            if (doWyrzutni < strefaZakazana) return;
        }

        // kamera ma wylądować nad celem (uwzględniamy jej przesunięcie względem Playera)
        Vector3 przesuniecie = kam.transform.position - gracz.position;
        przesuniecie.y = 0f;

        Vector3 nowa = new Vector3(cel.x - przesuniecie.x, gracz.position.y, cel.z - przesuniecie.z);

        if (cc != null) cc.enabled = false;
        gracz.position = nowa;
        if (cc != null) cc.enabled = true;

        ostatniTeleport = Time.time;
    }

#if UNITY_EDITOR
    // kliknięcie myszą w edytorze (symulator)
    void Update()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame) return;
        Camera kam = Camera.main;
        if (kam == null) return;

        Ray promien = kam.ScreenPointToRay(Mouse.current.position.ReadValue());
        RaycastHit trafienie;
        if (Physics.Raycast(promien, out trafienie, 200f, ~0, QueryTriggerInteraction.Ignore)
            && trafienie.collider.gameObject == gameObject)
        {
            Teleportuj(trafienie.point);
        }
    }
#endif
}