using System;
using System.IO;
using UnityEngine;

namespace Xiaoqi.Mode
{
    internal static class XqB17SeatReview
    {
        // Record the actual posed triangles in metre-scale world axes, relative to the pelvis.
        internal static void Capture(string dir, Animator a, SkinnedMeshRenderer cloth, Camera camera,
            RenderTexture target, Texture2D tex, Vector3 look, Vector3 forward, float scale)
        {
            var origin = a.GetBoneTransform(HumanBodyBones.Hips).position;
            var body = Array.Find(a.GetComponentsInChildren<SkinnedMeshRenderer>(), r => r.name == "ALBodyM");
            var skirt = Array.FindIndex(cloth.sharedMaterials, m => m && m.name.StartsWith("Black skirt |", StringComparison.Ordinal));
            if (body && skirt >= 0)
            {
                WriteMesh(Path.Combine(dir, "body.bin"), body, -1, origin, scale);
                WriteMesh(Path.Combine(dir, "skirt.bin"), cloth, skirt, origin, scale);
            }
            var saved = camera.transform.position;
            var rotation = camera.transform.rotation;
            float size = camera.orthographicSize;
            var centre = origin + Vector3.up * .045f * scale;
            camera.orthographicSize = .29f * scale;
            foreach (int angle in new[] {0, 85})
            {
                camera.transform.position = centre + Quaternion.AngleAxis(angle,Vector3.up)*forward*2f*scale;
                camera.transform.LookAt(centre);
                camera.Render();
                var previous = RenderTexture.active;
                RenderTexture.active = target;
                tex.ReadPixels(new Rect(0,0,tex.width,tex.height),0,0);
                tex.Apply(); RenderTexture.active = previous;
                File.WriteAllBytes(Path.Combine(dir, $"seated-{angle}.png"), tex.EncodeToPNG());
            }
            camera.orthographicSize=size;
            camera.transform.SetPositionAndRotation(saved,rotation);
            camera.Render();
        }

        private static void WriteMesh(string path, SkinnedMeshRenderer renderer, int slot, Vector3 origin, float scale)
        {
            var baked = new Mesh();
            renderer.BakeMesh(baked);
            var rest = renderer.sharedMesh.vertices;
            var posed = baked.vertices;
            int[] tris = slot < 0 ? baked.triangles : baked.GetTriangles(slot);
            using (var output = new BinaryWriter(File.Create(path)))
            {
                output.Write(posed.Length); output.Write(tris.Length);
                for (int i=0;i<posed.Length;i++)
                {
                    var p = (renderer.transform.TransformPoint(posed[i])-origin)/scale;
                    output.Write(rest[i].x); output.Write(rest[i].y); output.Write(rest[i].z);
                    output.Write(p.x); output.Write(p.y); output.Write(p.z);
                }
                foreach(int index in tris) output.Write(index);
            }
            UnityEngine.Object.Destroy(baked);
        }
    }
}
