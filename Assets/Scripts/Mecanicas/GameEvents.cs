using System;
using UnityEngine;

// barramento de eventos do jogo: quem gera o evento nao precisa conhecer quem reage a ele
// (inscreva-se em OnEnable e cancele em OnDisable para nao vazar entre cenas)
public static class GameEvents
{
    public static event Action<string> ItemCollected;
    public static event Action<Transform> CheckpointReached;
    public static event Action EnemyKilled;
    public static event Action<float> PlayerDamaged;

    public static void RaisePlayerDamaged(float damage) => PlayerDamaged?.Invoke(damage);

    public static void RaiseItemCollected(string itemId) => ItemCollected?.Invoke(itemId);
    public static void RaiseCheckpointReached(Transform point) => CheckpointReached?.Invoke(point);
    public static void RaiseEnemyKilled() => EnemyKilled?.Invoke();
}
