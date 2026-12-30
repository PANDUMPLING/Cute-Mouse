using System;
using System.Diagnostics;
using System.IO;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MoTuan {
    internal static class Win {
        [StructLayout(LayoutKind.Sequential)] internal struct PointI {
            public int X,Y;
            internal PointI(int x,int y){X=x;Y=y;}
        }
        [StructLayout(LayoutKind.Sequential)] internal struct CursorInfo {
            public int Size,Flags;public IntPtr Handle;public PointI Position;
        }
        [StructLayout(LayoutKind.Sequential)] internal struct Rect {
            public int X,Y,R,B;
            internal Rectangle Bounds {get{return Rectangle.FromLTRB(X,Y,R,B);}}
        }
        [StructLayout(LayoutKind.Sequential)] internal struct Display {
            public int Size;public Rect Monitor,Work;public uint Flags;
        }
        [StructLayout(LayoutKind.Sequential)] internal struct MouseDevice {
            public ushort Page,Usage;public int Flags;public IntPtr Target;
        }
        [StructLayout(LayoutKind.Sequential)] internal struct RawMouse {
            public uint Type,Size;public IntPtr Device,Message;
            public ushort Flags,Padding,ButtonFlags;public short Delta;
            public uint RawButtons;public int DX,DY;public uint Extra;
        }
        [StructLayout(LayoutKind.Sequential)] internal struct Dib {
            public uint Header;public int Width,Height;public ushort Planes,Depth;
            public uint Compression,ImageSize;public int DpiX,DpiY;public uint Used,Important;
        }
        [StructLayout(LayoutKind.Sequential,Pack=1)] internal struct Blend {
            public byte Operation,Flags,Alpha,Format;
        }
        [DllImport("user32.dll")] public static extern bool GetCursorInfo(ref CursorInfo info);
        [DllImport("user32.dll")] public static extern short GetAsyncKeyState(int key);
        [DllImport("user32.dll")] public static extern IntPtr MonitorFromPoint(PointI p,uint flags);
        [DllImport("user32.dll",CharSet=CharSet.Unicode)] public static extern bool GetMonitorInfo(IntPtr monitor,ref Display info);
        [DllImport("shcore.dll")] public static extern int GetDpiForMonitor(IntPtr monitor,int type,out uint dpiX,out uint dpiY);
        [DllImport("user32.dll")] public static extern IntPtr WindowFromPoint(PointI point);
        [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] public static extern IntPtr GetShellWindow();
        [DllImport("user32.dll")] public static extern IntPtr GetDesktopWindow();
        [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h,out Rect r);
        [DllImport("user32.dll")] public static extern bool IsZoomed(IntPtr h);
        [DllImport("user32.dll",EntryPoint="GetWindowLongW")] public static extern int GetWindowLong(IntPtr h,int index);
        [DllImport("user32.dll",CharSet=CharSet.Unicode)] public static extern int GetClassName(IntPtr h,System.Text.StringBuilder cls,int size);
        [DllImport("user32.dll",SetLastError=true)] public static extern bool RegisterRawInputDevices([In]MouseDevice[] devices,uint count,uint size);
        [DllImport("user32.dll",SetLastError=true)] public static extern uint GetRawInputData(IntPtr packet,uint command,out RawMouse mouse,ref uint count,uint header);
        [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr hwnd);
        [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hwnd,int cmd);
        [DllImport("gdi32.dll",SetLastError=true)] public static extern IntPtr CreateCompatibleDC(IntPtr dc);
        [DllImport("gdi32.dll",SetLastError=true)] public static extern IntPtr CreateDIBSection(IntPtr dc,ref Dib info,uint usage,out IntPtr bits,IntPtr file,uint offset);
        [DllImport("gdi32.dll",SetLastError=true)] public static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
        [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr obj);
        [DllImport("gdi32.dll")] public static extern bool DeleteDC(IntPtr dc);
        [DllImport("user32.dll",SetLastError=true)] public static extern bool UpdateLayeredWindow(IntPtr hwnd,IntPtr target,
            ref PointI at,ref PointI dimensions,IntPtr source,ref PointI start,uint key,ref Blend blend,uint flags);
        [DllImport("user32.dll",EntryPoint="LoadCursorW")] public static extern IntPtr LoadCursor(IntPtr h,IntPtr id);
        [DllImport("user32.dll",SetLastError=true)] public static extern IntPtr CreateIconFromResourceEx(byte[] bytes,uint length,bool icon,uint version,int x,int y,uint flags);
        [DllImport("user32.dll",SetLastError=true)] public static extern bool SetSystemCursor(IntPtr h,uint id);
        [DllImport("user32.dll",EntryPoint="SystemParametersInfoW",SetLastError=true)] public static extern bool SystemParametersInfo(uint action,uint param,IntPtr value,uint flags);
        [DllImport("user32.dll")] public static extern int GetSystemMetrics(int index);
        [DllImport("wtsapi32.dll")] public static extern bool WTSRegisterSessionNotification(IntPtr h,int level);
        [DllImport("wtsapi32.dll")] public static extern bool WTSUnRegisterSessionNotification(IntPtr h);
        [DllImport("wtsapi32.dll",CharSet=CharSet.Unicode)]
        static extern bool WTSQuerySessionInformation(IntPtr server,int session,int kind,out IntPtr data,out int bytes);
        [DllImport("wtsapi32.dll")] static extern void WTSFreeMemory(IntPtr data);
        // WTS notifications report future changes only. Read the initial state
        // from the x64 WTSINFOEX level 1 header when launched during a lock.
        internal static bool SessionLocked(){
            IntPtr data;int bytes;
            if(!WTSQuerySessionInformation(IntPtr.Zero,-1,25,out data,out bytes))return LockScreen();
            try {
                if(bytes<20 || Marshal.ReadInt32(data)!=1)return LockScreen();
                int state=Marshal.ReadInt32(data,12),flags=Marshal.ReadInt32(data,16);
                return state==4 || flags==0 || (flags!=1 && LockScreen());
            } finally { WTSFreeMemory(data); }
        }
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out uint pid);
        static IntPtr knownCore;
        static uint knownPid;
        static bool knownLock;
        internal static bool LockScreen(){
            var cls=new System.Text.StringBuilder(64);
            IntPtr h=GetForegroundWindow();
            if(h==IntPtr.Zero)return false;
            GetClassName(h,cls,64);
            if(cls.ToString()!="Windows.UI.Core.CoreWindow" && cls.ToString()!="LockScreenBackstopFrame"){
                knownCore=IntPtr.Zero;return false;
            }
            uint id;GetWindowThreadProcessId(h,out id);
            if(h==knownCore && id==knownPid)return knownLock;
            try{
                using(Process p=Process.GetProcessById((int)id)){
                    knownLock=p.ProcessName=="LockApp" || p.ProcessName=="LogonUI";
                    knownCore=h;knownPid=id;return knownLock;
                }
            }catch(ArgumentException){return false;}catch(System.ComponentModel.Win32Exception){return false;}
        }
        internal static bool InFullscreen(Rectangle monitor) {
            IntPtr w=GetForegroundWindow();
            if(w==IntPtr.Zero || w==GetDesktopWindow() || w==GetShellWindow())return false;
            Rect r;
            if(!GetWindowRect(w,out r) || !r.Bounds.Contains(monitor))return false;
            if(IsZoomed(w) && (GetWindowLong(w,-16)&0xc00000)!=0)return false;
            var s=new System.Text.StringBuilder(64);GetClassName(w,s,s.Capacity);
            string name=s.ToString();
            return name!="WorkerW" && name!="Progman" && name!="Shell_TrayWnd" && name!="Shell_SecondaryTrayWnd";
        }
        internal static bool MouseEvents(IntPtr handle,bool enable) {
            MouseDevice d=new MouseDevice{Page=1,Usage=2,Flags=enable?0x100:1,Target=enable?handle:IntPtr.Zero};
            return RegisterRawInputDevices(new[]{d},1,(uint)Marshal.SizeOf(typeof(MouseDevice)));
        }
        internal static int Buttons() {
            return (GetAsyncKeyState(1)<0?1:0)|(GetAsyncKeyState(2)<0?2:0)|(GetAsyncKeyState(4)<0?4:0);
        }
        internal static readonly int CursorSize=Marshal.SizeOf(typeof(CursorInfo));
        internal static readonly uint RawSize=(uint)Marshal.SizeOf(typeof(RawMouse));
        internal static readonly uint HeaderSize=(uint)(8+2*IntPtr.Size);
    }

    internal sealed class ScreenSpace {
        private IntPtr monitor;
        internal double Dpi=1;
        internal Rectangle Bounds;
        internal bool Locate(Win.PointI point,bool force) {
            IntPtr h=Win.MonitorFromPoint(point,2);
            if(h==IntPtr.Zero)return false;
            if(h==monitor && !force)return true;
            Win.Display d=new Win.Display{Size=Marshal.SizeOf(typeof(Win.Display))};
            if(!Win.GetMonitorInfo(h,ref d))return false;
            monitor=h;Bounds=d.Monitor.Bounds;
            uint x,y;
            Dpi=Win.GetDpiForMonitor(h,0,out x,out y)==0?Ease.Limit(x/96.0,.75,4):1;
            return true;
        }
    }

    // Replace only OCR_NORMAL for this session. No user scheme or registry writes.
    internal sealed class PointerStyle:IDisposable {
        internal bool Owned {get;private set;}
        internal static bool Reload(){return Win.SystemParametersInfo(0x57,0,IntPtr.Zero,0);}
        internal static IntPtr NativeDot(int px) {
            using(Stream s=Assembly.GetExecutingAssembly().GetManifestResourceStream("InkDot.cur"))
            using(BinaryReader rd=new BinaryReader(s)) {
                if(rd.ReadInt16()!=0 || rd.ReadInt16()!=2)throw new InvalidDataException("InkDot.cur");
                int count=rd.ReadUInt16(),best=int.MaxValue,hotX=0,hotY=0,length=0,offset=0,n=0;
                for(int i=0;i<count;i++) {
                    int size=rd.ReadByte();rd.ReadByte();rd.ReadUInt16();
                    int x=rd.ReadUInt16(),y=rd.ReadUInt16(),len=rd.ReadInt32(),at=rd.ReadInt32();
                    if(Math.Abs(size-px)<best) {
                        best=Math.Abs(size-px);hotX=x;hotY=y;offset=at;length=len;n=size;
                    }
                }
                s.Position=offset;
                byte[] resource=new byte[length+4];
                resource[0]=(byte)hotX;resource[2]=(byte)hotY;
                if(s.Read(resource,4,length)!=length)throw new EndOfStreamException();
                return Win.CreateIconFromResourceEx(resource,(uint)resource.Length,false,0x30000,n,n,0);
            }
        }
        internal bool Set(bool use) {
            if(Owned==use)return true;
            if(use) {
                IntPtr dot=NativeDot(Win.GetSystemMetrics(13));
                if(dot==IntPtr.Zero)return false;
                // Win32 takes ownership of the non-shared handle in SetSystemCursor.
                Owned=Win.SetSystemCursor(dot,32512);
                return Owned;
            }
            if(Owned && !Reload())return false;
            Owned=false;return true;
        }
        public void Dispose(){Set(false);}
    }
}
