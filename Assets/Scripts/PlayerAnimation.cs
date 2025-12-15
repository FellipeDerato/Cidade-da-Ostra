using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    public Animator animator;
    public float tempoTransicao = 0.2f;
    public CharacterController characterController;
    PlayerMovement pm;

    public string animacaoAtual = "";
    private void Start()
    {
        pm = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        string novaAnimacao = "";

        // Verifica primeiro se o jogador está pulando
        if (Input.GetKey(KeyCode.Space) || !characterController.isGrounded)
        {
            novaAnimacao = "Pulo2";
        }
        else
        {
            // Determina animação com base nas teclas pressionadas
            if (Input.GetKey(KeyCode.W))
            {
                novaAnimacao = pm.Correndo ? "correndo frente" :
                               pm.Agachado ? "agachado frente" :
                               "andando frente";
            }
            else if (Input.GetKey(KeyCode.A))
            {
                novaAnimacao = pm.Correndo ? "correndo esquerda" :
                               pm.Agachado ? "agachado esquerda" :
                               "andando esquerda";
            }
            else if (Input.GetKey(KeyCode.S))
            {
                novaAnimacao = pm.Correndo ? "correndo costas" :
                               pm.Agachado ? "agachado costas" :
                               "andando costas";
            }
            else if (Input.GetKey(KeyCode.D))
            {
                novaAnimacao = pm.Correndo ? "correndo direita" :
                               pm.Agachado ? "agachado direita" :
                               "andando direita";
            }
            else if (Input.GetKey(KeyCode.LeftControl))
            {
                // Caso o jogador esteja parado e pressione "agachar"
                novaAnimacao = "agachado parado";
            }
            else
            {
                novaAnimacao = "parado";
            }
        }

        // Atualiza a animação apenas se ela mudou
        if (novaAnimacao != animacaoAtual)
        {
            animacaoAtual = novaAnimacao;
            animator.CrossFade(animacaoAtual, tempoTransicao);
        }
    }
}
