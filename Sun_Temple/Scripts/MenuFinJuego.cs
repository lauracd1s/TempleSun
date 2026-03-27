using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MenuFinJuego : MonoBehaviour
{
    [Header("Panel Game Over")]
    public GameObject panelGameOver;

    [Header("Panel Victoria")]
    public GameObject panelVictoria;

    void Start()
    {
        if (panelGameOver != null) panelGameOver.SetActive(false);
        if (panelVictoria != null) panelVictoria.SetActive(false);
        Time.timeScale = 1f;
    }

    public void MostrarGameOver()
    {
        if (panelGameOver != null)
        {
            panelGameOver.SetActive(true);
            // ❌ Quitamos Time.timeScale = 0f
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            PlayerManager.juegoActivo = false; // bloquea disparo y movimiento
        }
    }

    public void MostrarVictoria()
    {
        if (panelVictoria != null)
        {
            panelVictoria.SetActive(true);
            // ❌ Quitamos Time.timeScale = 0f
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            PlayerManager.juegoActivo = false;
        }
    }

    public void Reintentar()
    {
        Debug.Log("Reintentar presionado"); // verifica en consola
        PlayerManager.juegoActivo = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void IrMenuPrincipal()
    {
        Debug.Log("Menu Principal presionado");
        PlayerManager.juegoActivo = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("MenuPrincipal");
    }

    public void VolverAJugar()
    {
        PlayerManager.juegoActivo = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("MenuPrincipal");
    }

    public void SalirVictoria()
    {
        Application.Quit();
        Debug.Log("Salir");
    }
}