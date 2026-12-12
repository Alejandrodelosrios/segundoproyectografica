using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

// Cuenta lo que logró el jugador y muestra la pantalla final.
public class GestorResultados : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] SaludJugador salud;
    [SerializeField] Transform jugador;
    [SerializeField] Transform puntoEncuentro;
    [SerializeField] Pulsador pulsador;
    [SerializeField] ControladorPrimeraPersona controlador;

    [Header("Pantalla")]
    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text texto;
    [SerializeField] GameObject pantallaRoja;

    [Header("Reglas")]
    [SerializeField] float distanciaLlegada = 5f;
    [SerializeField] int heridosRequeridos = 3;
    
    [SerializeField] float esperaFinal = 8f;   // segundos que espera a los heridos en el patio
    float llegadaDesde = -1f;
    float inicio;
    bool iniciado, terminado;
    PersonaEvacuando[] personas;

    public void Iniciar()
    {
        inicio = Time.time;
        iniciado = true;
        personas = FindObjectsByType<PersonaEvacuando>();
        panel.SetActive(false);
    }

        void Update()
    {
        if (terminado)
        {
            if (Keyboard.current.rKey.wasPressedThisFrame)
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }
        if (!iniciado) return;

        if (salud.Muerto)
        {
            Terminar(false);
            return;
        }

        if (Vector3.Distance(jugador.position, puntoEncuentro.position) < distanciaLlegada)
        {
            if (llegadaDesde < 0f) llegadaDesde = Time.time;

            // Termina cuando ya están todos los heridos a salvo, o tras esperar unos segundos.
            if (ContarHeridasSalvadas() >= heridosRequeridos || Time.time - llegadaDesde >= esperaFinal)
                Terminar(true);
        }
        else
        {
            llegadaDesde = -1f;
        }
    }

    int ContarHeridasSalvadas()
    {
        int n = 0;
        foreach (PersonaEvacuando p in personas)
        {
            if (p.Salvada && p.Herida) n++;
        }
        return n;
    }

    bool AlgunPulsadorActivado()
    {
        foreach (Pulsador p in FindObjectsByType<Pulsador>())
        {
            if (p.Activado) return true;
        }
        return false;
    }

    void Terminar(bool llegó)
    {
        terminado = true;
        float tiempo = Time.time - inicio;

        int salvadas = 0, heridasSalvadas = 0, totalHeridas = 0, puntaje = 0;
        foreach (PersonaEvacuando p in personas)
        {
            if (p.Herida) totalHeridas++;
            if (!p.Salvada) continue;
            salvadas++;
            if (p.Herida)
            {
                heridasSalvadas++;
                puntaje += p.Puntos;
            }
        }

        int misiones = 0;
        if (heridasSalvadas >= heridosRequeridos) misiones++;
        if (AlgunPulsadorActivado())
        {
            misiones++;
            puntaje += 100;
        }

        bool exito = llegó && !salud.Muerto && heridasSalvadas >= heridosRequeridos;
        if (exito) puntaje += 200;

        controlador.enabled = false;
        if (pantallaRoja != null) pantallaRoja.SetActive(false);
        panel.SetActive(true);
        texto.text =
            (exito ? "SIMULACRO EXITOSO" : "SIMULACRO FALLIDO") + "\n\n" +
            "Tiempo de evacuación: " + Mathf.RoundToInt(tiempo) + " s\n" +
            "Personas salvadas: " + salvadas + " de " + personas.Length + "\n" +
            "Desorientados rescatados: " + heridasSalvadas + " de " + totalHeridas + "\n" +
            "Misiones cumplidas: " + misiones + " de 2\n" +
            "PUNTAJE TOTAL: " + puntaje + "\n\n" +
            "Presiona R para reiniciar";
    }
}