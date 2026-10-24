using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotationSpeed = 5f;

    [Header("Passos")]
    public float stepInterval = 0.5f;
    private float stepTimer = 0f;
    private AudioController audioController;

    void Start()
    {
        audioController = Object.FindFirstObjectByType<AudioController>();
    }

    void Update()
    {
        Vector3 direction = Vector3.zero;
        bool moving = false;

        if (Keyboard.current != null && Keyboard.current.wKey.isPressed)
        {
            transform.position += Vector3.right * moveSpeed * Time.deltaTime;
            direction = Vector3.right;
            moving = true;
        }
        if (Keyboard.current != null && Keyboard.current.sKey.isPressed)
        {
            transform.position += Vector3.left * moveSpeed * Time.deltaTime;
            direction = Vector3.left;
            moving = true;
        }
        if (Keyboard.current != null && Keyboard.current.aKey.isPressed)
        {
            transform.position += Vector3.forward * moveSpeed * Time.deltaTime;
            direction = Vector3.forward;
            moving = true;
        }
        if (Keyboard.current != null && Keyboard.current.dKey.isPressed)
        {
            transform.position += Vector3.back * moveSpeed * Time.deltaTime;
            direction = Vector3.back;
            moving = true;
        }

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // Controle de passos
        if (moving)
        {
            stepTimer += Time.deltaTime;
            if (stepTimer >= stepInterval)
            {
                stepTimer = 0f;
                if (audioController != null)
                    audioController.TocarEfeito(AudioController.SOM_PASSOS);
            }
        }
        else
        {
            stepTimer = 0f;
        }
    }
}