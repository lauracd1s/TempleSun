using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public void JugarPartida()
    {
        SceneManager.LoadScene("DemoScene"); // nombre exacto de tu escena
    }

    public void Salir()
    {
        Application.Quit();
        Debug.Log("Salir del juego"); // solo se ve en editor
    }
}