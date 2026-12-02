using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UIYTimerManager : MonoBehaviour
{
    public static UIYTimerManager instancia;

    [Header("D. Temporizador en Cuenta Regresiva")]
    public float tiempoInicial = 90f;
    private float tiempoRestante;
    private bool juegoTerminado = false;

    [Header("E. Interfaz HUD (TextMeshPro)")]
    public TextMeshProUGUI textoMonedas;
    public TextMeshProUGUI textoVidas;
    public TextMeshProUGUI textoTemporizador;
    public TextMeshProUGUI textoAvisoEscenario; // <-- NUEVO: Aviso de apertura de puerta

    [Header("F. Pantallas de Victoria y Derrota")]
    public GameObject panelVictoria;
    public TextMeshProUGUI textoResumenVictoria;
    public GameObject panelDerrota;
    public TextMeshProUGUI textoResumenDerrota;

    private int monedasActuales = 0;
    private int monedasTotales = 0;
    private bool escenario2Abierto = false;
    private bool avisoMostrado = false;

    void Awake()
    {
        instancia = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        tiempoRestante = tiempoInicial;

        if (panelVictoria != null) panelVictoria.SetActive(false);
        if (panelDerrota != null) panelDerrota.SetActive(false);
        if (textoAvisoEscenario != null) textoAvisoEscenario.gameObject.SetActive(false);

        ActualizarTextoTiempo();
    }

    void Update()
    {
        if (juegoTerminado) return;

        tiempoRestante -= Time.deltaTime;

        if (tiempoRestante <= 0f)
        {
            tiempoRestante = 0f;
            ActualizarTextoTiempo();
            MostrarDerrota("¡Se acabó el tiempo!");
            return;
        }

        ActualizarTextoTiempo();
    }

    public void ActualizarMonedas(int recolectadas, int total, bool desbloqueadoEscenario2)
    {
        monedasActuales = recolectadas;
        monedasTotales = total;
        escenario2Abierto = desbloqueadoEscenario2;

        if (textoMonedas != null)
        {
            string estadoEscenario = escenario2Abierto ? " | ¡Puerta Abierta!" : " | Puerta Cerrada";
            textoMonedas.text = "Monedas: " + monedasActuales + " / " + monedasTotales + estadoEscenario;
        }

        // Dispara el aviso grande en pantalla la primera vez que se abre la puerta
        if (escenario2Abierto && !avisoMostrado)
        {
            avisoMostrado = true;
            if (textoAvisoEscenario != null)
            {
                StartCoroutine(MostrarAvisoPuerta());
            }
        }
    }

    IEnumerator MostrarAvisoPuerta()
    {
        textoAvisoEscenario.text = "¡PUERTA DESBLOQUEADA!\nAvanza al Escenario 2";
        textoAvisoEscenario.gameObject.SetActive(true);
        yield return new WaitForSeconds(3.5f); // Visible por 3.5 segundos
        textoAvisoEscenario.gameObject.SetActive(false);
    }

    public void ActualizarVidas(int vidas)
    {
        if (textoVidas != null)
        {
            textoVidas.text = "Vidas: " + vidas;
        }
    }

    void ActualizarTextoTiempo()
    {
        if (textoTemporizador != null)
        {
            int minutos = Mathf.FloorToInt(tiempoRestante / 60f);
            int segundos = Mathf.FloorToInt(tiempoRestante % 60f);
            textoTemporizador.text = string.Format("Tiempo: {0:00}:{1:00}", minutos, segundos);
        }
    }

    public void SumarTiempo(float segundosExtra)
    {
        if (juegoTerminado) return;
        tiempoRestante += segundosExtra;
        ActualizarTextoTiempo();
    }

    public void MostrarVictoria()
    {
        if (juegoTerminado) return;
        juegoTerminado = true;
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (panelVictoria != null)
        {
            panelVictoria.SetActive(true);
            if (textoResumenVictoria != null)
            {
                textoResumenVictoria.text = "¡VICTORIA!\nMonedas recolectadas: " + monedasActuales + " / " + monedasTotales;
            }
        }
    }

    public void MostrarDerrota(string motivo = "¡Has perdido!")
    {
        if (juegoTerminado) return;
        juegoTerminado = true;
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (panelDerrota != null)
        {
            panelDerrota.SetActive(true);
            if (textoResumenDerrota != null)
            {
                textoResumenDerrota.text = motivo + "\nMonedas recolectadas: " + monedasActuales + " / " + monedasTotales;
            }
        }
    }

    public void ReiniciarPartida()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}