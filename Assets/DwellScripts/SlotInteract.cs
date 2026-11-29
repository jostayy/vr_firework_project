using UnityEngine;

public class SlotInteract : Interactive
{
    public DyeManager dyeManager;

    public new void Interact()
    {
        if (dyeManager == null || !dyeManager.IsHolding) return;
        if (transform.childCount > 0) return; // Slot is already occupied

        // Place the held ball into this slot
        dyeManager.PlaceDye(transform);
        
        Debug.Log("Placed ball on slot!");
    }
}