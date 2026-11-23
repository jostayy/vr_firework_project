using UnityEngine;

public class DwellPlacement : MonoBehaviour
{
    void Start()
    {
        var interactable = GetComponent<DwellInteractable>();
        if (interactable != null)
        {
            interactable.onDwellComplete.AddListener(() =>
            {
                var manager = FindFirstObjectByType<DyeManager>();
                if (manager != null) manager.PlaceDye(transform);
            });
        }
    }
}