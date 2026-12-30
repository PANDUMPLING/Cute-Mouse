using System;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Security.Principal;
using System.Diagnostics;

[assembly: AssemblyTitle("墨团 · 猫咪鼠标")]
[assembly: AssemblyDescription("墨团 · 宠物与化形")]
[assembly: AssemblyProduct("墨团鼠标")]
[assembly: AssemblyCompany("MoTuan")]
[assembly: AssemblyVersion("4.0.0.0")]
[assembly: AssemblyFileVersion("4.0.0.0")]

namespace MoTuan {
    internal static class Prefs {
        internal static readonly string Folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"MoTuan");
        static string FileName {get{return Path.Combine(Folder,"preferences.ini");}}
        internal static bool Dot=true,Magic=true,Effects=true,HideFull=true;
        internal static Pet Companion;
        internal static Dream Scene;
        internal static int Size=1,Tolerance=6;
        internal static readonly int[] Tolerances={0,6,12,24};
        internal static readonly double[] Scales={.74,1,1.28,1.56};
        internal static void Read(){ReadFrom(FileName);}
        internal static void ReadFrom(string path) {
            Dot=Magic=Effects=HideFull=true;
            Size=1;Tolerance=6;Companion=Pet.Ragdoll;Scene=Dream.Cloud;
            try {
                if(!File.Exists(path))return;
                foreach(string v in File.ReadAllLines(path)) {
                    int split=v.IndexOf('=');
                    if(split<=0)continue;
                    string value=v.Substring(split+1).Trim();
                    int n;
                    switch(v.Substring(0,split).Trim()) {
                        case "Dot":Dot=value!="0";break;
                        case "Magic":Magic=value!="0";break;
                        case "Effects":Effects=value!="0";break;
                        case "HideFull":HideFull=value!="0";break;
                        case "Tolerance":if(int.TryParse(value,out n) && Array.IndexOf(Tolerances,n)>=0)Tolerance=n;break;
                        case "Size":if(int.TryParse(value,out n) && n>=0 && n<Scales.Length)Size=n;break;
                        case "Pet":if(Enum.IsDefined(typeof(Pet),value))Companion=(Pet)Enum.Parse(typeof(Pet),value);break;
                        case "Dream":if(Enum.IsDefined(typeof(Dream),value))Scene=(Dream)Enum.Parse(typeof(Dream),value);break;
                    }
                }
            }catch(IOException){}catch(UnauthorizedAccessException){}
        }
        internal static bool Save(){return SaveTo(FileName);}
        internal static bool SaveTo(string path){
            string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
                File.WriteAllLines(temp,new[]{"Dot="+(Dot?1:0),"Magic="+(Magic?1:0),"Effects="+(Effects?1:0),
                    "HideFull="+(HideFull?1:0),"Size="+Size,"Tolerance="+Tolerance,
                    "Pet="+Companion,"Dream="+Scene},Encoding.UTF8);
                if(File.Exists(path))File.Replace(temp,path,null);
                else File.Move(temp,path);
                return true;
            }catch(IOException){}catch(UnauthorizedAccessException){}
            try{File.Delete(temp);}catch(IOException){}catch(UnauthorizedAccessException){}
            return false;
        }
    }

    internal enum Command { None,Start,Exit,Toggle,Pause,Resume,Moon,Star,Love,Roll,Spin,Original,Dot,PatLeft,PatRight,Studio }
    // Shared only with commands in the current logon session. No mouse positions,
    // keystrokes, application names, or browsing information go into the channel.
    internal sealed class LocalChannel:IDisposable {
        readonly MemoryMappedFile file;
        readonly MemoryMappedViewAccessor data;
        internal LocalChannel(string name,bool create) {
            file=create?MemoryMappedFile.CreateNew(name,64):MemoryMappedFile.OpenExisting(name);
            data=file.CreateViewAccessor(0,64);
        }
        internal void Send(Command value){data.Write(0,(int)value);}
        internal Command Take() {
            int c=data.ReadInt32(0);
            if(c!=0)data.Write(0,0);
            return (Command)c;
        }
        internal void Report(int state,bool dotted,int frames,double idle,double magic,bool input,bool studio=false) {
            data.Write(4,state);data.Write(8,dotted?1:0);data.Write(12,frames);
            data.Write(16,(int)(Math.Min(idle,86400)*1000));
            data.Write(20,(int)(Math.Min(magic,86400)*1000));
            data.Write(24,input?1:0);data.Write(28,Prefs.Tolerance);
            data.Write(32,(int)Prefs.Companion);data.Write(36,(int)Prefs.Scene);
            data.Write(40,studio?1:0);data.Write(44,Prefs.Magic?1:0);
        }
        internal string Status() {
            string[] states={"starting","cat","maiden","moon-fishing","paused","cursor-hidden","fullscreen","locked","menu","closing","unavailable","studio"};
            int n=data.ReadInt32(4);
            return "state="+(n>=0 && n<states.Length?states[n]:"unknown")+
                " dot="+data.ReadInt32(8)+" frames="+data.ReadInt32(12)+" idle_ms="+data.ReadInt32(16)+
                " transformed_ms="+data.ReadInt32(20)+" raw_mouse="+data.ReadInt32(24)+" delay_ms=10000 tolerance_px="+data.ReadInt32(28)+
                " pet="+(Pet)data.ReadInt32(32)+" dream="+(Dream)data.ReadInt32(36)+
                " studio="+data.ReadInt32(40)+" auto="+data.ReadInt32(44);
        }
        public void Dispose(){data.Dispose();file.Dispose();}
    }

    static class Program {
        internal static readonly PointerStyle Pointer=new PointerStyle();
        internal static void Error(Exception ex) {
            try {
                Directory.CreateDirectory(Prefs.Folder);
                File.WriteAllText(Path.Combine(Prefs.Folder,"last-error.txt"),DateTime.Now.ToString("s")+Environment.NewLine+ex.ToString());
            } catch {}
        }
        static void Print(string s){try{Console.WriteLine(s);}catch(IOException){}}
        [STAThread] static int Main(string[] args) {
            string arg=args.Length==0?"start":args[0].TrimStart('-','/').ToLowerInvariant();
            Command cmd=Command.None;
            if(arg!="status" && arg!="restore" && (!Enum.TryParse(arg,true,out cmd) || !Enum.IsDefined(typeof(Command),cmd)))return 2;
            string name=@"Local\MoTuan.2026."+WindowsIdentity.GetCurrent().User.Value;
            bool primary;
            using(var mutex=new Mutex(true,name+".app",out primary)) {
                if(!primary) {
                    for(int k=0;k<20;k++) {
                        try {
                            using(var peer=new LocalChannel(name+".ipc",false)) {
                                if(arg=="status")Print(peer.Status());
                                else peer.Send(arg=="restore"?Command.Pause:args.Length==0?Command.Studio:cmd);
                            }
                            return 0;
                        } catch(FileNotFoundException) {Thread.Sleep(25);}
                    }
                    return 3;
                }
                try {
                    if(arg=="status"){Print("state=stopped");return 1;}
                    if(arg=="restore")return PointerStyle.Reload()?0:4;
                    if(cmd==Command.Exit || cmd==Command.Pause)return 0;
                    using(var host=new LocalChannel(name+".ipc",true)) {
                        AppDomain.CurrentDomain.ProcessExit+=delegate{Pointer.Dispose();};
                        AppDomain.CurrentDomain.UnhandledException+=delegate(object sender,UnhandledExceptionEventArgs ev){
                            Pointer.Dispose();Error(ev.ExceptionObject as Exception ?? new Exception("Unexpected error"));
                        };
                        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
                        Application.ThreadException+=delegate(object sender,ThreadExceptionEventArgs ev){
                            Pointer.Dispose();Error(ev.Exception);Application.Exit();
                        };
                        Application.EnableVisualStyles();
                        Application.SetCompatibleTextRenderingDefault(false);
                        Prefs.Read();
                        using(Desktop pet=new Desktop(host)){
                            pet.Begin(cmd);
                            Application.Run(pet.Context);
                        }
                    }
                } catch(Exception ex) {Pointer.Dispose();Error(ex);return 5;}
                finally{Pointer.Dispose();mutex.ReleaseMutex();}
                return 0;
            }
        }
    }
}
