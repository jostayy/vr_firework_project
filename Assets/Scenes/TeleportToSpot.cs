using UnityEngine;
using UnityEngine.Serialization;

public class TeleportToSpot : Interactive
{
    [FormerlySerializedAs("gracz")] public Transform player;   // the Player object
    [FormerlySerializedAs("cel")] public Transform target;     // empty object: position and viewing direction

    public new void Interact()
    {
        if (player == null || target == null) return;
        GameSounds.Click();

        var cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        // rotate first, then compensate the camera offset relative to the player
        player.rotation = Quaternion.Euler(0f, target.eulerAngles.y, 0f);
        Vector3 offset = Camera.main.transform.position - player.position;
        offset.y = 0f;
        Vector3 position = target.position - offset;
        position.y = player.position.y;
        player.position = position;

        if (cc != null) cc.enabled = true;
    }

#if UNITY_EDITOR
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