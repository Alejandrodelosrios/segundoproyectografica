using UnityEngine;
using UnityEngine.InputSystem;

// Con la tecla E, interactúa con lo que el jugador mira.
public class InteractuarJugador : MonoBehaviour
{
    [SerializeField] Transform camara;
    [SerializeField] float alcance = 4f;

    Extintor extintor;

    void Awake()
    {
        extintor = GetComponent<Extintor>();
    }

    void Update()
    {
        if (!Keyboard.current.eKey.wasPressedThisFrame) return;

        if (Physics.Raycast(camara.position, camara.forward, out RaycastHit golpe, alcance, ~0, QueryTriggerInteraction.Ignore))
        {
            PersonaEvacuando persona = golpe.collider.GetComponentInParent<PersonaEvacuando>();
            if (persona != null)
            {
                persona.Guiar(transform);
                return;
            }

            ExtintorRecogible item = golpe.collider.GetComponentInParent<ExtintorRecogible>();
            if (item != null && extintor != null) item.Recoger(extintor);
        }
    }
}