using UnityEngine;

public class Disparo : MonoBehaviour
{
    public Camera cam;
    public float distancia = 100f;
    

    void Update()
    {
        if (!PlayerManager.juegoActivo) return; // 👈 no dispara si el juego terminó

    if (Input.GetMouseButtonDown(0))
    {
        if (Municion.Disparar())
        {
            Disparar();
        }
    }
    }

    void Disparar()
    {
        RaycastHit hit;

        // Lanza un rayo desde la cámara hacia adelante
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, distancia))
        {
            Debug.Log("Le diste a: " + hit.collider.name);

            // Si le das a un objetivo
            if (hit.collider.CompareTag("Objetivo"))
            {
                Puntuacion.SumarPuntos(10);
                hit.collider.gameObject.SetActive(false);
                GestorNivel.Instance.DianaDestruida();

            }
            if (hit.collider.CompareTag("Jefe") || 
    hit.collider.transform.root.CompareTag("Jefe"))
{
    hit.collider.GetComponentInParent<ZombieJefe>().RecibirDano(1f);
}
        }
    }
}