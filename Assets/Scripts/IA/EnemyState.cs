// estado base da maquina de estados dos inimigos: cada estado e independente e so conhece o EnemyBrain
public abstract class EnemyState
{
    protected readonly EnemyBrain brain;

    protected EnemyState(EnemyBrain brain)
    {
        this.brain = brain;
    }

    public virtual void Enter() { }
    public virtual void Tick() { }
    public virtual void Exit() { }
}
