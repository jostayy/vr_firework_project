using UnityEngine;

public class FireworkButton : Interactive
{
    [Header("Co robi ten przycisk")]
    public FireworkController wyrzutnia;   // Raquet ze sceny
    public string kolor = "red";           // red, orange, green, blue
    public bool przelaczaWegiel = false;   // zaznacz tylko dla przycisku Charcoal

    public new void Interact()
    {
        if (wyrzutnia == null) return;

        if (przelaczaWegiel) wyrzutnia.PrzelaczWegiel();
        else wyrzutnia.UstawKolorIOdpal(kolor);
    }
}