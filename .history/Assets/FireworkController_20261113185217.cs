using UnityEngine;
using UnityEngine.InputSystem;

public class FireworkController : MonoBehaviour
{
    void Update()
    {
        // Nowy system sterowania: sprawdza kliknięcie myszą (w edytorze) lub dotknięcie ekranu (VR na telefonie)
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            GetComponent<ParticleSystem>().Play();
        }
    }
}