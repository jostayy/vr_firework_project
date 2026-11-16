using UnityEngine;

public class Orbit : MonoBehaviour
{
    // Zmienna kontrolująca prędkość obrotu, którą możesz modyfikować w oknie Inspector
    public float rotationSpeed = 50f;

    void Update()
    {
        // Używamy funkcji obiektu transform, aby obracać system planetarny wokół osi Y.
        // Mnożymy przez Time.deltaTime, aby prędkość zależała od czasu rzeczywistego, a nie liczby klatek na sekundę.
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }
}