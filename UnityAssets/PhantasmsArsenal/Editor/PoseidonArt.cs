using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class PoseidonArt
{
    const string Mod = "Assets/Blueprinter/Mods/PhantasmsArsenal";
    const string Pack = Mod + "/Packs/Poseidon";
    static readonly string Repo = Environment.GetEnvironmentVariable("ARSENAL_REPOSITORY")
        ?? Path.GetFullPath("../Phantasm's Arsenal");
    static PoseidonArt() => EditorApplication.update += Poll;
    static void Poll()
    {
        var file = Repo + "/verification/poseidon-art.request";
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode || !File.Exists(file)) return;
        File.Delete(file);
        EditorApplication.delayCall += Build;
    }

    static Material Jet(Shader shader, bool launch)
    {
        string name = launch ? "PoseidonBoost" : "PoseidonHeat";
        string path = Pack + "/Materials/" + name + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!mat)
        {
            mat = new Material(shader) { name = name };
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.shader = shader;
        mat.SetFloat("_Launch", launch ? 1 : 0);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    [MenuItem("Blueprinter/Phantasm's Arsenal/Refresh Poseidon art")]
    static void Build()
    {
        string result = Repo + "/verification/poseidon-art.result";
        try
        {
            AssetDatabase.Refresh();
            const string facePath = Mod + "/Packs/Apex/Materials/M_Apex6_M_Turbine_Blades_Radial.mat";
            var face = AssetDatabase.LoadAssetAtPath<Material>(facePath);
            var blades = AssetDatabase.LoadAssetAtPath<Texture2D>(Mod+"/Packs/Apex/Textures/T_Turbine_Albedo.png");
            if (!face || !blades) throw new Exception("Missing Apex disk assets");
            face.SetTexture("_BaseMap",blades);
            face.SetTexture("_MainTex",blades);
            EditorUtility.SetDirty(face);
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(Pack + "/Materials/PoseidonJet.shader");
            if (!shader || ShaderUtil.ShaderHasError(shader)) throw new Exception("Jet shader error");
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(Mod + "/Packs/ExperimentalMissiles/MPBM.prefab")
                .GetComponentsInChildren<ParticleSystem>(true).Single(p => p.name=="FireParticlesBooster");
            var template = source.GetComponent<ParticleSystemRenderer>();
            var heat = Jet(shader,false);
            var boost = Jet(shader,true);
            foreach (var variant in new[] {"TEST","Nuclear","TEL"})
            {
                var path = Pack + "/Prefabs/R_460_Poseidon_" + variant + ".prefab";
                using (var scope = new PrefabUtility.EditPrefabContentsScope(path))
                {
                    var root = scope.prefabContentsRoot;
                    var mesh = root.transform.Find("Visual").GetComponent<MeshFilter>().sharedMesh;
                    if (!mesh || Mathf.Abs(mesh.bounds.size.z-5.672f)>.005f || mesh.bounds.size.x>1.01f)
                        throw new Exception("Check Poseidon mesh binding " + variant);
                    foreach (var ps in root.GetComponentsInChildren<ParticleSystem>(true))
                    {
                        bool booster = ps.name == "fireParticles" && ps.transform.IsChildOf(root.transform.Find("VLS_Booster"));
                        if (!booster && ps.name != "FireParticlesJetStart") continue;
                        var renderer = ps.GetComponent<ParticleSystemRenderer>();
                        if (!booster && ps.transform.parent != root.transform)
                        {
                            renderer.enabled = false;
                            continue;
                        }
                        EditorUtility.CopySerialized(source,ps);
                        ps.transform.localPosition = booster ? Vector3.zero : Vector3.back * 2.5f;
                        ps.transform.localRotation = booster ? Quaternion.identity : Quaternion.Euler(0,180,0);
                        var main = ps.main;
                        main.startSize3D = true;
                        main.startSizeX = main.startSizeY = booster ? 1.12f : .71f;
                        main.startSizeZ = booster ? 2.15f : .71f;
                        main.loop = true;
                        renderer.renderMode = ParticleSystemRenderMode.Mesh;
                        renderer.alignment = ParticleSystemRenderSpace.Local;
                        renderer.mesh = template.mesh;
                        renderer.sharedMaterial = booster ? boost : heat;
                        renderer.SetActiveVertexStreams(new System.Collections.Generic.List<ParticleSystemVertexStream> {
                            ParticleSystemVertexStream.Position, ParticleSystemVertexStream.Normal,
                            ParticleSystemVertexStream.Color, ParticleSystemVertexStream.UV });
                    }
                }
            }
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(Pack + "/Models/PoseidonPod.fbx");
            var podMesh = model.GetComponentInChildren<MeshFilter>().sharedMesh;
            if (!podMesh || podMesh.bounds.size.z < 6.9f) throw new Exception("Pod import axis mismatch");
            var paint = AssetDatabase.LoadAssetAtPath<Material>(Pack + "/Materials/M_R460_Poseidon.mat");
            var podPath = Pack + "/Materials/PoseidonPod.mat";
            var pod = AssetDatabase.LoadAssetAtPath<Material>(podPath);
            if (!pod)
            {
                pod = new Material(paint.shader) { name = "PoseidonPod" };
                AssetDatabase.CreateAsset(pod, podPath);
            }
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(Pack + "/Materials/PoseidonPod.png");
            pod.SetTexture("_BaseMap",texture);
            pod.SetColor("_BaseColor",Color.white);
            pod.SetFloat("_Metallic",.32f);
            pod.SetFloat("_Smoothness",.42f);
            EditorUtility.SetDirty(pod);
            using (var truck = new PrefabUtility.EditPrefabContentsScope(Pack + "/Prefabs/R460_Poseidon_TEL.prefab"))
            {
                var frame = truck.prefabContentsRoot.GetComponentsInChildren<MeshFilter>(true).Single(m => m.name == "TEL");
                frame.sharedMesh = podMesh;
                frame.GetComponent<MeshRenderer>().sharedMaterial = pod;
                var cap=AssetDatabase.LoadAssetAtPath<GameObject>(Pack+"/Models/PoseidonPodCap.fbx")
                    .GetComponentInChildren<MeshFilter>().sharedMesh;
                if (!cap || cap.bounds.size.z>.15f) throw new Exception("Incorrect cap mesh");
                for(int i=1;i<=2;i++)
                {
                    var anchor=frame.transform.Find("launchTransform"+i);
                    if (!anchor) throw new Exception("Missing pod anchor "+i);
                    string name="PodCap_"+i;
                    var lid=frame.transform.Find(name);
                    if (!lid)
                    {
                        lid=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer)).transform;
                        lid.SetParent(frame.transform,false);
                    }
                    lid.gameObject.layer=frame.gameObject.layer;
                    lid.localPosition=anchor.localPosition;
                    lid.localRotation=anchor.localRotation;
                    lid.GetComponent<MeshFilter>().sharedMesh=cap;
                    lid.GetComponent<MeshRenderer>().sharedMaterial=pod;
                }
            }
            AssetDatabase.SaveAssets();
            if (face.GetTexture("_BaseMap") != blades) throw new Exception("Apex disk material lost its texture");
            File.Copy(facePath,Repo+"/UnityAssets/PhantasmsArsenal/Packs/Apex/Materials/"+Path.GetFileName(facePath),true);
            foreach (string file in Directory.EnumerateFiles(Pack,"*",SearchOption.AllDirectories))
            {
                if (!file.Contains("PoseidonPod") && !file.EndsWith("R460_Poseidon_TEL.prefab") && !file.Contains("PoseidonJet") && !file.Contains("PoseidonBoost") && !file.Contains("PoseidonHeat") &&
                    !Path.GetFileName(file).StartsWith("R_460_Poseidon_")) continue;
                File.Copy(file,Repo+"/UnityAssets/PhantasmsArsenal/Packs/Poseidon/"+file.Substring(Pack.Length+1),true);
            }
            File.WriteAllText(result,"ART "+DateTime.UtcNow.ToString("O"));
            var output = Repo + "/verification/poseidon-build";
            Directory.CreateDirectory(output);
            Blueprinter.ModBuilder.Build("PhantasmsArsenal","Phantasm's Arsenal","1.0.0",output);
            File.WriteAllText(result,"OK "+DateTime.UtcNow.ToString("O"));
        }
        catch(Exception e) { File.WriteAllText(result,e.ToString()); Debug.LogException(e); }
    }
}
