using UnityEngine;

namespace PhantasmsArsenal
{
    // Visual-only emitters. Share the soft, irregular cloud texture across launches.
    internal static class BurstVisuals
    {
        private static Material cloud;
        private static Material Cloud()
        {
            if (cloud) return cloud;
            var shader = Shader.Find("Sprites/Default") ?? Shader.Find("Particles/Standard Unlit");
            if (!shader) return null;
            const int n = 96;
            var texture = new Texture2D(n, n, TextureFormat.RGBA32, true) {
                name = "MPBM cloud", wrapMode = TextureWrapMode.Clamp
            };
            for (int y = 0; y < n; ++y)
            for (int x = 0; x < n; ++x)
            {
                float u = (x+.5f)/n, v = (y+.5f)/n;
                float noise = .7f*Mathf.PerlinNoise(u*5f,v*5f) + .3f*Mathf.PerlinNoise(u*15f,v*15f);
                float r = new Vector2(u-.5f,v-.5f).magnitude*2f;
                float alpha = Mathf.SmoothStep(0,1, (1f-r)*1.3f + (noise-.5f)*.68f) * Mathf.Clamp01((1-r)*5);
                texture.SetPixel(x,y,new Color(1,1,1,alpha));
            }
            texture.Apply(true,true);
            return cloud = new Material(shader) { mainTexture = texture, name = "MPBM vapour" };
        }

        internal static ParticleSystem Emitter(Transform parent, string name, int capacity)
        {
            var material = Cloud();
            if (!material) return null;
            var go = new GameObject(name);
            go.transform.SetParent(parent,false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.playOnAwake = false;
            main.maxParticles = capacity;
            main.startSpeed = 0;
            main.startRotation = new ParticleSystem.MinMaxCurve(0,Mathf.PI*2);
            main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
            var shape = ps.shape; shape.enabled = false;
            var emission = ps.emission; emission.enabled = false;
            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.maxParticleSize = 1.8f;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            var gradient = new Gradient
            {
                colorKeys = new[] {
                new GradientColorKey(Color.white,0),new GradientColorKey(new Color(.67f,.7f,.74f),1)
                },
                alphaKeys = new[] { new GradientAlphaKey(1,0),new GradientAlphaKey(.72f,.33f),new GradientAlphaKey(0,1) }
            };
            var color = ps.colorOverLifetime; color.enabled = true; color.color = gradient;
            var size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0,.27f,1,1));
            var spin = ps.rotationOverLifetime; spin.enabled = true;
            spin.z = new ParticleSystem.MinMaxCurve(-.85f,.85f);
            ps.Play(false);
            return ps;
        }

    }

    internal sealed class PoseidonExhaust : MonoBehaviour
    {
        private static readonly int Launch = Shader.PropertyToID("_Launch");
        private static readonly int Flow = Shader.PropertyToID("_Flow");
        private float motion, phaseTime;
        private ParticleSystemRenderer boostRenderer;
        private MaterialPropertyBlock properties;
        private ParticleSystem jet, booster, smoke;
        private ParticleSystemRenderer jetRenderer;
        private Missile owner;
        private Vector3 previous;
        private float ignition;
        private bool started, continuous, hasBooster;

        internal void Bind(Missile missile)
        {
            properties = new MaterialPropertyBlock();
            owner = missile;
            foreach (var ps in GetComponentsInChildren<ParticleSystem>(true))
            {
                if (ps.name == "FireParticlesJetStart" && ps.transform.parent == transform)
                {
                    jet = ps;
                    jetRenderer = ps.GetComponent<ParticleSystemRenderer>();
                }
                if (ps.name == "fireParticles") booster = ps;
            }
            hasBooster = booster != null;
            if (hasBooster) boostRenderer = booster.GetComponent<ParticleSystemRenderer>();
        }

        private void LateUpdate()
        {
            if (!owner || owner.disabled || !jet || Time.deltaTime <= 0) return;
            if (booster && !booster.transform.IsChildOf(transform)) booster = null;
            bool boosting = booster && booster.isPlaying;
            if (!started && !boosting && booster) return;
            if (!boosting && !jet.isPlaying) { continuous = false; return; }
            if (!started) { started = true; ignition = Time.time; }
            float elapsed = Time.time - ignition;
            float flare = hasBooster ? 0 : 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.24f, 1.32f, elapsed));
            motion = Mathf.Lerp(motion, Mathf.Clamp01(owner.speed / 360f), 1-Mathf.Exp(-8*Time.deltaTime));
            phaseTime += Time.deltaTime * (.6f + 1.28f*motion);
            var flow = new Vector4(motion,phaseTime,0,0);
            if (boosting && boostRenderer)
            {
                boostRenderer.GetPropertyBlock(properties);
                properties.SetVector(Flow,flow);
                boostRenderer.SetPropertyBlock(properties);
            }
            if (jet.isPlaying && jetRenderer.isVisible)
            {
                jetRenderer.GetPropertyBlock(properties);
                properties.SetVector(Flow,flow);
                properties.SetFloat(Launch, flare);
                jetRenderer.SetPropertyBlock(properties);
            }
            if (!boosting && flare <= 0)
            {
                ReleaseSmoke();
                return;
            }

            if (!smoke) smoke = BurstVisuals.Emitter(Datum.origin,"Poseidon launch smoke",360);
            if (!smoke) return;
            var nozzle = boosting ? booster.transform : jet.transform;
            Vector3 point = smoke.transform.InverseTransformPoint(nozzle.position);
            if (!continuous)
            {
                previous = point;
                if (boosting)
                {
                    for (int i = 0; i < 14; ++i)
                    {
                        float a = i * 2.4f;
                        smoke.Emit(new ParticleSystem.EmitParams {
                            position = point,
                            velocity = new Vector3(Mathf.Sin(a), .25f, Mathf.Cos(a)) * (2 + i % 4),
                            startLifetime = 2.8f,
                            startSize = 10 + i % 5,
                            startColor = new Color(.68f,.60f,.51f,.46f)
                        },1);
                    }
                }
            }
            int steps = Mathf.Clamp(Mathf.CeilToInt(Vector3.Distance(point,previous)/1.7f),1,32);
            Vector3 drift = -transform.forward * 5;
            for (int i=1; i<=steps; i++)
            {
                float phase = elapsed*19 + i*.7f;
                float wave = Mathf.Sin(phase);
                smoke.Emit(new ParticleSystem.EmitParams {
                    position = Vector3.Lerp(previous,point,(float)i/steps),
                    velocity = drift + new Vector3(wave,1.6f,Mathf.Cos(phase)),
                    startLifetime = boosting ? 2.9f : 1.7f,
                    startSize = (boosting ? 13f : 8f) * (1 + .19f*wave),
                    startColor = new Color(.89f,.88f,.85f,boosting ? .66f : .56f*flare)
                },1);
            }
            previous = point;
            continuous = true;
        }

        private void ReleaseSmoke()
        {
            if (!smoke) return;
            smoke.Stop(false,ParticleSystemStopBehavior.StopEmitting);
            Destroy(smoke.gameObject,3f);
            smoke = null;
        }

        private void OnDisable() => ReleaseSmoke();
    }

    internal sealed class BurstExhaust : MonoBehaviour
    {
        private Missile missile;
        private ParticleSystem boost, cruise, trail;
        private Vector3 last;
        private bool continuous;
        private float phase;
        internal void Bind(Missile owner)
        {
            missile = owner;
            phase = (GetInstanceID() & 255)*.21f;
            foreach (var ps in GetComponentsInChildren<ParticleSystem>(true))
            {
                if (ps.name == "FireParticlesBooster") boost = ps;
                if (ps.name == "fireParticlesSustainer") cruise = ps;
            }
        }

        private void LateUpdate()
        {
            if (!missile || missile.disabled || !missile.EngineOn()) { continuous = false; return; }
            var jet = boost && boost.isPlaying ? boost : cruise;
            if (!jet || !jet.isPlaying) { continuous = false; return; }
            float t = missile.timeSinceSpawn;
            float noise = 2*Mathf.PerlinNoise(phase,t*11f)-1;
            float surge = .19f*Mathf.Sin(17*t+phase)+.09f*Mathf.Sin(39*t)+noise*.31f;
            var main = jet.main;
            main.scalingMode = ParticleSystemScalingMode.Local;
            jet.transform.localScale = new Vector3(1+noise*.24f,1-surge*.38f,1+surge);
            jet.transform.localRotation = Quaternion.Euler(noise*3,180+surge*5,17*t+phase);
            if (!trail) trail = BurstVisuals.Emitter(Datum.origin,"MPBM smoke trail",420);
            if (!trail) return;
            var point = trail.transform.InverseTransformPoint(jet.transform.position);
            var delta = point-last;
            // Sample by distance so a low frame rate cannot turn the trail into dots.
            int count = continuous ? Mathf.Clamp(Mathf.CeilToInt(delta.magnitude/3.5f),1,32) : 1;
            if (Time.deltaTime <= 0) return;
            for (int i=1; i<=count; i++)
            {
                trail.Emit(new ParticleSystem.EmitParams {
                    position = Vector3.Lerp(last,point,(float)i/count),
                    velocity = new Vector3(noise,1.2f,surge)*1.7f,
                    startLifetime = jet == boost ? 2.25f : 1.55f,
                    startSize = (jet == boost ? 16 : 12)*(1+surge*.5f),
                    startColor = new Color(.94f,.93f,.9f,jet == boost ? .58f : .36f)
                },1);
            }
            continuous = true;
            last = point;
        }

        private void OnDisable()
        {
            continuous = false;
            if (!trail) return;
            trail.Stop(false,ParticleSystemStopBehavior.StopEmitting);
            Destroy(trail.gameObject,2.4f);
            trail = null;
        }
    }
}
