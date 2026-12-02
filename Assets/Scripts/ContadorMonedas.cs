using UnityEngine;
using TMPro;

public class ContadorMonedas : MonoBehaviour
{
    [Header("Interfaz de Usuario (Opcional si usas UIYTimerManager)")]
    public TextMeshProUGUI textoPuntaje;
    public GameObject mensajeVictoria;

    [Header("Escenario 2 - Compuerta y Jefe Final")]
    public GameObject compuertaEscenario2;
    public GameObject jefeFinal;

    private int puntos = 0;
    private int totalMonedas;
    private bool juegoGanado = false;
    private bool escenario2Desbloqueado = false;

    private Vector3 posicionInicial;
    private Rigidbody rb;
    private GameObject[] todasLasMonedas;
    private GameObject monedaMeta;

    void Start()
    {
        Time.timeScale = 1f;

        posicionInicial = transform.position;
        rb = GetComponent<Rigidbody>();

        todasLasMonedas = GameObject.FindGameObjectsWithTag("Moneda");
        monedaMeta = GameObject.FindGameObjectWithTag("Meta");

        totalMonedas = todasLasMonedas.Length + (monedaMeta != null ? 1 : 0);

        ActualizarUI();

        if (mensajeVictoria != null)
        {
            mensajeVictoria.SetActive(false);
        }

        if (compuertaEscenario2 != null)
        {
            compuertaEscenario2.SetActive(true);
        }

        if (jefeFinal != null)
        {
            jefeFinal.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (juegoGanado) return;

        // 1. Recoger monedas del Escenario 1
        if (other.CompareTag("Moneda"))
        {
            other.gameObject.SetActive(false);
            puntos++;

            // Desbloquea la compuerta y activa el Jefe Final al juntar las monedas del Escenario 1
            if (puntos >= todasLasMonedas.Length && !escenario2Desbloqueado)
            {
                escenario2Desbloqueado = true;
                if (compuertaEscenario2 != null) compuertaEscenario2.SetActive(false);
                if (jefeFinal != null) jefeFinal.SetActive(true);
            }

            ActualizarUI();
        }
        // 2. Recoger la moneda final / Meta del Escenario 2
        else if (other.CompareTag("Meta"))
        {
            if (puntos >= totalMonedas - 1)
            {
                other.gameObject.SetActive(false);
                puntos++;
                ActualizarUI();
                ActivarVictoria();
            }
            else if (textoPuntaje != null)
            {
                textoPuntaje.text = "¡Te faltan monedas! (" + puntos + " / " + totalMonedas + ")";
            }
        }
    }

    void ActivarVictoria()
    {
        juegoGanado = true;

        if (textoPuntaje != null)
        {
            textoPuntaje.text = "¡Ganaste! Puntos: " + puntos + " / " + totalMonedas;
        }

        // Despliega tu PanelVictoria, detiene el juego y muestra el resumen de monedas
        if (UIYTimerManager.instancia != null)
        {
            UIYTimerManager.instancia.MostrarVictoria();
        }
        else if (mensajeVictoria != null)
        {
            mensajeVictoria.SetActive(true);
        }
    }

    void ActualizarUI()
    {
        // Actualiza tu HUD en tiempo real (monedas + aviso de apertura del Escenario 2)
        if (UIYTimerManager.instancia != null)
        {
            UIYTimerManager.instancia.ActualizarMonedas(puntos, totalMonedas, escenario2Desbloqueado);
        }

        if (textoPuntaje != null)
        {
            textoPuntaje.text = "Puntos: " + puntos + " / " + totalMonedas;
        }
    }
}