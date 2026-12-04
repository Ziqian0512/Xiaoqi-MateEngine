using System;
using System.Collections;
using System.IO;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using Xiaoqi.Host;
using Xiaoqi.Mode;

namespace Xiaoqi.UI2
{
    // Explicit opt-in integration review; no microphone, chats, model switching,
    // registry preferences or music controls are invoked.
    public sealed class XqIdentityRefreshReview : MonoBehaviour
    {
        string _dir;JObject _report=new JObject();int _checks;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot(){var a=Environment.GetCommandLineArgs();int i=Array.IndexOf(a,"-xq-refresh-review");if(i<0||i+1>=a.Length)return;var go=new GameObject("XqIdentityRefreshReview");DontDestroyOnLoad(go);var r=go.AddComponent<XqIdentityRefreshReview>();r._dir=a[i+1];r.StartCoroutine(r.Run());}
        void Check(string name,bool pass){_report[name]=pass;_checks++;if(!pass)Debug.LogError("XQ_REFRESH_REVIEW failed "+name);}
        IEnumerator Switch(XqView mode){float end=Time.realtimeSinceStartup+15;while(XqMode.Busy&&Time.realtimeSinceStartup<end)yield return null;XqMode.Set(mode);yield return new WaitForSecondsRealtime(3);}
        IEnumerator Run()
        {
            Directory.CreateDirectory(_dir);float end=Time.realtimeSinceStartup+90;while((PetHost.I==null||!PetHost.I.Ready||Time.realtimeSinceStartup<10)&&Time.realtimeSinceStartup<end)yield return null;
            if(PetHost.I==null||!PetHost.I.Ready){Check("hostReady",false);Save();yield break;}
            yield return Switch(XqView.Pet);
            foreach(var corner in new[]{new Vector2(-750,-480),new Vector2(740,390)})
            {
                string name=corner.x<0?"top-left":"bottom-right";
                XqExpandedWindow.ReviewMove((int)corner.x,(int)corner.y);yield return new WaitForSecondsRealtime(.5f);
                var before=XqExpandedWindow.Review();_report[name+"-pet"]=before;
                yield return Switch(XqView.Close);var close=XqExpandedWindow.Review();_report[name+"-close"]=close;
                var client=(JArray)close["client"];var work=(JArray)close["work"];
                Check(name+"-screenOrigin",Mathf.Abs((int)client[0]-(int)work[0])<=2&&Mathf.Abs((int)client[1]-(int)work[1])<=2);
                Check(name+"-screenSize",Mathf.Abs((int)client[2]-(int)work[2])<=2&&Mathf.Abs((int)client[3]-(int)work[3])<=2);
                Check(name+"-fullCamera",Camera.main==null||Camera.main.rect==new Rect(0,0,1,1));yield return Capture(name+"-close");
                yield return Switch(XqView.Bench);var stage=XqBenchPanel.ReviewStage();_report[name+"-stage"]=RectJson(stage);
                var doc=XqClosePanel.PickDoc();float u=XqPanelXf.UnitsPerPx(doc.rootVisualElement.panel);
                Check(name+"-benchCentered",Mathf.Abs(stage.center.x-Screen.width*u/2)<4*u&&Mathf.Abs(stage.center.y-Screen.height*u/2)<12*u);
                Check(name+"-benchFits",stage.xMin>=-1&&stage.yMin>=-1&&stage.xMax<=Screen.width*u+1&&stage.yMax<=Screen.height*u+1);
                Check(name+"-settingsAction",XqBenchPanel.SweetReviewAction("tools"));yield return new WaitForSecondsRealtime(.6f);
                Check(name+"-settingsEmbedded",XqSettingsPanel.OpenNow&&XqSettingsPanel.Embedded&&XqSettingsPanel.ReviewParent()=="xq-bench-stage");
                var settings=XqSettingsPanel.Review();_report[name+"-settings"]=settings;var sb=(JArray)settings["bounds"];var rect=new Rect((float)sb[0],(float)sb[1],(float)sb[2],(float)sb[3]);
                Check(name+"-settingsInsideBench",stage.Contains(rect.min+Vector2.one)&&stage.Contains(rect.max-Vector2.one));yield return Capture(name+"-settings");
                if(corner.x<0)
                {
                    for(int page=0;page<4;page++)
                    {
                        Check("notebook-tab-"+page,XqSettingsPanel.ReviewActivate(XqSettingsPanel.PageNames[page]));yield return new WaitForSecondsRealtime(.35f);
                        var detail=XqSettingsPanel.Review();Check("notebook-content-"+page,(int)detail["page"]==page&&(bool)detail["clippedViewport"]);yield return Capture("notebook-"+page);
                    }
                    Check("notebook-privacy",XqSettingsPanel.ReviewActivate("安静与隐私"));yield return new WaitForSecondsRealtime(.3f);yield return Capture("notebook-privacy");
                    Check("notebook-privacy-back",XqSettingsPanel.ReviewActivate("‹ 返回本页"));yield return new WaitForSecondsRealtime(.2f);
                    XqSettingsPanel.ReviewOpen(3,"",true);yield return new WaitForSecondsRealtime(.3f);XqSettingsPanel.ReviewScrollBottom();yield return new WaitForSecondsRealtime(.3f);var advanced=XqSettingsPanel.Review();Check("notebook-advanced-scroll",(float)advanced["scrollRange"]>0&&(float)advanced["scrollOffset"]>0);yield return Capture("notebook-advanced");
                }
                Check(name+"-navFromSettings",XqBenchPanel.SweetReviewAction("nav-journal"));yield return new WaitForSecondsRealtime(.5f);Check(name+"-navClosedSettings",!XqSettingsPanel.OpenNow&&XqBenchPanel.SweetReviewAtPage(1));yield return Capture(name+"-journal");
                XqBenchPanel.SweetReviewAction("nav-memory");yield return new WaitForSecondsRealtime(.3f);yield return Capture(name+"-memory");
                var original=XqExpandedWindow.ClientBounds;XqBenchPanel.ReviewDrag(new Vector2(90,-45));yield return new WaitForSecondsRealtime(.3f);var moved=XqBenchPanel.ReviewStage();
                Check(name+"-dragMoved",Vector2.Distance(original.position,XqExpandedWindow.ClientBounds.position)>10);Check(name+"-dragContained",moved.xMin>=-1&&moved.yMin>=-1&&moved.xMax<=Screen.width*u+1&&moved.yMax<=Screen.height*u+1);yield return Capture(name+"-dragged");
                yield return Switch(XqView.Pet);var restored=XqExpandedWindow.Review();_report[name+"-restored"]=restored;Check(name+"-petPositionRestored",JToken.DeepEquals(before["window"],restored["window"]));
            }
            XqExpandedWindow.ReviewMove(0,0);yield return Switch(XqView.Bench);XqBenchPanel.SweetReviewAction("nav-now");yield return new WaitForSecondsRealtime(.3f);yield return Capture("now");
            _report["checks"]=_checks;Save();Debug.Log("XQ_REFRESH_REVIEW complete checks="+_checks);Destroy(gameObject);
        }
        static JArray RectJson(Rect r)=>new JArray(r.x,r.y,r.width,r.height);
        void Save(){File.WriteAllText(Path.Combine(_dir,"report.json"),_report.ToString());}
        IEnumerator Capture(string name)
        {
            var settings=XqClosePanel.PickDoc().panelSettings;var old=settings.targetTexture;bool clear=settings.clearColor;var color=settings.colorClearValue;
            var rt=new RenderTexture(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);rt.Create();var prev=RenderTexture.active;RenderTexture.active=rt;GL.Clear(true,true,Color.clear);RenderTexture.active=prev;settings.clearColor=true;settings.colorClearValue=Color.clear;settings.targetTexture=rt;
            yield return null;yield return new WaitForEndOfFrame();prev=RenderTexture.active;RenderTexture.active=rt;var image=new Texture2D(rt.width,rt.height,TextureFormat.RGBA32,false);image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);image.Apply();File.WriteAllBytes(Path.Combine(_dir,name+"-ui.png"),image.EncodeToPNG());RenderTexture.active=prev;settings.targetTexture=old;settings.clearColor=clear;settings.colorClearValue=color;Destroy(image);
            yield return null;yield return new WaitForEndOfFrame();yield return null;yield return new WaitForEndOfFrame();rt.Release();Destroy(rt);
            yield return new WaitForEndOfFrame();var frame=ScreenCapture.CaptureScreenshotAsTexture();if(frame!=null){File.WriteAllBytes(Path.Combine(_dir,name+"-frame.png"),frame.EncodeToPNG());Destroy(frame);}
        }
    }
}
