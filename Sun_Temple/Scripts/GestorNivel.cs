using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GestorNivel : MonoBehaviour
{
    [Header("Configuración")]
    public int totalDianas = 5;
    public string nombreEscenaJefe = "02NivelEnemigos"; // nombre exacto de tu escena

    [Header("UI")]
    public TextMeshProUGUI textoCargando; // opcional, un texto "Cargando..."

    private int dianasDestruidas = 0;
    private bool nivelCompletado = false;

    // Singleton para llamarlo desde cualquier script
    public static GestorNivel Instance;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (textoCargando != null)
            textoCargando.gameObject.SetActive(false);
    }

    // Llamar este método cada vez que se destruye una diana
    public void DianaDestruida()
    {
        if (nivelCompletado) return;

        dianasDestruidas++;

        if (dianasDestruidas >= totalDianas)
        {
            StartCoroutine(CargarNivelJefe());
        }
    }

    System.Collections.IEnumerator CargarNivelJefe()
    {
        nivelCompletado = true;

        // Mostrar texto de carga si tienes uno
        if (textoCargando != null)
        {
            textoCargando.gameObject.SetActive(true);
            textoCargando.text = "¡Nivel completado!";
        }

        yield return new WaitForSeconds(2f);

        SceneManager.LoadScene(nombreEscenaJefe);
    }
}
