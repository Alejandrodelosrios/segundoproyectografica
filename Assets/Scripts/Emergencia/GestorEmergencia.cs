using System;
using UnityEngine;
using UnityEngine.Events;

public class GestorEmergencia : MonoBehaviour
{

    [SerializeField] float segundosAntesDeEmpezar = 5f;
    [SerializeField] UnityEvent alIniciarEmergencia;

    void Start()
    {
        Invoke(nameof(IniciarEmergencia), segundosAntesDeEmpezar);        
    }

       public void IniciarEmergencia()
    {
        Debug.Log("!Empezo la emergencia!");
        foreach (PersonaEvacuando p in FindObjectsByType<PersonaEvacuando>())
        {
            p.Evacuar();
        }

        SenalizacionEmergencia senalizacion = FindAnyObjectByType<SenalizacionEmergencia>();
        if (senalizacion != null) senalizacion.Activar();

        RutaBloqueada ruta = FindAnyObjectByType<RutaBloqueada>();
        if (ruta != null) ruta.Iniciar();

        alIniciarEmergencia.Invoke();
    }
}
