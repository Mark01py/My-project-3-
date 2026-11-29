// Interface da maquina de estados: cada comportamento do inimigo e uma classe independente com
// Enter (ao entrar), Update (a cada frame) e Exit (ao sair). O EnemyBrain so guarda o estado atual
// e troca entre eles; a logica de cada comportamento fica isolada no proprio estado.
public interface IEnemyState
{
    void Enter();
    void Update();
    void Exit();
}
