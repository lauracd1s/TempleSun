using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ZombieJefe : MonoBehaviour
{
    [Header("Configuración")]
    public float vida = 10f;
    public float velocidad = 3.5f;
    public float distanciaAtaque = 2f;
    public float danoAtaque = 1f;
    public float tiempoEntreAtaques = 1.5f;

    [Header("UI")]
    public Slider barraVida; // 👈 arrastra el Slider aquí

    private Transform jugador;
    private NavMeshAgent agente;
    private float timerAtaque = 0f;
    private bool muerto = false;
    private float vidaMaxima;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        agente.speed = velocidad;

        jugador = GameObject.FindGameObjectWithTag("Player").transform;

        // Inicializa la barra
        vidaMaxima = vida;
        if (barraVida != null)
        {
            barraVida.minValue = 0;
            barraVida.maxValue = vidaMaxima;
            barraVida.value = vidaMaxima;
        }
    }

    void Update()
    {
        if (muerto) return;

        float distancia = Vector3.Distance(transform.position, jugador.position);

        if (distancia > distanciaAtaque)
        {
            agente.SetDestination(jugador.position);
        }
        else
        {
            agente.SetDestination(transform.position);
            timerAtaque += Time.deltaTime;

            if (timerAtaque >= tiempoEntreAtaques)
            {
                Atacar();
                timerAtaque = 0f;
            }
        }
    }

    void Atacar()
    {
        SistemaVidas.vidas -= (int)danoAtaque;
    }

    public void RecibirDano(float dano)
    {
        if (muerto) return;

        vida -= dano;

        // Actualiza la barra 👈
        if (barraVida != null)
            barraVida.value = vida;

        if (vida <= 0)
            Morir();
    }

    void Morir()
{
    muerto = true;
    agente.enabled = false;

    if (barraVida != null)
        barraVida.gameObject.SetActive(false);

    SceneManager.LoadScene("Victoria"); // 👈 carga la escena de victoria
    Destroy(gameObject, 2f);
}
}