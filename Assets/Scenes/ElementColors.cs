using UnityEngine;

// One place for all element colours. Used by the containers (ball, powder) and by the explosion.
// To add a new colour: add a line here and type the same name into the container's "Color" field.
public static class ElementColors
{
    public static Color FromName(string name)
    {
        switch (name)
        {
            case "red":    return new Color(1f, 0.15f, 0.1f);    // Sr
            case "orange": return new Color(1f, 0.5f, 0.1f);     // Ca
            case "yellow": return new Color(1f, 0.9f, 0.2f);     // Na
            case "green":  return new Color(0.2f, 1f, 0.3f);     // Ba
            case "blue":   return new Color(0.25f, 0.5f, 1f);    // Cu
            case "violet": return new Color(0.65f, 0.35f, 1f);   // K
            case "pink":   return new Color(1f, 0.35f, 0.6f);    // Li
            default:       return Color.white;
        }
    }
}