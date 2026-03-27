using UnityEngine;
using UnityEngine.SceneManagement;

public class GestorVictoria : MonoBehaviour
{
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void VolverAJugar()
    {
        SceneManager.LoadScene("DemoScene");
    }

    public void IrMenuPrincipal()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }
}