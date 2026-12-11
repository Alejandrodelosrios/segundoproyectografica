using UnityEngine;

// Cartel de salida. Su material (Shader Graph) cambia según el estado.
public class SenalSalida : MonoBehaviour
{
    public enum Estado { Normal = 0, Emergencia = 1, Bloqueada = 2 }

    [SerializeField] string grupo = "Oeste";   // a qué escalera pertenece

    public string Grupo => grupo;
    public Estado Actual { get; private set; }

    Renderer rend;
    static readonly int idEstado = Shader.PropertyToID("_Estado");

    void Awake()
    {
        rend = GetComponent<Renderer>();
        Poner(Estado.Normal);
    }

    public void Poner(Estado estado)
    {
        Actual = estado;
        rend.material.SetFloat(idEstado, (float)estado);
    }
}