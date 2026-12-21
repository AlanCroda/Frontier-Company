using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.Linq;
using Frontier;

[InitializeOnLoad]
public static class ExpeditionChecks
{
    const string Key="FrontierSmoke";
    static int frames;
    static ExpeditionChecks()
    {
        if(SessionState.GetBool(Key,false)) EditorApplication.update+=Check;
    }
    public static void Smoke()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        SessionState.SetBool(Key,true);
        EditorApplication.EnterPlaymode();
    }
    static void Check()
    {
        if(!EditorApplication.isPlaying || ++frames<30) return;
        SessionState.SetBool(Key,false);
        EditorApplication.update-=Check;
        try
        {
            var view=Object.FindObjectOfType<FrontierGame>();
            var sim=view.Campaign;
            sim.Found(0,sim.Map.First(s=>s.X==0 && s.Y==0));
            sim.Found(0,sim.Map.First(s=>s.Good==1 && sim.CanFound(0,s)));
            for(int i=0;i<16;i++) sim.Advance();
            if(sim.Routes.Count==0) throw new System.Exception("No freight");
            var copy=JsonUtility.FromJson<Expedition>(JsonUtility.ToJson(sim));
            while(!sim.Finished && sim.Month<48)
            {
                view.SendMessage("Step");
                copy.Tick();
                if(JsonUtility.ToJson(sim)!=JsonUtility.ToJson(copy)) throw new System.Exception("Reload diverged");
            }
            if(!sim.Finished) throw new System.Exception("No settlement");
            Debug.Log("Living Island Play Mode, cargo and save replay passed: "+sim.End);
            EditorApplication.Exit(0);
        }
        catch(System.Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
