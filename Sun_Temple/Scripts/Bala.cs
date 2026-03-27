using UnityEngine;

public class Bala : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Objetivo"))
        {
            Destroy(collision.gameObject);
        }

        Destroy(gameObject); // destruye la bala siempre
    }
}