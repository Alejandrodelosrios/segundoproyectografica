using UnityEngine;
using UnityEngine.InputSystem;

// Con la tecla E, interactúa con lo que el jugador mira.
public class InteractuarJugador : MonoBehaviour
{
    [SerializeField] Transform camara;
    [SerializeField] float alcance = 3f;

    void Update()
    {
        if (!Keyboard.current.eKey.wasPressedThisFrame) return;

        if (Physics.Raycast(camara.position, camara.forward, out RaycastHit golpe, alcance))
        {
            PersonaEvacuando persona = golpe.collider.GetComponentInParent<PersonaEvacuando>();
            if (persona != null)
            {
                persona.Guiar(transform);
            }
        }
    }
}