using UnityEngine;

public class InstantiateMat : MonoBehaviour
{
    [SerializeField] private Material originalMaterial;

    void Start()
    {
        if (originalMaterial == null)
        {
            Debug.LogError("Material não foi atribuído no inspector.");
            return;
        }

        Renderer renderer = this.gameObject.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material = Instantiate(originalMaterial);
        }
        else
        {
            Debug.LogError("Nenhum Renderer encontrado no GameObject.");
        }
    }
}
