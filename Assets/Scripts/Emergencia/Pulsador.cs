using UnityEngine;
using UnityEngine.InputSystem;

// Pulsador de alarma: el jugador lo activa con E estando cerca y mirándolo.
public class Pulsador : MonoBehaviour
{
    [SerializeField] Transform jugador;
    [SerializeField] float distancia = 2f;

    public bool Activado { get; private set; }

    void Update()
    {
        if (Activado || jugador == null) return;
        if (!Keyboard.current.eKey.wasPressedThisFrame) return;

        Transform cam = Camera.main.transform;
        Vector3 haciaPulsador = (transform.position - cam.position).normalized;
        bool mirando = Vector3.Dot(cam.forward, haciaPulsador) > 0.8f;

        if (mirando && Vector3.Distance(cam.position, transform.position) <= distancia)
        {
            Activado = true;
            Debug.Log("Pulsador de alarma activado.");
        }
    }
}