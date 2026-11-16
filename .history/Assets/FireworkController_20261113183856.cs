using UnityEngine;

public class FireworkController : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            GetComponent<ParticleSystem>().Play();
        }
    }
}