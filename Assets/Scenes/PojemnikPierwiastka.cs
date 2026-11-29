using UnityEngine;

public class PojemnikPierwiastka : Interactive
{
    public RakietaSkladanie skladanie;
    public string kolor = "blue";        // red, orange, yellow, green, blue
    public GameObject podswietlenie;     // opcjonalnie: obiekt włączany po zaznaczeniu

    public new void Interact()
    {
        if (skladanie == null) return;
        bool zaznaczony = skladanie.PrzelaczKolor(kolor);
        if (podswietlenie != null) podswietlenie.SetActive(zaznaczony);
    }

    public void Wyczysc()
    {
        if (podswietlenie != null) podswietlenie.SetActive(false);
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