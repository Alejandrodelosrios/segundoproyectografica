using UnityEngine;
using UnityEngine.InputSystem;

// El extintor tirado en el edificio. Se recoge con E estando cerca, sin necesidad de apuntarle.
public class ExtintorRecogible : MonoBehaviour
{
    [SerializeField] float distancia = 2.5f;
    [SerializeField] Transform jugador;

    void Update()
    {
        if (jugador == null) return;
        if (!Keyboard.current.eKey.wasPressedThisFrame) return;

        if (Vector3.Distance(jugador.position, transform.position) <= distancia)
        {
            Extintor extintor = jugador.GetComponent<Extintor>();
            if (extintor != null) Recoger(extintor);
        }
    }

    public void Recoger(Extintor extintor)
    {
        extintor.Equipar();
        gameObject.SetActive(false);
    }
}