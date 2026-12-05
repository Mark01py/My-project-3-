#if UNITY_EDITOR
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using Unity.Profiling;
using UnityEngine;

// medicao da cena OclusaoDemo (so com -ocdemo <etiqueta>): mesma camera, mesma cena; muda so a tecnica ligada.
// Grava medicoes/<etiqueta>.json e capturas em Capturas/oclusao/.
public class OclusaoDemoMedicao : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot() { var a = System.Environment.GetCommandLineArgs(); for (int i = 0; i < a.Length - 1; i++) if (a[i] == "-ocdemo") { new GameObject("OclusaoDemoMedicao").AddComponent<OclusaoDemoMedicao>().etiqueta = a[i + 1]; return; } }

    public string etiqueta = "X";

    IEnumerator Start()
    {
        UnityEngine.Profiling.Profiler.enabled = true;
        System.Threading.Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
        var cam = Camera.main; cam.targetTexture = new RenderTexture(1280, 720, 24);
        var portal = FindFirstObjectByType<OcclusionPortal>(); var demo = portal.GetComponent<PortaDemo>(); demo.enabled = false;
        string pasta = Path.GetFullPath(Path.Combine(Application.dataPath, "../../Capturas/oclusao/"));
        Directory.CreateDirectory(pasta);
        var sb = new StringBuilder("{ \"etiqueta\": \"" + etiqueta + "\", \"areas\": " + FindObjectsByType<OcclusionArea>(FindObjectsSortMode.None).Length + ", \"configs\": [\n");

        // config: nome, occlusion culling da camera ligado?, porta aberta?
        var configs = new (string nome, bool occ, bool aberta)[] {
            ("sem_oclusao", false, false), ("oclusao_portal_aberto", true, true), ("oclusao_portal_fechado", true, false) };
        for (int k = 0; k < configs.Length; k++)
        {
            cam.useOcclusionCulling = configs[k].occ;
            demo.aberta = configs[k].aberta; demo.Alternar(); demo.Alternar(); // reaplica o estado (porta + portal)
            yield return new WaitForSeconds(1.5f);
            using (var batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count"))
            using (var draws = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count"))
            using (var setpass = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count"))
            using (var tris = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count"))
            using (var verts = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Vertices Count"))
            {
                double b = 0, d = 0, s = 0, t = 0, v = 0; int n = 0;
                for (int f = 0; f < 90; f++) { yield return null; b += batches.LastValue; d += draws.LastValue; s += setpass.LastValue; t += tris.LastValue; v += verts.LastValue; n++; }
                int vis = 0, total = 0; foreach (var r in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) { total++; if (r.isVisible) vis++; }
                sb.AppendLine("  { \"config\": \"" + configs[k].nome + "\", \"batches\": " + (b / n).ToString("F0") + ", \"drawCalls\": " + (d / n).ToString("F0") + ", \"setPass\": " + (s / n).ToString("F0")
                    + ", \"triangulos\": " + (t / n).ToString("F0") + ", \"vertices\": " + (v / n).ToString("F0") + ", \"renderersVisiveis\": " + vis + ", \"renderersTotal\": " + total + " }" + (k < configs.Length - 1 ? "," : ""));
            }
            // captura da camera
            cam.Render();
            var rt = cam.targetTexture; var old = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); tex.Apply(); RenderTexture.active = old;
            File.WriteAllBytes(pasta + etiqueta + "_" + configs[k].nome + ".png", tex.EncodeToPNG());
        }
        sb.AppendLine("] }");
        File.WriteAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "../../medicoes/ocdemo_" + etiqueta + ".json")), sb.ToString());
        Debug.Log("ODM gravado " + etiqueta);
        UnityEditor.EditorApplication.Exit(0);
    }
}
#endif
