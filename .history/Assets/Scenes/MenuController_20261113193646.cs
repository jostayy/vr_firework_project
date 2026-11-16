using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void OdpalFajerwerki()
    {
        SceneManager.LoadScene("FajerwerkiScene"); 
        // Upewnij się, że nazwa w cudzysłowie idealnie pasuje do nazwy Twojej sceny z fajerwerkami!
    }
}