using UnityEngine;

// Trigger: area de perigo. Detecta o jogador entrando, permanecendo e saindo da regiao, sem barreira fisica.
//  OnTriggerEnter -> primeiro dano ao entrar;
//  OnTriggerStay  -> dano periodico enquanto permanece (a cada tickInterval);
//  OnTriggerExit  -> encerra o efeito.
// Responsabilidade unica: causar dano em area. Quem sofre o dano (PlayerHealth) e quem desenha a area
// (o objeto visual) sao outros componentes.
[RequireComponent(typeof(Collider))]
public class DamageZone : MonoBehaviour
{
    public float damagePerTick = 10f;
    public float tickInterval = 1f;

    private float nextTick;

    void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!TryGetPlayer(other, out PlayerHealth health)) return;
        health.TakeDamage(damagePerTick);
        nextTick = Time.time + tickInterval;
    }

    void OnTriggerStay(Collider other)
    {
        if (Time.time < nextTick) return;
        if (!TryGetPlayer(other, out PlayerHealth health)) return;
        health.TakeDamage(damagePerTick);
        nextTick = Time.time + tickInterval;
    }

    void OnTriggerExit(Collider other)
    {
        if (TryGetPlayer(other, out _)) nextTick = 0f;
    }

    static bool TryGetPlayer(Collider other, out PlayerHealth health)
    {
        health = other.GetComponentInParent<PlayerHealth>();
        return health != null;
    }
}
