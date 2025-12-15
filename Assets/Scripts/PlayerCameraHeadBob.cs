using System.Collections;
using UnityEngine;

public class PlayerCameraHeadBob : MonoBehaviour
{
    [Header("References")]
    public Vector3 restPosition = new Vector3(0, 1, 0);
    public Quaternion restRotation;
    public Transform CamPP;

    [Header("Settings")]
    public float bobSpeed = 4.8f;
    public float bobAmount = 0.05f;

    private float timer = Mathf.PI / 2;
    private bool isBobbing = false;
    private PlayerMovement pm;
    private CharacterController charC;
    public bool isMoving;
    private bool paro;
    private float height = 1;
    private bool control = false;
    private Coroutine coroutineAtual;
    private float currentHeight;

    private void Start()
    {
        pm = GetComponent<PlayerMovement>();
        charC = GetComponent<CharacterController>();
        bobSpeed = pm.velocidadeAtual;
        currentHeight = restPosition.y;
    }

    private void Update()
    {
        isMoving = pm.Andando && pm.canMove;
        control = Input.GetKey(KeyCode.LeftControl);

        if (isMoving && !isBobbing)
        {
            TrocarCoroutine(StartBobing(control));
        }
        else if (!isMoving && isBobbing)
        {
            TrocarCoroutine(StopBobing(control));
        }

        if (control)
        {
            currentHeight = Mathf.Lerp(currentHeight, restPosition.y - 0.5f, Time.deltaTime * 5f);
        }
        else
        {
            currentHeight = Mathf.Lerp(currentHeight, restPosition.y, Time.deltaTime * 5f);
        }
    }

    private void TrocarCoroutine(IEnumerator novaCoroutine)
    {
        if (coroutineAtual != null)
        {
            StopCoroutine(coroutineAtual);
        }
        coroutineAtual = StartCoroutine(novaCoroutine);
    }

    public void Bobing()
    {
        if (!paro)
        {
            float velocidadeAtual = control ? pm.velocidadeAtual * 0.5f : pm.velocidadeAtual;
            timer += velocidadeAtual * Time.deltaTime * (charC.isGrounded ? 1f : 0.3f);

            Vector3 newPosition = new Vector3(
                Mathf.Cos(timer) * bobAmount,
                currentHeight + Mathf.Abs(Mathf.Sin(timer) * bobAmount),
                restPosition.z
            );
            CamPP.localPosition = newPosition;
        }
    }

    public IEnumerator StartBobing(bool agacha)
    {
        isBobbing = true;
        paro = true;
        float elapsedTime = 0f;
        float duration = 0.2f;

        Vector3 initialPosition = CamPP.localPosition;
        Vector3 targetPosition = new Vector3(
            Mathf.Cos(timer) * bobAmount,
            restPosition.y + Mathf.Abs(Mathf.Sin(timer) * bobAmount),
            restPosition.z
        );

        if (agacha)
        {
            targetPosition.y = restPosition.y - 0.5f;
        }

        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;
            CamPP.localPosition = Vector3.Lerp(initialPosition, targetPosition, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        paro = false;

        while (isBobbing && pm.Andando && (!agacha || pm.Agachado))
        {
            height = agacha ? 0.5f : 0f;
            Bobing();
            yield return null;
        }
    }

    public IEnumerator StopBobing(bool agacha)
    {
        isBobbing = false;
        paro = true;
        float elapsedTime = 0f;
        float duration = 0.2f;

        Vector3 initialPosition = CamPP.localPosition;
        Vector3 targetPosition = restPosition;

        if (agacha)
        {
            targetPosition.y = restPosition.y - 0.5f;
        }

        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;
            CamPP.localPosition = Vector3.Lerp(initialPosition, targetPosition, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        paro = false;
    }
}
