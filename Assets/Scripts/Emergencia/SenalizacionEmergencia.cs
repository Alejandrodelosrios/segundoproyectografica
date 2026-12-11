using UnityEngine;

// Al empezar la emergencia: corta las luces normales, enciende las de emergencia
// (que laten) y pone los carteles en modo emergencia.
public class SenalizacionEmergencia : MonoBehaviour
{
    [SerializeField] Transform luzNormales;      // contenedor con las luces del techo
    [SerializeField] Transform luzEmergencia;    // contenedor con las luces rojas
    [SerializeField] float intensidadEmergencia = 2.5f;
    [SerializeField] float velocidadPulso = 3f;

    Light[] normales;
    Light[] deEmergencia;
    SenalSalida[] senales;
    bool activa;

    void Awake()
    {
        normales = luzNormales.GetComponentsInChildren<Light>(true);
        deEmergencia = luzEmergencia.GetComponentsInChildren<Light>(true);
        senales = FindObjectsByType<SenalSalida>();

        foreach (Light l in deEmergencia) l.enabled = false;
    }

    // La llama el GestorEmergencia.
    public void Activar()
    {
        activa = true;
        foreach (Light l in normales) l.enabled = false;
        foreach (Light l in deEmergencia) l.enabled = true;
        foreach (SenalSalida s in senales) s.Poner(SenalSalida.Estado.Emergencia);
    }

    // La llama RutaBloqueada: las señales de esa escalera se ponen en rojo.
    public void MarcarBloqueada(string grupo)
    {
        foreach (SenalSalida s in senales)
        {
            if (s.Grupo == grupo) s.Poner(SenalSalida.Estado.Bloqueada);
        }
    }

    void Update()
    {
        if (!activa) return;

        float pulso = 0.5f + 0.5f * Mathf.Sin(Time.time * velocidadPulso);
        foreach (Light l in deEmergencia)
        {
            l.intensity = intensidadEmergencia * (0.4f + 0.6f * pulso);
        }
    }
}