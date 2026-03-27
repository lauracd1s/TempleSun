using UnityEngine;
using UnityEngine.UI;

public class SistemaVidas : MonoBehaviour
{
    [Header("Corazones")]
    public Image[] corazones;          // arrastra los 5 aquí
    public Sprite corazonLleno;        // sprite corazón normal
    public Sprite corazonVacio;        // sprite corazón vacío (opcional)

    public static int vidas = 5;
    private int vidasAnteriores;

    void Start()
    {
        vidas = 5;
        vidasAnteriores = vidas;
        ActualizarCorazones();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
    {
        vidas--;
        if (vidas < 0) vidas = 0;
    }
        if (vidas != vidasAnteriores)
        {
            ActualizarCorazones();
            vidasAnteriores = vidas;
        }
    }

    void ActualizarCorazones()
    {
        for (int i = 0; i < corazones.Length; i++)
        {
            if (corazonVacio != null)
            {
                // Muestra corazón lleno o vacío
                corazones[i].sprite = (i < vidas) ? corazonLleno : corazonVacio;
            }
            else
            {
                // Si no tienes sprite vacío, activa/desactiva
                corazones[i].gameObject.SetActive(i < vidas);
            }
        }
    }
}
