using System.Collections;
using UnityEngine;

// Enciende fuegos nuevos con el tiempo y hace crecer los que no se apagaron.
public class PropagadorFuego : MonoBehaviour
{
    [SerializeField] Fuego[] fuegosIniciales;   // los que ya arden al empezar (Fuego_1, Fuego_2)
    [SerializeField] Fuego[] fuegosNuevos;      // aparecen uno por uno
    [SerializeField] float segundosEntreFuegos = 15f;
    [SerializeField] float segundosParaCrecer = 25f;

    // La llama el evento "Al Iniciar Emergencia".
    public void Iniciar()
    {
        foreach (Fuego f in fuegosIniciales) StartCoroutine(Crecer(f));
        StartCoroutine(Propagar());
    }

    IEnumerator Propagar()
    {
        foreach (Fuego f in fuegosNuevos)
        {
            yield return new WaitForSeconds(segundosEntreFuegos);
            f.Encender();
            StartCoroutine(Crecer(f));
        }
    }

    IEnumerator Crecer(Fuego f)
    {
        yield return new WaitForSeconds(segundosParaCrecer);
        f.HacerGrande();   // si ya se apagó, no hace nada
    }
}