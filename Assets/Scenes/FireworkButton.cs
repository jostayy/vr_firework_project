using UnityEngine;

public class FireworkButton : Interactive
{
    public enum Typ { Kolor, EfektWegiel, EfektStrobe, EfektIskry }

    [Header("Co robi ten przycisk")]
    public FireworkController wyrzutnia;   // Raquet ze sceny
    public Typ typ = Typ.Kolor;
    public string kolor = "red";           // tylko dla typu Kolor: red, orange, green, blue

    public new void Interact()
    {
        if (wyrzutnia == null) return;

        switch (typ)
        {
            case Typ.Kolor:       wyrzutnia.UstawKolorIOdpal(kolor); break;
            case Typ.EfektWegiel: wyrzutnia.PrzelaczEfekt(EfektFajerwerku.Wegiel); break;
            case Typ.EfektStrobe: wyrzutnia.PrzelaczEfekt(EfektFajerwerku.Strobe); break;
            case Typ.EfektIskry:  wyrzutnia.PrzelaczEfekt(EfektFajerwerku.Iskry); break;
        }
    }

#if UNITY_EDITOR
    // Tylko do testów w edytorze: kliknięcie myszą w przycisk w Game view.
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