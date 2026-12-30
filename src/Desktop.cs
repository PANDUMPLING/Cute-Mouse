using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace MoTuan {
    internal sealed class Desktop:Form {
        readonly Stopwatch clock=Stopwatch.StartNew();
        readonly Motion cat=new Motion();
        readonly Renderer artist=new Renderer(true);
        readonly ScreenSpace display=new ScreenSpace();
        readonly LocalChannel bus;
        readonly Timer timer=new Timer{Interval=15};
        internal readonly ApplicationContext Context=new ApplicationContext();
        readonly IntPtr ibeam=Win.LoadCursor(IntPtr.Zero,(IntPtr)32513);
        readonly IntPtr ns=Win.LoadCursor(IntPtr.Zero,(IntPtr)32645),we=Win.LoadCursor(IntPtr.Zero,(IntPtr)32644);
        readonly IntPtr nw=Win.LoadCursor(IntPtr.Zero,(IntPtr)32642),ne=Win.LoadCursor(IntPtr.Zero,(IntPtr)32643);
        Tray tray;
        StudioForm studio;
        int buttons,lastButtons,wheel,frames,failed,state;
        bool paused,ending,raw,sessionEvents,hidden=true,refresh=true,locked,foregroundLocked,fullscreen,performing,disposed;
        string pending;
        double playAt,environment=-1,lastDotAttempt=-20;
        internal Desktop(LocalChannel channel) {
            bus=channel;AutoScaleMode=AutoScaleMode.None;
            Text="墨团 · 猫咪鼠标";ShowInTaskbar=false;FormBorderStyle=FormBorderStyle.None;
            StartPosition=FormStartPosition.Manual;
            Bounds=new Rectangle(-30000,-30000,1,1);
            TopMost=true;ControlBox=false;
            SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint,true);
            timer.Tick+=Pulse;
        }
        protected override CreateParams CreateParams {
            get {
                var p=base.CreateParams;
                p.ExStyle|=0x80000 | 0x20 | 0x80 | 0x08000000 | 0x8;
                p.ExStyle&=~0x40000;
                return p;
            }
        }
        protected override bool ShowWithoutActivation {get{return true;}}
        protected override void OnPaint(PaintEventArgs e){}
        protected override void OnPaintBackground(PaintEventArgs e){}
        internal void Begin(Command command){
            IntPtr handle=Handle;
            sessionEvents=Win.WTSRegisterSessionNotification(handle,0);
            locked=sessionEvents && Win.SessionLocked();
            tray=new Tray(Receive,RefreshSettings);
            RefreshSettings();
            if(command!=Command.Start)Receive(command);
            if(!ending){timer.Start();Pulse(null,EventArgs.Empty);}
        }
        protected override void WndProc(ref Message m) {
            switch(m.Msg) {
                case 0x84: m.Result=(IntPtr)(-1);return; // HTTRANSPARENT
                case 0x21: m.Result=(IntPtr)3;return;  // MA_NOACTIVATE
                case 0x00ff:
                    if(raw && !ending)ReadMouse(m.LParam);
                    break;
                case 0x7e: case 0x2e0:
                    refresh=true;environment=-1;break;
                case 0x2b1:
                    // WTS_SESSION_LOCK / UNLOCK, remote disconnect / reconnect.
                    if(m.WParam==(IntPtr)7 || m.WParam==(IntPtr)4 || m.WParam==(IntPtr)2) {
                        locked=true;environment=-1;
                        if(studio!=null)studio.SuspendPreview(true);
                        SleepOverlay(7,true);
                    }
                    if(m.WParam==(IntPtr)8 || m.WParam==(IntPtr)3 || m.WParam==(IntPtr)1) {
                        locked=false;foregroundLocked=false;environment=-1;refresh=true;timer.Interval=15;
                        if(studio!=null)studio.SuspendPreview(false);
                    }
                    break;
                case 0x11: case 0x16:
                    Program.Pointer.Dispose();break;
            }
            base.WndProc(ref m);
        }
        void ReadMouse(IntPtr packet) {
            Win.RawMouse r;uint n=Win.RawSize;
            uint got=Win.GetRawInputData(packet,0x10000003,out r,ref n,Win.HeaderSize);
            if(got!=Win.RawSize || r.Type!=0)return;
            int f=r.ButtonFlags;
            if((f&1)!=0)buttons|=1;
            if((f&4)!=0)buttons|=2;
            if((f&16)!=0)buttons|=4;
            if((f&0xc00)!=0)wheel+=r.Delta;
        }
        void RefreshSettings() {
            cat.Companion=Prefs.Companion;cat.Scene=Prefs.Scene;
            if(studio!=null)studio.Sync(Prefs.Companion,Prefs.Scene,Prefs.Magic,paused);
            cat.AutoGirl=Prefs.Magic;cat.Quiet=!Prefs.Effects;cat.Tolerance=Prefs.Tolerance;
            refresh=true;environment=-1;timer.Interval=15;
        }
        bool Choose(Pet pet,Dream dream,bool auto) {
            Prefs.Companion=pet;Prefs.Scene=dream;Prefs.Magic=auto;
            bool saved=Prefs.Save();
            tray.Sync(paused);RefreshSettings();
            if(paused)SleepOverlay(4,true);
            return saved;
        }
        void ShowStudio(){
            if(studio==null || studio.IsDisposed){
                studio=new StudioForm(Choose);
                studio.FormClosed+=delegate{
                    studio=null;
                    if(!ending){timer.Interval=paused?180:15;Publish(state);}
                };
                studio.Sync(Prefs.Companion,Prefs.Scene,Prefs.Magic,paused);
            }
            studio.SuspendPreview(locked || foregroundLocked);
            studio.Reveal();
            Publish(state);
        }
        void Receive(Command c) {
            if(ending || c==Command.None)return;
            if(c==Command.Exit){StopPet();return;}
            if(c==Command.Studio){ShowStudio();return;}
            if(c==Command.Toggle)c=paused?Command.Resume:Command.Pause;
            if(c==Command.Dot || c==Command.Original) {
                Prefs.Dot=(c==Command.Dot);
                Prefs.Save();tray.Sync(paused);RefreshSettings();return;
            }
            if(c==Command.Pause || c==Command.Resume || c==Command.Start) {
                paused=c==Command.Pause;pending=null;
                tray.Sync(paused);RefreshSettings();
                if(paused){SleepOverlay(4,true);return;}
                timer.Interval=15;return;
            }
            if(paused){paused=false;tray.Sync(false);RefreshSettings();}
            switch(c) {
                case Command.PatLeft:pending="left";break;
                case Command.PatRight:pending="right";break;
                case Command.Moon:pending="moon";break;
                case Command.Star:pending="star";break;
                case Command.Love:pending="love";break;
                case Command.Spin:pending="spin";break;
                case Command.Roll:pending="roll";break;
            }
            playAt=clock.Elapsed.TotalSeconds+.105;
            timer.Interval=15;
        }
        void Publish(int n){
            state=n;
            bus.Report(n,Program.Pointer.Owned,frames,hidden?0:cat.Idle,
                hidden || !cat.Maiden?-1:cat.MagicAge,raw,studio!=null && studio.Visible);
        }
        void SleepOverlay(int n,bool recover) {
            if(ending || disposed)return;
            if(!hidden) {
                Hide();hidden=true;artist.Clear();
                if(raw){Win.MouseEvents(Handle,false);raw=false;}
                buttons=lastButtons=wheel=0;performing=false;
            }
            if(recover && Program.Pointer.Owned){Program.Pointer.Dispose();lastDotAttempt=-20;}
            timer.Interval=(n==7 || n==4)?180:(n==5?50:n==11?32:92);
            if(!ending)Publish(n);
        }
        void Pulse(object sender,EventArgs e) {
            if(ending || disposed)return;
            Command c=bus.Take();
            if(c!=Command.None)Receive(c);
            if(ending)return;
            if(paused){if(state!=4)SleepOverlay(4,true);return;}
            double t=clock.Elapsed.TotalSeconds;
            if(locked){SleepOverlay(7,true);return;}
            if(tray.Busy){SleepOverlay(8,false);return;}
            Win.CursorInfo info=new Win.CursorInfo{Size=Win.CursorSize};
            if(!Win.GetCursorInfo(ref info) || !display.Locate(info.Position,refresh && environment<0)) {
                SleepOverlay(10,true);return;
            }
            if(t>=environment) {
                environment=t+.34;
                foregroundLocked=Win.LockScreen();
                if(studio!=null)studio.SuspendPreview(foregroundLocked);
                fullscreen=Prefs.HideFull && Win.InFullscreen(display.Bounds);
            }
            if(foregroundLocked){SleepOverlay(7,true);return;}
            if(fullscreen){SleepOverlay(6,true);return;}
            if((info.Flags&1)==0 || (info.Flags&2)!=0){SleepOverlay(5,false);return;}
            if(studio!=null && studio.Visible && studio.Bounds.Contains(info.Position.X,info.Position.Y) &&
                Win.WindowFromPoint(info.Position)==studio.Handle){SleepOverlay(11,false);return;}
            double scale=Prefs.Scales[Prefs.Size]*display.Dpi;
            scale=Motion.Fit(display.Bounds,scale);
            V pointer=new V(info.Position.X,info.Position.Y);
            int down=Win.Buttons();
            if(hidden || refresh) {
                cat.Reset(t,pointer,display.Bounds,scale);artist.Clear();
                if(!raw)raw=Win.MouseEvents(Handle,true);
                buttons=wheel=0;lastButtons=down;
                refresh=false;
            }
            if(Program.Pointer.Owned!=Prefs.Dot && (t-lastDotAttempt>=2 || !Prefs.Dot)) {
                lastDotAttempt=t;
                if(!Program.Pointer.Set(Prefs.Dot) && Prefs.Dot) {
                    tray.Warn("暂时无法替换箭头。小猫会继续陪你。");
                    Prefs.Dot=false;tray.Sync(paused);
                }
            }
            bool precise=info.Handle==ibeam || info.Handle==we || info.Handle==ns || info.Handle==nw || info.Handle==ne;
            int hits=buttons|(down&~lastButtons);
            bool still=down==0 && hits==0 && wheel==0;
            if(pending!=null && (!still || cat.OutsideRest(pointer)))playAt=t+.09;
            if(pending!=null && t>=playAt && still) {
                // Preview only in the local animation. No synthetic mouse input.
                if(pending=="left")hits=1;
                else if(pending=="right")hits=2;
                else cat.Trick(pending,t);
                performing=pending!="moon";
                pending=null;
            }
            cat.Quiet=!Prefs.Effects && !performing;
            if(performing && t-playAt>3.2)performing=false;
            cat.Step(t,pointer,display.Bounds,scale,down,hits,wheel,precise);
            lastButtons=down;buttons=wheel=0;
            if(!artist.Frame(cat).Present(Handle,cat)) {
                if(++failed>=4)throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error(),"UpdateLayeredWindow failed");
                SleepOverlay(10,true);return;
            }
            failed=0;frames++;
            if(hidden){
                hidden=false;Show();
                if(!Win.IsWindowVisible(Handle))Win.ShowWindow(Handle,4);
            }
            Publish(cat.Maiden?2:cat.Play>.01?3:1);
            bool active=cat.Idle<1.2 || cat.Run>.03 || cat.Speed>3 || cat.Play>.01 || cat.Cuddle>.01 ||
                        cat.Dizzy>.01 || (cat.Maiden && cat.MagicAge<2.65) || cat.ReturnAge<.6 ||
                        (cat.Idle>3.32 && cat.Idle<4.98) || (cat.Idle>5.10 && cat.Idle<6.63) || (cat.Idle>9.85 && cat.Idle<10.1);
            int interval=active?14:cat.Maiden?31:30;
            if(timer.Interval!=interval)timer.Interval=interval;
        }
        void StopPet() {
            if(ending)return;
            ending=true;
            timer.Stop();
            if(studio!=null)studio.Close();
            if(raw && IsHandleCreated)Win.MouseEvents(Handle,false);
            raw=false;
            if(Visible)Hide();
            hidden=true;
            Program.Pointer.Dispose();Publish(9);
            Context.ExitThread();
        }
        protected override void OnFormClosed(FormClosedEventArgs e){StopPet();base.OnFormClosed(e);}
        protected override void Dispose(bool disposing) {
            if(disposing && !disposed){
                disposed=true;
                if(!ending)StopPet();
                if(sessionEvents && IsHandleCreated)Win.WTSUnRegisterSessionNotification(Handle);
                timer.Dispose();artist.Dispose();
                if(tray!=null)tray.Dispose();
                Context.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
