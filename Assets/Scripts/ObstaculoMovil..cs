using UnityEngine;

public class ObstaculoMovil : MonoBehaviour
{
    [Header("1. Patrulla Amplia")]
    public Vector3 direccionPatrulla = Vector3.right;
    public float distanciaPatrulla = 4.5f;
    public float velocidadPatrulla = 2.2f;

    [Header("2. Persecución Real y Radio Límite")]
    public bool perseguirJugador = true;
    public float rangoDeteccion = 6.0f;       // Te detecta apenas te acercas a su sector
    public float radioMaximoZona = 11.0f;     // Radio máximo desde su origen para no seguirte por todo el nivel
    public float velocidadPersecucion = 2.7f;
    public float distanciaMinima = 1.05f;

    [Header("3. Salto a 1 Plataforma Vecina")]
    public Transform plataformaVecina;        // Arrastra aquí la PlataformaAlta vecina
    public float alturaSalto = 1.6f;
    public float duracionSalto = 0.55f;
    public float enfriamientoSalto = 1.8f;

    private Vector3 puntoOrigen;
    private Bounds limitesVecina;
    private Vector3 puntoDestinoVecina;
    private bool tieneVecinaValida = false;
    private bool estaEnVecina = false;

    private bool estaSaltando = false;
    private float progresoSalto = 0f;
    private float tiempoUltimoSalto = -10f;
    private Vector3 inicioSalto;
    private Vector3 destinoSalto;

    private Transform jugador;
    private Rigidbody rb;

    void Start()
    {
        puntoOrigen = transform.position;

        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = false;
            rb.isKinematic = true;
        }

        if (plataformaVecina != null)
        {
            Collider colVecina = plataformaVecina.GetComponent<Collider>();
            if (colVecina != null)
            {
                limitesVecina = colVecina.bounds;
                float altoFantasma = transform.localScale.y * 0.5f;
                puntoDestinoVecina = new Vector3(limitesVecina.center.x, limitesVecina.max.y + altoFantasma, limitesVecina.center.z);
                tieneVecinaValida = true;
            }
        }

        GameObject objJugador = GameObject.FindGameObjectWithTag("Player");
        if (objJugador == null) objJugador = GameObject.Find("Jugador");
        if (objJugador != null) jugador = objJugador.transform;
    }

    void Update()
    {
        // 1. Ejecutar salto parabólico si está en el aire
        if (estaSaltando)
        {
            progresoSalto += Time.deltaTime / duracionSalto;
            Vector3 posLineal = Vector3.Lerp(inicioSalto, destinoSalto, progresoSalto);
            float arco = Mathf.Sin(Mathf.Clamp01(progresoSalto) * Mathf.PI) * alturaSalto;
            transform.position = posLineal + Vector3.up * arco;

            if (progresoSalto >= 1f)
            {
                transform.position = destinoSalto;
                estaSaltando = false;
                estaEnVecina = !estaEnVecina;
                tiempoUltimoSalto = Time.time;
            }
            return;
        }

        // 2. Persecución y salto inmediato si pisas la plataforma vecina
        if (perseguirJugador && jugador != null)
        {
            float alturaActual = estaEnVecina ? puntoDestinoVecina.y : puntoOrigen.y;
            Vector3 posJugadorPlana = new Vector3(jugador.position.x, alturaActual, jugador.position.z);

            float distJugador = Vector3.Distance(transform.position, posJugadorPlana);
            float distDesdeOrigen = Vector3.Distance(puntoOrigen, jugador.position);

            if (distJugador <= rangoDeteccion && distDesdeOrigen <= radioMaximoZona)
            {
                if (tieneVecinaValida && Time.time - tiempoUltimoSalto >= enfriamientoSalto)
                {
                    bool jugadorEnPlataformaVecina = EstaSobreLaVecina(jugador.position);

                    if (!estaEnVecina && jugadorEnPlataformaVecina)
                    {
                        IniciarSalto(puntoDestinoVecina);
                        return;
                    }
                    else if (estaEnVecina && !jugadorEnPlataformaVecina)
                    {
                        IniciarSalto(puntoOrigen);
                        return;
                    }
                }

                if (distJugador > distanciaMinima)
                {
                    transform.position = Vector3.MoveTowards(transform.position, posJugadorPlana, velocidadPersecucion * Time.deltaTime);
                }

                GirarHacia(posJugadorPlana);
                return;
            }
        }

        // 3. Regresar saltando a su plataforma base si el jugador se alejó
        if (estaEnVecina && Time.time - tiempoUltimoSalto >= enfriamientoSalto)
        {
            IniciarSalto(puntoOrigen);
            return;
        }

        // 4. Patrulla amplia en su plataforma de origen
        float desplazamiento = Mathf.PingPong(Time.time * velocidadPatrulla, distanciaPatrulla);
        Vector3 puntoPatrulla = puntoOrigen + (direccionPatrulla.normalized * desplazamiento);
        transform.position = Vector3.MoveTowards(transform.position, puntoPatrulla, velocidadPatrulla * Time.deltaTime);
        GirarHacia(puntoPatrulla);
    }

    bool EstaSobreLaVecina(Vector3 posJugador)
    {
        // Revisa si el jugador está dentro de los bordes X/Z de la plataforma vecina (con un margen de 0.6)
        bool dentroX = posJugador.x >= (limitesVecina.min.x - 0.6f) && posJugador.x <= (limitesVecina.max.x + 0.6f);
        bool dentroZ = posJugador.z >= (limitesVecina.min.z - 0.6f) && posJugador.z <= (limitesVecina.max.z + 0.6f);
        return dentroX && dentroZ;
    }

    void IniciarSalto(Vector3 destino)
    {
        estaSaltando = true;
        progresoSalto = 0f;
        inicioSalto = transform.position;
        destinoSalto = destino;
        GirarHacia(destino);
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