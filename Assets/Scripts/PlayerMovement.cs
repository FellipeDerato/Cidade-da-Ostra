using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public Camera playerCamera;
    public float velocidadeAndando = 6f;
    public float velocidadeCorrendo = 12f;
    public float forçaPulo = 7f;
    public float gravidade = 10f;
    public float Sensibilidade = 2f;
    public float LimiteAnguloCamX = 45f;
    public float alturaPadrao = 2f;
    public float alturaAgachado = 1f;
    public float velocidadeAgachado = 3f;
    public float FOV = 60;
    public bool Agachado = false;
    public bool Correndo = false;
    public bool Andando = true;
    public float velocidadeAtual = 0;
    public int PulosDisponiveis = 0;
    public int PulosNoAr = 0;

    public float testefloat = 0f;


    public Vector3 moveDirection = Vector3.zero;
    private float rotationX = 0;
    private CharacterController characterController;
    bool stun = false;

    public bool canMove = true;
    public bool canMoveMouse = true;
    public bool lunetaAtiva = false;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        velocidadeAtual = velocidadeAndando;
    }

    

    void Update()
    {
        Shader.SetGlobalVector("_TransformPlayer", transform.position.normalized);
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        float curSpeedX = canMove ? velocidadeAtual * Input.GetAxis("Vertical") : 0;
        float curSpeedY = canMove ? velocidadeAtual * Input.GetAxis("Horizontal") : 0;
        float movementDirectionY = moveDirection.y;
        moveDirection = (forward * curSpeedX) + (right * curSpeedY);
        

        if (PulosDisponiveis == 0)
        {
            if (Input.GetButton("Jump") && characterController.isGrounded && canMove)
            {
                moveDirection.y = forçaPulo;
                PulosNoAr = PulosDisponiveis;
            }
            else
            {
                moveDirection.y = movementDirectionY;
            }
            if (!characterController.isGrounded)
            {
                moveDirection.y -= gravidade * Time.deltaTime;
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.Space) && characterController.isGrounded && canMove)
            {
                moveDirection.y = forçaPulo;
                PulosNoAr = PulosDisponiveis;
            }
            else if (Input.GetKeyDown(KeyCode.Space) && !characterController.isGrounded && canMove && PulosNoAr >= 1)
            {
                moveDirection.y = forçaPulo;
                PulosNoAr -= 1;
            }
            else
            {
                moveDirection.y = movementDirectionY;
            }
            if (!characterController.isGrounded)
            {
                moveDirection.y -= gravidade * Time.deltaTime;
            }
        }

        if (Input.GetKey(KeyCode.C))
        {
            canMove = false;
            StopCoroutine(AnimFovAndando());
            StopCoroutine(AnimFovCorrendo());
            StopCoroutine(AnimFovAgachando());
            StartCoroutine(AnimFovLuneta());
        }
        else if (Input.GetKeyUp(KeyCode.C))
        {
            canMove = true;
            lunetaAtiva = false;
            Correndo = true;
            Agachado = true;
            StopCoroutine(AnimFovLuneta());
            StopCoroutine(AnimFovCorrendo());
            StopCoroutine(AnimFovAgachando());
            StartCoroutine(AnimFovAndando());
        }
        
       

        if (canMove)
        {

            if (Input.GetKeyDown(KeyCode.LeftControl))
            {
                StopCoroutine(AnimFovAndando());
                StopCoroutine(AnimFovCorrendo());
                StartCoroutine(AnimFovAgachando());
            }
            if ((Input.GetKeyUp(KeyCode.LeftControl)))
            {
                StopCoroutine(AnimFovAgachando());
                StartCoroutine(AnimFovAndando());
            }
            if (!Input.GetKey(KeyCode.LeftControl))
            {
                if (Input.GetKeyDown(KeyCode.LeftShift))
                {
                    StopCoroutine(AnimFovAndando());
                    StopCoroutine(AnimFovAgachando());
                    StartCoroutine(AnimFovCorrendo());                
                }

                if (Input.GetKeyUp(KeyCode.LeftShift))
                {
                    StopCoroutine(AnimFovCorrendo());
                    StopCoroutine(AnimFovAgachando());
                    StartCoroutine(AnimFovAndando());
                }
            }
        }

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D) && canMove && !Correndo && !Agachado)
        {
            Andando = true;
        }
        else
        {
            Andando = false;
        }

        characterController.Move((moveDirection) * Time.deltaTime);

        if (canMoveMouse)
        {
            rotationX += -Input.GetAxis("Mouse Y") * Sensibilidade;
            rotationX = Mathf.Clamp(rotationX, -LimiteAnguloCamX, LimiteAnguloCamX);
            playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
            transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * Sensibilidade, 0);           
        }
        
    }

    public IEnumerator AnimFovCorrendo()
    {
        if (Correndo) { yield break; }
        Andando = false;
        float startFOV = playerCamera.fieldOfView;
        float targetFOV = FOV * 1.15f;
        float duration = .2f;
        float elapsedTime = 0f;
        float startSpeed = velocidadeAtual;
        float targetSpeed = velocidadeCorrendo;
        float startHeight = characterController.height;

        while (elapsedTime < duration)
        {
            if (stun) { yield break; }; if (lunetaAtiva) { yield break; };
            // Atualiza o FOV progressivamente
            playerCamera.fieldOfView = Mathf.Lerp(startFOV, targetFOV, elapsedTime / duration);
            velocidadeAtual = Mathf.Lerp(startSpeed, targetSpeed, elapsedTime / (duration * .9f));
            characterController.height = Mathf.Lerp(startHeight, alturaPadrao, elapsedTime / (duration * .8f));
            elapsedTime += Time.deltaTime;

            yield return null; // Espera at� o pr�ximo frame
        }
        // Garante que o FOV e velocidade final � exatamente o alvo
        playerCamera.fieldOfView = targetFOV;
        velocidadeAtual = targetSpeed;
        characterController.height = alturaPadrao;
        Correndo = true;
        Agachado = false;
    }
    public IEnumerator AnimFovAndando()
    {
        if (!Agachado) { if (!Correndo) { yield break; }; }

        float startFOV = playerCamera.fieldOfView;
        float targetFOV = FOV;
        float duration = .2f;
        float elapsedTime = 0f;
        float startSpeed = velocidadeAtual;
        float targetSpeed = velocidadeAndando;
        float startHeight = characterController.height;
        float startCenterY = characterController.center.y;
        float targetCenterY = 0f;

        while (elapsedTime < duration)
        {
            if (lunetaAtiva) { yield break ; };
            // Atualiza o FOV progressivamente
            playerCamera.fieldOfView = Mathf.Lerp(startFOV, targetFOV, elapsedTime / duration);
            velocidadeAtual = Mathf.Lerp(startSpeed, targetSpeed, elapsedTime / (duration * .9f));
            characterController.height = Mathf.Lerp(startHeight, alturaPadrao, elapsedTime / (duration * .8f));
            //
            Vector3 newCenter = characterController.center;
            newCenter.y = Mathf.Lerp(startCenterY, targetCenterY, elapsedTime / duration);
            characterController.center = newCenter;
            elapsedTime += Time.deltaTime;

            if (Agachado)
            {
                Vector3 newCamPos = playerCamera.transform.localPosition;
                newCamPos.y = Mathf.Lerp(.5f, 1, elapsedTime / (duration * .8f));
                playerCamera.transform.localPosition = newCamPos;
            }            

            yield return null; // Espera at� o pr�ximo frame
        }
        // Garante que o FOV e velocidade final � exatamente o alvo
        playerCamera.fieldOfView = targetFOV;
        velocidadeAtual = targetSpeed;
        characterController.height = alturaPadrao;
        characterController.center = new Vector3(characterController.center.x, targetCenterY, characterController.center.z);
        Correndo = false;
        Agachado = false;
    }
    public IEnumerator AnimFovAgachando()
    {
        if (Agachado) {yield break; }
        Andando = false;
        Correndo = false;
        float startFOV = playerCamera.fieldOfView;
        float targetFOV = FOV * .9f;
        float duration = .2f;
        float elapsedTime = 0f;
        float startSpeed = velocidadeAtual;
        float targetSpeed = velocidadeAgachado;
        float startHeight = characterController.height;
        float startCenterY = characterController.center.y;
        float targetCenterY = -.5f;

        while (elapsedTime < duration)
        {
            if (lunetaAtiva) { yield break; };

            playerCamera.fieldOfView = Mathf.Lerp(startFOV, targetFOV, elapsedTime / duration);
            velocidadeAtual = Mathf.Lerp(startSpeed, targetSpeed, elapsedTime / (duration * .9f));
            characterController.height = Mathf.Lerp(startHeight, alturaAgachado, elapsedTime / (duration * .8f));
            //
            Vector3 newCenter = characterController.center;
            newCenter.y = Mathf.Lerp(startCenterY, targetCenterY, elapsedTime / duration);
            characterController.center = newCenter;

            Vector3 newCamPos = playerCamera.transform.localPosition;
            newCamPos.y = Mathf.Lerp(1, .5f, elapsedTime / (duration * .8f));
            playerCamera.transform.localPosition = newCamPos; 

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ajustes finais
        playerCamera.fieldOfView = targetFOV;
        velocidadeAtual = targetSpeed;
        characterController.height = alturaAgachado;
        characterController.center = new Vector3(characterController.center.x, targetCenterY, characterController.center.z);
        Agachado = true;
    }

    public IEnumerator AnimFovLuneta()
    {
        if (lunetaAtiva) {  yield break; };
        float startFOV = playerCamera.fieldOfView;
        float targetFOV = 20;
        float duration = .1f;
        float elapsedTime = 0f;
        int zoom = 4;
        while (elapsedTime < duration)
        {
            playerCamera.fieldOfView = Mathf.LerpAngle(startFOV, targetFOV, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;            
        }
        playerCamera.fieldOfView = targetFOV;
        lunetaAtiva = true;
        while (lunetaAtiva)
        {
            if (Input.GetKeyDown(KeyCode.Mouse0) && zoom > 1)
            {
                zoom -= 1;
            }
            else if (Input.GetKeyDown(KeyCode.Mouse1) && zoom < 7)
            {
                zoom += 1;
            }

            switch (zoom)
            {
                case 1:
                    playerCamera.fieldOfView = 4f;
                    break;
                case 2:
                    playerCamera.fieldOfView = 8f;
                    break;
                case 3:
                    playerCamera.fieldOfView = 12f;
                    break;
                case 4:
                    playerCamera.fieldOfView = 16f;
                    break;
                case 5:
                    playerCamera.fieldOfView = 20f;
                    break;
                case 6:
                    playerCamera.fieldOfView = 24f;
                    break;
                case 7:
                    playerCamera.fieldOfView = 28f;
                    break;
            }

            yield return null;
        }
    }



    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == ("Estrutura"))
        {
            other.GetComponent<LigarObjetos>().Ligar();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == ("Estrutura"))
        {
            other.GetComponent<LigarObjetos>().Desligar();
        }
    }


    public void stopMoving()
    {
        stun = true;
        canMove = false;
        StartCoroutine(AnimFovAndando());
    }
    public void startMoving()
    {
        stun = false;
        canMove = true;
    }
}