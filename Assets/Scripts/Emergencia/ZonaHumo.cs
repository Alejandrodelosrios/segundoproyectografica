using UnityEngine;

// Zona donde hay humo. Al empezar solo cubre desde alturaInicial hacia arriba
// y con el tiempo baja hasta alturaFinal (el humo va llenando los pisos de abajo).
[RequireComponent(typeof(BoxCollider))]
public class ZonaHumo : MonoBehaviour
{
    [SerializeField] float alturaInicial = 5.5f;     // piso 2 hacia arriba
    [SerializeField] float alturaFinal = 2.5f;       // piso 1 hacia arriba
    [SerializeField] float segundosParaBajar = 45f;

    public bool JugadorDentro { get; private set; }

    BoxCollider caja;
    Transform jugador;
    bool activa;
    float tiempo;

    void Awake()
    {
        caja = GetComponent<BoxCollider>();
        SaludJugador salud = FindFirstObjectByType<SaludJugador>();
        if (salud != null) jugador = salud.transform;
    }

    // La llama HumoAmbiente al empezar la emergencia.
    public void Iniciar()
    {
        activa = true;
    }

    void Update()
    {
        if (!activa || jugador == null) { JugadorDentro = false; return; }

        tiempo += Time.deltaTime;
        float yMinima = Mathf.Lerp(alturaInicial, alturaFinal, Mathf.Clamp01(tiempo / segundosParaBajar));

        Bounds b = caja.bounds;
        Vector3 p = jugador.position;
        JugadorDentro = p.x >= b.min.x && p.x <= b.max.x
                     && p.z >= b.min.z && p.z <= b.max.z
                     && p.y >= yMinima && p.y <= b.max.y;
    }
}