using UnityEngine;

public class Diana : MonoBehaviour
{
    private Vector3 posicionOriginal;
    private Quaternion rotacionOriginal;

    void Start()
    {
        // Guarda posición y rotación al inicio
        posicionOriginal = transform.position;
        rotacionOriginal = transform.rotation;
    }

    // Llamado cuando el jugador reinicia
    public void Resetear()
    {
        gameObject.SetActive(true);
        transform.position = posicionOriginal;
        transform.rotation = rotacionOriginal;
    }
}