
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class Veiculo : MonoBehaviour
{
    public MapaCoreScript mcs;

    [Header("P'NEUS")]
    public GameObject pneu_FE;
    public GameObject pneu_FD;
    public GameObject pneu_TE;
    public GameObject pneu_TD;

    [Header("COLLIDERS DOS P'NEUS")]
    public WheelCollider FE_wc;
    public WheelCollider FD_wc;
    public WheelCollider TE_wc;
    public WheelCollider TD_wc;

    [Header("CARRO")]
    public GameObject CorpoCarro;

    [Header("Parametros")]
    public float Torque = 300;
    public float Freio = 300;
    public float velocidadeVolante = 1;
    public float anguloMaximo = 45;
    public float distanciaMinima = 7;
    public float porcentagemDistanciaMinima = 20;
    public float multiplicadorTorque;

    [Header("Sistema")]
    public string AçãoVeiculo;
    public float TorqueAtual;
    public float FreioAtual;
    public float velocidade;    
    public float porcentagemAtual;
    public float distancia;
    public float distanciaTotal;
    public float angulo;
    public float anguloAtual;
    float anguloClamp;
    public Vector3 direcao;

    [Header("WayPoints")]
    public Transform WayPointAtual;
    public Transform WayPointAnterior;
    public int inicio;
    public int atual;
    public int anterior;

    [Header("DetectarCarros")]
    public List<Veiculo> VeiculosProximos;
    public bool VeiculoAFrente;
    public float distanceToVehicle;
    public bool pertoDeVeiculos;
    public float timer;
    public float timerPraDesativar = 180;

    [Header("P'NEUs ADUCIONAIS")]
    public GameObject PA1E;
    public GameObject PA1D;
    public GameObject PA2E;
    public GameObject PA2D;

    float raioPneu = 1;

    private void Start()
    {
        InvokeRepeating("Principal", 0, .2f);
    }

    private void Update()
    {
        Rodas();
    }

    private void Principal()
    {
        Parametros();
        WayPoints();
        DetectarVeiculos();
        Movimento();
    }




    private void DetectarVeiculos()
    {
        RaycastHit[] hits;
        VeiculoAFrente = false; // Sempre redefine para evitar estados inconsistentes

        // Lança múltiplos Raycasts para capturar mais informações
        hits = Physics.RaycastAll(
            transform.position + Vector3.up * 1.0f, // Adiciona altura ao ponto de origem
            transform.forward, // Direção do Raycast
            50 // Distância máxima do Raycast
        );

        foreach (var hit in hits)
        {
            if (hit.transform.CompareTag("Veiculo"))
            {
                // Calcula a distância até o outro veículo
                distanceToVehicle = Vector3.Distance(transform.position, hit.transform.position);

                // Verifica se o veículo está na mesma direção
                if (Mathf.Abs(hit.transform.eulerAngles.y - transform.eulerAngles.y) < 30)
                {
                    if (velocidade > 3)
                    {
                        if (distanceToVehicle <= 50) 
                        {
                            FreioTotal();
                            VeiculoAFrente = true;
                        }
                        else if (distanceToVehicle <= 30)
                        {
                            DesacelerarSemFreio();
                            VeiculoAFrente = true;
                        }
                        else if (distanceToVehicle <= 20)
                        {
                            DesacelerarComFreio();
                            VeiculoAFrente = true;
                        }
                    }
                    else if (velocidade <= 3)
                    {
                        if (distanceToVehicle <= 20)
                        {
                            FreioTotal();
                            VeiculoAFrente = true;
                        }
                        else if (distanceToVehicle > 20)
                        {
                            DesacelerarSemFreio();
                            VeiculoAFrente = true;
                        }
                    }
                }
            }
        }
    }


    private void Parametros()
    {
        distancia = Vector3.Distance(transform.position, WayPointAtual.position);
        direcao = WayPointAtual.position - transform.position;
        angulo = Vector3.SignedAngle(transform.forward, direcao, Vector3.up);
        anguloClamp = Mathf.Clamp(angulo, -anguloMaximo, anguloMaximo);
        distanciaTotal = Vector3.Distance(WayPointAnterior.position, WayPointAtual.position);
        porcentagemAtual = (distancia * 100) / distanciaTotal;        
        velocidade = GetComponent<Rigidbody>().linearVelocity.magnitude;

        // se capotou, desativar
        if (velocidade <= 0.6)
        {
            if (transform.eulerAngles.z > 70 && transform.eulerAngles.z < 110)
            {
                Ativo(false);
            }
            else if (transform.eulerAngles.z > 250 && transform.eulerAngles.z < 290)
            {
                Ativo(false);
            }
            else if (transform.eulerAngles.z > 160 && transform.eulerAngles.z < 200)
            {
                Ativo(false);
            }
            else if (transform.eulerAngles.z > 350 || transform.eulerAngles.z < 10)
            {
                timer -=  Time.deltaTime * 10;
                if (timer <= 0)
                {
                    Ativo(false);
                    timer = timerPraDesativar;
                }
            }
                
        }
        else { timer = timerPraDesativar; }
    }
    private void WayPoints()
    {
        if (distancia <= distanciaMinima && WayPointAtual != WayPointAnterior)
        {
            WayPointAnterior.GetComponent<WaypointScript>().TemCarroPerto = false;
            WayPointAtual.GetComponent<WaypointScript>().TemCarroPerto = true;
            int idArray = UnityEngine.Random.Range(0, WayPointAtual.GetComponent<WaypointScript>().Proximos.Count());
            WayPointAnterior = WayPointAtual;
            WayPointAtual = WayPointAtual.GetComponent<WaypointScript>().Proximos.ElementAt(idArray);
        }
    }
    private void Rodas()
    {
        // Aplica o ângulo nas rodas dianteiras
        FE_wc.steerAngle = anguloClamp;
        FD_wc.steerAngle = anguloClamp;

        // Atualiza a rotação no eixo Y (direção) nos objetos pai
        float rotacaoAtualFE = pneu_FE.transform.parent.localRotation.eulerAngles.y;
        float rotacaoAtualFD = pneu_FD.transform.parent.localRotation.eulerAngles.y;

        // Suaviza a rotação para o ângulo alvo (anguloClamp)
        float novaRotacaoFE = Mathf.LerpAngle(rotacaoAtualFE, anguloClamp, Time.deltaTime * velocidadeVolante);
        float novaRotacaoFD = Mathf.LerpAngle(rotacaoAtualFD, anguloClamp, Time.deltaTime * velocidadeVolante);

        // Aplica a nova rotação suavizada
        pneu_FE.transform.parent.localRotation = Quaternion.Euler(0, novaRotacaoFE, 0);
        pneu_FD.transform.parent.localRotation = Quaternion.Euler(0, novaRotacaoFD, 0);


        // Calcula a rotação dos pneus baseando-se na velocidade do carro
        float rotacaoPneuVelo = velocidade * Time.deltaTime * 360 / (2 * Mathf.PI * raioPneu);

        // Aplica a rotação no eixo X (movimento) nos modelos dos pneus
        pneu_FE.transform.Rotate(Vector3.right, rotacaoPneuVelo);
        pneu_FD.transform.Rotate(Vector3.right, rotacaoPneuVelo);
        pneu_TE.transform.Rotate(Vector3.right, rotacaoPneuVelo);
        pneu_TD.transform.Rotate(Vector3.right, rotacaoPneuVelo);

        if (PA1E || PA1D) { MovimentosAdicionais1(rotacaoPneuVelo); }
        if (PA2E || PA2D) { MovimentosAdicionais2(rotacaoPneuVelo); }
    }

    //Muvimento do Carro
    private void Movimento()
    {
        if (VeiculoAFrente) { return; }
        if (WayPointAtual.GetComponent<WaypointScript>().éUmFarol)
        {
            if (WayPointAtual.GetComponent<WaypointScript>().EstadoFarol && WayPointAtual.GetComponent<WaypointScript>().TimerFarol > 4)
            {
                movPadrao(); 
            }
            else 
            { 
                if (velocidade > 3)
                { 
                    if (distancia > distanciaMinima * 2 && distancia <= (distanciaMinima * 2) + 40) { FreioTotal(); }
                    else if (distancia <= distanciaMinima * 2) { FreioTotal(); }
                    else { movPadrao(); }
                }
                else if (velocidade <= 3)
                {
                    if (distancia <= distanciaMinima * 2) { FreioTotal(); }
                    else { movPadrao(); }
                }
                else { movPadrao(); }
                    
            }
        }
        else { movPadrao(); }


        TorqueAtual = TE_wc.motorTorque;
        FreioAtual = TE_wc.brakeTorque;
    }// Setup Movimento Automatico

    void movPadrao()
    {
        if (velocidade > 9)
        {
            FreioTotal();
        }
        else if (velocidade <= 9 && velocidade > 4)
        {
            if (distancia <= 15)
            {
                if (porcentagemAtual > porcentagemDistanciaMinima)
                {
                    DesacelerarComFreio();
                }
                else
                {
                    DesacelerarSemFreio();
                }
            }
            else
            {
                Acelerar();
            }
        }
        else if (velocidade <= 4)
        {
            Acelerar();
        }
        
    }
    public void FreioTotal()
    {
        TE_wc.motorTorque = 0;
        TD_wc.motorTorque = 0;

        TE_wc.brakeTorque = Freio;
        TD_wc.brakeTorque = Freio;

        AçãoVeiculo = "Freio Total";
    }
    public void DesacelerarComFreio()
    {
        TE_wc.motorTorque = Torque * (multiplicadorTorque / 100);
        TD_wc.motorTorque = Torque * (multiplicadorTorque / 100);

        TE_wc.brakeTorque = Freio;
        TD_wc.brakeTorque = Freio;

        AçãoVeiculo = "Desacelerar Com Freio";
    }
    public void DesacelerarSemFreio()
    {
        TE_wc.motorTorque = Torque * (multiplicadorTorque / 100);
        TD_wc.motorTorque = Torque * (multiplicadorTorque / 100);

        TE_wc.brakeTorque = 0;
        TD_wc.brakeTorque = 0;

        AçãoVeiculo = "Desacelerar Sem Freio";
    }
    public void Acelerar()
    {
        TE_wc.motorTorque = Torque;
        TD_wc.motorTorque = Torque;

        TE_wc.brakeTorque = 0;
        TD_wc.brakeTorque = 0;

        AçãoVeiculo = "Acelerar";
    }


    private void MovimentosAdicionais1(float rotacaoPneuVelo)
    {
        PA1E.transform.Rotate(Vector3.right, rotacaoPneuVelo);
        PA1D.transform.Rotate(Vector3.right, rotacaoPneuVelo);
    }
    private void MovimentosAdicionais2(float rotacaoPneuVelo)
    {
        PA2E.transform.Rotate(Vector3.right, rotacaoPneuVelo);
        PA2D.transform.Rotate(Vector3.right, rotacaoPneuVelo);
    }

    public void Ativo(bool ativo)
    {
        if (ativo)
        {
            InvokeRepeating("Principal", 0, .2f);
            gameObject.SetActive(true);
        }
        else if (!ativo)
        {
            CancelInvoke("Principal");
            gameObject.SetActive(false);
        }
    }
}
