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
            yield return ReviewMotion(dir,a,top);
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
            var layers=new MeshRenderer[skins.Length];
            for(int i=0;i<skins.Length;i++)
            {
                var obj=new GameObject("Pose snapshot");
                obj.layer=skins[i].gameObject.layer;
                obj.transform.SetParent(skins[i].transform,false);
                snapshots[i]=new Mesh();
                obj.AddComponent<MeshFilter>().sharedMesh=snapshots[i];
                layers[i]=obj.AddComponent<MeshRenderer>();
                layers[i].sharedMaterials=skins[i].sharedMaterials;
                skins[i].enabled=false;
            }
            foreach(string pose in new[]{"neutral","bend","side","recline"})
            {
                spine.localRotation=neutral;chest.localRotation=rib;
                Vector3 axis=pose=="side" ? Vector3.forward : Vector3.right;
                if(pose!="neutral")
                {
                    float sign=pose=="recline"?-1:1;
                    spine.rotation=Quaternion.AngleAxis(sign*(pose=="side"?14:19),axis)*spine.rotation;
                    chest.rotation=Quaternion.AngleAxis(sign*(pose=="side"?10:13),axis)*chest.rotation;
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
                if(pose=="recline") camera.transform.position-=Vector3.up*.50f*unit;
                camera.transform.LookAt(centre); camera.Render();
                var prev=RenderTexture.active;RenderTexture.active=target;
                tex.ReadPixels(new Rect(0,0,420,330),0,0);tex.Apply();RenderTexture.active=prev;
                File.WriteAllBytes(Path.Combine(dir,pose+".png"),tex.EncodeToPNG());
                for(int i=0;i<skins.Length;i++) layers[i].enabled=i==blouse;
                camera.Render(); RenderTexture.active=target;
                tex.ReadPixels(new Rect(0,0,420,330),0,0);tex.Apply(); RenderTexture.active=prev;
                File.WriteAllBytes(Path.Combine(dir,pose+"-cloth.png"),tex.EncodeToPNG());
                int body=Array.FindIndex(skins,r=>r.name=="ALBodyM");
                if(body>=0)
                {
                    layers[body].enabled=true; camera.Render(); RenderTexture.active=target;
                    tex.ReadPixels(new Rect(0,0,420,330),0,0); tex.Apply(); RenderTexture.active=prev;
                    File.WriteAllBytes(Path.Combine(dir,pose+"-pair.png"),tex.EncodeToPNG());
                    Dump(dir,pose+"-body",skins[body],snapshots[body],basis.inverse);
                    Dump(dir,pose+"-top",top,snapshots[blouse],basis.inverse);
                }
                foreach(var layer in layers) layer.enabled=true;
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
        private static void Dump(string dir,string label,SkinnedMeshRenderer r,Mesh m,Matrix4x4 frame)
        {
            var vertices=m.vertices;
            var transform=frame*r.transform.localToWorldMatrix;
            using(var writer=new BinaryWriter(File.Create(Path.Combine(dir,label+".bin"))))
                foreach(var vertex in vertices)
                {
                    var p=transform.MultiplyPoint3x4(vertex);
                    writer.Write(p.x);writer.Write(p.y);writer.Write(p.z);
                }
            using(var writer=new BinaryWriter(File.Create(Path.Combine(dir,label+"-faces.bin"))))
                foreach(int i in m.triangles)writer.Write(i);
            using(var writer=new BinaryWriter(File.Create(Path.Combine(dir,label+"-rest.bin"))))
                foreach(var p in r.sharedMesh.vertices){writer.Write(p.x);writer.Write(p.y);writer.Write(p.z);}
        }

        private static IEnumerator ReviewMotion(string dir,Animator a,SkinnedMeshRenderer top)
        {
            float deadline=Time.realtimeSinceStartup+40;
            while(Time.realtimeSinceStartup<deadline)
            {
                var initial=a.GetCurrentAnimatorClipInfo(0);
                if(initial.Length>0 && initial[0].clip && !initial[0].clip.name.Contains("INTRO")) break;
                yield return null;
            }
            int oldRate=Time.captureFramerate; Time.captureFramerate=30;
            // Keep A/B camera framing and spring simulation at the same avatar size.
            // This review player exits after capture and never writes the preference.
            var avatar=a.GetComponentInParent<AvatarAnimatorController>();
            float reviewScale=1;
            if(float.TryParse(Environment.GetEnvironmentVariable("XQ_HEM_REVIEW_SCALE"),
                System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,
                out float requestedScale) && requestedScale>=.3f && requestedScale<=2) reviewScale=requestedScale;
            if(avatar)avatar.transform.localScale=Vector3.one*reviewScale;
            bool dense=Environment.GetEnvironmentVariable("XQ_HEM_REVIEW_DENSE")=="1";
            var window=a.GetComponentInChildren<AvatarWindowHandler>(true);
            if(!window)window=a.GetComponentInParent<AvatarWindowHandler>();
            if(window)window.enabled=false;
            var hem=Array.FindAll(top.bones,t=>t && t.name.StartsWith("JK_Drape_"));
            var body=Array.Find(a.GetComponentsInChildren<SkinnedMeshRenderer>(),s=>s.name=="ALBodyM");
            var camera=new GameObject("Recorded motion inspection").AddComponent<Camera>();
            camera.CopyFrom(Camera.main);camera.enabled=false;camera.orthographic=true;
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.30f,.31f,.36f);
            var target=new RenderTexture(420,330,24);camera.targetTexture=target;camera.aspect=420f/330;
            var pixels=new Texture2D(420,330,TextureFormat.RGB24,false);
            var hip=a.GetBoneTransform(HumanBodyBones.Hips);
            int hipIndex=Array.IndexOf(top.bones,hip);
            var mesh=new Mesh();
            var rest=top.sharedMesh.vertices;
            var log=new StringBuilder("frame,clip,hem_bones,max_local_rotation_deg\n");
            var axes=new StringBuilder("frame,down_x,down_y,down_z,clip_time\n");
            for(int f=0;f<120;f++)
            {
                if(f==6)a.SetBool("isDragging",true);
                if(f==12){a.SetFloat("WindowSitIndex",1);a.SetBool("isTaskbarSit",false);a.SetBool("isWindowSit",true);a.SetBool("isDragging",false);}
                if(f==72)a.SetBool("isWindowSit",false);
                yield return new WaitForEndOfFrame();
                float angle=0;
                foreach(var t in hem)angle=Mathf.Max(angle,Quaternion.Angle(Quaternion.identity,t.localRotation));
                var clip=a.GetCurrentAnimatorClipInfo(0);
                log.AppendFormat(System.Globalization.CultureInfo.InvariantCulture,"{0},{1},{2},{3:F3}\n",
                    f,clip.Length>0?clip[0].clip.name:"",hem.Length,angle);
                if(dense || f%8==0 || f==119)
                {
                    if(body)
                    {
                        var frame=hip.localToWorldMatrix*top.sharedMesh.bindposes[hipIndex];
                        var basis=frame.inverse;
                        var down=basis.MultiplyVector(Vector3.down).normalized;
                        axes.AppendFormat(System.Globalization.CultureInfo.InvariantCulture,"{0},{1:R},{2:R},{3:R},{4:R}\n",
                            f,down.x,down.y,down.z,a.GetCurrentAnimatorStateInfo(0).normalizedTime);
                        top.BakeMesh(mesh);Dump(dir,"live"+f+"-top",top,mesh,basis);
                        var posed=mesh.vertices;
                        Vector3 centre=Vector3.zero;int samples=0;
                        for(int v=0;v<rest.Length;v++)
                            if(rest[v].y<.875f && Mathf.Abs(rest[v].x)<.115f)
                            {centre+=top.transform.TransformPoint(posed[v]);samples++;}
                        centre/=Mathf.Max(1,samples);
                        float unit=frame.MultiplyVector(Vector3.up).magnitude;
                        camera.orthographicSize=.15f*unit;
                        camera.nearClipPlane=.005f*unit;camera.farClipPlane=5*unit;
                        var direction=Vector3.ProjectOnPlane(frame.MultiplyVector(Vector3.forward),Vector3.up).normalized;
                        camera.transform.position=centre+(Quaternion.AngleAxis(26,Vector3.up)*direction-.18f*Vector3.up)*unit;
                        camera.transform.LookAt(centre);
                        var previous=RenderTexture.active;camera.Render();RenderTexture.active=target;
                        pixels.ReadPixels(new Rect(0,0,420,330),0,0);pixels.Apply();RenderTexture.active=previous;
                        File.WriteAllBytes(Path.Combine(dir,"live"+f+".png"),pixels.EncodeToPNG());
                        camera.usePhysicalProperties=false;camera.lensShift=Vector2.zero;
                        camera.ResetProjectionMatrix();camera.ResetWorldToCameraMatrix();
                        camera.orthographicSize=.128f*unit;
                        camera.transform.position=centre+Quaternion.AngleAxis(85,Vector3.up)*direction*unit;
                        camera.transform.LookAt(centre);camera.Render();RenderTexture.active=target;
                        pixels.ReadPixels(new Rect(0,0,420,330),0,0);pixels.Apply();RenderTexture.active=previous;
                        File.WriteAllBytes(Path.Combine(dir,"side-live"+f+".png"),pixels.EncodeToPNG());
                        body.BakeMesh(mesh); Dump(dir,"live"+f+"-body",body,mesh,basis);
                    }
                }
            }
            UnityEngine.Object.Destroy(mesh);UnityEngine.Object.Destroy(pixels);
            UnityEngine.Object.Destroy(camera.gameObject);UnityEngine.Object.Destroy(target);
            File.WriteAllText(Path.Combine(dir,"motion.csv"),log.ToString());
            File.WriteAllText(Path.Combine(dir,"gravity.csv"),axes.ToString());
            Time.captureFramerate=oldRate;
        }

        private static int Depth(Transform t)
        {
            int d=0;while(t){d++;t=t.parent;}return d;
        }
    }
}
