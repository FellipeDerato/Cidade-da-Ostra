using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class InventarioInteracao : MonoBehaviour
{
    public List<GameObject> inventario; // Lista de objetos no inventário
    public Camera CameraPlayer; // Referência à câmera do jogador
    public float distanciaMaxima = 2f; // Distância máxima para interagir
    public float anguloTolerancia = 10f; // Ângulo de tolerância para "estar olhando"
    public MapaCoreScript mcs;

    private void Start()
    {
        //InvokeRepeating
    }


    private void Update()
    {
        RaycastHit _hit = new RaycastHit();
        if (Physics.Raycast(CameraPlayer.transform.position, CameraPlayer.transform.forward, out _hit, distanciaMaxima))
        {
            if (mcs.Itens.Contains(_hit.collider.gameObject))
            {

                if (Input.GetKeyDown(KeyCode.E))
                {
                    inventario.Add(_hit.collider.gameObject);
                    _hit.collider.gameObject.SetActive(false);
                }
            }
        }
        if (Input.GetKeyDown(KeyCode.T)) { inventario.Clear(); }
    }
}
