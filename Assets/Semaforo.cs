using UnityEngine;

public class Semaforo : MonoBehaviour
{
    public Renderer rendererVerde;
    public Renderer rendererAmarelo;
    public Renderer rendererVermelho;

    [Header("Cores Semaforos Emission")]
    Color VerdeLigado = Color.green * 20;
    Color VerdeDesligado = Color.green;

    Color AmareloLigado = Color.yellow * 20;
    Color AmareloDesligado = Color.yellow;

    Color VermelhoLigado = Color.red * 20;
    Color VermelhoDesligado = Color.red;

    private void Start()
    {
        Vermelho();
    }

    public void Verde()
    {
        SetEmission(rendererVerde.GetComponent<Renderer>().material, true, VerdeLigado);
        SetEmission(rendererAmarelo.GetComponent<Renderer>().material, false, AmareloDesligado);
        SetEmission(rendererVermelho.GetComponent<Renderer>().material, false, VermelhoDesligado);
    }
    public void Amarelo()
    {
        SetEmission(rendererVerde.GetComponent<Renderer>().material, false, VerdeDesligado);
        SetEmission(rendererAmarelo.GetComponent<Renderer>().material, true, AmareloLigado);
        SetEmission(rendererVermelho.GetComponent<Renderer>().material, false, VermelhoDesligado);
    }
    public void Vermelho()
    {
        SetEmission(rendererVerde.GetComponent<Renderer>().material, false, VerdeDesligado);
        SetEmission(rendererAmarelo.GetComponent<Renderer>().material, false, AmareloDesligado);
        SetEmission(rendererVermelho.GetComponent<Renderer>().material, true, VermelhoLigado);
    }

    public void SetEmission(Material material, bool enable, Color corEmission)
    {
        if (enable)
        {
            material.EnableKeyword("_EMISSION");
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
            material.SetColor("_EmissionColor", corEmission);
        }
        else
        {
            material.DisableKeyword("_EMISSION");
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
            material.SetColor("_EmissionColor", corEmission);
        }
    }
}