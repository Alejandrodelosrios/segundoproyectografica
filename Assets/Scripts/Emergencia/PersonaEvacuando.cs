using UnityEngine;
using UnityEngine.AI;

// Una persona del edificio. Antes de la alarma camina entre puntos de su piso;
// al sonar, evacúa al punto de encuentro. Si es desorientada, se queda quieta
// hasta que el jugador la guíe con Guiar().
public class PersonaEvacuando : MonoBehaviour
{
    public enum Estado { Actividad, Evacuando, Quieta, Siguiendo, Salvada }

    [Header("Referencias")]
    [SerializeField] Transform puntoEncuentro;   // si queda vacío, busca un objeto llamado "PuntoEncuentro"
    [SerializeField] Transform cuerpo;

    [Header("Actividad antes de la alarma")]
    [SerializeField] int piso = 0;                                   // usa los PuntoRuta de este piso
    [SerializeField] Vector2 esperaEntrePuntos = new Vector2(2f, 6f);

    [Header("Velocidades (se sortea una por persona)")]
    [SerializeField] Vector2 velocidadCaminar = new Vector2(1.2f, 2f);
    [SerializeField] Vector2 velocidadEvacuar = new Vector2(2.8f, 4.2f);

    [Header("Comportamiento")]
    [SerializeField] bool desorientada;

    [Header("Puntaje (solo desorientados)")]
    [SerializeField] int puntos = 100;
    [SerializeField] bool fija;

    [Header("Rebote al caminar")]
    [SerializeField] float alturaRebote = 0.12f;
    [SerializeField] float pasosPorSegundo = 3f;

    public Estado EstadoActual { get; private set; } = Estado.Actividad;
    public bool Salvada => EstadoActual == Estado.Salvada;
    public bool Desorientada => desorientada;
    public bool Herida => desorientada;
    public int Puntos => puntos;

    NavMeshAgent agente;
    Vector3 posicionCuerpo;
    PuntoRuta[] ruta;
    float espera;
    float rapidezCaminar, rapidezEvacuar;

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
        posicionCuerpo = cuerpo.localPosition;
        rapidezCaminar = Random.Range(velocidadCaminar.x, velocidadCaminar.y);
        rapidezEvacuar = Random.Range(velocidadEvacuar.x, velocidadEvacuar.y);

        if (puntoEncuentro == null)
        {
            GameObject go = GameObject.Find("PuntoEncuentro");
            if (go != null) puntoEncuentro = go.transform;
        }
    }

    void Start()
    {
        // Solo los puntos de ruta de mi piso.
        PuntoRuta[] todos = FindObjectsByType<PuntoRuta>();
        System.Collections.Generic.List<PuntoRuta> mios = new System.Collections.Generic.List<PuntoRuta>();
        foreach (PuntoRuta p in todos)
        {
            if (p.piso == piso) mios.Add(p);
        }
        ruta = mios.ToArray();
        if (fija) ruta = new PuntoRuta[0];

        agente.speed = rapidezCaminar;
        IrAlSiguientePunto();
    }

    void Update()
    {
        Rebotar();

        if (EstadoActual == Estado.Actividad)
        {
            if (ruta.Length == 0 || !HaLlegado()) return;
            espera -= Time.deltaTime;
            if (espera <= 0f) IrAlSiguientePunto();
        }
        else if (EstadoActual == Estado.Evacuando && HaLlegado())
        {
            EstadoActual = Estado.Salvada;
            agente.ResetPath();
            Debug.Log(name + " llegó al punto de encuentro.");
        }
                else if (EstadoActual == Estado.Siguiendo)
        {
            // Cerca del patio, deja de seguirte y evacúa sola.
            if (Vector3.Distance(transform.position, puntoEncuentro.position) < 6f)
            {
                IrAlPuntoDeEncuentro();
            }
            else if (Vector3.Distance(transform.position, objetivo.position) > 2.5f)
            {
                agente.SetDestination(objetivo.position);
            }
            else
            {
                agente.ResetPath();
            }
        }
    }

    void IrAlSiguientePunto()
    {
        if (ruta == null || ruta.Length == 0) return;
        agente.SetDestination(ruta[Random.Range(0, ruta.Length)].transform.position);
        espera = Random.Range(esperaEntrePuntos.x, esperaEntrePuntos.y);
    }

    // La llama el GestorEmergencia cuando suena la alarma.
    public void Evacuar()
    {
        if (EstadoActual == Estado.Salvada) return;

        if (desorientada)
        {
            EstadoActual = Estado.Quieta;
            agente.ResetPath();   // se queda parada hasta que la guíen
            return;
        }
        IrAlPuntoDeEncuentro();
    }

    Transform objetivo;

    // La llama el jugador con la tecla E: la persona lo sigue.
    public void Guiar(Transform jugador)
    {
      if (EstadoActual != Estado.Quieta) return;
      objetivo = jugador;
      EstadoActual = Estado.Siguiendo;
      agente.speed = rapidezEvacuar;   
    }

    void IrAlPuntoDeEncuentro()
    {
        EstadoActual = Estado.Evacuando;
        agente.speed = rapidezEvacuar;
        agente.SetDestination(puntoEncuentro.position);
    }

    // La llama RutaBloqueada: vuelve a pedir la ruta al punto de encuentro.
    public void Recalcular()
    {
        if (EstadoActual == Estado.Evacuando)
        {
            agente.SetDestination(puntoEncuentro.position);
        }
    }

    bool HaLlegado()
    {
        return !agente.pathPending
            && agente.remainingDistance <= agente.stoppingDistance + 0.3f
            && (!agente.hasPath || agente.velocity.sqrMagnitude < 0.01f);
    }

    void Rebotar()
    {
        float rapidez = agente.velocity.magnitude / Mathf.Max(agente.speed, 0.01f);
        float rebote = Mathf.Abs(Mathf.Sin(Time.time * pasosPorSegundo * Mathf.PI)) * alturaRebote * rapidez;
        cuerpo.localPosition = posicionCuerpo + Vector3.up * rebote;
    }
}