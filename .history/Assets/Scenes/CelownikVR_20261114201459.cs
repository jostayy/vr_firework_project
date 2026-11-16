using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using Google.XR.Cardboard; 

public class CelownikVR : MonoBehaviour
{
    void Update()
    {
        bool wcisnieto = false;

        // 1. GŁÓWNE WYKRYWANIE VR: Pyta gogle Cardboard, czy kliknięto ekran / przycisk
        if (Api.IsTriggerPressed)
        {
            wcisnieto = true;
        }

        // 2. Zapasowe wykrywanie dla testów w edytorze na komputerze
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            wcisnieto = true;
        }

        // 3. Zapasowe wykrywanie dotyku (gdyby Cardboard był wyłączony)
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            wcisnieto = true;
        }

        if (wcisnieto)
        {
            Ray laser = new Ray(transform.position, transform.forward);
            RaycastHit trafienie;

            if (Physics.Raycast(laser, out trafienie, 100f))
            {
                Button przycisk = trafienie.transform.GetComponent<Button>();
                if (przycisk != null)
                {
                    przycisk.onClick.Invoke(); 
                }
            }
        }
    }
}