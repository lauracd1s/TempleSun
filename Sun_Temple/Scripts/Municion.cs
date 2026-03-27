using UnityEngine;

public class Municion : MonoBehaviour
{
    public static int balas = 30;

    public static bool Disparar()
    {
        if (balas > 0)
        {
            balas--;
            Debug.Log("Balas restantes: " + balas);
            return true;
        }
        else
        {
            Debug.Log("Sin balas");
            return false;
        }
    }
}