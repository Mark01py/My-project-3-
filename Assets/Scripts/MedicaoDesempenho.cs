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
    };

    IEnumerator Start()
    {
        UnityEngine.Profiling.Profiler.enabled = true; // habilita os contadores de renderizacao (Stats/Profiler)
        System.Threading.Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
        // A = antes (sem LOD e sem Occlusion); C = depois (LOD + Occlusion); sufixo N = sem zumbis (isola o cenario)
        bool occ = modo[0] == 'C';
        QualitySettings.lodBias = modo[0] == 'A' ? 1000f : 2f; // 1000 = sempre o LOD0 (sem LOD)
        if (modo.EndsWith("N")) foreach (var b in FindObjectsByType<EnemyBrain>(FindObjectsSortMode.None)) foreach (var rr in b.GetComponentsInChildren<Renderer>()) rr.enabled = false; // zumbis continuam vivos (a fase nao muda), so nao sao desenhados
        var cam = Camera.main;
        if (cam != null)
        {
            cam.useOcclusionCulling = occ;
            // renderiza para uma textura (sem janela de jogo no modo batch), na resolucao do jogo
            cam.targetTexture = new RenderTexture(1280, 720, 24);
        }

        yield return new WaitForSeconds(4f);

        var player = GameObject.FindWithTag("Player");
        var rb = player.GetComponent<Rigidbody>();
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
}
#endif
