using UnityEngine;

// Marca el área donde hay humo. Fuera de ella el humo no daña.
public class ZonaHumo : MonoBehaviour
{
    public bool JugadorDentro { get; private set; }

    void OnTriggerEnter(Collider otro)
    {
        if (otro.GetComponent<SaludJugador>() != null) JugadorDentro = true;
    }

    void OnTriggerExit(Collider otro)
    {
        if (otro.GetComponent<SaludJugador>() != null) JugadorDentro = false;
    }
}