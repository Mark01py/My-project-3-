using UnityEngine;

// Faz a câmera seguir o jogador com suavização.
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target; // quem a câmera deve seguir

    [Header("Offset")]
    public Vector3 offset = new Vector3(0f, 5f, -6f);

    [Header("Smoothing")]
    [Range(0f, 1f)]
    public float smoothFactor = 0.08f;

    [Header("Behavior")]
    public bool lookAtTarget = true;
    public Vector3 lookAtOffset = new Vector3(0f, 1.5f, 0f);

    private bool initialized = false;
    private Vector3 worldOffset; // offset já convertido para o mundo, calculado só uma vez

    void Start()
    {
        if (target == null)
        {
            var playerGO = GameObject.FindWithTag("Player");
            if (playerGO != null)
            {
                target = playerGO.transform;
            }
            else
            {
                var pm = FindFirstObjectByType<PlayerMovement>();
                if (pm != null)
                {
                    target = pm.transform;
                }
                else
                {
                    var ph = FindFirstObjectByType<PlayerHealth>();
                    if (ph != null)
                    {
                        target = ph.transform;
                    }
                    else
                    {
                        var named = GameObject.Find("Player");
                        if (named != null)
                        {
                            target = named.transform;
                        }
                    }
                }
            }
        }

        if (target != null)
        {
            InitializeCamera();
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        if (!initialized)
        {
            InitializeCamera();
        }

        Vector3 desiredPosition = target.position + worldOffset;
        Vector3 smoothed = Vector3.Lerp(transform.position, desiredPosition, smoothFactor);
        transform.position = smoothed;

        if (lookAtTarget)
        {
            transform.LookAt(target.position + lookAtOffset);
        }
    }

    void InitializeCamera()
    {
        // converte o offset para o mundo usando a rotação do player SÓ nesse momento
        // depois disso, o offset fica fixo e não acompanha mais a rotação dele
        worldOffset = target.rotation * offset;

        Vector3 desiredPosition = target.position + worldOffset;
        transform.position = desiredPosition;

        if (lookAtTarget)
        {
            transform.rotation = Quaternion.LookRotation(target.position + lookAtOffset - transform.position);
        }

        initialized = true;
    }
}