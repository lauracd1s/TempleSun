using UnityEngine;

public class Puntuacion : MonoBehaviour
{
    public static int puntos = 0;

    public static void SumarPuntos(int cantidad)
    {
        puntos += cantidad;
        Debug.Log("Puntos: " + puntos);
    }
}