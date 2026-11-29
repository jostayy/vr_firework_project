using UnityEngine;
using System.Collections.Generic;

public class DyeManager : MonoBehaviour
{
    public Transform handAnchor;
    public Transform[] sheetSlots;
    public int maxDyes = 4;

    private GameObject _heldDye;
    private List<GameObject> _placedDyes = new List<GameObject>();

    public bool IsHolding => _heldDye != null;
    public int PlacedCount => _placedDyes.Count;

    public void ForcePickUp(GameObject dyeSphere)
    {
        if (IsHolding) return;
        _heldDye = dyeSphere;
        
        _heldDye.transform.SetParent(handAnchor);
        _heldDye.transform.localPosition = Vector3.zero;
        _heldDye.transform.localRotation = Quaternion.identity;

        // Disable physics while holding
        var rb = _heldDye.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;
    }

    public void PlaceDye(Transform slot)
    {
        if (_heldDye == null) return;
        if (PlacedCount >= maxDyes) return;
        if (slot.childCount > 0) return; // Slot already full

        _heldDye.transform.SetParent(slot);
        _heldDye.transform.localPosition = Vector3.zero;
        _heldDye.transform.localRotation = Quaternion.identity;
        
        var rb = _heldDye.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = false; // Turn physics back on so it rests on the paper

        _placedDyes.Add(_heldDye);
        _heldDye = null;
    }
}