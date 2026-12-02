using UnityEngine;
using UnityEngine.SceneManagement;

public class SistemaVidasYCheckpoints : MonoBehaviour
{
    [Header("Configuración de Vidas y Caída")]
    public int vidas = 3;
    public float alturaCaida = -5f;

    [Header("Conexión UI (Para tu compañero)")]
    public GameObject panelDerrota;

    private Vector3 checkpointActual;
    private Rigidbody rb;
    private float tiempoInvulnerable = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Guarda el punto de inicio como el primer Checkpoint
        checkpointActual = transform.position;

        // Muestra las 3 vidas iniciales en tu HUD apenas arranca el juego
        if (UIYTimerManager.instancia != null)
        {
            UIYTimerManager.instancia.ActualizarVidas(vidas);
        }
    }

    void Update()
    {
        if (tiempoInvulnerable > 0f)
        {
            tiempoInvulnerable -= Time.deltaTime;
        }

        // Detectar caída al vacío
        if (transform.position.y < alturaCaida)
        {
            PerderVida();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Choque con fantasma/obstáculo
        if (other.CompareTag("Obstaculo"))
        {
            PerderVida();
        }

        // Guardar nuevo Checkpoint al cruzarlo
        if (other.CompareTag("Checkpoint"))
        {
            checkpointActual = other.transform.position;
            Debug.Log("Checkpoint activado: " + checkpointActual);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstaculo"))
        {
            PerderVida();
        }
    }

    public void PerderVida()
    {
        if (tiempoInvulnerable > 0f) return;
        tiempoInvulnerable = 1f;

        vidas--;
        Debug.Log("Vidas restantes: " + vidas);

        // Actualiza el contador de vidas en pantalla
        if (UIYTimerManager.instancia != null)
        {
            UIYTimerManager.instancia.ActualizarVidas(vidas);
        }

        if (vidas > 0)
        {
            ReaparecerEnCheckpoint();
        }
        else
        {
            ActivarDerrota();
        }
    }

    public void ReaparecerEnCheckpoint()
    {
        // Frena la esfera en seco para no conservar impulso (requisito rúbrica)
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        transform.position = checkpointActual + Vector3.up * 0.5f;
    }

    public void ActivarDerrota()
    {
        Debug.Log("DERROTA - 0 vidas");

        // Llama a tu pantalla de Derrota con resumen de monedas y botón de reinicio
        if (UIYTimerManager.instancia != null)
        {
            UIYTimerManager.instancia.MostrarDerrota("¡Te quedaste sin vidas!");
        }
        else if (panelDerrota != null)
        {
            panelDerrota.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}