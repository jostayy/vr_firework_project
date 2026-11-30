using UnityEngine;

// Inheriting from the university's Interactive script
public class DispenserInteract : Interactive
{
    public GameObject dyeSpherePrefab;
    public Transform handAnchor;
    public DyeManager dyeManager;

    // Overriding the Interact method from the base class
    public new void Interact()        {
        if (dyeManager == null) return;
        if (dyeManager.IsHolding) return;
        if (dyeManager.PlacedCount >= dyeManager.maxDyes) return;

        // Spawn the ball in front of the player's face
        GameObject newBall = Instantiate(dyeSpherePrefab, handAnchor.position, handAnchor.rotation, handAnchor);
        
        // Tell the manager we are holding this new ball
        dyeManager.ForcePickUp(newBall);
        
        Debug.Log("Spawned a new ball from dispenser!");
    }
}