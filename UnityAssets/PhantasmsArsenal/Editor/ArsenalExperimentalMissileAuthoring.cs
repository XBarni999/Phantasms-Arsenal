using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

[InitializeOnLoad]
public static class ArsenalExperimentalMissileAuthoring
{
    private const string Mod = "Assets/Blueprinter/Mods/PhantasmsArsenal";
    private const string Stock = "Assets/Blueprinter/_donotship";
    private const string Reference = Mod + "/Packs/HaveDashII";
    private const string Pack = Mod + "/Packs/ExperimentalMissiles";
    private static readonly string Repository = Environment.GetEnvironmentVariable("ARSENAL_REPOSITORY")
        ?? Path.GetFullPath("../Phantasm's Arsenal");
    private const string Title = "Phantasm's Arsenal";

    static ArsenalExperimentalMissileAuthoring() => EditorApplication.update += Poll;

    private static void Poll()
    {
        string request = Repository + "/verification/experimental-missiles.request";
        if (!File.Exists(request) || EditorApplication.isCompiling || EditorApplication.isUpdating ||
            EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        File.Delete(request);
        EditorApplication.delayCall += AuthorAndBuild;
    }

    [MenuItem("Blueprinter/Phantasm's Arsenal/Build experimental missiles")]
    public static void AuthorAndBuild()
    {
        Directory.CreateDirectory(Repository + "/verification");
        string result = Repository + "/verification/experimental-missiles.result";
        try
        {
            Directory.CreateDirectory(Pack + "/Models");
            Directory.CreateDirectory(Pack + "/Materials");
            AssetDatabase.Refresh();
            Author("MPBM", true);
            Author("QAAM", false);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            CopyAssetsToRepository();

            string output = Repository + "/verification/experimental-build";
            Directory.CreateDirectory(output);
            string artifact = output + "/" + Title + "_1.0.0.nobp";
            if (File.Exists(artifact))
                File.Delete(artifact);
            Blueprinter.ModBuilder.Build("PhantasmsArsenal", Title, "1.0.0", output);
            if (!File.Exists(artifact))
                throw new InvalidOperationException("Blueprinter did not write " + artifact);
            File.WriteAllText(result, "OK " + DateTime.UtcNow.ToString("O") + "\n" + artifact);
        }
        catch (Exception error)
        {
            File.WriteAllText(result, error.ToString());
            Debug.LogException(error);
        }
    }

    private static void Author(string name, bool burst)
    {
        string displayName = name;
        string description = burst
            ? "Heavy burst missile with radar guidance against aircraft and optical guidance against surface targets."
            : "Wide-angle infrared missile. Can make one powered reattack after a clean miss.";
        float cost = burst ? 3.2f : 0.95f;
        float mass = burst ? 440f : 105f;
        string flightDonor = burst ? Reference + "/Prefabs/HaveDashII.prefab" : StockPrefab("AAM1");
        string infoDonor = burst
            ? Reference + "/WeaponInfo/WI_HaveDashII.asset"
            : StockAsset("AAM1_info");
        string definitionDonor = burst
            ? Reference + "/Definitions/Def_HaveDashII.asset"
            : StockAsset("AAM1");

        var mesh = ImportModel(name, out var materials);
        var info = CopyAsset<ScriptableObject>(infoDonor, "WI_" + name + ".asset");
        var definition = CopyAsset<ScriptableObject>(definitionDonor, "Def_" + name + ".asset");

        var store = new SerializedObject(info);
        Set(store, "weaponName", displayName);
        Set(store, "shortName", name);
        Set(store, "description", description);
        Set(store, "costPerRound", cost);
        Set(store, "massPerRound", mass);
        Set(store, "targetRequirements.maxRange", burst ? 24000f : 8000f);
        Set(store, "targetRequirements.minRange", burst ? 1600f : 300f);
        Set(store, "targetRequirements.minAlignment", burst ? 32f : 65f);
        Set(store, "targetRequirements.minAltitude", burst ? -10f : 2f);
        Set(store, "effectiveness.antiSurface", burst ? 0.86f : 0f);
        Set(store, "effectiveness.antiAir", burst ? 0.62f : 0.94f);
        Set(store, "effectiveness.antiMissile", 0f);
        Set(store, "fireInterval", burst ? 1.75f : 0.55f);
        Set(store, "visibilityWhenFired", burst ? 6500f : 3000f);
        store.ApplyModifiedPropertiesWithoutUndo();

        var unit = new SerializedObject(definition);
        Set(unit, "jsonKey", name);
        Set(unit, "unitName", displayName);
        Set(unit, "description", description);
        Set(unit, "length", mesh.bounds.size.z);
        Set(unit, "width", mesh.bounds.size.x);
        Set(unit, "height", mesh.bounds.size.y);
        Set(unit, "mass", mass);
        Set(unit, "value", cost);
        Set(unit, "radarSize", burst ? 0.035f : 0.012f);
        Set(unit, "roleIdentity.antiSurface", burst ? 1f : 0f);
        unit.ApplyModifiedPropertiesWithoutUndo();

        var flight = EditPrefab(flightDonor, name, root =>
        {
            ReplaceVisual(root, mesh, materials, burst);
            var missile = ComponentNamed(root, "Missile");
            var identity = new SerializedObject(ComponentNamed(root, "NetworkIdentity"));
            Set(identity, "_prefabHash", burst ? 1603785601 : 1603785602);
            identity.ApplyModifiedPropertiesWithoutUndo();
            var data = new SerializedObject(missile);
            Set(data, "definition", definition);
            Set(data, "info", info);
            Set(data, "mass", mass);
            Set(data, "gLimit", burst ? 23f : 100f);
            Set(data, "maxTurnRate", burst ? 19f : 180f);
            if (burst)
            {
                // Copy the matching native effect family and its gameplay strength together.
                // Do not copy the donor armed state or its other flight properties.
                var donor = new SerializedObject(ComponentNamed(Load<GameObject>(StockPrefab("BallisticMissile1")), "Missile"));
                foreach (string field in new[] { "airEffect", "armorEffect", "terrainEffect", "waterSurfaceEffect", "underwaterEffect" })
                {
                    string path = "warhead." + field;
                    var effect = donor.FindProperty(path).objectReferenceValue;
                    if (!effect) throw new InvalidOperationException("Missing Piledriver " + path);
                    data.FindProperty(path).objectReferenceValue = effect;
                }
                Set(data, "blastYield", donor.FindProperty("blastYield").floatValue);
            }
            else Set(data, "blastYield", 11f);
            Set(data, "pierceDamage", burst ? 170f : 400f);
            SetMotor(data, 0, burst ? 38500f : 22100f, burst ? 2.5f : 8.5f,
                burst ? 56f : 30f, burst ? 580f : 590f);
            if (burst)
                SetMotor(data, 1, 15500f, 10.5f, 53f, 580f);
            data.ApplyModifiedPropertiesWithoutUndo();

            foreach (var particle in root.GetComponentsInChildren<ParticleSystem>(true))
            {
                if (particle.name.IndexOf("fire", StringComparison.OrdinalIgnoreCase) >= 0 &&
                    particle.name.IndexOf("particle", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    if (burst) { AuthorPlume(particle, mesh.bounds.min.z); continue; }
                    var position = particle.transform.localPosition;
                    position.z += mesh.bounds.min.z + (burst ? 1.8f : 1.5f);
                    particle.transform.localPosition = position;
                }
            }
            if (burst)
                AddBurstOptics(root, missile);
            else
            {
                var infrared = new SerializedObject(ComponentNamed(root, "IRSeeker"));
                Set(infrared, "guidanceDelay", 0.18f);
                infrared.ApplyModifiedPropertiesWithoutUndo();
            }
        });

        SetAssetReference(info, "weaponPrefab", flight);
        SetAssetReference(definition, "unitPrefab", flight);
        if (burst)
        {
            AuthorRack(name, "Single", "BallisticMissile1_single", info, mesh, materials, mass, burst);
            AuthorRack(name, "InternalSingle", "AGM_heavy_internal", info, mesh, materials, mass, burst);
            AuthorRack(name, "InternalTwin", "BallisticMissile1_internalx2", info, mesh, materials, mass, burst);
        }
        else
        {
            AuthorRack(name, "Single", "AAM1_single", info, mesh, materials, mass, burst);
            AuthorRack(name, "Twin", "AAM1_double", info, mesh, materials, mass, burst);
            AuthorRack(name, "Triple", "AAM1_triple", info, mesh, materials, mass, burst);
            AuthorRack(name, "InternalSingle", "AAM1_single_internal", info, mesh, materials, mass, burst);
            AuthorRack(name, "InternalTwin", "AAM1_double_internal", info, mesh, materials, mass, burst);
            AuthorRack(name, "InternalTriple", "AAM1_internalx3", info, mesh, materials, mass, burst);
        }
        Debug.Log($"Authored {name}: ${cost:0.00}m, {mesh.bounds.size.z:0.00} m, {mass:0} kg.");
    }

    private static void AuthorRack(string name, string variant, string donor, ScriptableObject info,
        Mesh mesh, Material[] materials, float mass, bool burst)
    {
        string mountName = name + "_" + variant;
        var mount = CopyAsset<ScriptableObject>(StockAsset(donor), "WM_" + mountName + ".asset");
        var mountData = new SerializedObject(mount);
        int ammo = mountData.FindProperty("ammo").intValue;
        bool internalRack = mountData.FindProperty("missileBay").boolValue;
        float rackMass = mountData.FindProperty("emptyMass").floatValue;

        var rack = EditPrefab(StockPrefab(donor), mountName, root =>
        {
            var rounds = root.GetComponentsInChildren<Component>(true)
                .Where(component => component && component.GetType().Name == "MountedMissile").ToArray();
            if (rounds.Length != ammo)
                throw new InvalidOperationException($"{donor}: {rounds.Length} rounds for {ammo} ammo");

            for (int i = 0; i < rounds.Length; i++)
            {
                var round = rounds[i];
                ReplaceVisual(round.gameObject, mesh, materials, burst);
                // Internal MMR-S3 racks use 0.30 m cell spacing. This first QAAM
                // model has integral fins, so only the stored display is narrowed.
                if (internalRack && !burst)
                    round.transform.localScale = Vector3.Scale(round.transform.localScale, new Vector3(0.66f, 1f, 1f));
                round.name = $"{name}_Round_{i + 1}";
                SetAssetReference(round, "info", info);
            }
        });

        Set(mountData, "prefab", rack);
        Set(mountData, "jsonKey", mountName);
        Set(mountData, "mountName", ammo == 1 ? name : $"{name} x{ammo}");
        Set(mountData, "info", info);
        Set(mountData, "mass", mass * ammo + rackMass);
        if (!internalRack)
        {
            Set(mountData, "drag", (burst ? 0.15f : 0.055f) * ammo);
            Set(mountData, "RCS", (burst ? 0.035f : 0.012f) * ammo);
        }
        mountData.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void AddBurstOptics(GameObject root, Component missile)
    {
        var radar = new SerializedObject(ComponentNamed(root, "ARHSeeker"));
        Set(radar, "terminalRange", 7200f);
        Set(radar, "maxTrackingAngle", 56f);
        Set(radar, "proximityFuse", false);
        Set(radar, "loftAmount", 0.25f);
        radar.ApplyModifiedPropertiesWithoutUndo();

        var donor = Load<GameObject>(Mod + "/Packs/Spice1000/Prefabs/SPICE1000.prefab");
        var donorOptical = ComponentNamed(donor, "OpticalSeeker");
        var optical = root.AddComponent(donorOptical.GetType());
        EditorUtility.CopySerialized(donorOptical, optical);
        var settings = new SerializedObject(optical);
        Set(settings, "missile", missile);
        Set(settings, "proximityFuse", false);
        Set(settings, "triggerMissileWarning", false);
        Set(settings, "useDatalink", true);
        Set(settings, "terrainAvoidance", false);
        Set(settings, "loftAmount", 0f);
        Set(settings, "maxTargetSpeed", 58f);
        Set(settings, "searchAngle", 58f);
        settings.ApplyModifiedPropertiesWithoutUndo();
    }

    // The original flight prefab starts and stops each emitter independently.
    // One stationary mesh per stage keeps the jet continuous even at low FPS.
    private static void AuthorPlume(ParticleSystem ps, float tail)
    {
        bool boost = ps.name.IndexOf("Booster", StringComparison.OrdinalIgnoreCase) >= 0;
        string id = boost ? "MPBM_Ignition" : "MPBM_Cruise";
        var shader = Load<Shader>(Pack + "/MPBMPlume.shader");
        if (ShaderUtil.ShaderHasError(shader)) throw new InvalidOperationException("Plume shader failed");
        var mat = new Material(shader) { name = id };
        mat.SetFloat("_Power", boost ? 1.15f : 0.82f);
        var vertices = new Vector3[16];
        var uv = new Vector2[16];
        var triangles = new int[24];
        for (int i = 0; i < 4; i++)
        {
            var axis = Quaternion.AngleAxis(i * 60f, Vector3.forward) * Vector3.right;
            for (int j = 0; j < 4; j++)
            {
                int u = j / 2, v = j % 2;
                vertices[4*i+j] = i == 3
                    ? new Vector3(u-.5f, v-.5f, .015f) * .86f
                    : axis * ((v-.5f)*(boost ? 1.15f : .94f)) + Vector3.forward * (u*(boost ? 4.3f : 2.65f));
                uv[4*i+j] = new Vector2(i == 3 ? 2+u : u, v);
            }
            int k = 0;
            foreach (int n in new[] {0,1,2,2,1,3}) triangles[6*i+k++] = 4*i+n;
        }
        var mesh = new Mesh { name = id, vertices = vertices, uv = uv, triangles = triangles };
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.transform.localPosition = new Vector3(0,0,tail);
        ps.transform.localRotation = Quaternion.Euler(0,180,0);
        ps.transform.localScale = Vector3.one;
        var main = ps.main;
        main.loop = true;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.startDelay = 0;
        main.startSpeed = 0;
        main.startRotation3D = main.startSize3D = false;
        main.startSize = 1;
        main.startRotation = 0;
        main.startColor = Color.white;
        main.gravityModifier = 0;
        main.maxParticles = 1;
        main.startLifetime = .065f;
        var shape = ps.shape; shape.enabled = false;
        var noise = ps.noise; noise.enabled = false;
        var velocity = ps.velocityOverLifetime; velocity.enabled = false;
        var size = ps.sizeOverLifetime; size.enabled = false;
        var color = ps.colorOverLifetime; color.enabled = false;
        var rot = ps.rotationOverLifetime; rot.enabled = false;
        var sheet = ps.textureSheetAnimation; sheet.enabled = false;
        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = 120;
        emission.rateOverDistance = 0;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0, (short)1) });
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Mesh;
        renderer.alignment = ParticleSystemRenderSpace.Local;
        renderer.mesh = SaveAsset(mesh, Pack + "/Models/" + id + ".asset");
        renderer.sharedMaterial = SaveAsset(mat, Pack + "/Materials/" + id + ".mat");
        renderer.SetActiveVertexStreams(new System.Collections.Generic.List<ParticleSystemVertexStream> {
            ParticleSystemVertexStream.Position, ParticleSystemVertexStream.Normal,
            ParticleSystemVertexStream.Color, ParticleSystemVertexStream.UV });
    }

    private static Mesh ImportModel(string name, out Material[] materials)
    {
        string modelPath = Pack + "/Models/" + name + "_Prototype.fbx";
        string texturePath = Pack + "/Models/" + name + "_BaseColor.png";
        File.Copy(Repository + "/Art/MissilePrototypes/" + name + "_Prototype.fbx", modelPath, true);
        File.Copy(Repository + "/Art/MissilePrototypes/" + name + "_BaseColor.png", texturePath, true);
        AssetDatabase.ImportAsset(modelPath, ImportAssetOptions.ForceSynchronousImport);
        AssetDatabase.ImportAsset(texturePath, ImportAssetOptions.ForceSynchronousImport);
        var importer = (ModelImporter)AssetImporter.GetAtPath(modelPath);
        importer.isReadable = true;
        importer.SaveAndReimport();

        var model = Load<GameObject>(modelPath);
        var source = model.GetComponentInChildren<MeshFilter>();
        var mesh = Object.Instantiate(source.sharedMesh);
        var vertices = mesh.vertices;
        var normals = mesh.normals;
        var tangents = mesh.tangents;
        var matrix = source.transform.localToWorldMatrix;
        var points = vertices.Select(matrix.MultiplyPoint3x4).ToArray();
        float lowest = points.Min(point => point.z);
        float highest = points.Max(point => point.z);
        if (highest - lowest < 2.9f || highest - lowest > 4.7f)
            throw new InvalidOperationException("Unexpected model scale or flight axis: " + modelPath);
        float fore = RadialWidth(points, lowest, highest, true);
        float aft = RadialWidth(points, lowest, highest, false);
        if (fore > aft)
            matrix = Matrix4x4.Rotate(Quaternion.Euler(0f, 180f, 0f)) * matrix;

        for (int i = 0; i < vertices.Length; i++)
        {
            vertices[i] = matrix.MultiplyPoint3x4(vertices[i]);
            if (i < normals.Length)
                normals[i] = matrix.MultiplyVector(normals[i]).normalized;
            if (i < tangents.Length)
            {
                var tangent = matrix.MultiplyVector(tangents[i]).normalized;
                tangents[i] = new Vector4(tangent.x, tangent.y, tangent.z, tangents[i].w);
            }
        }
        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.tangents = tangents;
        mesh.RecalculateBounds();
        mesh.name = name + "_Airframe";
        mesh = SaveAsset(mesh, Pack + "/Models/" + mesh.name + ".asset");
        var template = Load<Material>(Reference + "/Materials/HaveDashII.mat");
        var texture = Load<Texture2D>(texturePath);
        var imported = source.GetComponent<MeshRenderer>().sharedMaterials;
        materials = new Material[imported.Length];
        for (int i = 0; i < imported.Length; i++)
        {
            var original = imported[i];
            var material = new Material(template.shader) { name = name + "_" + i };
            bool paint = original.name.IndexOf("airframe", StringComparison.OrdinalIgnoreCase) >= 0;
            material.SetColor("_BaseColor", paint ? Color.white : original.color);
            material.SetTexture("_BaseMap", paint ? texture : null);
            material.SetFloat("_Metallic", name == "MPBM" ? 0.48f : 0.17f);
            material.SetFloat("_Smoothness", name == "MPBM" ? 0.55f : 0.35f);
            materials[i] = SaveAsset(material, Pack + "/Materials/" + material.name + ".mat");
        }
        return mesh;
    }

    private static float RadialWidth(Vector3[] vertices, float low, float high, bool front)
    {
        float margin = 0.08f;
        return vertices.Where(vertex => front ? vertex.z > high - margin : vertex.z < low + margin)
            .Max(vertex => new Vector2(vertex.x, vertex.y).sqrMagnitude);
    }

    private static void ReplaceVisual(GameObject root, Mesh mesh, Material[] materials, bool burst)
    {
        root.GetComponent<MeshFilter>().sharedMesh = mesh;
        root.GetComponent<MeshRenderer>().sharedMaterials = materials;
        var collider = root.GetComponent<CapsuleCollider>();
        if (collider)
        {
            collider.direction = 2;
            collider.height = mesh.bounds.size.z;
            collider.radius = burst ? 0.35f : 0.128f;
            collider.center = mesh.bounds.center;
        }
    }

    private static void SetMotor(SerializedObject data, int index, float thrust, float time, float fuel, float topSpeed)
    {
        string path = $"motors.Array.data[{index}].";
        Set(data, path + "thrust", thrust);
        Set(data, path + "burnTime", time);
        Set(data, path + "fuelMass", fuel);
        Set(data, path + "topSpeed", topSpeed);
    }

    private static GameObject EditPrefab(string donor, string name, Action<GameObject> modify)
    {
        var root = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(donor));
        try
        {
            PrefabUtility.UnpackPrefabInstance(root, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            root.name = name;
            modify(root);
            return PrefabUtility.SaveAsPrefabAsset(root, Pack + "/" + name + ".prefab");
        }
        finally
        {
            Object.DestroyImmediate(root);
        }
    }

    private static T Load<T>(string path) where T : Object =>
        AssetDatabase.LoadAssetAtPath<T>(path) ?? throw new FileNotFoundException(path);

    private static Component ComponentNamed(GameObject root, string name) =>
        root.GetComponentsInChildren<Component>(true)
            .FirstOrDefault(component => component && component.GetType().Name == name)
        ?? throw new InvalidOperationException($"{root.name} has no {name} component");

    private static T CopyAsset<T>(string donor, string file) where T : Object
    {
        var asset = Object.Instantiate(Load<T>(donor));
        asset.name = Path.GetFileNameWithoutExtension(file);
        return SaveAsset(asset, Pack + "/" + file);
    }

    private static T SaveAsset<T>(T newAsset, string path) where T : Object
    {
        var previous = AssetDatabase.LoadAssetAtPath<T>(path);
        if (!previous)
        {
            AssetDatabase.CreateAsset(newAsset, path);
            return newAsset;
        }
        EditorUtility.CopySerialized(newAsset, previous);
        Object.DestroyImmediate(newAsset);
        return previous;
    }

    private static string StockPrefab(string name) => Stock + "/GameObject/" + name + "_PLACEHOLDER.prefab";
    private static string StockAsset(string name) => Stock + "/MonoBehaviour/" + name + "_PLACEHOLDER.asset";

    private static void SetAssetReference(Object asset, string name, Object value)
    {
        var data = new SerializedObject(asset);
        Set(data, name, value);
        data.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void Set(SerializedObject data, string name, object value)
    {
        var property = data.FindProperty(name) ??
            throw new InvalidOperationException($"{data.targetObject.name} lacks serialized field {name}");
        switch (value)
        {
            case string text: property.stringValue = text; break;
            case float number: property.floatValue = number; break;
            case int integer: property.intValue = integer; break;
            case bool flag: property.boolValue = flag; break;
            case Object asset: property.objectReferenceValue = asset; break;
            default: throw new ArgumentException(name);
        }
    }

    private static void CopyAssetsToRepository()
    {
        string destination = Repository + "/UnityAssets/PhantasmsArsenal/Packs/ExperimentalMissiles";
        foreach (string file in Directory.EnumerateFiles(Pack, "*", SearchOption.AllDirectories))
        {
            string target = Path.Combine(destination, file.Substring(Pack.Length + 1));
            Directory.CreateDirectory(Path.GetDirectoryName(target));
            File.Copy(file, target, true);
        }
        File.Copy(Pack + ".meta", destination + ".meta", true);
    }
}
