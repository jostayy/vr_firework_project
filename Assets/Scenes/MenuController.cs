using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    // Note the "string color" parameter
    public void LaunchFireworks(string color)
    {
        // Remember the chosen colour under the key "SelectedColor"
        PlayerPrefs.SetString("SelectedColor", color);
        SceneManager.LoadScene("Fireworks");
    }

    // ---- TEMPORARY legacy name, only for UnityEvent buttons in the old menu scene. ----
    // Re-bind those buttons to LaunchFireworks, then delete this method.
    public void OdpalFajerwerki(string kolor) { LaunchFireworks(kolor); }
}
