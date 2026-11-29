// guarda o estado atual e cuida da troca (Exit do antigo -> Enter do novo)
public class EnemyStateMachine
{
    public EnemyState Current { get; private set; }

    public void Change(EnemyState next)
    {
        if (next == null || next == Current) return;
        Current?.Exit();
        Current = next;
        Current.Enter();
    }

    public void Tick()
    {
        Current?.Tick();
    }
}
