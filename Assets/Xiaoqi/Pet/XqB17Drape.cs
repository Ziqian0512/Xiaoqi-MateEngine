using System;
using System.Collections.Generic;
using UnityEngine;

namespace Xiaoqi.Spike
{
    // One cloth sample contains the skirt and all of its attached overlays in pelvis space.
    internal sealed class XqB17Drape
    {
        internal const string FileName = "XiaoqiData/Xiaoqi_StageB17.vrm";
        private readonly SkinnedMeshRenderer cloth;
        private readonly Transform hips, left, leftKnee, right, rightKnee;
        private readonly Vector3 down, front;
        private readonly Transform gravityGuide;
        private readonly XqB17SeatContact frontContact;
        private readonly Vector3 tie;
        private readonly List<Key> descent = new List<Key>(), rise = new List<Key>(), tail = new List<Key>();
        private readonly float[] desired, applied;
        private bool rising, wasSeated, leavingSeat;
        private float turningPoint, elapsed, phaseTime, seatPitch;

        private struct Key
        {
            internal float at;
            internal int slot;
            internal Key(float at, int slot) { this.at = at; this.slot = slot; }
        }

        internal static XqB17Drape Bind(Animator animator)
        {
            if (!animator || !animator.isHuman) return null;
            foreach (var r in animator.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (!r.sharedMesh || r.sharedMesh.blendShapeCount == 0 ||
                    !r.sharedMesh.GetBlendShapeName(0).StartsWith("B17_D_", StringComparison.Ordinal)) continue;
                var drape = new XqB17Drape(animator, r);
                if (drape.descent.Count < 2 || drape.rise.Count < 2 || drape.tail.Count < 2) return null;
                Debug.Log("XQ_B17 bound descent=" + drape.descent.Count + " rise=" + drape.rise.Count + " tail=" + drape.tail.Count);
                return drape;
            }
            return null;
        }

        private XqB17Drape(Animator a, SkinnedMeshRenderer r)
        {
            cloth = r;
            hips = a.GetBoneTransform(HumanBodyBones.Hips);
            left = a.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
            right = a.GetBoneTransform(HumanBodyBones.RightUpperLeg);
            leftKnee = a.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
            rightKnee = a.GetBoneTransform(HumanBodyBones.RightLowerLeg);
            var index = Array.IndexOf(r.bones, hips);
            var bind = r.sharedMesh.bindposes[index];
            gravityGuide=Array.Find(r.bones,b=>b && b.name=="B17_TrainGravity");
            if(gravityGuide)
            {
                var materials=r.sharedMaterials;
                int buckle=Array.FindIndex(materials,m=>m && m.name.StartsWith("Bow | small champagne button",StringComparison.Ordinal));
                if(buckle>=0)
                {
                    var corners=r.sharedMesh.GetTriangles(buckle);
                    var vertices=r.sharedMesh.vertices;
                    Vector3 sum=Vector3.zero;
                    foreach(int corner in corners) sum+=vertices[corner];
                    tie=bind.MultiplyPoint3x4(sum/Mathf.Max(1,corners.Length));
                }
            }
            foreach(var accessory in a.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                if(accessory.name.Contains("Mary Jane"))
                {
                    accessory.updateWhenOffscreen=true;
                }
            down = bind.MultiplyVector(Vector3.down).normalized;
            front = bind.MultiplyVector(Vector3.forward).normalized;
            desired = new float[r.sharedMesh.blendShapeCount];
            applied = new float[desired.Length];
            for (int i = 0; i < desired.Length; i++)
            {
                var parts = r.sharedMesh.GetBlendShapeName(i).Split('_');
                if (parts.Length != 3 || parts[0] != "B17" || !int.TryParse(parts[2], out var value)) continue;
                var keys = parts[1] == "D" ? descent : parts[1] == "U" ? rise : tail;
                keys.Add(new Key(value * .1f, i));
            }
            foreach (var list in new[] { descent, rise, tail }) list.Sort((x,y) => x.at.CompareTo(y.at));
            r.updateWhenOffscreen = true;
            var surface = Array.Find(a.GetComponentsInChildren<SkinnedMeshRenderer>(true), b => b.name=="ALBodyM");
            if (surface && left && leftKnee && r.sharedMesh.isReadable && surface.sharedMesh.isReadable)
                frontContact = new XqB17SeatContact(r,surface,Vector3.Distance(left.position,leftKnee.position)/.295f);
        }

        private float Angle(Transform thigh, Transform knee)
        {
            var v = hips.InverseTransformDirection(knee.position - thigh.position);
            return Mathf.Atan2(Vector3.Dot(v, front), Vector3.Dot(v, down)) * Mathf.Rad2Deg;
        }

        private void Sample(List<Key> keys, float t)
        {
            if (t <= keys[0].at) { desired[keys[0].slot] = 100; return; }
            for (int i=1; i<keys.Count; i++)
            {
                if (t > keys[i].at) continue;
                float w = Mathf.InverseLerp(keys[i-1].at, keys[i].at, t);
                desired[keys[i-1].slot] = 100 * (1 - w);
                desired[keys[i].slot] = 100 * w;
                return;
            }
            desired[keys[keys.Count-1].slot] = 100;
        }

        internal void Apply(bool seated)
        {
            if (!cloth) return;
            if(gravityGuide)
            {
                var up=hips.TransformDirection(-down).normalized;
                float tilt=Vector3.Angle(up,Vector3.up);
                var correct=Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(up,Vector3.up),
                    Mathf.SmoothStep(0,1,Mathf.InverseLerp(8,45,tilt)));
                var pivot=hips.TransformPoint(tie);
                gravityGuide.SetPositionAndRotation(pivot+correct*(hips.position-pivot),correct*hips.rotation);
            }
            float l = Angle(left,leftKnee), r = Angle(right,rightKnee);
            float pitch = Mathf.Max(0, seated ? (l+r)*.5f : Mathf.Min(l,r));
            float dt = Time.deltaTime;
            if (seated != wasSeated)
            {
                phaseTime=0; elapsed=0; leavingSeat=!seated; rising=!seated;
                if (seated) seatPitch=0;
                wasSeated=seated;
            }
            phaseTime+=dt;
            if (seated)
            {
                // Native seated idle loops rock the thighs; sitting remains one descent and settlement.
                float settle=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.35f,1.5f,phaseTime));
                seatPitch=Mathf.Max(seatPitch,Mathf.Lerp(pitch,descent[descent.Count-1].at,settle));
                pitch=seatPitch;
            }
            else if (leavingSeat)
            {
                // On release, carry tension away from the waist even if the stand transition
                // briefly plays a dragging pose and bends the legs again.
                seatPitch=Mathf.Min(seatPitch,Mathf.Lerp(pitch,0,Mathf.Clamp01(phaseTime/1.8f)));
                pitch=seatPitch;
                if (elapsed>tail[tail.Count-1].at+.1f)
                { leavingSeat=false; rising=false; turningPoint=0; pitch=0; }
            }
            else if (rising)
            {
                turningPoint = Mathf.Min(turningPoint,pitch);
                if (pitch > turningPoint + 5) { rising=false; turningPoint=pitch; }
            }
            else
            {
                turningPoint = Mathf.Max(turningPoint,pitch);
                if (pitch < turningPoint - 4) { rising=true; turningPoint=pitch; }
            }
            Array.Clear(desired,0,desired.Length);
            if (rising && pitch <= rise[0].at + .6f)
            {
                elapsed += dt;
                Sample(tail,elapsed);
            }
            else
            {
                elapsed=0;
                Sample(rising ? rise : descent,pitch);
            }
            float response = 1 - Mathf.Exp(-dt*24);
            for (int i=0; i<applied.Length; i++)
            {
                if (applied[i]==desired[i]) continue;
                applied[i] = Mathf.Lerp(applied[i],desired[i],response);
                if (Mathf.Abs(applied[i]-desired[i]) < .08f) applied[i]=desired[i];
                cloth.SetBlendShapeWeight(i,applied[i]);
            }
            var heading=Vector3.ProjectOnPlane(hips.TransformDirection(front),Vector3.up);
            if (heading.sqrMagnitude>.00001f)
                frontContact?.Apply(seated,(l+r)*.5f,applied,hips.position,heading.normalized,dt);
        }
    }
}
