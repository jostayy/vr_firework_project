using UnityEngine;

public class GazeInteraction : MonoBehaviour
{
    // Kolor, na który obiekt zmieni się po spojrzeniu w goglach
    public Color highlightColor = Color.yellow; 
    
    private Color originalColor;
    private Renderer objRenderer;

    void Start()
    {
        objRenderer = GetComponent<Renderer>();
        originalColor = objRenderer.sharedMaterial.color;
    }

    public void OnPointerEnter()
    {
        objRenderer.sharedMaterial.color = highlightColor;
    }

    public void OnPointerExit()
    {
        objRenderer.sharedMaterial.color = originalColor;
    }
}