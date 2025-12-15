using UnityEngine;

public class WaypointScript : MonoBehaviour
{
    public Transform[] Proximos; // Array de Transforms próximos
    public bool TemCarroPerto;

    [Header("Farois")]
    public Transform Farol1;
    public Transform Farol2;
    public Transform Farol3;
    public Transform Farol4;
    public Transform Farol5;
    public Semaforo Semaforo;

    public float TimerFarol;
    public float maisTempoFarol;
    public bool EstadoFarol;
    public bool éUmFarol;

    private void OnDrawGizmos()
    {
        Gizmos.DrawSphere(transform.position, 0.5f);
    }
}
