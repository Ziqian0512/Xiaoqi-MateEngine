using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using Xiaoqi.Host;
using Xiaoqi.Spike;

namespace Xiaoqi.Mode
{
    internal static class XqSailorHemReview
    {
        internal static IEnumerator Run(string dir)
        {
            Directory.CreateDirectory(dir);
            yield return new WaitForSecondsRealtime(6);
            if (!XiaoqiModelFiles.IsSame(XiaoqiRuntime.Config.model_path,XiaoqiModelFiles.Sailor))
                Xiaoqi.UI2.XqSettingsPanel.SelectModelForReview("使用水手服");
            Animator a=null;
            SkinnedMeshRenderer top=null;
            float until=Time.realtimeSinceStartup+60;
            while(!top && Time.realtimeSinceStartup<until)
            {
                a=MeHost.Instance?.Animator;
                if(a) top=Array.Find(a.GetComponentsInChildren<SkinnedMeshRenderer>(), r=>r.name=="Tripo sailor blouse");
                yield return null;
            }
            if(!top) {Application.Quit(3);yield break;}
            yield return new WaitForEndOfFrame();
            // All controlled poses are rendered in a single frame with the native rest
            // transforms reconstructed from the garment bind matrices.
            var bones=top.bones; var bind=top.sharedMesh.bindposes;
            var hips=a.GetBoneTransform(HumanBodyBones.Hips);
            int id=Array.IndexOf(bones,hips);
            var hipMatrix=hips.localToWorldMatrix*bind[id];
            float scale=hipMatrix.MultiplyVector(Vector3.up).magnitude;
            var basis=Matrix4x4.TRS(hips.position,Quaternion.identity,Vector3.one*scale)*
                Matrix4x4.Translate(-bind[id].inverse.MultiplyPoint3x4(Vector3.zero));
            var order=new int[bones.Length];
            for(int i=0;i<order.Length;i++)order[i]=i;
            Array.Sort(order,(i,j)=>Depth(bones[i]).CompareTo(Depth(bones[j])));
            foreach(int i in order)
            {
                if(!bones[i]) continue;
                Matrix4x4 m=basis*bind[i].inverse;
                bones[i].SetPositionAndRotation(m.MultiplyPoint3x4(Vector3.zero),m.rotation);
            }
            var spine=a.GetBoneTransform(HumanBodyBones.Spine); var chest=a.GetBoneTransform(HumanBodyBones.Chest);
            var neutral=spine.localRotation; var rib=chest.localRotation;
            var driver=top.GetComponent<XqSailorHem>();
            var camera=new GameObject("JK hem inspection").AddComponent<Camera>();
            camera.CopyFrom(Camera.main);camera.enabled=false;camera.orthographic=true;
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.30f,.31f,.36f);
            int mask=0;foreach(var r in a.GetComponentsInChildren<Renderer>()) mask|=1<<r.gameObject.layer;
            camera.cullingMask=mask;camera.orthographicSize=.128f*scale;
            var target=new RenderTexture(420,330,24); camera.targetTexture=target;camera.aspect=420f/330;
            var tex=new Texture2D(420,330,TextureFormat.RGB24,false);
            var log=new StringBuilder("pose,front,back,right,left\n");
            var skins=Array.FindAll(a.GetComponentsInChildren<SkinnedMeshRenderer>(),r=>r.enabled && r.sharedMesh);
            int blouse=Array.IndexOf(skins,top);
            var rest=top.sharedMesh.vertices;
            var snapshots=new Mesh[skins.Length];
            for(int i=0;i<skins.Length;i++)
            {
                var obj=new GameObject("Pose snapshot");
                obj.layer=skins[i].gameObject.layer;
                obj.transform.SetParent(skins[i].transform,false);
                snapshots[i]=new Mesh();
                obj.AddComponent<MeshFilter>().sharedMesh=snapshots[i];
                obj.AddComponent<MeshRenderer>().sharedMaterials=skins[i].sharedMaterials;
                skins[i].enabled=false;
            }
            foreach(string pose in new[]{"neutral","bend","side"})
            {
                spine.localRotation=neutral;chest.localRotation=rib;
                Vector3 axis=pose=="side" ? Vector3.forward : Vector3.right;
                if(pose!="neutral")
                {
                    spine.rotation=Quaternion.AngleAxis(pose=="side"?14:19,axis)*spine.rotation;
                    chest.rotation=Quaternion.AngleAxis(pose=="side"?10:13,axis)*chest.rotation;
                }
                if(driver)driver.Evaluate(1);
                // Unity's renderer can reuse its skinned buffer for several camera renders
                // in one frame. Bake the actual posed vertices for each controlled pose.
                for(int i=0;i<skins.Length;i++)
                {
                    skins[i].BakeMesh(snapshots[i]);
                    snapshots[i].RecalculateBounds();
                }
                var points=snapshots[blouse].vertices;
                var centre=Vector3.zero; int count=0;
                for(int i=0;i<rest.Length;i++)
                    if(rest[i].y<.855f && Mathf.Abs(rest[i].x)<.115f)
                    { centre+=top.transform.TransformPoint(points[i]); count++; }
                centre/=Mathf.Max(count,1);
                float span=0;
                for(int i=0;i<points.Length;i++)
                    span=Mathf.Max(span,Vector3.Distance(top.transform.TransformPoint(points[i]),centre));
                float unit=span/.46f;
                centre+=Vector3.up*.012f*unit;
                camera.orthographicSize=.115f*unit;
                camera.nearClipPlane=.005f*unit;camera.farClipPlane=8f*unit;
                camera.useOcclusionCulling=false;
                camera.transform.position=centre+Quaternion.AngleAxis(pose=="bend"?54:15,Vector3.up)*Vector3.forward*unit;
                camera.transform.LookAt(centre); camera.Render();
                var prev=RenderTexture.active;RenderTexture.active=target;
                tex.ReadPixels(new Rect(0,0,420,330),0,0);tex.Apply();RenderTexture.active=prev;
                File.WriteAllBytes(Path.Combine(dir,pose+".png"),tex.EncodeToPNG());
                log.Append(pose);
                foreach(string n in new[]{"Front","Back","Right","Left"})
                {
                    int slot=top.sharedMesh.GetBlendShapeIndex("XqHem_"+n);
                    log.AppendFormat(System.Globalization.CultureInfo.InvariantCulture,",{0:F2}",slot<0?0:top.GetBlendShapeWeight(slot));
                }
                log.AppendLine();
            }
            File.WriteAllText(Path.Combine(dir,"hem.csv"),log.ToString());
            Debug.Log("XQ_JK_HEM review complete driver="+(driver!=null));
            Application.Quit();
        }
        private static int Depth(Transform t)
        {
            int d=0;while(t){d++;t=t.parent;}return d;
        }
    }
}
