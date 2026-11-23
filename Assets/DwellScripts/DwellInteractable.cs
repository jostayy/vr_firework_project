using UnityEngine;
using UnityEngine.Events;

public class DwellInteractable : MonoBehaviour
{
    public UnityEvent onDwellComplete;
    public float dwellTime = 1.5f;

    private float _timer;
    private bool _isLookedAt;

    void Update()
    {
        // Check every frame whether the player is looking at this object
        CheckGaze();

        if (_isLookedAt)
        {
            _timer += Time.deltaTime;
            if (_timer >= dwellTime)
            {
                onDwellComplete?.Invoke();
                _isLookedAt = false; // Prevent repeated triggering until the player looks away and then back
            }
        }
        else
        {
            _timer = 0f; // Reset the timer immediately when the player looks away
        }
    }
    // Provide empty implementations to receive messages sent by the Cardboard reticle, eliminating warnings
    public void OnPointerEnter()
    {
        // The logic is already handled by our own CheckGaze, no action needed here
    }

    public void OnPointerExit()
    {
        // Same as above, no action needed
    }

    private void CheckGaze()
    {
        // Cast a ray from the center of the camera
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;

        // Only detect objects on the "Interactive" layer
        if (Physics.Raycast(ray, out hit, 10f, LayerMask.GetMask("Interactive")))
        {
            // If the object hit by the ray is this object, it is being stared at
            if (hit.collider.gameObject == this.gameObject)
            {
                _isLookedAt = true;
                return;
            }
        }
        
        // If no matching object is hit, it is not being stared at
        _isLookedAt = false;
    }
}