using UnityEngine;

public class DwellPickup : MonoBehaviour
{
    void Start()
    {
        var interactable = GetComponent<DwellInteractable>();
        if (interactable != null)
        {
            interactable.onDwellComplete.AddListener(() =>
            {
                var manager = FindFirstObjectByType<DyeManager>();
                if (manager != null) manager.PickUpDye(gameObject);
            });
        }
    }
}