using UnityEngine;

public class FireworkButton : Interactive
{
    [Header("Co robi ten przycisk")]
    public FireworkController wyrzutnia;   // Raquet ze sceny
    public string kolor = "red";           // red, orange, green, blue
    public bool przelaczaWegiel = false;   // zaznacz tylko dla przycisku Charcoal

    public new void Interact()
    {
        Debug.Log("Interact: " + name + " | przelaczaWegiel=" + przelaczaWegiel + " | wyrzutnia ustawiona=" + (wyrzutnia != null));
        if (wyrzutnia == null) return;

        if (przelaczaWegiel) wyrzutnia.PrzelaczWegiel();
        else wyrzutnia.UstawKolorIOdpal(kolor);
    }

#if UNITY_EDITOR
    // Tylko do testów w edytorze: kliknięcie myszą w przycisk w Game view.
    // Ten fragment nie trafia do wersji na telefon.
    void Update()
    {
        var mysz = UnityEngine.InputSystem.Mouse.current;
        if (mysz == null || !mysz.leftButton.wasPressedThisFrame || Camera.main == null) return;

        Ray promien = Camera.main.ScreenPointToRay(mysz.position.ReadValue());
        if (Physics.Raycast(promien, out RaycastHit trafienie) && trafienie.collider.gameObject == gameObject)
        {
            Interact();
        }
    }
#endif
}