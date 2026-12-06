using UnityEngine;

// Optional helper for GazeHighlight. Put it on the object that has the Interactive script
// when that object is only an invisible collider (for example the paper's RollButton).
//   Visual = the object that should light up and grow (e.g. the paper model)
//   Ignore = never highlight this object
public class HighlightProxy : MonoBehaviour
{
    public Transform visual;
    public bool ignore;
}