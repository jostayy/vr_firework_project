using UnityEngine;

public class QuizButtonVisuals : MonoBehaviour
{
    private Renderer _renderer;
    private Color _originalColor;

    void Start()
    {
        _renderer = GetComponent<Renderer>();
        if (_renderer != null)
        {
            // Save the original color so we can reset it later
            _originalColor = _renderer.material.color;
        }
    }

    public void SetColor(Color newColor)
    {
        if (_renderer != null)
        {
            _renderer.material.color = newColor;
        }
    }

    public void ResetColor()
    {
        if (_renderer != null)
        {
            _renderer.material.color = _originalColor;
        }
    }
}