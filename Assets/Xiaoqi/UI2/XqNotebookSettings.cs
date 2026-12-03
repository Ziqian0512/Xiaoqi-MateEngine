using System;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.UIElements;
using Xiaoqi.Host;

namespace Xiaoqi.UI2
{
    public static partial class XqSettingsPanel
    {
        static VisualElement _noteTabs,_noteColumn;
        static NotebookPaper _notePaper;
        sealed class NotebookPaper : VisualElement
        {
            public float Unit=1;
            public NotebookPaper(){pickingMode=PickingMode.Ignore;style.position=Position.Absolute;style.backgroundColor=new Color(1,.996f,.980f);generateVisualContent+=Draw;}
            void Draw(MeshGenerationContext context)
            {
                var p=context.painter2D;float w=contentRect.width,h=contentRect.height;
                p.strokeColor=new Color(.77f,.81f,.91f,.22f);p.lineWidth=.65f*Unit;
                for(float y=32*Unit;y<h;y+=28*Unit){p.BeginPath();p.MoveTo(new Vector2(20*Unit,y));p.LineTo(new Vector2(w-20*Unit,y));p.Stroke();}
                p.strokeColor=new Color(.68f,.68f,.80f,.15f);p.lineWidth=2*Unit;p.BeginPath();p.MoveTo(new Vector2(w/2,18*Unit));p.LineTo(new Vector2(w/2,h-18*Unit));p.Stroke();
            }
        }
        static void NotebookBuild()
        {
            _notePaper=new NotebookPaper{name="preference-notebook-paper"};_card.Insert(0,_notePaper);XqVoiceOverlay.Radius(_notePaper,12*_u);
            _noteTabs=Node(_card,"preference-notebook-tabs");
        }
        static void NotebookHeading(VisualElement parent,string title,string kicker)
        {
            Text(parent,kicker,9,Accent).style.marginBottom=8*_u;
            var label=Text(parent,title,18);label.style.marginBottom=18*_u;label.style.unityFontStyleAndWeight=FontStyle.Bold;
        }
        static void NotebookNote(VisualElement parent,string text)
        {
            var label=Text(parent,text,12,Muted);label.style.marginTop=18*_u;label.style.marginBottom=10*_u;label.style.whiteSpace=WhiteSpace.Normal;
        }
        static void NotebookAdvanced(string title)
        {
            var b=Button(_noteColumn,_advanced?"收起更多选项":"展开"+title,()=>{_advanced=!_advanced;Render();});b.style.marginTop=18*_u;b.style.alignSelf=Align.FlexStart;
        }
        static void NotebookRender()
        {
            Actions.Clear();Drags.Clear();_pressed=null;_drag=null;_side.Clear();_header.Clear();_footer.Clear();_body.Clear();_noteTabs.Clear();_diagnostics=null;_voiceRule=null;_noteColumn=null;
            _side.style.display=DisplayStyle.None;_noteTabs.style.display=DisplayStyle.Flex;_notePaper.style.display=DisplayStyle.Flex;
            Text(_header,"PREFERENCES  /  OUR LITTLE HABITS",9,Accent).style.marginBottom=8*_u;
            _title=Text(_header,_sub=="models"?"今天，想穿哪一件？":_sub=="privacy"?"留一点安静给我们。":_sub=="about"?"关于这份陪伴。":"把陪伴，调成喜欢的样子。",24);_title.style.unityFontStyleAndWeight=FontStyle.Normal;
            var back=Button(_header,"返回展示  ↗",()=>{CloseIfOpen();_swallow=Time.frameCount;});back.style.position=Position.Absolute;back.style.right=0;back.style.top=8*_u;
            _noteTabs.style.flexDirection=FlexDirection.Row;
            for(int i=0;i<4;i++){int page=i;var tab=Button(_noteTabs,PageNames[i],()=>{_page=page;_sub="";_advanced=false;Render();},page==_page);tab.style.width=144*_u;tab.style.height=35*_u;tab.style.marginRight=10*_u;}
            var about=Button(_footer,_sub==""?"关于与许可":"‹ 返回本页",()=>{if(_sub=="")ShowSub("about");else{_sub="";Render();}});about.style.position=Position.Absolute;Rect(about,0,6,112,30);
            var hint=Text(_footer,"这些小习惯，会留在这台电脑。",11,Muted);hint.style.position=Position.Absolute;Rect(hint,142,13,420,22);
            _pagePortrait.style.display=DisplayStyle.Flex;_pageCaption.style.display=DisplayStyle.None;
            if(_sub!="")
            {
                _body.contentContainer.style.flexDirection=FlexDirection.Column;
                _body.contentContainer.style.paddingTop=18*_u;_body.contentContainer.style.paddingLeft=_body.contentContainer.style.paddingRight=28*_u;
                if(_sub=="models"){var method=typeof(XqSettingsPanel).GetMethod("Models",BindingFlags.NonPublic|BindingFlags.Static);if(method!=null)method.Invoke(null,null);else NotebookNote(_body,"当前构建未包含衣装选择页。");}
                else if(_sub=="privacy")Privacy();else About();
                _body.scrollOffset=Vector2.zero;UpdateStatus(true);return;
            }
            _body.contentContainer.style.paddingTop=_body.contentContainer.style.paddingLeft=0;_body.contentContainer.style.paddingRight=6*_u;
            _body.contentContainer.style.flexDirection=FlexDirection.Row;
            var left=new VisualElement{name="notebook-left-page",pickingMode=PickingMode.Ignore};var right=new VisualElement{name="notebook-right-page",pickingMode=PickingMode.Ignore};
            foreach(var page in new[]{left,right}){page.style.flexBasis=0;page.style.flexGrow=1;page.style.minWidth=0;page.style.paddingTop=22*_u;page.style.paddingBottom=25*_u;page.style.paddingLeft=page.style.paddingRight=28*_u;_body.Add(page);}
            if(_page==0)NotebookTogether(left,right);else if(_page==1)NotebookVoice(left,right);else if(_page==2)NotebookDesktop(left,right);else NotebookMaintenance(left,right);
            _noteColumn=null;_body.scrollOffset=Vector2.zero;UpdateStatus(true);
        }
        static void NotebookTogether(VisualElement left,VisualElement right)
        {
            var c=Cfg;_noteColumn=left;NotebookHeading(left,"眼神，和小小回应","01 / A LITTLE CLOSER");
            Toggle("看向鼠标","让目光轻轻跟着你",c.look_at_mouse,v=>{c.look_at_mouse=v;XqSettingsApply.SetLookAtMouse(v);HostSave();});
            Toggle("双击摸摸头","轻轻两下，就当是打招呼",c.pat_double,v=>{c.pat_double=v;XqSettingsApply.SetPatDouble(v);});
            NotebookAdvanced("眼神参数");if(_advanced)SliderRow("看向的力度",0,1,c.look_strength,v=>{c.look_strength=v;XqSettingsApply.SetLookStrength(v);},HostSave,v=>Mathf.RoundToInt(v*100)+"%");
            NotebookNote(left,"不必一直说话，\n偶尔对上目光，也是在陪伴。");
            _noteColumn=right;NotebookHeading(right,"一起待着的方式","02 / SIDE BY SIDE");
            Toggle("坐在窗口边","窗口合适时，就在旁边陪你",c.window_sit,v=>{c.window_sit=v;XqSettingsApply.SetWindowSit(v);});
            Toggle("听到音乐时跳舞","跟随系统检测到的音乐活动",c.dance_on_music,v=>{c.dance_on_music=v;XqSettingsApply.SetDancing(v);HostSave();});
            if(_advanced){int[] mins={0,1,3,5,10};Choice("闲置休息",new[]{"关闭","1 分钟","3 分钟","5 分钟","10 分钟"},Mathf.Max(0,Array.IndexOf(mins,c.idle_sleep_min)),i=>{c.idle_sleep_min=mins[i];XqSettingsApply.SetIdleSleep(mins[i]);});Toggle("随心情变化表情","手动摸头仍可独立回应",c.emotion_line,v=>c.emotion_line=v);}
            NotebookNote(right,"闲置休息只影响桌面动作，\n不会改动小祈在云端的作息。");
        }
        static void NotebookVoice(VisualElement left,VisualElement right)
        {
            _noteColumn=left;NotebookHeading(left,"说给小祈听","01 / I'M LISTENING");
            var key=Text(left,"Ctrl + N",28,Accent);key.style.marginBottom=13*_u;NotebookNote(left,"全局按住说话，松开发送。\nEsc 取消这一段录音。\n桌宠模式只通过这组快捷键输入。");
            var rules=Text(left,"3 条对话   /   8 秒留白",18,Ink);rules.style.marginTop=24*_u;
            NotebookNote(left,"新消息靠近小祈，旧消息轻轻往上。\n长句完整换行，交谈结束八秒后隐去。");
            _noteColumn=right;NotebookHeading(right,"声音的距离","02 / SOFTLY, WITH YOU");
            Toggle("静音小祈","保留文字，不影响音乐播放器",Cfg.muted,XqSettingsApply.SetMuted);
            SliderRow("小祈的音量",0,1,Cfg.volume,XqSettingsApply.SetVolume,()=>XqSettingsApply.CommitVolume(Cfg.volume),v=>Mathf.RoundToInt(v*100)+"%");
            _voiceRule=Text(right,XqConsoleVoicePolicy.Summary,12,Accent);_voiceRule.style.marginTop=20*_u;
            NotebookNote(right,"近景直接回应会发声；桌宠读取控制台概率。\n静音、勿扰与办公隐私优先，文字照常保留。");
        }
        static void NotebookDesktop(VisualElement left,VisualElement right)
        {
            var h=PetHost.I;var c=Cfg;_noteColumn=left;NotebookHeading(left,"留一个舒服的位置","01 / ON YOUR DESKTOP");
            SliderRow("桌宠大小",.5f,2,h?.Size??1,v=>{if(h!=null)h.Size=v;},HostSave,v=>v.ToString("0.00")+" ×");
            Toggle("保持置顶","在普通窗口前面陪你",h?.Topmost??c.topmost,v=>{c.topmost=v;if(h!=null)h.Topmost=v;HostSave();});
            Toggle("全屏应用时让开","游戏、演示全屏时暂时隐藏",c.hide_on_fullscreen,v=>c.hide_on_fullscreen=v);
            _noteColumn=right;NotebookHeading(right,"把日常放轻一点","02 / MAKE ROOM FOR LIFE");
            Choice("小祈外出时",new[]{"仍然显示","暂时隐藏"},c.pet_when_out=="hide"?1:0,i=>c.pet_when_out=i==1?"hide":"show");
            NotebookAdvanced("显示与性能");if(_advanced){Toggle("随系统启动","仅影响这台电脑",h?.StartWithWindows??false,v=>{if(h!=null)h.StartWithWindows=v;HostSave();});Choice("画质",new[]{"低","中","高"},Mathf.Clamp(h?.Quality??1,0,2),i=>{if(h!=null)h.Quality=i;HostSave();});int[] fps={30,60,90,144};Choice("帧率",new[]{"30 FPS","60 FPS","90 FPS","144 FPS"},Mathf.Max(0,Array.IndexOf(fps,h?.Fps??60)),i=>{if(h!=null)h.Fps=fps[i];HostSave();});if(h!=null)foreach(var action in h.Actions)if(action.Id=="chibi"){Toggle("Q 版头身比例","使用当前模型支持的比例",h.IsChibi,v=>{if(h.IsChibi!=v)h.RunAction("chibi");});break;}}
            NotebookNote(right,"近景与工作台会在所在屏幕展开。\n工作台的空白处可以拖动。");
        }
        static void NotebookMaintenance(VisualElement left,VisualElement right)
        {
            _noteColumn=left;NotebookHeading(left,"小祈的随身小工坊","01 / LITTLE CARE KIT");
            var models=typeof(XqSettingsPanel).GetMethod("Models",BindingFlags.Static|BindingFlags.NonPublic);if(models!=null)Link("衣装与模型","挑一件今天想穿的衣服",()=>ShowSub("models"));
            Link("安静与隐私","勿扰与办公隐私，各自安排",()=>ShowSub("privacy"));
            Link("互动日志","看看本机留下的互动记录",()=>OpenPath(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Xiaoqi")));
            Link("重新整理当前形象","仅重载当前 VRM，用于异常恢复",()=>{string path=Cfg.model_path;if(!Path.IsPathRooted(path))path=Path.GetFullPath(Path.Combine(Application.dataPath,"..",path));if(PetHost.I!=null&&PetHost.I.Ready&&File.Exists(path))PetHost.I.LoadModel(path);else XqVoiceOverlay.Notice("当前形象文件不可读取。");});
            _noteColumn=right;NotebookHeading(right,"陪伴的连接","02 / KEEP IN TOUCH");
            _diagnostics=Text(right,"正在读取本机状态…",12,Muted);_diagnostics.style.marginBottom=16*_u;
            Link("打开已有控制台","人设、预算和云端规则在这里",()=>{var method=typeof(XqSettingsPanel).GetMethod("OpenLegacyConsole",BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public);if(method!=null)method.Invoke(null,null);else Application.OpenURL(Cfg.server.TrimEnd('/')+"/p/set");});
            NotebookAdvanced("连接选项");if(_advanced){Field("控制台地址",Cfg.server,false,v=>{Cfg.server=v.Trim().TrimEnd('/');Save();});Field("访问令牌",Cfg.token,true,v=>{Cfg.token=v.Trim();Save();});Button(right,_testing?"正在测试…":"测试状态连接",()=>{if(!_testing){_testing=true;XqVoiceChatClient.Ensure().StartCoroutine(TestConnection());Render();}});NotebookNote(right,_connection);}
            NotebookNote(right,"每条通道分别确认状态。\n读到状态，不代表对话与语音都已验证。");
        }
        static void NotebookPlace(float w,float h)
        {
            _side.style.display=DisplayStyle.None;_notePaper.Unit=_u;Rect(_header,28,16,w-56,70);Rect(_noteTabs,28,94,w-56,38);
            Rect(_notePaper,24,146,w-48,h-211);Rect(_body,32,152,w-64,h-225);Rect(_footer,28,h-53,w-140,44);
            Rect(_pagePortrait,w-115,h-110,92,85);_pageCaption.style.display=DisplayStyle.None;XqVoiceOverlay.ClipScroll(_body,_u);
        }
    }
}
