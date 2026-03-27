using UnityEngine;
using UnityEngine.SceneManagement;

public class GestorGameOver : MonoBehaviour
{
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Reintentar()
    {
        SceneManager.LoadScene("DemoScene");
    }

    public void IrMenuPrincipal()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }
}