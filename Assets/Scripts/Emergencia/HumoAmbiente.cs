using UnityEngine;

public class HumoAmbiente : MonoBehaviour
{

    [SerializeField] Color colorHumo = new Color(0.35f, 0.35f, 0.35f);
    [SerializeField] float densidadMaxima = 0.06f;
    [SerializeField] float segundosHastaMaximo = 30;

    bool activo;

    public bool Activo => activo;

    // 0 = sin humo, 1 = humo al máximo.
    public float Nivel =>densidadMaxima > 0f ? RenderSettings.fogDensity / densidadMaxima : 0f;

    public void Activar()
    {
        activo = true;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = colorHumo;
        RenderSettings.fogDensity = 0f;
    }

    void Update()
    {
        if (!activo)
        {
            return;
        }

        float paso = densidadMaxima / segundosHastaMaximo * Time.deltaTime;
        RenderSettings.fogDensity = Mathf.MoveTowards(RenderSettings.fogDensity, densidadMaxima, paso);
    }
}
