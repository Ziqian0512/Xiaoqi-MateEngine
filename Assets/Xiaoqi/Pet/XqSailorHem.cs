using System;
using UnityEngine;

namespace Xiaoqi.Spike
{
    [DefaultExecutionOrder(5110)]
    internal sealed class XqSailorHem : MonoBehaviour
    {
        private SkinnedMeshRenderer top;
        private Transform hips, chest;
        private Matrix4x4 hipBind, chestBind;
        private int[] slots;
        private Vector2 filtered;

        internal static void Attach(Animator animator, SkinnedMeshRenderer renderer)
        {
            var mesh=renderer.sharedMesh;
            var slots=Array.ConvertAll(new[]{"Front","Back","Right","Left"}, n=>mesh.GetBlendShapeIndex("XqHem_"+n));
            if(Array.Exists(slots,i=>i<0) || renderer.GetComponent<XqSailorHem>()) return;
            var hips=animator.GetBoneTransform(HumanBodyBones.Hips);
            var chest=animator.GetBoneTransform(HumanBodyBones.Chest);
            int h=Array.IndexOf(renderer.bones,hips), c=Array.IndexOf(renderer.bones,chest);
            if(h<0 || c<0) return;
            var driver=renderer.gameObject.AddComponent<XqSailorHem>();
            driver.top=renderer; driver.hips=hips; driver.chest=chest;
            driver.hipBind=mesh.bindposes[h]; driver.chestBind=mesh.bindposes[c]; driver.slots=slots;
        }

        private void LateUpdate() => Evaluate(Time.deltaTime);

        internal void Evaluate(float dt)
        {
            if(!top) return;
            var hipSpace=hips.localToWorldMatrix*hipBind;
            var ribUp=(hipSpace.inverse*chest.localToWorldMatrix*chestBind).MultiplyVector(Vector3.up).normalized;
            var gravity=hipSpace.inverse.MultiplyVector(Vector3.down).normalized;
            var bend=Vector2.ClampMagnitude(new Vector2(ribUp.x+.2f*gravity.x,ribUp.z+.2f*gravity.z)/.45f,1);
            filtered=Vector2.Lerp(filtered,bend,1-Mathf.Exp(-dt*16));
            top.SetBlendShapeWeight(slots[0],100*Mathf.Max(0,filtered.y));
            top.SetBlendShapeWeight(slots[1],100*Mathf.Max(0,-filtered.y));
            top.SetBlendShapeWeight(slots[2],100*Mathf.Max(0,filtered.x));
            top.SetBlendShapeWeight(slots[3],100*Mathf.Max(0,-filtered.x));
        }
    }
}
