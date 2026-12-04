using System.Collections;
using UnityEngine;

// Liga a IA ao Animator: atualiza os parametros da Blend Tree 2D de locomocao (Speed e Alert) e dispara os
// eventos de animacao (Attack, Hurt, Dead). Parametros que o controller nao tem sao ignorados, sem avisos.
//  - Speed: velocidade real do NavMeshAgent (0 = parado)
//  - Alert: 0 = calmo (patrulha), 1 = em alerta (perseguindo). Muda o ritmo da caminhada na Blend Tree.
// Sem clipe de dano no controller, o inimigo faz um "tranco" por codigo (Flinch) ao levar dano.
public class EnemyAnimator : MonoBehaviour
{
    public Animator animator;
    public string speedParameter = "Speed";

    private static readonly int AlertHash = Animator.StringToHash("Alert");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int HurtHash = Animator.StringToHash("Hurt");
    private static readonly int DeadHash = Animator.StringToHash("Dead");
    private int speedHash;
    private bool hasSpeed, hasAlert, hasAttack, hasHurt, hasDead;
    private float alertTarget, alertValue;
    private Coroutine flinch;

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

    // chamado todo frame pelo EnemyBrain
    public void SetSpeed(float speed)
    {
        if (animator == null || !animator.enabled)
            return;

        if (hasSpeed)
            animator.SetFloat(speedHash, speed, 0.1f, Time.deltaTime); // transicao suave

        if (hasAlert)
        {
            alertValue = Mathf.MoveTowards(alertValue, alertTarget, 5f * Time.deltaTime);
            animator.SetFloat(AlertHash, alertValue);
        }
    }

    public void SetAlert(bool alert)
    {
        alertTarget = alert ? 1f : 0f;
    }

    public void PlayAttack()
    {
        if (animator != null && hasAttack)
            animator.SetTrigger(AttackHash);
    }

    public void PlayHurt()
    {
        if (animator == null) return;

        if (hasHurt) animator.SetTrigger(HurtHash);
        else
        {
            if (flinch != null) StopCoroutine(flinch);
            flinch = StartCoroutine(Flinch());
        }
    }

    public void SetDead(bool dead)
    {
        if (animator != null && hasDead)
            animator.SetBool(DeadHash, dead);
    }

    // tranco: o corpo se inclina para tras e volta, como reacao ao golpe
    IEnumerator Flinch()
    {
        Transform model = animator.transform;
        const float duracao = 0.28f;
        for (float t = 0f; t < duracao; t += Time.deltaTime)
        {
            model.localRotation = Quaternion.Euler(-16f * Mathf.Sin(Mathf.PI * t / duracao), 0f, 0f);
            yield return null;
        }
        model.localRotation = Quaternion.identity;
    }
}
