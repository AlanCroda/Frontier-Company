using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.Linq;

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
        var view=Object.FindObjectOfType<FrontierGame>();
        if(!view) { EditorApplication.Exit(1); return; }
        var sim=view.Campaign;
        sim.Found(0,sim.Map.First(s=>s.X==0 && s.Y==0));
        sim.Build(0,sim.Map.First(s=>s.Owner<0));
        view.SendMessage("Step");
        if(sim.Turn!=1 || !sim.Map.Any(s=>s.Owner==0 && s.Cargo>0))
        {
            Debug.LogError("First shipment failed");
            EditorApplication.Exit(1);
            return;
        }
        while(sim.End==null && sim.Turn<72) view.SendMessage("Step");
        if(sim.End==null) { EditorApplication.Exit(1); return; }
        Debug.Log("Frontier Play Mode bootstrap, dispatch and settlement passed: "+sim.End);
        EditorApplication.Exit(0);
    }
}
