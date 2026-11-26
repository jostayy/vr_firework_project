using UnityEngine;

public class DyeDispenser : MonoBehaviour
{
    public GameObject dyeSpherePrefab; // We will drag the ball prefab here
    public Transform handAnchor;       // Where the ball appears
    public DyeManager dyeManager;      // To tell the manager we are holding something

    // This will be called when the player finishes dwelling on the dispenser
    public void Dispense()
    {
        // 1. Check if we are already holding a ball or if the sheet is full
        if (dyeManager.IsHolding) return;
        if (dyeManager.PlacedCount >= dyeManager.maxDyes) return;

        // 2. Spawn a new ball
        GameObject newBall = Instantiate(dyeSpherePrefab, handAnchor.position, handAnchor.rotation, handAnchor);
        
        // 3. Tell the DyeManager to treat this new ball as the "held" object
        dyeManager.ForcePickUp(newBall);
    }
}