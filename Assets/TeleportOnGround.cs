using UnityEngine;
using UnityEngine.Serialization;
#if UNITY_EDITOR
using UnityEngine.InputSystem;
#endif

// Teleport by clicking/twisting on the ground. Put it on the ground object (Plane) that has its own collider.
// Protection against accidental teleports:
//  - minDistance: looking down at your own feet does nothing
//  - cooldownAfterTeleport: after a jump you cannot jump again for a moment
//  - forbiddenRadius: no teleporting close to the launcher
public class TeleportOnGround : Interactive
{
    [Header("References")]
    [FormerlySerializedAs("gracz")] public Transform player;       // the Player object
    [FormerlySerializedAs("wyrzutnia")] public Transform launcher;  // the launcher / rocket (optional)

    [Header("Limits")]
    [FormerlySerializedAs("minDystans")] public float minDistance = 4f;          // min distance from the player to the target (m)
    [FormerlySerializedAs("maksDystans")] public float maxDistance = 60f;        // max distance to the target (m)
    [FormerlySerializedAs("strefaZakazana")] public float forbiddenRadius = 0f;  // radius around the launcher where it is not allowed (0 = off)
    [FormerlySerializedAs("blokadaPoTeleporcie")] public float cooldownAfterTeleport = 2f;  // seconds pause after a teleport

    float lastTeleportTime = -100f;
    CharacterController characterController;

    void Awake()
    {
        if (player != null) characterController = player.GetComponent<CharacterController>();
    }

    public new void Interact()
    {
        Camera cam = Camera.main;
        if (cam == null || player == null) return;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 200f, ~0, QueryTriggerInteraction.Ignore)
            && hit.collider.gameObject == gameObject)
        {
            TeleportTo(hit.point);
        }
    }

    void TeleportTo(Vector3 target)
    {
        Camera cam = Camera.main;
        if (cam == null || player == null) return;

        if (Time.time - lastTeleportTime < cooldownAfterTeleport) return;

        // horizontal distance from the player's eyes to the target
        Vector3 eyes = cam.transform.position;
        float distance = Vector2.Distance(new Vector2(eyes.x, eyes.z), new Vector2(target.x, target.z));
        if (distance < minDistance || distance > maxDistance) return;

        if (launcher != null && forbiddenRadius > 0f)
        {
            float toLauncher = Vector2.Distance(new Vector2(launcher.position.x, launcher.position.z),
                                                new Vector2(target.x, target.z));
            if (toLauncher < forbiddenRadius) return;
        }

        // the camera should land above the target (account for its offset from the Player)
        Vector3 offset = cam.transform.position - player.position;
        offset.y = 0f;

        Vector3 newPosition = new Vector3(target.x - offset.x, player.position.y, target.z - offset.z);

        if (characterController != null) characterController.enabled = false;
        player.position = newPosition;
        if (characterController != null) characterController.enabled = true;

        lastTeleportTime = Time.time;
    }

#if UNITY_EDITOR
    // mouse click in the editor (simulator)
    void Update()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame) return;
        Camera cam = Camera.main;
        if (cam == null) return;

        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 200f, ~0, QueryTriggerInteraction.Ignore)
            && hit.collider.gameObject == gameObject)
        {
            TeleportTo(hit.point);
        }
    }
#endif
}