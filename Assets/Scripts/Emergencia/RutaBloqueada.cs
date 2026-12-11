using System.Collections;
using UnityEngine;

// Pasado un tiempo, cae un derrumbe con NavMeshObstacle (carve) y las personas
// recalculan su ruta. Después van cayendo escombros más pequeños en otros pisos.
public class RutaBloqueada : MonoBehaviour
{
    [SerializeField] GameObject obstaculo;
    [SerializeField] GameObject[] escombros;
    [SerializeField] SenalizacionEmergencia senalizacion;
    [SerializeField] string grupoSenales = "Oeste";
    [SerializeField] float segundosHastaBloqueo = 4f;
    [SerializeField] float segundosEntreEscombros = 8f;

    // La llama el GestorEmergencia.
    public void Iniciar()
    {
        StartCoroutine(Bloquear());
    }

    IEnumerator Bloquear()
    {
        yield return new WaitForSeconds(segundosHastaBloqueo);

        obstaculo.SetActive(true);   // al activarse, el carve recorta el NavMesh
        if (senalizacion != null) senalizacion.MarcarBloqueada(grupoSenales);
        Debug.Log("¡Ruta bloqueada: derrumbe en la escalera " + grupoSenales + "!");
        yield return RecalcularRutas();

        foreach (GameObject escombro in escombros)
        {
            yield return new WaitForSeconds(segundosEntreEscombros);
            escombro.SetActive(true);
            Debug.Log("Cayó un escombro: " + escombro.name);
            yield return RecalcularRutas();
        }
    }

    // Espera un instante a que el NavMesh se recorte y recalcula las rutas.
    IEnumerator RecalcularRutas()
    {
        yield return new WaitForSeconds(0.6f);
        foreach (PersonaEvacuando p in FindObjectsByType<PersonaEvacuando>())
        {
            p.Recalcular();
        }
    }
}