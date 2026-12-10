using UnityEngine;

// Un foco de fuego. Está apagado hasta que empieza la emergencia.
// Encendido, quema al jugador que entra en su zona.
// Si es pequeño se puede apagar con el extintor; si es grande, no.
public class Fuego : MonoBehaviour
{
    [Header("Partes del fuego")]
    [SerializeField] ParticleSystem llamas;
    [SerializeField] ParticleSystem humo;
    [SerializeField] Light luz;
    [SerializeField] AudioSource sonido;

    [Header("Luz")]
    [SerializeField] float intensidadLuz = 3f;
    [SerializeField] float velocidadParpadeo = 8f;

    [Header("Extintor")]
    [SerializeField] bool grande;
    [SerializeField] float segundosParaApagar = 2f;
    [SerializeField] float escalaAlCrecer = 1.8f;

    public bool Encendido => encendido;
    public bool Grande => grande;

    bool encendido;
    float exposicion;             // segundos que lleva recibiendo extintor
    SaludJugador jugadorDentro;

    void Awake()
    {
        luz.enabled = false;
    }

    // La llama el evento "Al Iniciar Emergencia" o el PropagadorFuego.
    public void Encender()
    {
        if (encendido) return;
        encendido = true;
        llamas.Play();
        humo.Play();
        luz.enabled = true;
        sonido.Play();
    }

    // La llama el extintor en cada cuadro mientras apunta al fuego.
    public void Extinguir(float segundos)
    {
        if (!encendido || grande) return;   // los fuegos grandes no se apagan
        exposicion += segundos;
        if (exposicion >= segundosParaApagar) Apagar();
    }

    void Apagar()
    {
        encendido = false;
        llamas.Stop();
        humo.Stop();
        luz.enabled = false;
        sonido.Stop();
        jugadorDentro = null;
        Debug.Log(name + " fue apagado.");
    }

    // La llama el PropagadorFuego cuando el fuego no se apagó a tiempo.
    public void HacerGrande()
    {
        if (!encendido || grande) return;
        grande = true;
        transform.localScale *= escalaAlCrecer;
    }

    void Update()
    {
        if (!encendido) return;

        // Si dejas de apuntarle, el fuego se recupera poco a poco.
        exposicion = Mathf.Max(0f, exposicion - Time.deltaTime * 0.5f);

        float ruido = Mathf.PerlinNoise(Time.time * velocidadParpadeo, 0f);
        luz.intensity = intensidadLuz * (0.6f + 0.4f * ruido);

        if (jugadorDentro != null) jugadorDentro.Prender();
    }

    void OnTriggerEnter(Collider otro)
    {
        SaludJugador salud = otro.GetComponent<SaludJugador>();
        if (salud != null) jugadorDentro = salud;
    }

    void OnTriggerExit(Collider otro)
    {
        if (otro.GetComponent<SaludJugador>() != null) jugadorDentro = null;
    }
}