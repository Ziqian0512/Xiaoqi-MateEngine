using System;
using System.Collections;
using System.IO;
using System.Text;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using Xiaoqi.Host;
using Xiaoqi.Mode;

namespace Xiaoqi.UI2
{
    // Opt-in, synthetic text only. Does not save preferences or send messages.
    public sealed class XqJournalLayoutReview : MonoBehaviour
    {
        string _dir;readonly JObject _report=new JObject();int _checks;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot(){var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,"-xq-journal-layout-review");if(i<0||i+1>=args.Length)return;var go=new GameObject("XqJournalLayoutReview");DontDestroyOnLoad(go);var review=go.AddComponent<XqJournalLayoutReview>();review._dir=args[i+1];review.StartCoroutine(review.Run());}
        void Check(string key,bool pass){_report[key]=pass;_checks++;if(!pass)Debug.LogError("XQ_JOURNAL_LAYOUT failed "+key);}
        IEnumerator Run()
        {
            Directory.CreateDirectory(_dir);float end=Time.realtimeSinceStartup+90;
            while((PetHost.I==null||!PetHost.I.Ready||Time.realtimeSinceStartup<10||XqMode.Busy)&&Time.realtimeSinceStartup<end)yield return null;
            if(PetHost.I==null||!PetHost.I.Ready){Check("hostReady",false);Save();yield break;}
            XqMode.Set(XqView.Bench);yield return new WaitForSecondsRealtime(3);
            var text=new StringBuilder("今天的小小记录\n\n");for(int i=1;i<=35;i++)text.Append(i+". 走过安静的校园，把课堂、午饭与晚风慢慢记下来。长句应该按照书页宽度自然换行，读到这里也不会从边框里跑出去。\n\n");text.Append("【全文结束】最后一行也能完整读到。");string body=text.ToString();
            foreach(string entry in new[]{"letter","portrait","diary"})
            {
                XqBenchPanel.SweetReviewAction(entry=="letter"?"nav-now":"nav-journal");yield return new WaitForSecondsRealtime(.4f);
                // A live data response can rebuild hit targets immediately before
                // this frame's layout. Wait for their actual rendered geometry.
                bool opened=false;float until=Time.realtimeSinceStartup+2;
                while(!opened&&Time.realtimeSinceStartup<until){yield return new WaitForEndOfFrame();opened=XqBenchPanel.SweetReviewLongText(entry,body)&&XqBenchPanel.SweetReviewModal();if(!opened)yield return new WaitForSecondsRealtime(.1f);}
                Check(entry+"-entry",opened);if(!opened){Save();yield break;}yield return new WaitForSecondsRealtime(.4f);
                var card=XqBenchPanel.SweetReviewModalBody();var scroll=card.Q<ScrollView>("journal-fulltext");var copy=card.Q<Label>("journal-fulltext-copy");var viewport=scroll.contentViewport;
                Check(entry+"-fullText",copy.text==body&&copy.style.textOverflow.value!=TextOverflow.Ellipsis);
                Check(entry+"-viewportClipped",viewport.style.overflow.value==Overflow.Hidden&&viewport.resolvedStyle.borderTopLeftRadius==0);
                Check(entry+"-viewportInside",card.worldBound.Contains(viewport.worldBound.min+Vector2.one)&&card.worldBound.Contains(viewport.worldBound.max-Vector2.one));
                Check(entry+"-wrappedWidth",copy.worldBound.width<=viewport.worldBound.width+1);
                Check(entry+"-scrollable",scroll.verticalScroller.highValue>500);
                yield return Capture(entry+"-start");
                scroll.verticalScroller.value=scroll.verticalScroller.highValue;yield return new WaitForSecondsRealtime(.3f);
                Check(entry+"-bottomReached",scroll.scrollOffset.y>500&&Mathf.Abs(copy.worldBound.yMax-viewport.worldBound.yMax)<15);
                var hint=card.Q<Label>("sweet-modal-reading-hint");Check(entry+"-footerSeparate",hint.worldBound.yMin>viewport.worldBound.yMax);
                _report[entry+"-geometry"]=new JObject{["characters"]=body.Length,["scrollRange"]=scroll.verticalScroller.highValue,["bottomOffset"]=scroll.scrollOffset.y,["viewportHeight"]=viewport.worldBound.height};
                yield return Capture(entry+"-bottom");XqBenchPanel.SweetReviewCloseModal();
            }
            Check("settings-entry",XqBenchPanel.SweetReviewAction("tools"));yield return new WaitForSecondsRealtime(.3f);
            for(int page=0;page<4;page++)
            {
                Check("settings-tab-"+page,XqSettingsPanel.ReviewActivate(XqSettingsPanel.PageNames[page]));yield return new WaitForSecondsRealtime(.3f);
                Check("settings-transparent-"+page,(float)XqSettingsPanel.Review()["backgroundAlpha"]==0&&XqBenchPanel.SweetReviewSettingsSurface());
                if(page==0||page==3)yield return Capture("settings-"+page);
            }
            Check("settings-return",XqSettingsPanel.ReviewActivate("返回展示  ↗"));yield return new WaitForSecondsRealtime(.2f);Check("display-restored",!XqSettingsPanel.OpenNow&&!XqBenchPanel.SweetReviewSettingsSurface());
            XqExpandedWindow.CaptureDrag(true);Check("drag-capture",XqExpandedWindow.ReviewDragCapture());XqExpandedWindow.CaptureDrag(false);Check("drag-release",!XqExpandedWindow.ReviewDragCapture());
            var original=XqExpandedWindow.DisplayWork;var displays=XqExpandedWindow.ReviewDisplays();_report["displayCount"]=displays.Count;int index=0;
            foreach(var display in displays)
            {
                string key="display-"+index++;XqBenchPanel.ReviewDragDesktop(display.position+Vector2.Scale(display.size,new Vector2(.48f,.45f)),new Vector2(.5f,.5f));yield return new WaitForSecondsRealtime(.6f);
                var window=XqExpandedWindow.Review();_report[key]=window;var client=(JArray)window["client"];
                Check(key+"-origin",Mathf.Abs((float)client[0]-display.x)<2&&Mathf.Abs((float)client[1]-display.y)<2);
                Check(key+"-size",Mathf.Abs((float)client[2]-display.width)<2&&Mathf.Abs((float)client[3]-display.height)<2);
                var before=XqBenchPanel.ReviewStage();XqBenchPanel.ReviewDragDesktop(display.position+Vector2.Scale(display.size,new Vector2(.52f,.55f)),new Vector2(.5f,.5f));yield return new WaitForSecondsRealtime(.3f);var after=XqBenchPanel.ReviewStage();
                Check(key+"-continues",Vector2.Distance(before.position,after.position)>10);Check(key+"-camera",Camera.main==null||Camera.main.rect==new Rect(0,0,1,1));yield return Capture(key);
            }
            XqBenchPanel.ReviewDragDesktop(original.center,new Vector2(.5f,.5f));yield return new WaitForSecondsRealtime(.5f);
            Check("display-return",XqExpandedWindow.DisplayWork==original);
            _report["checks"]=_checks;Save();Debug.Log("XQ_JOURNAL_LAYOUT complete checks="+_checks);Destroy(gameObject);
        }
        void Save(){File.WriteAllText(Path.Combine(_dir,"report.json"),_report.ToString());}
        IEnumerator Capture(string name)
        {
            var settings=XqClosePanel.PickDoc().panelSettings;var old=settings.targetTexture;bool clear=settings.clearColor;var color=settings.colorClearValue;
            var rt=new RenderTexture(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);rt.Create();var previous=RenderTexture.active;RenderTexture.active=rt;GL.Clear(true,true,Color.clear);RenderTexture.active=previous;settings.clearColor=true;settings.colorClearValue=Color.clear;settings.targetTexture=rt;
            yield return null;yield return new WaitForEndOfFrame();previous=RenderTexture.active;RenderTexture.active=rt;var image=new Texture2D(rt.width,rt.height,TextureFormat.RGBA32,false);image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);image.Apply();File.WriteAllBytes(Path.Combine(_dir,name+".png"),image.EncodeToPNG());RenderTexture.active=previous;settings.targetTexture=old;settings.clearColor=clear;settings.colorClearValue=color;Destroy(image);
            yield return null;yield return new WaitForEndOfFrame();rt.Release();Destroy(rt);
        }
    }
}
