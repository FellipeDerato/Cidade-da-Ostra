using Unity.VisualScripting;
using UnityEngine;

public class LigarObjetos : MonoBehaviour
{
    public GameObject[] Objetos;
    public int Dentro;

    public void Desligar()
    {
        Dentro -= 1;
        if (Dentro >= 1) { return; }
        foreach (GameObject objetos in Objetos)
        {
            objetos.SetActive(false);
        }
    }

    public void Ligar()
    {
        Dentro += 1;
        if (Dentro <= 0) { Dentro = 0; return; }
        foreach (GameObject objetos in Objetos)
        {
            objetos.SetActive(true);
        }
    }
}
