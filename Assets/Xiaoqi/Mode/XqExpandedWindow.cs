using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Xiaoqi.UI2;

namespace Xiaoqi.Mode
{
    // One owned HWND, two policies: Close fits a display; Bench is a normal
    // movable window. Desktop dragging never consults or clamps to a monitor.
    public sealed class XqExpandedWindow : MonoBehaviour
    {
        [StructLayout(LayoutKind.Sequential)] struct R { public int left,top,right,bottom; }
        [StructLayout(LayoutKind.Sequential)] struct P { public int x,y; }
        [StructLayout(LayoutKind.Sequential)] struct M { public int size; public R monitor,work; public uint flags; }
        delegate bool EnumProc(IntPtr window,IntPtr state);
        delegate bool MonitorProc(IntPtr monitor,IntPtr dc,ref R area,IntPtr state);
        [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc proc,IntPtr state);
        [DllImport("user32.dll")] static extern bool EnumDisplayMonitors(IntPtr dc,IntPtr clip,MonitorProc proc,IntPtr state);
        [DllImport("user32.dll")] static extern bool GetCursorPos(out P point);
        [DllImport("user32.dll")] static extern IntPtr SetCapture(IntPtr window);
        [DllImport("user32.dll")] static extern IntPtr GetCapture();
        [DllImport("user32.dll")] static extern bool ReleaseCapture();
        [DllImport("user32.dll",EntryPoint="GetWindowThreadProcessId")] static extern uint Owner(IntPtr h,out uint pid);
        [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr h,System.Text.StringBuilder text,int size);
        [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h,out R r);
        [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr h,out R r);
        [DllImport("user32.dll")] static extern bool ClientToScreen(IntPtr h,ref P p);
        [DllImport("user32.dll")] static extern IntPtr MonitorFromPoint(P p,uint flags);
        [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern bool GetMonitorInfo(IntPtr monitor,ref M info);
        [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h,int index);
        [DllImport("user32.dll")] static extern bool AdjustWindowRectEx(ref R r,int style,bool menu,int exStyle);
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int w,int height,uint flags);
        static XqExpandedWindow _i;
        static IntPtr _window;
        static R _saved,_target;
        static bool _captured,_expanded;
        static bool _dragCapture;
        static bool _floatingBench;
        static float _topologyAt;
        static string _topology;
        static bool _restoring;static float _restoreUntil;
        static readonly List<Behaviour> Paused=new List<Behaviour>();
        public static bool Expanded => _expanded;
        public static bool FloatingBench => _expanded&&_floatingBench;
        public static Rect DisplayWork => new Rect(_target.left,_target.top,_target.right-_target.left,_target.bottom-_target.top);
        public static Rect ClientBounds
        {
            get{var h=OwnWindow;GetClientRect(h,out var rect);var point=new P();ClientToScreen(h,ref point);return new Rect(point.x,point.y,rect.right-rect.left,rect.bottom-rect.top);}
        }
        public static bool DesktopPointer(out Vector2 point)
        {
            point=default(Vector2);if(Application.platform!=RuntimePlatform.WindowsPlayer||!GetCursorPos(out var p))return false;point=new Vector2(p.x,p.y);return true;
        }
        public static void CaptureDrag(bool active)
        {
            if(Application.platform!=RuntimePlatform.WindowsPlayer)return;var window=OwnWindow;
            if(active&&window!=IntPtr.Zero){SetCapture(window);_dragCapture=true;}
            else if(_dragCapture){_dragCapture=false;if(GetCapture()==window)ReleaseCapture();}
        }
        internal static bool ReviewDragCapture()=>OwnWindow!=IntPtr.Zero&&GetCapture()==OwnWindow;
        internal static void ReviewResizeBench(Vector2 size){if(FloatingBench){var rect=ClientBounds;rect.size=size;SetClientBounds(rect);}}
        static bool WorkAt(Vector2 point,out R work)
        {
            work=default(R);var monitor=MonitorFromPoint(new P{x=Mathf.RoundToInt(point.x),y=Mathf.RoundToInt(point.y)},2);
            var info=new M{size=Marshal.SizeOf(typeof(M))};if(monitor==IntPtr.Zero||!GetMonitorInfo(monitor,ref info))return false;work=info.work;return true;
        }
        public static bool EnterBenchWindow()
        {
            if(Application.platform!=RuntimePlatform.WindowsPlayer||!_expanded)return false;if(_floatingBench)return true;
            if(!WorkAt(ClientBounds.center,out var work))return false;
            float scale=Mathf.Min(1,(work.right-work.left)*.94f/1440,(work.bottom-work.top)*.90f/810);
            int width=Mathf.RoundToInt(1440*scale),height=Mathf.RoundToInt(810*scale);
            _floatingBench=true;_topology=Topology(ReviewDisplays());_topologyAt=Time.unscaledTime+1;
            SetClientBounds(new Rect(work.left+(work.right-work.left-width)/2,work.top+(work.bottom-work.top-height)/2,width,height));XqMonitor.Invalidate();return true;
        }
        public static void ExpandCloseWindow()
        {
            if(!_expanded||!_floatingBench)return;CaptureDrag(false);
            if(WorkAt(ClientBounds.center,out var work))_target=work;
            _floatingBench=false;Maintain();XqMonitor.Invalidate();
        }
        static void SetClientBounds(Rect client)
        {
            var border=new R{left=0,top=0,right=Mathf.RoundToInt(client.width),bottom=Mathf.RoundToInt(client.height)};
            AdjustWindowRectEx(ref border,GetWindowLong(OwnWindow,-16),false,GetWindowLong(OwnWindow,-20));
            SetWindowPos(OwnWindow,IntPtr.Zero,Mathf.RoundToInt(client.x)+border.left,Mathf.RoundToInt(client.y)+border.top,border.right-border.left,border.bottom-border.top,0x14);
        }
        public static void MoveBenchClient(Vector2 origin)
        {
            if(!FloatingBench)return;var client=ClientBounds;GetWindowRect(OwnWindow,out var outer);
            SetWindowPos(OwnWindow,IntPtr.Zero,Mathf.RoundToInt(origin.x)+outer.left-Mathf.RoundToInt(client.x),Mathf.RoundToInt(origin.y)+outer.top-Mathf.RoundToInt(client.y),0,0,0x15);XqMonitor.Invalidate();
        }
        public static void DragBench(Vector2 windowStart,Vector2 pointerStart,Vector2 pointerNow)
        {
            MoveBenchClient(windowStart+pointerNow-pointerStart);
        }
        static string Topology(List<Rect> areas){return string.Join(";",areas.ConvertAll(r=>r.ToString()).ToArray());}
        static void PollTopology()
        {
            if(Time.unscaledTime<_topologyAt)return;_topologyAt=Time.unscaledTime+1;
            var areas=ReviewDisplays();var key=Topology(areas);if(key==_topology||_dragCapture)return;_topology=key;
            // Only recover a lost title area after a real display-layout change.
            // Adding a screen never relocates a currently reachable window.
            var client=ClientBounds;var title=new Rect(client.x+12,client.y,Mathf.Max(1,client.width-24),64);
            if(areas.Exists(r=>r.Overlaps(title)))return;
            if(WorkAt(client.center,out var work))MoveBenchClient(new Vector2(work.left+Mathf.Max(12,(work.right-work.left-client.width)/2),work.top+12));
        }
        internal static List<Rect> ReviewDisplays()
        {
            var areas=new List<Rect>();if(Application.platform!=RuntimePlatform.WindowsPlayer)return areas;
            EnumDisplayMonitors(IntPtr.Zero,IntPtr.Zero,(IntPtr monitor,IntPtr dc,ref R area,IntPtr state)=>{var info=new M{size=Marshal.SizeOf(typeof(M))};if(GetMonitorInfo(monitor,ref info))areas.Add(new Rect(info.work.left,info.work.top,info.work.right-info.work.left,info.work.bottom-info.work.top));return true;},IntPtr.Zero);return areas;
        }
        public static IntPtr OwnWindow
        {
            get
            {
                if(_window!=IntPtr.Zero)return _window;
                uint own=(uint)Process.GetCurrentProcess().Id;
                EnumWindows((h,s)=>{Owner(h,out uint pid);if(pid!=own)return true;var name=new System.Text.StringBuilder(128);GetClassName(h,name,128);if(name.ToString()!="UnityWndClass")return true;_window=h;return false;},IntPtr.Zero);
                return _window;
            }
        }
        public static void Begin()
        {
            if(Application.platform!=RuntimePlatform.WindowsPlayer||_captured)return;
            if(_restoring)FinishRestore();
            var h=OwnWindow;if(h==IntPtr.Zero||!GetWindowRect(h,out _saved))return;
            var body=XqBodyAnchor.Stable();var point=new P{x=Mathf.RoundToInt(body.center.x),y=Mathf.RoundToInt(Screen.height-body.center.y)};ClientToScreen(h,ref point);
            var monitor=MonitorFromPoint(point,2);var info=new M{size=Marshal.SizeOf(typeof(M))};if(monitor==IntPtr.Zero||!GetMonitorInfo(monitor,ref info))return;
            _target=info.work;_captured=_expanded=true;
            foreach(var behaviour in UnityEngine.Object.FindObjectsByType<AvatarWindowHandler>(FindObjectsInactive.Include,FindObjectsSortMode.None))if(behaviour.enabled){Paused.Add(behaviour);behaviour.enabled=false;}
            if(_i==null){var go=new GameObject("XqExpandedWindow");DontDestroyOnLoad(go);_i=go.AddComponent<XqExpandedWindow>();}
            Maintain();XqMonitor.Invalidate();
            UnityEngine.Debug.Log("XQ_EXPANDED display work="+_target.left+","+_target.top+","+(_target.right-_target.left)+","+(_target.bottom-_target.top));
        }
        void LateUpdate(){Maintain();if(_restoring){RestoreRect();if(Time.unscaledTime>=_restoreUntil)FinishRestore();}}
        static void Maintain()
        {
            if(!_expanded||_window==IntPtr.Zero)return;
            if(_floatingBench){PollTopology();return;}
            var outer=new R{left=0,top=0,right=_target.right-_target.left,bottom=_target.bottom-_target.top};AdjustWindowRectEx(ref outer,GetWindowLong(_window,-16),false,GetWindowLong(_window,-20));
            int x=_target.left+outer.left,y=_target.top+outer.top,w=outer.right-outer.left,h=outer.bottom-outer.top;
            if(!GetWindowRect(_window,out var current)||current.left!=x||current.top!=y||current.right-current.left!=w||current.bottom-current.top!=h)SetWindowPos(_window,IntPtr.Zero,x,y,w,h,0x14);
        }
        public static void Suspend(){CaptureDrag(false);_expanded=false;}
        public static void Restore()
        {
            if(!_captured)return;_expanded=false;_floatingBench=false;
            RestoreRect();_restoring=true;_restoreUntil=Time.unscaledTime+.5f;_captured=false;XqMonitor.Invalidate();
        }
        static void RestoreRect(){SetWindowPos(_window,IntPtr.Zero,_saved.left,_saved.top,_saved.right-_saved.left,_saved.bottom-_saved.top,0x14);}
        static void FinishRestore(){RestoreRect();_restoring=false;foreach(var behaviour in Paused)if(behaviour!=null)behaviour.enabled=true;Paused.Clear();XqMonitor.Invalidate();}
        internal static JObject Review()
        {
            var h=OwnWindow;GetWindowRect(h,out var window);GetClientRect(h,out var client);var origin=new P();ClientToScreen(h,ref origin);
            return new JObject{["expanded"]=_expanded,["floatingBench"]=FloatingBench,["savedWindow"]=new JArray(_saved.left,_saved.top,_saved.right-_saved.left,_saved.bottom-_saved.top),["client"]=new JArray(origin.x,origin.y,client.right,client.bottom),["work"]=new JArray(_target.left,_target.top,_target.right-_target.left,_target.bottom-_target.top),["window"]=new JArray(window.left,window.top,window.right-window.left,window.bottom-window.top)};
        }
        internal static void ReviewMove(int x,int y){var h=OwnWindow;GetWindowRect(h,out var r);SetWindowPos(h,IntPtr.Zero,x,y,r.right-r.left,r.bottom-r.top,0x14);XqMonitor.Invalidate();}
    }
}
