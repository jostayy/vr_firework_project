using UnityEngine;
using UnityEngine.Serialization;

// Teleports the player to a point at a given distance and direction from the launcher.
public class TeleportAroundLauncher : Interactive
{
    [Header("Where to teleport")]
    [FormerlySerializedAs("gracz")] public Transform player;                 // the Player object
    [FormerlySerializedAs("wyrzutnia")] public FireworkController launcher;  // the launcher (Raquet) from the scene
    [FormerlySerializedAs("dystans")] public float distance = 30f;           // metres from the launcher (0 = right under the firework)
    [FormerlySerializedAs("kierunekStopnie")] public float directionDegrees = 0f;   // from which side (0 = from +Z, 90 = from +X ...)
    [FormerlySerializedAs("patrzNaWyrzutnie")] public bool lookAtLauncher = true;

    public new void Interact()
    {
        if (player == null || launcher == null) return;
        GameSounds.Click();

        Vector3 center = launcher.transform.position;
        Vector3 direction = Quaternion.Euler(0f, directionDegrees, 0f) * Vector3.forward;
        Vector3 position = center + direction * distance;
        position.y = player.position.y;           // eye height stays the same

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;       // otherwise the CharacterController resets the position
        player.position = position;
        if (cc != null) cc.enabled = true;

        if (lookAtLauncher && distance > 0.5f)
        {
            Vector3 d = center - position; d.y = 0f;
            player.rotation = Quaternion.LookRotation(d);   // horizontal rotation only
        }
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