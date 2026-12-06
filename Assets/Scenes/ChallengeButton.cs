using UnityEngine;

// A button (look at it and press) that starts or stops the challenge mode.
// Put it on an object with a collider, assign the ChallengeManager,
// and set "Interact Mode Override" to Press so it works like the other buttons.
public class ChallengeButton : Interactive
{
    public ChallengeManager manager;

    public new void Interact()
    {
        GameSounds.Click();
        if (manager != null) manager.Toggle();
    }

#if UNITY_EDITOR
    // Editor testing only: click the button with the mouse in the Game view.
    void Update()
    {
        var mouse = UnityEngine.InputSystem.Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame || Camera.main == null) return;
        Ray ray = Camera.main.ScreenPointToRay(mouse.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit) && hit.collider.gameObject == gameObject)
            Interact();
    }
#endif
}