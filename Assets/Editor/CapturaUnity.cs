using System.Diagnostics; using System.IO; using System.Reflection;
using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using Debug = UnityEngine.Debug;

// Captura de tela do proprio editor da Unity (Game view com Stats e janela Frame Debugger) para o relatorio de otimizacao.
// Roda no editor (modo Edit, sem Play) sobre a cena OclusaoDemo; um script PowerShell traz a janela da Unity para a frente e fotografa a tela.
// Uso: Unity.exe -projectPath ... -executeMethod CapturaUnity.Iniciar -capturaunity <script.ps1> <pasta de saida>
public static class CapturaUnity
{
    static string ps, pasta; static int etapa; static double proximo; static Camera cam; static OcclusionPortal portal; static PortaDemo demo;
    static EditorWindow gv, fd; static System.Type fdTipo, fdUtil;
    static readonly (string nome, bool occ, bool aberta)[] configs = { ("1_sem_oclusao", false, false), ("2_oclusao_portal_aberto", true, true), ("3_oclusao_portal_fechado", true, false) };
    static int cfg; static EnterPlayModeOptions opcoesAntes; static bool habilitadoAntes;

    public static void Iniciar()
    {
        try { IniciarInterno(); } catch (System.Exception e) { File.WriteAllText(System.IO.Path.Combine(System.IO.Path.GetTempPath(), "captura_erro.txt"), e.ToString()); throw; }
    }

    static void IniciarInterno()
    {
        File.WriteAllText(System.IO.Path.Combine(System.IO.Path.GetTempPath(), "captura_inicio.txt"), "iniciou");
        var a = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < a.Length - 2; i++) if (a[i] == "-capturaunity") { ps = a[i + 1]; pasta = a[i + 2]; }
        Directory.CreateDirectory(pasta);
        EditorSceneManager.OpenScene("Assets/Scenes/OclusaoDemo.unity", OpenSceneMode.Single);
        cam = Camera.main; portal = Object.FindFirstObjectByType<OcclusionPortal>(); demo = portal.GetComponent<PortaDemo>();
        fdTipo = typeof(Editor).Assembly.GetType("UnityEditor.FrameDebuggerWindow");
        fdUtil = typeof(Editor).Assembly.GetType("UnityEditorInternal.FrameDebuggerInternal.FrameDebuggerUtility");
        gv = EditorWindow.GetWindow(typeof(Editor).Assembly.GetType("UnityEditor.GameView"));
        gv.GetType().GetField("m_Stats", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(gv, true);
        // SRP Batcher desligado so para a captura: assim cada desenho vira um evento no Frame Debugger e a contagem de eventos
        // reflete os objetos realmente enviados a renderizacao
        UnityEngine.Rendering.GraphicsSettings.useScriptableRenderPipelineBatching = false;
        // Play mode sem recarregar o dominio: campos estaticos e EditorApplication.update sobrevivem; o Frame Debugger
        // pausa o jogo mas o update do editor continua
        opcoesAntes = EditorSettings.enterPlayModeOptions; habilitadoAntes = EditorSettings.enterPlayModeOptionsEnabled;
        EditorSettings.enterPlayModeOptionsEnabled = true; EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload | EnterPlayModeOptions.DisableSceneReload;
        EditorApplication.isPlaying = true;
        etapa = 0; cfg = 0; proximo = EditorApplication.timeSinceStartup + 4; EditorApplication.update += Passo;
    }

    // lista os eventos do Frame Debugger (via reflexao nas classes internas) e soma desenhos/vertices/indices de cada um
    static void ResumoEventos(string nome)
    {
        var tData = typeof(Editor).Assembly.GetType("UnityEditorInternal.FrameDebuggerInternal.FrameDebuggerEventData");
        var flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        int n = (int)fdUtil.GetProperty("count", flags).GetValue(null);
        var getData = fdUtil.GetMethod("GetFrameEventData", flags); var getNome = fdUtil.GetMethod("GetFrameEventInfoName", flags);
        int somaDraws = 0, somaIdx = 0, maior = 0, idxMaior = 0;
        var linhas = new System.Text.StringBuilder("{ \"config\": \"" + nome + "\", \"eventos\": [" + System.Environment.NewLine);
        for (int i = 0; i < n; i++)
        {
            var d = System.Activator.CreateInstance(tData);
            getData.Invoke(null, new object[] { i, d });
            int draws = (int)tData.GetField("m_DrawCallCount", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(d);
            int idx = (int)tData.GetField("m_IndexCount", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(d);
            int inst = (int)tData.GetField("m_InstanceCount", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(d);
            string nomeEv = (string)getNome.Invoke(null, new object[] { i });
            somaDraws += draws; somaIdx += idx; if (draws > maior) { maior = draws; idxMaior = i; }
            linhas.AppendLine("  { \"i\": " + i + ", \"nome\": \"" + nomeEv + "\", \"drawCalls\": " + draws + ", \"indices\": " + idx + ", \"instancias\": " + inst + " }" + (i < n - 1 ? "," : ""));
        }
        linhas.AppendLine("], \"eventos_total\": " + n + ", \"drawCalls_total\": " + somaDraws + ", \"indices_total\": " + somaIdx + " }");
        File.WriteAllText(Path.GetFullPath(Path.Combine(pasta, "..", "..", "medicoes", "fd_" + nome + ".json")), linhas.ToString());
        Debug.Log("CAP FD " + nome + ": eventos=" + n + " drawCalls=" + somaDraws + " indices=" + somaIdx + " maior evento #" + idxMaior + " (" + maior + " desenhos)");
        // seleciona o evento de desenho de objetos para a captura
        fdUtil.GetProperty("limit", flags).SetValue(null, idxMaior + 1);
    }

    static void Foto(string nome)
    {
        var p = Process.Start(new ProcessStartInfo("powershell", "-NoProfile -ExecutionPolicy Bypass -File \"" + ps + "\" \"" + Path.Combine(pasta, nome + ".png") + "\"") { CreateNoWindow = true, UseShellExecute = false });
        p.WaitForExit();
    }

    static void Passo()
    {
        if (EditorApplication.timeSinceStartup < proximo) return;
        if (!EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isPlaying) { proximo = EditorApplication.timeSinceStartup + 1; return; }
        // resolve de novo a cada passo (uma recompilacao/domain reload zera os campos estaticos)
        if (cam == null) cam = Camera.main;
        if (portal == null) { portal = Object.FindFirstObjectByType<OcclusionPortal>(); demo = portal != null ? portal.GetComponent<PortaDemo>() : null; }
        if (cam == null || portal == null || demo == null) { proximo = EditorApplication.timeSinceStartup + 1; return; }
        if (fdTipo == null) { fdTipo = typeof(Editor).Assembly.GetType("UnityEditor.FrameDebuggerWindow"); fdUtil = typeof(Editor).Assembly.GetType("UnityEditorInternal.FrameDebuggerInternal.FrameDebuggerUtility"); }
        if (gv == null) gv = EditorWindow.GetWindow(typeof(Editor).Assembly.GetType("UnityEditor.GameView"));
        if (ps == null) { var a = System.Environment.GetCommandLineArgs(); for (int i = 0; i < a.Length - 2; i++) if (a[i] == "-capturaunity") { ps = a[i + 1]; pasta = a[i + 2]; } }
        var c = configs[cfg]; Debug.Log("CAP etapa " + etapa + " cfg " + cfg);
        switch (etapa)
        {
            case 0: // aplica a configuracao
                cam.useOcclusionCulling = c.occ; demo.aberta = c.aberta; demo.Alternar(); demo.Alternar();
                gv.Focus(); gv.Repaint(); UnityEditorInternal.InternalEditorUtility.RepaintAllViews(); etapa = 6; proximo = EditorApplication.timeSinceStartup + 0.6; break;
            case 6: case 7: case 8: gv.Repaint(); UnityEditorInternal.InternalEditorUtility.RepaintAllViews(); EditorApplication.QueuePlayerLoopUpdate(); etapa++; proximo = EditorApplication.timeSinceStartup + 0.6; if (etapa == 9) etapa = 1; break;
            case 1: Foto("status_" + c.nome); etapa = 2; proximo = EditorApplication.timeSinceStartup; break;
            case 2: // liga o Frame Debugger
                fd = EditorWindow.GetWindow(fdTipo);
                fdTipo.GetMethod("EnableFrameDebugger", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)?.Invoke(fd, null);
                etapa = 3; proximo = EditorApplication.timeSinceStartup + 2.5; break;
            case 3:
                int ev = (int)fdUtil.GetProperty("count", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).GetValue(null);
                Debug.Log("CAP eventos do Frame Debugger " + c.nome + " = " + ev);
                try { ResumoEventos(c.nome); } catch (System.Exception e) { Debug.Log("CAP erro resumo " + e.Message); }
                fd.Repaint(); etapa = 4; proximo = EditorApplication.timeSinceStartup + 0.7; break;
            case 4: Foto("framedebugger_" + c.nome);
                fdUtil.GetMethod("SetEnabled", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Invoke(null, new object[] { false, 0 });
                fd.Close(); etapa = 5; proximo = EditorApplication.timeSinceStartup + 1; break;
            case 5:
                cfg++; etapa = 0;
                if (cfg >= configs.Length) { EditorSettings.enterPlayModeOptions = opcoesAntes; EditorSettings.enterPlayModeOptionsEnabled = habilitadoAntes; AssetDatabase.SaveAssets(); UnityEngine.Rendering.GraphicsSettings.useScriptableRenderPipelineBatching = true; Debug.Log("CAP FIM"); EditorApplication.update -= Passo; EditorApplication.Exit(0); }
                break;
        }
    }
}
