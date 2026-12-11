using UnityEngine;

public class HumoAmbiente : MonoBehaviour
{
    [SerializeField] Color colorHumo = new Color(0.35f, 0.35f, 0.35f);
    [SerializeField] float densidadMaxima = 0.06f;
    [SerializeField] float segundosDeRetraso = 15f;     // tarda en aparecer el humo
    [SerializeField] float segundosHastaMaximo = 60f;
    [SerializeField] ZonaHumo zona;
    [Range(0f, 1f)] [SerializeField] float nieblaFuera = 0.1f;   // niebla visible fuera de la zona

    bool activo;
    float tiempo;
    float nivel;

    public bool Activo => activo;

    // 0 = sin humo, 1 = humo al máximo.
    public float Nivel => nivel;

    public void Activar()
    {
        activo = true;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = colorHumo;
        RenderSettings.fogDensity = 0f;
        if (zona != null) zona.Iniciar();
    }

    void Update()
    {
        if (!activo) return;

        tiempo += Time.deltaTime;
        nivel = Mathf.Clamp01((tiempo - segundosDeRetraso) / segundosHastaMaximo);

        float factor = (zona == null || zona.JugadorDentro) ? 1f : nieblaFuera;
        float meta = nivel * densidadMaxima * factor;
        RenderSettings.fogDensity = Mathf.MoveTowards(RenderSettings.fogDensity, meta, densidadMaxima * Time.deltaTime);
    }
}