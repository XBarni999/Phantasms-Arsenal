using UnityEngine;
using System.Linq;
using Mirage;
namespace CircuitBreaker
{
    public sealed class LocustDispenser : MonoBehaviour
    {
        Missile missile; bool opened, payloadHidden, destructionScheduled; float openedAt,releaseDelay,nextPair,finishedAt,boundAt; int released; Animation animation; WeaponInfo mineInfo;
        const float PairInterval=.08f;
        public void Bind(Missile m){if(!Plugin.InMission||missile==m)return;missile=m;boundAt=Time.time;animation=m.GetComponentInChildren<Animation>(true);releaseDelay=(animation&&animation.clip?animation.clip.length:.77f)+.05f;}
        float Age=>Mathf.Max(missile.timeSinceSpawn,Time.time-boundAt);
        public void Impact(Vector3 normal){if(!Plugin.InMission||!missile||!missile.LocalSim||missile.disabled)return;missile.Arm();missile.Detonate(normal,false,true);}
        public void CheckImpact(){
            if(!Plugin.InMission||!missile||!missile.LocalSim||missile.disabled||!missile.rb||Age<.3f)return;
            Vector3 velocity=missile.rb.linearVelocity;
            foreach(var hit in Physics.RaycastAll(transform.position,velocity.normalized,velocity.magnitude*Time.fixedDeltaTime*1.1f,PhysicsLayers.StaticsMask|PhysicsLayers.ShipsMask,QueryTriggerInteraction.Ignore)){
                if(hit.collider.GetComponentInParent<Unit>()==missile)continue;Impact(hit.normal);return;
            }
        }
        void FixedUpdate(){
            if(!Plugin.InMission||!missile||missile.disabled||!missile.rb||released>=8)return;
            if(Age<.3f)return;
            if(missile.LocalSim&&!missile.IsTangible())missile.SetTangible(true);
            missile.UpdateRadarAlt();float height=Mathf.Max(0,missile.radarAlt);
            if(missile.LocalSim&&(height<=.25f||Age>120)){Impact(Vector3.up);return;}
            if(missile.rb.linearVelocity.y>0)return;
            if(!opened){
                // Start the doors early enough for a fast, high-altitude drop; the mines release
                // near the intended altitude after the entire clip has completed.
                if(!LocustDeploymentRules.ShouldOpen(Age,missile.rb.linearVelocity.y,height,releaseDelay))return;
                opened=true;openedAt=Time.time;nextPair=openedAt+releaseDelay;if(animation)animation.Play();
            }
            if(!missile.LocalSim||Time.time<nextPair)return;
            if(!mineInfo)mineInfo=Resources.FindObjectsOfTypeAll<WeaponInfo>().FirstOrDefault(w=>w.name==(Plugin.Is(missile,"WI_LawnChair")?"WI_ZhdanMine":"WI_LocustMine"));
            if(!mineInfo||!mineInfo.weaponPrefab){Debug.LogError("Locust mine prefab unavailable");released=8;finishedAt=Time.time;return;}
            Vector3 forward=missile.rb.linearVelocity;forward.y=0;forward.Normalize();if(forward.sqrMagnitude<.5f)forward=transform.forward;
            Vector3 right=Vector3.Cross(Vector3.up,forward);
            // 4 longitudinal pairs; ground footprint approx 150 x 40 m at 325 m release.
            for(int pair=0;pair<2;pair++){
                int i=released++;
                float row=i/2;float vy=missile.rb.linearVelocity.y;float t=Mathf.Max(.3f,(vy+Mathf.Sqrt(vy*vy+2*9.81f*height))/9.81f);
                // Keep the broad four-pair footprint while breaking up the two perfectly straight mine lines.
                bool contact = mineInfo.name == "WI_LocustMine";
                float longitudinalJitter=UnityEngine.Random.Range(-9f,9f);
                float lateral = i % 2 == 0 ? -20f : 20f;
                if (contact && (i / 2) % 2 == i % 2) lateral = 0f;
                float lateralJitter = UnityEngine.Random.Range(lateral == 0f ? -2f : -6f, lateral == 0f ? 2f : 6f);
                Vector3 v=missile.rb.linearVelocity+forward*((row-1.5f)*50f+longitudinalJitter)/t+right*(lateral+lateralJitter)/t;
                Vector3 port=transform.TransformPoint(new Vector3(i%2==0?-.13f:.13f,-.32f,-.55f+row*.35f));
                NetworkSceneSingleton<Spawner>.i.SpawnMissile(mineInfo.weaponPrefab,port,Quaternion.identity,v,null,missile);
            }
            nextPair=Time.time+PairInterval;if(released==8)finishedAt=Time.time;
        }
        void Update()
        {
            if (!Plugin.InMission || !opened) return;
            if (!payloadHidden && Time.time - openedAt >= releaseDelay + 3 * PairInterval)
            {
                payloadHidden = true;
                foreach (var t in GetComponentsInChildren<Transform>(true))
                    if (t.name == "CBU_InternalPayloadMines") t.gameObject.SetActive(false);
            }
            if (destructionScheduled || released != 8 || Time.time - finishedAt <= .4f ||
                !missile || !missile.LocalSim || missile.disabled) return;

            destructionScheduled = true;
            missile.Networkdisabled = true;
            Destroy(missile.gameObject, 4);
        }
    }
    public sealed class LocustMine : MonoBehaviour
    {
        const float TriggerRadius = 5f;
        Missile missile; float landedAt,check; Vector3 previous; bool exploded; SphereCollider trigger;
        readonly Collider[] overlaps=new Collider[64];
        public bool Grounded {get;private set;}
        public void Bind(Missile m){if(!Plugin.InMission||missile==m)return;missile=m;previous=transform.position;var a=m.GetComponentInChildren<Animation>(true);if(a)a.Play();}
        void FixedUpdate(){
            if(!Plugin.InMission||!missile||missile.disabled||exploded||!missile.LocalSim)return;
            if(!Grounded&&missile.timeSinceSpawn>Plugin.MineLife.Value+45){Explode();return;}
            if(!Grounded){
                Vector3 step=transform.position-previous;
                if(missile.timeSinceSpawn>.1f && Physics.Raycast(previous+Vector3.up*.2f,step.sqrMagnitude>.001f?step.normalized:Vector3.down,out var hit,step.magnitude+.4f,PhysicsLayers.StaticsMask,QueryTriggerInteraction.Ignore)){
                    transform.position=hit.point+hit.normal*.09f;transform.rotation=Quaternion.FromToRotation(Vector3.up,hit.normal);
                    missile.rb.linearVelocity=Vector3.zero;missile.rb.angularVelocity=Vector3.zero;missile.rb.isKinematic=true;Grounded=true;landedAt=Time.time;
                    trigger=gameObject.AddComponent<SphereCollider>();trigger.radius=TriggerRadius;trigger.isTrigger=true;missile.Arm();
                }
                previous=transform.position;return;
            }
            if(Time.time-landedAt>=Plugin.MineLife.Value){Explode();return;}
            if(Time.time-landedAt<4||Time.time<check)return;check=Time.time+.1f;
            // Poll also catches a vehicle already overlapping at arming time.
            int count=Physics.OverlapSphereNonAlloc(transform.position,TriggerRadius,overlaps,PhysicsLayers.Everything,QueryTriggerInteraction.Ignore);
            for(int i=0;i<count;i++)if(Vehicle(overlaps[i])){Explode();break;}
        }
        bool Vehicle(Collider c){var u=c.GetComponentInParent<Unit>();return u&&!u.disabled&&(u is GroundVehicle||u is Aircraft);}
        void OnTriggerEnter(Collider c){if(Grounded&&Time.time-landedAt>=4&&missile&&missile.LocalSim&&Vehicle(c))Explode();}
        void Explode(){if(exploded)return;exploded=true;missile.Arm();missile.Detonate(Vector3.up,true,true);}
    }
}
