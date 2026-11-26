using UnityEngine;
using System.Collections.Generic;

public class DyeManager : MonoBehaviour
{
    public Transform handAnchor;
    public Transform[] sheetSlots;
    public int maxDyes = 4;

    private GameObject _heldDye;
    private List<GameObject> _placedDyes = new List<GameObject>();

    public void PickUpDye(GameObject dyeSphere)
    {
        if (_heldDye != null) return;
        if (_placedDyes.Count >= maxDyes) return;

        _heldDye = dyeSphere;
        _heldDye.transform.SetParent(handAnchor);
        _heldDye.transform.localPosition = Vector3.zero;
        _heldDye.transform.localRotation = Quaternion.identity;

        var rb = _heldDye.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;
    }

    public void PlaceDye(Transform slot)
    {
        if (_heldDye == null) return;
        if (_placedDyes.Count >= maxDyes) return;
        if (slot.childCount > 0) return; // Slot already has a dye

        _heldDye.transform.SetParent(slot);
        _heldDye.transform.localPosition = Vector3.zero;
        _heldDye.transform.localRotation = Quaternion.identity;

        _placedDyes.Add(_heldDye);
        _heldDye = null;
    }
    
    public void ForcePickUp(GameObject dyeSphere)
    {
        // This is the same as PickUpDye, but it skips the parent checks
        // because the dispenser already handled the spawning.
        _heldDye = dyeSphere;
        
        var rb = _heldDye.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;
    }

    public int PlacedCount => _placedDyes.Count;
    public bool IsHolding => _heldDye != null;
}