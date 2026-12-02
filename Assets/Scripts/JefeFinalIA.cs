using UnityEngine;

public class JefeFinalIA : MonoBehaviour
{
    [Header("Patrulla Dinámica por el Salón")]
    public float radioPatrullaSalon = 6.5f;
    public float velocidadPatrulla = 3.8f;

    [Header("Defensa de Moneda Meta e Impredecibilidad")]
    public float rangoDeteccion = 15f;
    public float radioMaximoSalon = 10.5f;
    public float velocidadNormal = 3.6f;
    public float velocidadEmbestida = 8.2f;
    public float radioAlertaMoneda = 5.5f;    // Distancia a la moneda Meta en la que el jefe la protege activo
    public float distanciaMinima = 1.25f;

    private Vector3 centroSalon;
    private Vector3 puntoPatrullaAleatorio;
    private Transform jugador;
    private Transform monedaMeta;
    private Rigidbody rb;

    private float temporizadorAccion = 0f;
    private float proximoCambioImpredecible = 2.2f;
    private bool enEmbestida = false;
    private bool enRecuperacion = false;
    private float direccionFlanqueo = 1f;

    void Awake()
    {
        centroSalon = transform.position;
        ElegirNuevoPuntoAleatorio();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = false;
            rb.isKinematic = true;
        }

        GameObject objJugador = GameObject.FindGameObjectWithTag("Player");
        if (objJugador == null) objJugador = GameObject.Find("Jugador");
        if (objJugador != null) jugador = objJugador.transform;

        GameObject objMeta = GameObject.FindGameObjectWithTag("Meta");
        if (objMeta != null) monedaMeta = objMeta.transform;

        proximoCambioImpredecible = Random.Range(1.8f, 3.2f);
    }

    void Update()
    {
        if (jugador != null)
        {
            Vector3 posJugadorPlana = new Vector3(jugador.position.x, centroSalon.y, jugador.position.z);
            float distJugador = Vector3.Distance(transform.position, posJugadorPlana);
            float distDesdeCentro = Vector3.Distance(centroSalon, posJugadorPlana);

            if (distJugador <= rangoDeteccion && distDesdeCentro <= radioMaximoSalon)
            {
                temporizadorAccion += Time.deltaTime;

                // Alterna entre persecución con flanqueo, embestida sorpresa y pequeña pausa justa
                if (!enEmbestida && !enRecuperacion && temporizadorAccion >= proximoCambioImpredecible)
                {
                    enEmbestida = true;
                    temporizadorAccion = 0f;
                }
                else if (enEmbestida && temporizadorAccion >= 0.45f)
                {
                    enEmbestida = false;
                    enRecuperacion = true;
                    temporizadorAccion = 0f;
                }
                else if (enRecuperacion && temporizadorAccion >= 0.65f)
                {
                    enRecuperacion = false;
                    temporizadorAccion = 0f;
                    proximoCambioImpredecible = Random.Range(1.8f, 3.6f);
                    direccionFlanqueo = Random.value > 0.5f ? 1f : -1f;
                }

                // Determinar objetivo táctico: interceptar si vas directo a la moneda Meta
                Vector3 objetivoTactico = posJugadorPlana;

                if (monedaMeta != null && monedaMeta.gameObject.activeInHierarchy)
                {
                    Vector3 posMetaPlana = new Vector3(monedaMeta.position.x, centroSalon.y, monedaMeta.position.z);
                    float distJugadorAMeta = Vector3.Distance(posJugadorPlana, posMetaPlana);

                    if (distJugadorAMeta <= radioAlertaMoneda && !enEmbestida)
                    {
                        // Se coloca entre el jugador y la moneda para defenderla sin quedarse quieto
                        objetivoTactico = Vector3.Lerp(posMetaPlana, posJugadorPlana, 0.45f);
                    }
                }

                // Aplicar movimiento según el estado actual
                if (enRecuperacion)
                {
                    // Se mueve lento tras embestir para darte oportunidad real de pasarlo
                    transform.position = Vector3.MoveTowards(transform.position, objetivoTactico, (velocidadNormal * 0.45f) * Time.deltaTime);
                }
                else if (enEmbestida)
                {
                    if (distJugador > distanciaMinima)
                    {
                        transform.position = Vector3.MoveTowards(transform.position, posJugadorPlana, velocidadEmbestida * Time.deltaTime);
                    }
                }
                else
                {
                    // Persecución con ligero ángulo lateral impredecible
                    Vector3 dirHaciaObjetivo = (objetivoTactico - transform.position).normalized;
                    Vector3 lateral = new Vector3(-dirHaciaObjetivo.z, 0f, dirHaciaObjetivo.x) * direccionFlanqueo * 1.4f;
                    Vector3 destinoConFinta = objetivoTactico + lateral;

                    if (distJugador > distanciaMinima)
                    {
                        transform.position = Vector3.MoveTowards(transform.position, destinoConFinta, velocidadNormal * Time.deltaTime);
                    }
                }

                GirarHacia(posJugadorPlana);
                return;
            }
        }

        // Patrulla errática por todo el salón café mientras no entras
        enEmbestida = false;
        enRecuperacion = false;
        transform.position = Vector3.MoveTowards(transform.position, puntoPatrullaAleatorio, velocidadPatrulla * Time.deltaTime);
        GirarHacia(puntoPatrullaAleatorio);

        if (Vector3.Distance(transform.position, puntoPatrullaAleatorio) < 0.35f)
        {
            ElegirNuevoPuntoAleatorio();
        }
    }

    void ElegirNuevoPuntoAleatorio()
    {
        Vector2 circulo = Random.insideUnitCircle * radioPatrullaSalon;
        puntoPatrullaAleatorio = centroSalon + new Vector3(circulo.x, 0f, circulo.y);
    }

    void GirarHacia(Vector3 destino)
    {
        Vector3 dir = destino - transform.position;
        if (dir.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.LookRotation(dir);
        }
    }
}