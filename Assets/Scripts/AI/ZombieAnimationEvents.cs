using UnityEngine;

// recebe os Animation Events do clipe de ataque (ficam no GameObject do Animator).
// O dano sai no frame em que o punho chega ao ponto mais avancado do golpe, nao por um timer.
public class ZombieAnimationEvents : MonoBehaviour
{
    private EnemyBrain brain;

    void Awake()
    {
        brain = GetComponentInParent<EnemyBrain>();
    }

    // nome usado no evento do clipe (Zumbi/Attack.fbx)
    public void AnimHit()
    {
        if (brain != null) brain.OnAnimHit();
    }
}
