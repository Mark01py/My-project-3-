using UnityEngine;
using UnityEngine.InputSystem;

// procura objetos interativos perto do player (OverlapSphere), confere se nao ha parede
// no caminho (Linecast) e usa o mais proximo ao apertar E
public class PlayerInteractor : MonoBehaviour
{
    public float radius = 2.2f;
    [Range(-1f, 1f)] public float minFacing = 0.1f;
    public LayerMask obstacleMask = ~0;
    public LayerMask interactableMask = ~0;

    public string CurrentPrompt { get; private set; } = "";

    private IInteractable current;
    private readonly Collider[] buffer = new Collider[16];
    private float nextScan;

    void Update()
    {
        if (Time.time >= nextScan)
        {
            nextScan = Time.time + 0.1f;
            Scan();
        }

        if (current != null && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            current.Interact(gameObject);
    }

    void Scan()
    {
        current = null;
        CurrentPrompt = "";

        // LayerMask: so procura objetos da layer Interactable (portas, elevadores...), ignorando o resto do cenario
        int count = Physics.OverlapSphereNonAlloc(transform.position, radius, buffer, interactableMask, QueryTriggerInteraction.Ignore);
        float best = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            var interactable = buffer[i].GetComponentInParent<IInteractable>();
            if (interactable == null || !interactable.CanInteract(gameObject)) continue;

            Vector3 point = buffer[i].ClosestPoint(transform.position);
            Vector3 to = point - transform.position;
            to.y = 0f;
            float distance = to.magnitude;
            if (distance < 0.01f) { Accept(interactable, distance, ref best); continue; }

            if (Vector3.Dot(transform.forward, to / distance) < minFacing) continue;
            if (IsBlocked(point, buffer[i])) continue;

            Accept(interactable, distance, ref best);
        }
    }

    void Accept(IInteractable interactable, float distance, ref float best)
    {
        if (distance >= best) return;
        best = distance;
        current = interactable;
        CurrentPrompt = interactable.Prompt;
    }

    bool IsBlocked(Vector3 point, Collider target)
    {
        if (!Physics.Linecast(transform.position, point, out RaycastHit hit, obstacleMask, QueryTriggerInteraction.Ignore))
            return false;
        if (hit.transform.IsChildOf(transform)) return false;
        return hit.collider != target && !hit.transform.IsChildOf(target.transform.root);
    }

    void OnGUI()
    {
        if (string.IsNullOrEmpty(CurrentPrompt)) return;
        var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 22 };
        GUI.Label(new Rect(0, Screen.height - 120, Screen.width, 40), "[E] " + CurrentPrompt, style);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
