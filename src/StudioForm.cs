using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace MoTuan {
    internal sealed class StudioForm:Form {
        readonly StudioView panel=new StudioView();
        readonly Func<Pet,Dream,bool,bool> select;
        readonly Stopwatch clock=Stopwatch.StartNew();
        readonly Timer tick=new Timer{Interval=24};
        readonly Icon logo;
        double ratio=1,last;
        bool disposed,renderReady,flash,suspended;
        Rectangle redraw;
        internal StudioView View {get{return panel;}}
        internal StudioForm(Func<Pet,Dream,bool,bool> apply) {
            select=apply;
            SetStyle(ControlStyles.AllPaintingInWmPaint|ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.ResizeRedraw,true);
            AutoScaleMode=AutoScaleMode.None;
            Text="墨团 · 宠物与化形";AccessibleName=Text;
            StartPosition=FormStartPosition.Manual;
            FormBorderStyle=FormBorderStyle.None;MaximizeBox=false;MinimizeBox=true;
            BackColor=Ink.C(0x191828);KeyPreview=true;ShowInTaskbar=true;
            using(Stream s=Assembly.GetExecutingAssembly().GetManifestResourceStream("MoTuan.ico"))
            using(Icon icon=new Icon(s,new Size(32,32)))logo=(Icon)icon.Clone();
            Icon=logo;
            tick.Tick+=UpdateScene;
            Place();
        }
        void Place(){
            Point pt=Cursor.Position;
            var display=new ScreenSpace();
            display.Locate(new Win.PointI(pt.X,pt.Y),true);
            Fit(Screen.FromPoint(pt).WorkingArea,display.Dpi,null);
        }
        void Fit(Rectangle area,double dpi,Point? at){
            ratio=Math.Min(dpi,Math.Min((area.Width-20.0)/StudioView.Width,(area.Height-20.0)/StudioView.Height));
            ratio=Math.Max(.25,ratio);
            int w=(int)Math.Round(StudioView.Width*ratio),h=(int)Math.Round(StudioView.Height*ratio);
            int x=at.HasValue?at.Value.X:area.Left+(area.Width-w)/2;
            int y=at.HasValue?at.Value.Y:area.Top+(area.Height-h)/2;
            Bounds=new Rectangle(Math.Max(area.Left,Math.Min(area.Right-w,x)),Math.Max(area.Top,Math.Min(area.Bottom-h,y)),w,h);
            redraw=Rectangle.FromLTRB((int)(19*ratio),(int)(66*ratio),(int)(446*ratio),(int)(578*ratio));
            Invalidate();
        }
        internal void Reveal() {
            if(WindowState==FormWindowState.Minimized)WindowState=FormWindowState.Normal;
            if(!SystemInformation.VirtualScreen.IntersectsWith(Bounds))Place();
            if(!Visible)Show();
            BringToFront();Activate();
        }
        internal void Sync(Pet pet,Dream dream,bool magic,bool paused){
            panel.Sync(pet,dream,magic,paused);Invalidate();
        }
        internal void SuspendPreview(bool value) {
            if(suspended==value)return;
            suspended=value;
            Schedule();
        }
        void Schedule() {
            if(disposed)return;
            bool active=!suspended && Visible && WindowState!=FormWindowState.Minimized;
            if(active && !tick.Enabled){last=clock.Elapsed.TotalSeconds;tick.Start();}
            if(!active)tick.Stop();
        }
        protected override void OnVisibleChanged(EventArgs e){base.OnVisibleChanged(e);Schedule();}
        protected override void OnResize(EventArgs e){base.OnResize(e);if(tick!=null)Schedule();}
        void UpdateScene(object sender,EventArgs e){
            if(suspended || disposed)return;
            double now=clock.Elapsed.TotalSeconds;
            panel.Live.Advance(Math.Min(.09,now-last));last=now;
            bool changed=panel.Live.Clock-panel.Changed<2;
            if(changed!=flash){flash=changed;Invalidate();}else Invalidate(redraw);
            Motion m=panel.Live.Pose;
            int rate=m.Maiden && m.MagicAge>2.5 || !m.Maiden && m.Idle>7.6?50:23;
            if(!ContainsFocus)rate=Math.Max(rate,66);
            if(tick.Interval!=rate)tick.Interval=rate;
        }
        protected override void OnPaintBackground(PaintEventArgs e){}
        protected override void OnPaint(PaintEventArgs e){
            if(disposed)return;
            bool partial=renderReady && redraw.Contains(e.ClipRectangle);
            panel.Draw(e.Graphics,ratio,partial);
            if(!renderReady){renderReady=true;last=clock.Elapsed.TotalSeconds;}
        }
        Pick Target(Point at){return StudioView.Hit((float)(at.X/ratio),(float)(at.Y/ratio));}
        protected override void OnMouseMove(MouseEventArgs e) {
            base.OnMouseMove(e);
            Pick hit=Target(e.Location);
            if(hit!=panel.Hot){
                panel.Hot=hit;Cursor=hit==Pick.None?Cursors.Default:Cursors.Hand;Invalidate();
            }
        }
        protected override void OnMouseLeave(EventArgs e){
            base.OnMouseLeave(e);panel.Hot=Pick.None;Cursor=Cursors.Default;Invalidate();
        }
        protected override void OnMouseDown(MouseEventArgs e) {
            base.OnMouseDown(e);
            Pick hit=Target(e.Location);
            if(e.Button!=MouseButtons.Left && !(e.Button==MouseButtons.Right && (hit==Pick.Stage || hit==Pick.Pat)))return;
            panel.Focus=Pick.None;panel.Pressed=hit;
            if(hit==Pick.Stage || hit==Pick.Pat)Choose(hit,e.Button==MouseButtons.Right);
            Invalidate();
        }
        protected override void OnMouseUp(MouseEventArgs e){
            base.OnMouseUp(e);
            Pick hit=Target(e.Location),press=panel.Pressed;panel.Pressed=Pick.None;Invalidate();
            if(hit==press && hit!=Pick.None && hit!=Pick.Stage && hit!=Pick.Pat && e.Button==MouseButtons.Left)Choose(hit,false);
        }
        protected override void OnDeactivate(EventArgs e) {
            panel.Pressed=Pick.None;panel.Hot=Pick.None;Invalidate();base.OnDeactivate(e);
        }
        void Choose(Pick hit,bool right) {
            if(hit==Pick.Close){Close();return;}
            if(hit==Pick.Minimize){WindowState=FormWindowState.Minimized;return;}
            panel.Select(hit,select,right);
            last=clock.Elapsed.TotalSeconds;Invalidate();
        }
        protected override bool ProcessCmdKey(ref Message msg,Keys key) {
            if(key==Keys.Escape){Close();return true;}
            if(key==Keys.Tab || key==(Keys.Shift|Keys.Tab) || key==Keys.Left || key==Keys.Right || key==Keys.Up || key==Keys.Down){
                bool back=key==(Keys.Shift|Keys.Tab) || key==Keys.Left || key==Keys.Up;
                int count=StudioView.Areas.Length,index=(int)panel.Focus;
                if(index<0)index=back?count-1:0;
                else index=(index+(back?-1:1)+count)%count;
                panel.Focus=(Pick)index;Invalidate();return true;
            }
            if((key==Keys.Space || key==Keys.Enter) && panel.Focus!=Pick.None){Choose(panel.Focus,false);return true;}
            return base.ProcessCmdKey(ref msg,key);
        }
        protected override void WndProc(ref Message msg) {
            if(msg.Msg==0x84 && ratio>0) {
                long p=msg.LParam.ToInt64();
                Point client=PointToClient(new Point((short)p,(short)(p>>16)));
                if(client.Y>=0 && client.Y<66*ratio && Target(client)==Pick.None){msg.Result=(IntPtr)2;return;}
            }
            if(msg.Msg==0x2e0 && msg.LParam!=IntPtr.Zero) {
                var r=(Win.Rect)System.Runtime.InteropServices.Marshal.PtrToStructure(msg.LParam,typeof(Win.Rect));
                Fit(Screen.FromRectangle(r.Bounds).WorkingArea,(msg.WParam.ToInt64()&65535)/96.0,r.Bounds.Location);
                msg.Result=IntPtr.Zero;return;
            }
            base.WndProc(ref msg);
        }
        protected override void Dispose(bool disposing){
            if(disposing && !disposed){disposed=true;tick.Stop();tick.Dispose();panel.Dispose();logo.Dispose();}
            base.Dispose(disposing);
        }
    }
}
