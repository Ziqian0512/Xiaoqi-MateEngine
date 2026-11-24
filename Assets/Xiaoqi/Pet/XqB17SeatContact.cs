using System;
using System.Collections.Generic;
using UnityEngine;

namespace Xiaoqi.Spike
{
    // Fit the seated apron to the two posed thighs in the horizontal plane.
    // The waistband and the train are outside the fitted material set.
    internal sealed class XqB17SeatContact
    {
        private readonly Mesh skirt;
        private readonly Vector3[] rest, output, fitted;
        private readonly int[] indices;
        private readonly BoneWeight[] skin, bodySkin;
        private readonly float[] influence, spacing;
        private readonly Vector3[][] shapes;
        private readonly Transform[] bones, bodyBones;
        private readonly Matrix4x4[] bind, bodyBind, matrices, bodyMatrices;
        private readonly Vector3[] bodyRest, bodyPoints;
        private readonly int[] bodyTriangles;
        private float strength;
        private readonly float scale;

        private const int Width = 81, Depth = 101;
        private const float Cell = .009f, X0 = -.36f, Z0 = -.36f;
        private readonly float[] surface = new float[Width*Depth];
        private readonly float[] extended = new float[Width*Depth];

        internal XqB17SeatContact(SkinnedMeshRenderer garment, SkinnedMeshRenderer body, float metres)
        {
            scale = metres;
            skirt = garment.sharedMesh;
            rest = skirt.vertices;
            output = (Vector3[])rest.Clone();
            bones = garment.bones; bind = skirt.bindposes; matrices = new Matrix4x4[bones.Length];
            var allWeights = skirt.boneWeights;
            var ids = new List<int>();
            var strengths = new List<float>();
            var offsets = new List<float>();
            var used = new HashSet<int>();
            var materials = garment.sharedMaterials;
            for (int slot=0;slot<materials.Length;slot++)
            {
                string name = materials[slot] ? materials[slot].name : "";
                if (!name.StartsWith("Black skirt |",StringComparison.Ordinal) &&
                    !name.StartsWith("Ivory chiffon.00",StringComparison.Ordinal)) continue;
                foreach (int i in skirt.GetTriangles(slot))
                {
                    if (!used.Add(i)) continue;
                    var v = rest[i];
                    float w = Ramp((.743f-v.y)/.085f) * Ramp((v.z+.060f)/.065f);
                    if (w<.001f) continue;
                    ids.Add(i); strengths.Add(w);
                    offsets.Add(name.StartsWith("Black skirt |",StringComparison.Ordinal) ? .004f :
                        name.StartsWith("Ivory chiffon.001",StringComparison.Ordinal) ? .011f : .015f);
                }
            }
            indices = ids.ToArray(); influence = strengths.ToArray(); spacing=offsets.ToArray();
            skin = Array.ConvertAll(indices,i=>allWeights[i]);
            fitted = new Vector3[indices.Length];
            shapes = new Vector3[skirt.blendShapeCount][];
            var deltas = new Vector3[rest.Length];
            for(int i=0;i<shapes.Length;i++)
            {
                skirt.GetBlendShapeFrameVertices(i,0,deltas,null,null);
                shapes[i] = Array.ConvertAll(indices,index=>deltas[index]);
            }
            var bm = body.sharedMesh;
            var verts = bm.vertices; var weights = bm.boneWeights;
            var mapped = new Dictionary<int,int>();
            var tri = new List<int>();
            var triangles = bm.triangles;
            for(int i=0;i<triangles.Length;i+=3)
            {
                var centre = (verts[triangles[i]]+verts[triangles[i+1]]+verts[triangles[i+2]])/3;
                if (centre.y<.34f || centre.y>.675f || Mathf.Abs(centre.x)>.16f) continue;
                for(int j=0;j<3;j++)
                {
                    int id=triangles[i+j];
                    if (!mapped.TryGetValue(id,out var index)) mapped.Add(id,index=mapped.Count);
                    tri.Add(index);
                }
            }
            bodyRest=new Vector3[mapped.Count]; bodySkin=new BoneWeight[mapped.Count];
            foreach(var pair in mapped) {bodyRest[pair.Value]=verts[pair.Key];bodySkin[pair.Value]=weights[pair.Key];}
            bodyTriangles=tri.ToArray(); bodyPoints=new Vector3[mapped.Count];
            bodyBones=body.bones; bodyBind=bm.bindposes; bodyMatrices=new Matrix4x4[bodyBones.Length];
        }

        private static float Ramp(float t) => Mathf.SmoothStep(0,1,Mathf.Clamp01(t));

        private static void Matrices(Matrix4x4 frame, Transform[] bones, Matrix4x4[] binds, Matrix4x4[] result)
        {
            for(int i=0;i<bones.Length;i++)
                if (bones[i]) result[i]=frame*bones[i].localToWorldMatrix*binds[i];
        }

        private static Vector3 Point(Vector3 p, BoneWeight w, Matrix4x4[] m)
        {
            var a=m[w.boneIndex0].MultiplyPoint3x4(p)*w.weight0;
            if(w.weight1>0) a+=m[w.boneIndex1].MultiplyPoint3x4(p)*w.weight1;
            if(w.weight2>0) a+=m[w.boneIndex2].MultiplyPoint3x4(p)*w.weight2;
            if(w.weight3>0) a+=m[w.boneIndex3].MultiplyPoint3x4(p)*w.weight3;
            return a;
        }

        private static Vector3 Axis(Vector3 v,BoneWeight w,Matrix4x4[] m)
        {
            var a=m[w.boneIndex0].MultiplyVector(v)*w.weight0;
            if(w.weight1>0) a+=m[w.boneIndex1].MultiplyVector(v)*w.weight1;
            if(w.weight2>0) a+=m[w.boneIndex2].MultiplyVector(v)*w.weight2;
            if(w.weight3>0) a+=m[w.boneIndex3].MultiplyVector(v)*w.weight3;
            return a;
        }

        private void BuildSurface()
        {
            for(int i=0;i<surface.Length;i++) surface[i]=-2f;
            for(int i=0;i<bodyPoints.Length;i++)
                bodyPoints[i]=Point(bodyRest[i],bodySkin[i],bodyMatrices);
            for(int i=0;i<bodyTriangles.Length;i+=3)
            {
                var a=bodyPoints[bodyTriangles[i]];
                var b=bodyPoints[bodyTriangles[i+1]]-a; var c=bodyPoints[bodyTriangles[i+2]]-a;
                float det=b.x*c.z-b.z*c.x;
                if(Mathf.Abs(det)<1e-9f) continue;
                int xMin=Mathf.Max(0,Mathf.CeilToInt((a.x+Mathf.Min(0,Mathf.Min(b.x,c.x))-X0)/Cell));
                int xMax=Mathf.Min(Width-1,Mathf.FloorToInt((a.x+Mathf.Max(0,Mathf.Max(b.x,c.x))-X0)/Cell));
                int zMin=Mathf.Max(0,Mathf.CeilToInt((a.z+Mathf.Min(0,Mathf.Min(b.z,c.z))-Z0)/Cell));
                int zMax=Mathf.Min(Depth-1,Mathf.FloorToInt((a.z+Mathf.Max(0,Mathf.Max(b.z,c.z))-Z0)/Cell));
                for(int z=zMin;z<=zMax;z++) for(int x=xMin;x<=xMax;x++)
                {
                    float dx=X0+x*Cell-a.x, dz=Z0+z*Cell-a.z;
                    float u=(dx*c.z-dz*c.x)/det, v=(dz*b.x-dx*b.z)/det;
                    if(u<0 || v<0 || u+v>1) continue;
                    int k=z*Width+x;
                    surface[k]=Mathf.Max(surface[k],a.y+u*b.y+v*c.y);
                }
            }
            // A fabric bridge across the knees and a smooth continuation past their edges.
            // Limit the downward slope there so the apron doesn't acquire a new hard fold.
            Array.Copy(surface,extended,surface.Length);
            for(int z=0;z<Depth;z++) for(int x=0;x<Width;x++)
            {
                int k=z*Width+x;
                if(x>0) extended[k]=Mathf.Max(extended[k],extended[k-1]-.65f*Cell);
                if(z>0) extended[k]=Mathf.Max(extended[k],extended[k-Width]-.65f*Cell);
            }
            for(int z=Depth-1;z>=0;z--) for(int x=Width-1;x>=0;x--)
            {
                int k=z*Width+x;
                if(x+1<Width) extended[k]=Mathf.Max(extended[k],extended[k+1]-.65f*Cell);
                if(z+1<Depth) extended[k]=Mathf.Max(extended[k],extended[k+Width]-.65f*Cell);
            }
            // Over a thigh, use its own surface. Let the neighbouring raised knee
            // influence only the unsupported gap between the thighs.
            for(int z=1;z<Depth-1;z++) for(int x=1;x<Width-1;x++)
            {
                int k=z*Width+x;
                float low=Mathf.Min(Mathf.Min(surface[k-1],surface[k+1]),Mathf.Min(surface[k-Width],surface[k+Width]));
                if (low<-.9f || surface[k]<-.9f) continue;
                float high=Mathf.Max(Mathf.Max(surface[k-1],surface[k+1]),Mathf.Max(surface[k-Width],surface[k+Width]));
                float interior=1-Ramp((high-low-.013f)/.025f);
                extended[k]=Mathf.Lerp(extended[k],Mathf.Min(extended[k],Mathf.Max(high,surface[k])+.002f),interior);
            }
        }

        internal void Apply(bool seated,float thighAngle,float[] applied,Vector3 origin,Vector3 forward,float dt)
        {
            float target=seated ? Ramp((thighAngle-25)/40) : 0;
            if(strength==0 && target==0) return;
            strength=Mathf.Lerp(strength,target,1-Mathf.Exp(-dt*(seated?22:32)));
            if(strength<.001f && target==0)
            {
                strength=0; Array.Copy(rest,output,rest.Length); skirt.vertices=output; return;
            }
            var frame=Matrix4x4.TRS(origin,Quaternion.LookRotation(forward),Vector3.one*scale).inverse;
            Matrices(frame,bones,bind,matrices); Matrices(frame,bodyBones,bodyBind,bodyMatrices);
            BuildSurface();
            for(int i=0;i<indices.Length;i++) fitted[i]=rest[indices[i]];
            for(int slot=0;slot<applied.Length;slot++)
            {
                float w=.01f*applied[slot];
                if(w<.001f) continue;
                for(int i=0;i<indices.Length;i++) fitted[i]+=shapes[slot][i]*w;
            }
            for(int i=0;i<indices.Length;i++)
            {
                int id=indices[i]; var bw=skin[i]; var p=Point(fitted[i],bw,matrices);
                float col=Mathf.Clamp((p.x-X0)/Cell,0,Width-1.001f);
                float row=Mathf.Clamp((p.z-Z0)/Cell,0,Depth-1.001f);
                int x=(int)col,z=(int)row,k=z*Width+x;
                float h=Mathf.Lerp(Mathf.Lerp(extended[k],extended[k+1],col-x),
                    Mathf.Lerp(extended[k+Width],extended[k+Width+1],col-x),row-z);
                float gap=h+spacing[i]-p.y;
                float dy=Mathf.Clamp(gap,-.11f,.04f)*strength*influence[i];
                // Invert just the vertical column of the weighted skin transform.
                var vx=Axis(Vector3.right,bw,matrices); var vy=Axis(Vector3.up,bw,matrices);
                var vz=Axis(Vector3.forward,bw,matrices);
                var cross=Vector3.Cross(vy,vz); float det=Vector3.Dot(vx,cross);
                if(Mathf.Abs(det)>.05f)
                    output[id]=rest[id]+new Vector3(cross.y,Vector3.Cross(vz,vx).y,Vector3.Cross(vx,vy).y)*(dy/det);
            }
            skirt.vertices=output;
        }
    }
}
