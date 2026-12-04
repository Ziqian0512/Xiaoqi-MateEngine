using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class XqIdentityRefreshBuild
{
    public static void VerifyAndBuild()
    {
        foreach(var path in Directory.GetFiles("Assets/Xiaoqi/Resources/SweetNotebook","*.png"))Preserve(path);
        Preserve("Assets/Xiaoqi/Resources/XqMusicCover.png");
        XqCompanionBuild.VerifyAndBuild();
    }
    static void Preserve(string path)
    {
        var importer=AssetImporter.GetAtPath(path) as TextureImporter;if(importer==null)throw new Exception("Missing identity texture "+path);
        importer.textureType=TextureImporterType.Default;importer.textureShape=TextureImporterShape.Texture2D;
        importer.npotScale=TextureImporterNPOTScale.None;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=4096;importer.alphaIsTransparency=true;importer.wrapMode=TextureWrapMode.Clamp;
        var platform=importer.GetPlatformTextureSettings("Standalone");platform.overridden=false;importer.SetPlatformTextureSettings(platform);importer.SaveAndReimport();
        var original=new Texture2D(2,2);ImageConversion.LoadImage(original,File.ReadAllBytes(path));var actual=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if(actual==null)throw new Exception("Missing imported 2D identity texture "+path);
        if(original.width!=actual.width||original.height!=actual.height)throw new Exception("Identity texture changed dimensions "+path);UnityEngine.Object.DestroyImmediate(original);
    }
}
