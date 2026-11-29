using UnityEngine;

// Liga a IA ao Animator: atualiza parametros (Speed, Alert) e dispara os eventos de animacao (Attack, Hurt, Dead).
// Parametros que o controller nao tem sao ignorados, sem avisos no Console.
public class EnemyAnimator : MonoBehaviour
{
    public Animator animator;
    public string speedParameter = "Speed";

    [Tooltip("Velocidade (mundo) em que a animacao de andar tem o ritmo original")]
    public float walkReferenceSpeed = 2f;

    private static readonly int AlertHash = Animator.StringToHash("Alert");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int HurtHash = Animator.StringToHash("Hurt");
    private static readonly int DeadHash = Animator.StringToHash("Dead");
    private int speedHash;
    private bool hasSpeed, hasAlert, hasAttack, hasHurt, hasDead;

    void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        speedHash = Animator.StringToHash(speedParameter);

        if (animator == null || animator.runtimeAnimatorController == null)
            return;

        foreach (var p in animator.parameters)
        {
            if (p.nameHash == speedHash) hasSpeed = true;
            else if (p.nameHash == AlertHash) hasAlert = true;
            else if (p.nameHash == AttackHash) hasAttack = true;
            else if (p.nameHash == HurtHash) hasHurt = true;
            else if (p.nameHash == DeadHash) hasDead = true;
        }
    }

    public void SetSpeed(float speed)
    {
        if (animator == null || !hasSpeed || !animator.enabled)
            return;

        // transicao suave entre Idle e Walk (Blend Tree 1D) e passo proporcional a velocidade real
        animator.SetFloat(speedHash, speed, 0.1f, Time.deltaTime);
        animator.speed = Mathf.Clamp(speed / walkReferenceSpeed, 1f, 3f);
    }

    public void SetAlert(bool alert)
    {
        if (animator != null && hasAlert)
            animator.SetBool(AlertHash, alert);
    }

    public void PlayAttack()
    {
        if (animator != null && hasAttack)
            animator.SetTrigger(AttackHash);
    }

    public void PlayHurt()
    {
        if (animator != null && hasHurt)
            animator.SetTrigger(HurtHash);
    }

    public void SetDead(bool dead)
    {
        if (animator != null && hasDead)
            animator.SetBool(DeadHash, dead);
    }
}
