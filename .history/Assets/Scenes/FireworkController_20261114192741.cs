using UnityEngine;
using UnityEngine.InputSystem;

public class FireworkController : MonoBehaviour
{
    // Tę funkcję podepniemy bezpośrednio pod przyciski!
    public void UstawKolorIOdpal(string kolor)
    {
        ParticleSystem.MainModule rakietaMain = GetComponent<ParticleSystem>().main;
        ParticleSystem.MainModule wybuchMain = transform.GetChild(0).GetComponent<ParticleSystem>().main;

        if (kolor == "red")
        {
            wybuchMain.startColor = Color.red;
            rakietaMain.startColor = Color.red;
        }
        else if (kolor == "orange")
        {
            Color pomaranczowy = new Color(1f, 0.5f, 0f);
            wybuchMain.startColor = pomaranczowy;
            rakietaMain.startColor = pomaranczowy;
        }
        else if (kolor == "green")
        {
            wybuchMain.startColor = Color.green;
            rakietaMain.startColor = Color.green;
        }
        else if (kolor == "blue")
        {
            wybuchMain.startColor = Color.blue;
            rakietaMain.startColor = Color.blue;
        }

        // Odpalamy rakietę natychmiast po kliknięciu w menu
        GetComponent<ParticleSystem>().Play();
    }
}