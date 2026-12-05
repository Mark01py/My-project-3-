#if UNITY_EDITOR
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using Unity.Profiling;
using UnityEngine;

// medicao de desempenho com ProfilerRecorder (os mesmos contadores da janela Stats/Profiler):
// teleporta o player por pontos da fase e registra a media de ~90 frames em cada um.
// So roda quando o Unity e aberto com -medir <modo>.
public class MedicaoDesempenho : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        var args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
            if (args[i] == "-medir")
            {
                var go = new GameObject("MedicaoDesempenho");
                var m = go.AddComponent<MedicaoDesempenho>();
                m.modo = args[i + 1];
                return;
            }
    }

    // mesma semente em todas as medicoes: zumbis nascem e patrulham de forma comparavel
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Semente()
    {
        foreach (var a in System.Environment.GetCommandLineArgs()) if (a == "-medir") { Random.InitState(7); return; }
    }

    public string modo = "X";
    private readonly Vector3[] pontos =
    {
        new Vector3(-18.3f, 3.2f, 0f), new Vector3(0f, 3.2f, 0f),
        new Vector3(33f, 3.2f, 20f), new Vector3(33f, 3.2f, -24f),
        new Vector3(-25.2f, 3.2f, 8f), new Vector3(25.1f, 3.2f, -8f),
    };

    IEnumerator Start()
    {
        UnityEngine.Profiling.Profiler.enabled = true; // habilita os contadores de renderizacao (Stats/Profiler)
        System.Threading.Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
        // A = antes (sem LOD e sem Occlusion); C = depois (LOD + Occlusion); sufixo N = sem zumbis (isola o cenario)
        bool occ = modo[0] == 'C' || modo[0] == 'P' || (modo[0] == 'O' && modo != "O0"); // O0 = LOD sem occlusion; O1 = bake so de Occlusion Culling; O2 = + Occlusion Area + Portals (portas fechadas); O3 = idem com portas abertas
        QualitySettings.lodBias = modo[0] == 'A' ? 1000f : 2f; // 1000 = sempre o LOD0 (sem LOD)
        if (modo.EndsWith("N")) foreach (var b in FindObjectsByType<EnemyBrain>(FindObjectsSortMode.None)) foreach (var rr in b.GetComponentsInChildren<Renderer>()) rr.enabled = false; // zumbis continuam vivos (a fase nao muda), so nao sao desenhados
        if (modo == "O3" || modo == "PO") foreach (var po in FindObjectsByType<OcclusionPortal>(FindObjectsSortMode.None)) po.open = true;
        int portais = FindObjectsByType<OcclusionPortal>(FindObjectsSortMode.None).Length, portaisAbertos = 0; foreach (var po in FindObjectsByType<OcclusionPortal>(FindObjectsSortMode.None)) if (po.open) portaisAbertos++;
        Debug.Log("MED portais=" + portais + " abertos=" + portaisAbertos + " areas=" + FindObjectsByType<OcclusionArea>(FindObjectsSortMode.None).Length);
        var cam = Camera.main;
        if (cam != null)
        {
            cam.useOcclusionCulling = occ;
            // renderiza para uma textura (sem janela de jogo no modo batch), na resolucao do jogo
            cam.targetTexture = new RenderTexture(1280, 720, 24);
        }

        yield return null; yield return null;
        var intro = FindFirstObjectByType<IntroPanel>(); if (intro != null) intro.Fechar(); // a introducao pausa o jogo (timeScale 0)
        yield return new WaitForSeconds(4f);

        var player = GameObject.FindWithTag("Player");
        var rb = player.GetComponent<Rigidbody>();
        if (modo[0] == 'P') { yield return PortaisTeste(cam); yield break; }
        var sb = new StringBuilder();
        sb.AppendLine("{ \"modo\": \"" + modo + "\", \"occlusion\": " + occ.ToString().ToLower() + ", \"gpu\": \"" + SystemInfo.graphicsDeviceName + "\", \"pontos\": [");

        for (int p = 0; p < pontos.Length; p++)
        {
            rb.position = pontos[p]; rb.linearVelocity = Vector3.zero; player.transform.position = pontos[p];
            yield return new WaitForSeconds(3f);

            using (var batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count"))
            using (var draws = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count"))
            using (var setpass = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count"))
            using (var tris = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count"))
            using (var verts = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Vertices Count"))
            using (var shadow = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Shadow Casters Count"))
            using (var skinned = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Visible Skinned Meshes Count"))
            using (var main = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", 15))
            {
                double somaB = 0, somaD = 0, somaS = 0, somaT = 0, somaV = 0, somaSh = 0, somaSk = 0, somaMain = 0, somaDt = 0;
                int n = 0;
                for (int f = 0; f < 90; f++)
                {
                    yield return null;
                    somaB += batches.LastValue; somaD += draws.LastValue; somaS += setpass.LastValue;
                    somaT += tris.LastValue; somaV += verts.LastValue; somaSh += shadow.LastValue; somaSk += skinned.LastValue;
                    somaMain += main.LastValue; somaDt += Time.unscaledDeltaTime; n++;
                }
                int visiveis = 0, total = 0; foreach (var r in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) { total++; if (r.isVisible) visiveis++; }
                sb.AppendLine("  { \"ponto\": " + p + ", \"renderersVisiveis\": " + visiveis + ", \"renderersTotal\": " + total + ", \"batches\": " + (somaB / n).ToString("F0") + ", \"drawCalls\": " + (somaD / n).ToString("F0")
                    + ", \"setPass\": " + (somaS / n).ToString("F0") + ", \"triangulos\": " + (somaT / n).ToString("F0") + ", \"vertices\": " + (somaV / n).ToString("F0")
                    + ", \"shadowCasters\": " + (somaSh / n).ToString("F0") + ", \"skinnedVisiveis\": " + (somaSk / n).ToString("F0")
                    + ", \"mainThreadMs\": " + (somaMain / n / 1e6).ToString("F2") + ", \"fps\": " + (n / somaDt).ToString("F1") + " }" + (p < pontos.Length - 1 ? "," : ""));
            }
        }
        sb.AppendLine("] }");
        string saida = Path.GetFullPath(Path.Combine(Application.dataPath, "../../medicoes/" + modo + ".json"));
        File.WriteAllText(saida, sb.ToString());
        Debug.Log("MED gravado " + saida);
        UnityEditor.EditorApplication.Exit(0);
    }

    // PC = portas fechadas, PO = portas abertas: camera fixa de frente para cada porta, olhando a sala de tras
    IEnumerator PortaisTeste(Camera cam)
    {
        var sf = cam.GetComponent<CameraFollow>(); if (sf != null) sf.enabled = false;
        var portas = FindObjectsByType<KeyDoor>(FindObjectsSortMode.None);
        System.Array.Sort(portas, (a, b) => string.CompareOrdinal(a.name, b.name));
        var sb = new StringBuilder();
        sb.AppendLine("{ \"modo\": \"" + modo + "\", \"portaisAbertos\": " + (modo == "PO").ToString().ToLower() + ", \"portas\": [");
        for (int i = 0; i < portas.Length; i++)
        {
            float lado = portas[i].transform.position.z > 0 ? 1f : -1f;
            cam.transform.position = new Vector3(portas[i].transform.position.x, 4.5f, portas[i].transform.position.z - lado * 7f);
            cam.transform.rotation = Quaternion.LookRotation(new Vector3(0f, -0.05f, lado));
            yield return new WaitForSeconds(2f);
            using (var batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count"))
            using (var draws = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count"))
            using (var tris = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count"))
            using (var skinned = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Visible Skinned Meshes Count"))
            {
                double sb1 = 0, sd = 0, st = 0, sk = 0; int n = 0;
                for (int f = 0; f < 60; f++) { yield return null; sb1 += batches.LastValue; sd += draws.LastValue; st += tris.LastValue; sk += skinned.LastValue; n++; }
                sb.AppendLine("  { \"porta\": \"" + portas[i].name + "\", \"pos\": \"" + portas[i].transform.position + "\", \"batches\": " + (sb1 / n).ToString("F0") + ", \"drawCalls\": " + (sd / n).ToString("F0")
                    + ", \"triangulos\": " + (st / n).ToString("F0") + ", \"skinnedVisiveis\": " + (sk / n).ToString("F0") + " }" + (i < portas.Length - 1 ? "," : ""));
            }
        }
        sb.AppendLine("] }");
        string saida = Path.GetFullPath(Path.Combine(Application.dataPath, "../../medicoes/" + modo + ".json"));
        File.WriteAllText(saida, sb.ToString());
        Debug.Log("MED gravado " + saida);
        UnityEditor.EditorApplication.Exit(0);
    }
}
#endif
