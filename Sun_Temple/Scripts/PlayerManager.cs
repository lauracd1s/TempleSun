using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerManager : MonoBehaviour
{
    private Vector3 posicionInicial;
    private GameObject[] todasLasDianas;

    [Header("UI")]
    public TextMeshProUGUI gameOverText;
    public float tiempoGameOver = 2f;
    public MenuFinJuego menuFinJuego;
    public static bool juegoActivo = true;

    private bool reiniciando = false;

    void Start()
    {
        juegoActivo = true;
        posicionInicial = transform.position;
        todasLasDianas = GameObject.FindGameObjectsWithTag("Objetivo");

        if (gameOverText != null)
            gameOverText.gameObject.SetActive(false);
    }

    void Update()
    {
        // Se activa cuando balas llegan a 0 O vidas llegan a 0
        if ((Municion.balas <= 0 || SistemaVidas.vidas <= 0) && !reiniciando)
        {
            StartCoroutine(Reiniciar());
        }
    }

    System.Collections.IEnumerator Reiniciar()
{
    reiniciando = true;
    juegoActivo = false;

    yield return new WaitForSeconds(1f);

    SceneManager.LoadScene("GameOver"); // 👈 carga la escena directamente
}
}