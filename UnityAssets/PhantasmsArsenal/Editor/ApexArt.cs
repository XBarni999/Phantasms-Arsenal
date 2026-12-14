using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
static class ApexArt
{
    const string Root = "Assets/Blueprinter/Mods/PhantasmsArsenal/Packs/Apex/";
    static readonly string Repo = Environment.GetEnvironmentVariable("ARSENAL_REPOSITORY") ?? Path.GetFullPath("../Phantasm's Arsenal");
    static ApexArt() => EditorApplication.update += Poll;
    static void Poll()
    {
        string file = Repo + "/verification/apex-art.request";
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode || !File.Exists(file)) return;
        File.Delete(file);
        EditorApplication.delayCall += Build;
    }
    static void Build()
    {
        string result=Repo+"/verification/apex-art.result";
        try
        {
            AssetDatabase.Refresh();
            string paintPath=Root+"Materials/ApexRack.mat";
            var paint=AssetDatabase.LoadAssetAtPath<Material>(paintPath);
            if (!paint)
            {
                paint=new Material(AssetDatabase.LoadAssetAtPath<Material>(Root+"Materials/M_Apex6_M_Stealth_Hull.mat"));
                AssetDatabase.CreateAsset(paint,paintPath);
            }
            paint.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Textures/ApexRack.png"));
            paint.SetColor("_BaseColor",Color.white);
            EditorUtility.SetDirty(paint);
            foreach(int id in new[]{6,8})
            {
                string name="Apex"+id;
                var mesh=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Models/"+name+"Rack.fbx").GetComponentInChildren<MeshFilter>().sharedMesh;
                if (mesh.bounds.size.z<2.5f || mesh.bounds.size.y>3.2f) throw new Exception(mesh.bounds.ToString());
                using(var scope=new PrefabUtility.EditPrefabContentsScope(Root+"Prefabs/"+name+"_TEL.prefab"))
                {
                    var rack=scope.prefabContentsRoot.GetComponentsInChildren<Transform>(true).Single(t=>t.name==name+(id==6?"_SixRailRack":"_FourRailRack"));
                    foreach(var r in rack.GetComponentsInChildren<MeshRenderer>(true))
                        if(r.name=="RackBase" || r.name.Contains("Upright") || r.name.StartsWith("Crossmember_") || r.name.StartsWith("Guide_")) r.enabled=false;
                    var filter=rack.GetComponent<MeshFilter>(); if (!filter) filter=rack.gameObject.AddComponent<MeshFilter>();
                    filter.sharedMesh=mesh;
                    var render=rack.GetComponent<MeshRenderer>(); if (!render) render=rack.gameObject.AddComponent<MeshRenderer>();
                    render.sharedMaterial=paint;
                    if(rack.GetComponentsInChildren<MeshFilter>(true).Any(f=>!f.sharedMesh)) throw new Exception("Missing mesh in "+name);
                }
            }
            AssetDatabase.SaveAssets();
            foreach(var file in Directory.EnumerateFiles(Root,"*",SearchOption.AllDirectories))
                if(file.Contains("Rack") || file.EndsWith("_TEL.prefab"))
                    File.Copy(file,Repo+"/UnityAssets/PhantasmsArsenal/Packs/Apex/"+file.Substring(Root.Length),true);
            File.WriteAllText(result,"BUILD");
            Blueprinter.ModBuilder.Build("PhantasmsArsenal","Phantasm's Arsenal","1.0.0",Repo+"/verification/poseidon-build");
            File.WriteAllText(result,"OK "+DateTime.UtcNow.ToString("O"));
        }
        catch(Exception e){File.WriteAllText(result,e.ToString());Debug.LogException(e);}
    }
}
