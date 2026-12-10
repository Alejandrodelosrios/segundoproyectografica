using UnityEngine;
using UnityEngine.InputSystem;

// Extintor del jugador. Se mantiene el clic izquierdo para rociar.
public class Extintor : MonoBehaviour
{
    [SerializeField] Transform camara;
    [SerializeField] ParticleSystem chorro;
    [SerializeField] float alcance = 4f;
    [SerializeField] float cargaMaxima = 20f;   // segundos de rociado

    public bool Equipado { get; private set; }
    public float Carga { get; private set; }

    public void Equipar()
    {
        Equipado = true;
        Carga = cargaMaxima;
        Debug.Log("Extintor recogido.");
    }

    void Update()
    {
        if (!Equipado) return;

        bool rociando = Mouse.current.leftButton.isPressed && Carga > 0f;

        if (rociando && !chorro.isPlaying) chorro.Play();
        else if (!rociando && chorro.isPlaying) chorro.Stop();

        if (!rociando) return;

        Carga -= Time.deltaTime;

        // El rayo atraviesa los triggers (como la zona de humo) pero se detiene en paredes.
        RaycastHit[] golpes = Physics.RaycastAll(camara.position, camara.forward, alcance, ~0, QueryTriggerInteraction.Collide);
        System.Array.Sort(golpes, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit golpe in golpes)
        {
            Fuego fuego = golpe.collider.GetComponentInParent<Fuego>();
            if (fuego != null)
            {
                fuego.Extinguir(Time.deltaTime);
                break;
            }
            if (!golpe.collider.isTrigger) break;   // una pared tapa el rociado
        }
    }
}