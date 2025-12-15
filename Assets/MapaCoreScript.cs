using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class MapaCoreScript : MonoBehaviour
{
    public List<GameObject> Itens;

    [Header("Veiculos")]
    public GameObject[] PrefabsVeiculos;
    public GameObject ParentVeiculos;
    public int QuantidadeMinima, QuantidadeMaxima;
    public int TotalCarros;
    public List<GameObject> VeiculosInstanciados;

    [Header("Waypoints / Farois / Onibus")]
    public Transform[] WayPointsRua;    
    public Transform[] ParadasOnibus;
    public float TempoDosFarois;

    private void Start()
    {
        TotalCarros = UnityEngine.Random.Range(QuantidadeMinima, QuantidadeMaxima);
        StartCoroutine(SpawnCarrosStart(TotalCarros)); // Spawn Veiculos Aleatorios

        foreach (Transform farol in WayPointsRua)
        {
            WaypointScript wp = farol.GetComponent<WaypointScript>();
            if (wp.Semaforo != null)
            {
                StartCoroutine(Farois(wp));
                wp.éUmFarol = true;
            }
        }
    }

    public IEnumerator SpawnCarrosStart(int Total)
    {
        HashSet<int> waypointsOcupados = new HashSet<int>();
        float distanciaMinima = 30f;

        while (Total > 0)
        {
            Total -= 1;

            int QualWayPoint;
            bool waypointValido;

            // Escolhe um waypoint aleatório que não esteja ocupado e respeite a distância mínima
            do
            {
                waypointValido = true;
                QualWayPoint = UnityEngine.Random.Range(0, WayPointsRua.Length);

                // Verifica se o waypoint já está ocupado
                if (waypointsOcupados.Contains(QualWayPoint) || WayPointsRua[QualWayPoint].GetComponent<WaypointScript>().TemCarroPerto)
                {
                    waypointValido = false;
                    continue;
                }

                // Verifica a distância do waypoint atual para todos os waypoints já ocupados
                foreach (int ocupado in waypointsOcupados)
                {
                    if (Vector3.Distance(WayPointsRua[QualWayPoint].position, WayPointsRua[ocupado].position) < distanciaMinima)
                    {
                        waypointValido = false;
                        break;
                    }
                }

            } while (!waypointValido);

            waypointsOcupados.Add(QualWayPoint);
            WayPointsRua[QualWayPoint].GetComponent<WaypointScript>().TemCarroPerto = true;

            // Escolhe um prefab de veículo aleatório
            int QualPrefab = UnityEngine.Random.Range(0, PrefabsVeiculos.Length);

            // Configura o waypoint atual e o próximo
            Transform anterior = WayPointsRua[QualWayPoint];
            Transform atual = anterior.GetComponent<WaypointScript>().Proximos[
                UnityEngine.Random.Range(0, anterior.GetComponent<WaypointScript>().Proximos.Count())
            ];

            // Instancia o veículo
            GameObject Veiculo = Instantiate(
                PrefabsVeiculos[QualPrefab],
                anterior.position,
                Quaternion.LookRotation((atual.position - anterior.position).normalized)
            );

            Veiculo.transform.parent = ParentVeiculos.transform;
            Veiculo.GetComponent<Veiculo>().mcs = GetComponent<MapaCoreScript>();

            // Configura os waypoints do veículo
            Veiculo.GetComponent<Veiculo>().WayPointAnterior = anterior;
            Veiculo.GetComponent<Veiculo>().WayPointAtual = atual;

            // Adiciona à lista de veículos instanciados
            VeiculosInstanciados.Add(Veiculo);

            yield return null;
        }
    }

    private void InicializaFarol(WaypointScript farol)
    {
        farol.éUmFarol = true;
        farol.EstadoFarol = false;
        farol.TimerFarol = TempoDosFarois + farol.maisTempoFarol;
        farol.Semaforo.Vermelho();  
    }

    public IEnumerator Farois(WaypointScript wp)
    {
        while (true)
        {
            // Garantir que todos os faróis estejam corretamente configurados antes de executar o loop
            if (wp.Farol1 != null) yield return GerenciarFarol(wp.Farol1);
            if (wp.Farol2 != null) yield return GerenciarFarol(wp.Farol2);
            if (wp.Farol3 != null) yield return GerenciarFarol(wp.Farol3);
            if (wp.Farol4 != null) yield return GerenciarFarol(wp.Farol4);
            if (wp.Farol5 != null) yield return GerenciarFarol(wp.Farol5);

            yield return null;
        }
    }

    private IEnumerator GerenciarFarol(Transform farol)
    {
        WaypointScript wpFarol = farol.GetComponent<WaypointScript>();
        wpFarol.EstadoFarol = true;
        wpFarol.TimerFarol = TempoDosFarois + wpFarol.maisTempoFarol;


        while (wpFarol.TimerFarol > 0)
        {
            if (wpFarol.TimerFarol > 5)
            {
                if (wpFarol.Semaforo)
                wpFarol.Semaforo.Verde();
            }
            else
            {
                if (wpFarol.Semaforo)
                    wpFarol.Semaforo.Amarelo();
            }
            wpFarol.TimerFarol -= 1f;
            yield return new WaitForSeconds(1f);
        }

        wpFarol.EstadoFarol = false;
        wpFarol.TimerFarol = TempoDosFarois + wpFarol.maisTempoFarol;
        if (wpFarol.Semaforo)
        wpFarol.Semaforo.Vermelho();
    }





}
