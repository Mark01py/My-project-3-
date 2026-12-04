using UnityEngine;

// recebe os Animation Events dos clipes do Skatista (fica no GameObject do Animator)
public class SkatistaAnimationEvents : MonoBehaviour
{
    // contador de Animation Events recebidos (estatistica para testes)
    public static int HitCount;

    private PlayerAttack attack;

    void Awake()
    {
        attack = GetComponentInParent<PlayerAttack>();
    }

    // nome usado no evento do clipe de ataque (Skatista/Attack.fbx)
    public void AttackHit()
    {
        HitCount++;
        if (attack != null) attack.OnAttackHit();
    }
}
