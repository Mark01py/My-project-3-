using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

// monta a IA ensinada nos 3 prefabs de zumbi: EnemyBrain + EnemySensor + EnemyMovement + EnemyAnimator +
// EnemyCommunication (+ EyePoint na altura dos olhos), no lugar da IA antiga
public static class ZumbiIASetup
{
    const int LayerPlayer = 6, LayerEnemy = 7;
    static readonly string[] Zumbis = { "Assets/Prefab/Zumbi.prefab", "Assets/Prefab/Zumbi 1.prefab", "Assets/Prefab/Zumbi 2.prefab" };

    public static void Aplicar()
    {
        foreach (var caminho in Zumbis) Montar(caminho);
        AssetDatabase.SaveAssets();
    }

    static void Montar(string caminho)
    {
        var raiz = PrefabUtility.LoadPrefabContents(caminho);

        // remove componentes da IA antiga (scripts que nao existem mais)
        int removidos = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(raiz);
        foreach (var t in raiz.GetComponentsInChildren<Transform>(true))
            if (t != raiz.transform) removidos += GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);

        var agent = raiz.GetComponent<NavMeshAgent>();
        float velocidade = agent != null ? agent.speed : 3.5f;
        var modelo = raiz.transform.Find("Modelo");
        var animator = modelo != null ? modelo.GetComponent<Animator>() : null;

        // EyePoint: Empty filho, na altura dos olhos
        var olhos = raiz.transform.Find("EyePoint");
        if (olhos == null)
        {
            var go = new GameObject("EyePoint");
            go.transform.SetParent(raiz.transform, false);
            olhos = go.transform;
        }
        olhos.localPosition = new Vector3(0f, 0.9f, 0f); // raiz escala 4.23: ~3.8 de altura no mundo
        olhos.gameObject.layer = LayerEnemy;

        var sensor = Obter<EnemySensor>(raiz);
        sensor.eyePoint = olhos;
        sensor.viewDistance = 25f;
        sensor.viewAngle = 120f;
        sensor.sphereRadius = 0.35f;
        sensor.obstacleMask = ~((1 << LayerPlayer) | (1 << LayerEnemy)); // paredes bloqueiam; player e inimigos nao

        var mov = Obter<EnemyMovement>(raiz);
        mov.agent = agent;
        mov.arrivalTolerance = 1f;

        var anim = Obter<EnemyAnimator>(raiz);
        anim.animator = animator;

        var com = Obter<EnemyCommunication>(raiz);
        com.alertRadius = 20f;
        com.enemyLayer = 1 << LayerEnemy;

        Obter<EnemyFootGrounding>(raiz).animator = animator;

        var brain = Obter<EnemyBrain>(raiz);
        brain.sensor = sensor;
        brain.movement = mov;
        brain.enemyAnimator = anim;
        brain.communication = com;
        brain.isPatroller = true;
        brain.searchTime = 5f;
        brain.chaseSpeed = velocidade;
        brain.patrolSpeed = Mathf.Min(2f, velocidade * 0.6f);
        brain.investigateSpeed = Mathf.Min(2.5f, velocidade * 0.75f);

        PrefabUtility.SaveAsPrefabAsset(raiz, caminho);
        PrefabUtility.UnloadPrefabContents(raiz);
        Debug.Log("IA montada: " + caminho + " (scripts antigos removidos: " + removidos + ", chaseSpeed=" + velocidade + ")");
    }

    static T Obter<T>(GameObject go) where T : Component
    {
        var c = go.GetComponent<T>();
        return c != null ? c : go.AddComponent<T>();
    }
}
