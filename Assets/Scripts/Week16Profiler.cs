#if UNITY_EDITOR || SIPA_EVIDENCE
using System;
using System.IO;
using System.Text;
using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Profiling;
using Unity.Profiling;

public sealed class Week16Profiler : MonoBehaviour
{
    private string output;
    private readonly StringBuilder rows = new StringBuilder("elapsed,frame_ms,main_thread_ns,gc_frame_bytes,total_memory_bytes,draw_calls,setpass\n");
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Boot()
    {
        var args = Environment.GetCommandLineArgs(); int i = Array.IndexOf(args, "-week16Profile");
        if (i < 0 || i+1 >= args.Length) return;
        var r = new GameObject("Week16 profiler").AddComponent<Week16Profiler>();
        r.output = Path.GetFullPath(args[i+1]); Directory.CreateDirectory(r.output);
        DontDestroyOnLoad(r.gameObject); Application.runInBackground = true;
        r.StartCoroutine(r.Run());
    }
    private IEnumerator Run()
    {
        QualitySettings.vSyncCount = 0; Application.targetFrameRate = 60;
        UnityEngine.Random.InitState(1601);
        PlayerProfile.UseEvidenceDirectory(Path.Combine(output,"ProfileFixture"));
        float loadStart = Time.realtimeSinceStartup;
        SceneManager.LoadScene("GameScene");
        yield return null; yield return null;
        float loadMs = (Time.realtimeSinceStartup-loadStart)*1000;
        while (!GameManager.Instance.IsPlaying)
        {
            if (GameManager.Instance.State == GameState.Paused) GameManager.Instance.TogglePause();
            yield return null;
        }
        var sipa = FindAnyObjectByType<SipaController>(); sipa.SetFrozen(true);
        // Repeatable input-heavy scenario: frozen out-of-range sipa and 20 kick callbacks/s.
        var player = FindAnyObjectByType<PlayerController>();
        var visual = FindAnyObjectByType<PlayerVisualController>();
        var zone = FindAnyObjectByType<KickZone>();
        yield return new WaitForSecondsRealtime(2);
        Profiler.logFile = Path.Combine(output,"capture.raw");
        Profiler.enableBinaryLog = true; Profiler.maxUsedMemory = 128*1024*1024; Profiler.enabled = true;
        var cpu = ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Main Thread");
        var gc = ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame");
        var mem = ProfilerRecorder.StartNew(ProfilerCategory.Memory,"Total Used Memory");
        var draw = ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count");
        var passes = ProfilerRecorder.StartNew(ProfilerCategory.Render,"SetPass Calls Count");
        string environment = "Unity="+Application.unityVersion+"\nOS="+SystemInfo.operatingSystem+"\nCPU="+SystemInfo.processorType+"\nGPU="+SystemInfo.graphicsDeviceName+"\nRAM_MB="+SystemInfo.systemMemorySize+"\nResolution="+Screen.width+"x"+Screen.height+"\nQuality="+QualitySettings.names[QualitySettings.GetQualityLevel()]+"\nTargetFPS=60\nVSync=0\nScene=GameScene\nDevelopment="+Debug.isDebugBuild+"\nSceneLoadMs="+loadMs.ToString(CultureInfo.InvariantCulture)+"\nCountersValid="+cpu.Valid+","+gc.Valid+","+mem.Valid+","+draw.Valid+","+passes.Valid+"\n";
        float start = Time.realtimeSinceStartup, next = 0; int kicks = 0, interruptions = 0;
        while (Time.realtimeSinceStartup-start < 60)
        {
            if (GameManager.Instance.State == GameState.Paused) { GameManager.Instance.TogglePause(); interruptions++; }
            float elapsed = Time.realtimeSinceStartup-start;
            if (elapsed >= next) { player.Kick(); kicks++; next += .05f; }
            rows.AppendFormat(CultureInfo.InvariantCulture,"{0:F4},{1:F4},{2},{3},{4},{5},{6}\n",elapsed,Time.unscaledDeltaTime*1000,cpu.LastValue,gc.LastValue,mem.LastValue,draw.LastValue,passes.LastValue);
            yield return null;
        }
        cpu.Dispose(); gc.Dispose(); mem.Dispose(); draw.Dispose(); passes.Dispose();
        Profiler.enabled=false; Profiler.logFile="";
        File.WriteAllText(Path.Combine(output,"frames.csv"),rows.ToString());
        File.WriteAllText(Path.Combine(output,"environment.txt"),environment+"KickCalls="+kicks+"\nFocusResumes="+interruptions+"\n");
        // Isolate candidate costs; identical loops before/after, outside the frame capture.
        var probe = new StringBuilder("operation,calls,elapsed_ms,managed_alloc_bytes\n");
        Measure(probe,"ShowKick",()=>visual.ShowKick());
        Measure(probe,"TryKick_miss",()=>zone.TryKick());
        File.WriteAllText(Path.Combine(output,"probes.csv"),probe.ToString());
        yield return new WaitForEndOfFrame();
        var image=ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes(Path.Combine(output,"scenario.png"),image.EncodeToPNG()); Destroy(image);
        File.WriteAllText(Path.Combine(output,"complete.txt"),"60-second controlled input scenario completed. Frozen sipa; not natural gameplay or mobile-device evidence.");
        Application.Quit(0);
    }
    private static void Measure(StringBuilder text,string name,Action call)
    {
        long before=GC.GetAllocatedBytesForCurrentThread(); var clock=System.Diagnostics.Stopwatch.StartNew();
        for(int i=0;i<1000;i++) call();
        clock.Stop(); long allocated=GC.GetAllocatedBytesForCurrentThread()-before;
        text.AppendFormat(CultureInfo.InvariantCulture,"{0},1000,{1:F4},{2}\n",name,clock.Elapsed.TotalMilliseconds,allocated);
    }
}
#endif
