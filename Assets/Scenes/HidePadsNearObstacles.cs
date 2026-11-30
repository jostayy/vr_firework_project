using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// Hides those pads (children of this object) that would overlap the given objects
// (containers, paper, LAUNCH button, table). Pads stay children of the Player and move with the player.
// Put it on the TeleportPads object (parent of the pads) and fill the "Obstacles" list.
public class HidePadsNearObstacles : MonoBehaviour
{
    [Tooltip("Objects the pads must not overlap (containers, Roll_animation, table...). Do NOT add the ground or the powder here.")]
    [FormerlySerializedAs("przeszkody")] public Transform[] obstacles;

    [Tooltip("Pad radius in metres (half of its width)")]
    [FormerlySerializedAs("promienPada")] public float padRadius = 1.2f;

    [Tooltip("Extra margin around the obstacles (m)")]
    [FormerlySerializedAs("margines")] public float margin = 0.3f;

    [FormerlySerializedAs("odstepSprawdzania")] public float checkInterval = 0.2f;

    float nextCheckTime;
    readonly List<Bounds> areas = new List<Bounds>();
    static readonly List<Renderer> buffer = new List<Renderer>();

    void Update()
    {
        if (Time.time < nextCheckTime) return;
        nextCheckTime = Time.time + checkInterval;

        CollectAreas();

        foreach (Transform pad in transform)
        {
            bool blocked = IsBlocked(pad.position);
            if (pad.gameObject.activeSelf == blocked)
                pad.gameObject.SetActive(!blocked);
        }
    }

    // bounds of all obstacles, computed once per check
    void CollectAreas()
    {
        areas.Clear();
        if (obstacles == null) return;

        foreach (Transform t in obstacles)
        {
            if (t == null || !t.gameObject.activeInHierarchy) continue;
            t.GetComponentsInChildren(false, buffer);
            foreach (Renderer r in buffer)
            {
                if (r is ParticleSystemRenderer) continue;   // particles have huge bounds
                areas.Add(r.bounds);
            }
        }
    }

    bool IsBlocked(Vector3 p)
    {
        float reach = padRadius + margin;
        foreach (Bounds b in areas)
        {
            float dx = Mathf.Max(b.min.x - p.x, 0f, p.x - b.max.x);
            float dz = Mathf.Max(b.min.z - p.z, 0f, p.z - b.max.z);
            if (dx * dx + dz * dz < reach * reach) return true;
        }
        return false;
    }
}