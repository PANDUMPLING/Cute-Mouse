using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MoTuan {
    internal static class Tests {
        static Rectangle screen=new Rectangle(0,0,1920,1080);
        static V origin=new V(764,516);
        static int checks;
        static void Assert(bool ok,string label){
            if(!ok)throw new Exception("FAILED "+label);
            ++checks;
        }
        static void Pass(string label){Console.WriteLine("PASS "+label);}
        static Motion New(){
            Motion m=new Motion();m.Reset(0,origin,screen,1);return m;
        }
        static void Sim(Motion m,double end,int stepMs=16) {
            while(m.T<end)
                m.Step(Math.Min(end,m.T+stepMs*.001),m.Pointer,screen,1,0,0,0,false);
        }
        static void Timing(){
            foreach(int interval in new[]{8,16,32,48,71,120}){
                Motion m=New();
                Sim(m,3,interval);Assert(m.Sit>.96,"sit");
                Sim(m,5,interval);Assert(m.Loaf>.96,"loaf");
                Sim(m,7.5,interval);Assert(m.Sleep>.97,"sleep");
                Sim(m,9.999,interval);Assert(!m.Maiden,"not before 10 seconds");
                Sim(m,10,interval);Assert(m.Maiden && m.MagicAge==0,"10 second deadline");
                Sim(m,12.17,interval);Assert(m.Maiden && m.Shift>.999,"fully transformed");
                for(int i=1;i<=6;i++) {
                    m.Step(12.17+.02*i,origin+new V(i,0),screen,1,0,0,0,false);
                    Assert(m.Maiden,"micro motion must not wake");
                }
                m.Step(12.32,origin+new V(7,0),screen,1,0,0,0,false);
                Assert(!m.Maiden && m.ReturnAge==0 && m.Idle==0,"wakes after leaving the circle");
            }
            for(int j=0;j<3;j++) {
                Motion m=New();Sim(m,9.8);
                m.Step(9.85,origin,screen,1,j==0?1:0,j==1?2:0,j==2?120:0,false);
                Sim(m,11.1);Assert(!m.Maiden,"input resets idle");
            }
            var manual=New();manual.AutoGirl=false;Sim(manual,15);
            Assert(!manual.Maiden,"toggle automatic");
            manual.Trick("moon",15);Sim(manual,16);
            Assert(manual.Maiden,"manual magic available");
            manual.Step(16.01,origin,screen,1,0,1,0,false);Assert(!manual.Maiden,"click to return");
            var hold=New();
            for(int i=1;i<800;i++)hold.Step(i/60.0,origin,screen,1,1,0,0,false);
            Assert(hold.Pat>.96 && !hold.Maiden && hold.Idle==0,"drag does not transform");
            Pass("deadlines, activity reset, manual and automatic modes");
            foreach(int radius in Prefs.Tolerances){
                var quick=New();quick.AutoGirl=false;quick.Tolerance=radius;
                var left=origin-new V(radius,0);
                var right=origin+new V(radius,0);
                quick.Step(.03,left,screen,1,0,0,0,false);
                Assert(!quick.OutsideRest(right),"tray command tolerates jitter before the action");
                quick.Trick("moon",.12);
                quick.Step(.13,right,screen,1,0,0,0,false);
                Assert(quick.Maiden,"tray animation keeps its anchor at "+radius);
                quick.Step(.15,right+new V(1,0),screen,1,0,0,0,false);
                Assert(!quick.Maiden,"manual wake outside radius at "+radius);
                var jitter=New();jitter.Tolerance=radius;
                for(int j=1;j<=600;j++) {
                    double a=j*2.39;
                    var p=origin+new V((int)(radius*Math.Cos(a)),(int)(radius*Math.Sin(a)));
                    if(j==600)p=origin+new V(radius,0);
                    jitter.Step(j/60.0,p,screen,1,0,0,0,false);
                }
                Assert(jitter.Maiden,"jitter cannot veto auto magic at "+radius);
                Sim(jitter,12.25);
                V seat=jitter.Pos;
                for(int j=1;j<=100;j++){
                    var p=origin+new V(j%2==0?radius:-radius,0);
                    jitter.Step(12.25+j*.016,p,screen,1,0,0,0,false);
                    Assert(jitter.Maiden && (jitter.Pos-seat).Length<.1,"jitter anchor");
                }
                jitter.Step(13.9,origin+new V(radius,1),screen,1,0,0,0,false);
                Assert(!jitter.Maiden,"diagonal outside threshold");
            }
            foreach(int hit in new[]{1,2,4,8}) {
                var wake=New();Sim(wake,12);
                wake.Step(12.02,origin,screen,1,0,hit==8?0:hit,hit==8?120:0,false);
                Assert(!wake.Maiden,"wake on button or wheel");
            }
            Pass("0/6/12/24 px, repeated jitter, diagonal escape, slow motion, buttons and wheel");
        }
        static void TextOpacity(){
            foreach(bool automatic in new[]{false,true}){
                var m=New();m.AutoGirl=automatic;
                for(int i=1;i<=30;i++)
                    m.Step(i*.02,origin+new V(i*8,0),screen,1,0,0,0,true);
                Assert(Math.Abs(m.Light-.49)<.002,"moving over text");
                V stop=m.Pointer;
                for(int i=1;i<=750;i++){
                    m.Step(.6+i*.02,stop,screen,1,0,0,0,true);
                    Assert(Math.Abs(m.Light-.49)<.002,"text opacity after "+i*20+" ms at rest");
                    if(i==400)Assert(m.Sleep>.99,"sleep over text");
                }
                Assert(m.Maiden==automatic && (!automatic || m.Shift>.999),"automatic setting over text");
                // The cursor shape can change under a stationary mouse.
                for(int i=1;i<=30;i++)m.Step(15.6+i*.02,stop,screen,1,0,0,0,false);
                Assert(m.Light>.999 && m.Maiden==automatic,"leave text without movement");
                for(int i=1;i<=30;i++)m.Step(16.2+i*.02,stop,screen,1,0,0,0,true);
                Assert(Math.Abs(m.Light-.49)<.002 && m.Maiden==automatic,"text appears below sleeping pet");
                for(int i=1;i<=30;i++)m.Step(16.8+i*.02,stop+new V(i,0),screen,1,1,0,0,true);
                Assert(Math.Abs(m.Light-.12)<.002 && !m.Maiden,"dragging over text wakes pet");
                for(int i=1;i<=75;i++)m.Step(17.4+i*.02,m.Pointer,screen,1,0,0,0,true);
                Assert(Math.Abs(m.Light-.49)<.002,"release and rest over text");
                Sim(m,19.6);
                Assert(m.Light>.999,"full opacity outside text");
            }
            Pass("text opacity during motion, pause, sleep, transformation, cursor changes and selection");
        }
        static void Interaction() {
            for(int dir=-1;dir<=1;dir+=2){
                for(int n=0;n<3;n++){
                    Motion m=New();double period=.46+n*.46;
                    for(int i=1;i<=48;i++){
                        double angle=(double)i/48*dir*2*Math.PI;
                        var point=origin+new V(65*Math.Cos(angle),58*Math.Sin(angle));
                        m.Step(period*i/48,point,screen,1,0,0,0,false);
                    }
                    Sim(m,period+.36);
                    Assert(m.Play>.8,"circle "+period+", dir "+dir);
                }
            }
            Motion shake=New();
            for(int i=1;i<=48;i++){
                V p=origin+new V(63*Math.Sin(i*.32),2);
                shake.Step(i/60.0,p,screen,1,0,0,0,false);
            }
            Sim(shake,1.15);Assert(shake.Dizzy>.95,"shake");
            var roll=New();
            roll.Step(.12,origin,screen,1,0,0,120,false);Sim(roll,.4);
            Assert(roll.Roll>.98 && roll.RollAngle<0,"wheel");
            var click=New();click.Step(.06,origin,screen,1,0,1,0,false);
            Sim(click,.16);Assert(click.Pat>.97 && click.Paw==1,"short press");
            var quiet=New();quiet.Quiet=true;
            quiet.Step(.1,origin,screen,1,0,0,120,true);Sim(quiet,.27);Assert(quiet.Roll==0,"quiet wheel");
            Sim(quiet,10.2);Assert(quiet.Maiden,"quiet idle");
            Motion drag=New();
            for(int i=1;i<=32;i++)drag.Step(i*.016,origin+new V(i*3,10),screen,1,1,0,0,true);
            Assert(drag.Light<.14,"text drag fade");
            var pet=New();Sim(pet,2);
            using(Renderer r=new Renderer()){
                r.Frame(pet);
                V first=pet.Pos+pet.Head;
                double love=0;
                for(int i=1;i<=56;i++){
                    double t=i/60.0;
                    V p=t<.15?V.Lerp(origin,first,t/.15):first+new V(9*Math.Sin(t*23),3);
                    pet.Step(2+t,p,screen,1,0,0,0,false);r.Frame(pet);
                    love=Math.Max(love,pet.Cuddle);
                }
                Assert(love>.8,"petting the head");
            }
            Pass("circles both ways, shake, petting, click, scroll, text selection, effects switch");
        }
        // Verify the actual rendered light on transparent pixels, including
        // a tiny cursor on a non-primary monitor. Eye colour is outside the ROI.
        static int Tone(Cell cell,V at,double rx,double ry,int kind) {
            int count=0;cell.Pixels();
            double z=cell.Scale,x=cell.X+at.X*z,y=cell.Y+at.Y*z;
            for(int j=(int)(y-ry*z);j<=y+ry*z;j++)
            for(int i=(int)(x-rx*z);i<=x+rx*z;i++){
                Color c=cell.Pic.GetPixel(i,j);
                if(c.A<80)continue;
                if(kind==0?c.R>191 && c.R>c.G+40 && c.B>c.G:
                   kind==1?c.R>180 && c.R>c.B+85 && c.G>106:
                   c.B>185 && c.B>c.R+75 && c.G>134)count++;
            }
            return count;
        }
        static void Pounces(){
            foreach(int key in new[]{1,2})
            foreach(int side in new[]{1,-1})
            foreach(double z in new[]{.74,1.56})using(var cell=new Cell(z)){
                V p=side>0?origin:new V(screen.Right-105*z,origin.Y);
                var m=new Motion();m.Reset(0,p,screen,z);
                var cat=new Kitten();
                for(int i=1;i<=40;i++)m.Step(i*.025,p,screen,z,0,0,0,false);
                cat.Draw(cell.Clean(),m);
                double firstHead=cat.LastHead.Y,impact=key==1?.107:.141;
                double raised=0,low=0;
                double[] times={0,impact*.52,impact*.93,impact+.025,impact+.134,impact+.182,.46,.69};
                foreach(double t in times){
                    int hit=t==0?key:0;
                    m.Step(1+t,p,screen,z,hit,hit,0,false);cat.Draw(cell.Clean(),m);
                    string msg=" key="+key+" side="+side+" size="+z+" t="+t;
                    Assert(m.Side==side && m.Tap.Number==1,"single press"+msg);
                    if(t==times[1]){
                        V paw=key==1?cat.NearFoot:cat.FarFoot;
                        V brace=key==2?cat.NearFoot:cat.FarFoot;
                        Assert((cat.StrikePoint-paw).Length<.01 && paw.Y<(key==1?-40:-54),"lift"+msg);
                        Assert(brace.Y> -6 && Math.Abs(brace.X)<10,"weight on opposite paw"+msg);
                        Assert(Tone(cell,paw,9,9,0)>27*z*z,"visible pink toe pads"+msg);
                        raised=cat.LastHead.Y;
                        Assert(raised<firstHead-3,"head lifted"+msg);
                    }
                    if(t<impact)Assert(cat.StampNumber==0,"no early flash"+msg);
                    if(t==times[3]){
                        low=cat.LastHead.Y;
                        Assert(m.Tap.Pose.Shut>.95 && low-raised>23,"squash and shut eyes"+msg);
                        Assert(cat.StampNumber==1 && (cat.StampAt-m.Pointer).Length<7*z,"contact near cursor"+msg);
                        Assert(m.Tap.Pose.Crush>(key==1?.98:1.18),"impact power"+msg);
                        Assert(Tone(cell,cat.StrikePoint+new V(-side*20,3),23,17,key)>47*z*z,"coloured burst"+msg);
                    }
                    if(t==times[4])Assert(m.Tap.Pose.Spring>.97 && low-cat.LastHead.Y>11,"rebound"+msg);
                    if(t==times[5])Assert(Tone(cell,new V(-side*49,-16),12,12,key)>13*z*z,"coloured paw print"+msg);
                    if(t==times[7])Assert(m.Pat==0 && !m.Tap.Live && !m.NeedWide && cat.StampNumber==0,"cleanup"+msg);
                }
            }
            using(var cell=new Cell(.74)){
                var cat=new Kitten();
                foreach(int key in new[]{1,2,3,4}){
                    var m=New();V mark=new V();
                    for(int i=0;i<=100;i++){
                        double t=i*.016;
                        V p=origin+new V(-Math.Max(0,t-.19)*115,0);
                        m.Step(t,p,screen,1,i<68?key:0,i==0?key:0,0,false);
                        cat.Draw(cell.Clean(),m);
                        Assert(m.Tap.Number==1,"one impact through long drag and release");
                        if(i==11){
                            Assert(cat.StampNumber==1,"stamp on hold");mark=cat.StampAt;
                            if(key>2)Assert(m.Paw==0 && (cat.NearFoot-cat.FarFoot).Length>13,"double paw lanes");
                        }
                        if(i>11 && i<28)Assert((cat.StampAt-mark).Length<.001,"print pinned to desktop");
                        if(i==63)Assert(m.Pat>.99 && !m.Tap.Wide,"hold without new glow");
                    }
                    Assert(!m.Tap.Live && m.Pat==0,"released");
                }
                foreach(int second in new[]{1,2})foreach(double step in new[]{.008,.016,.033,.054}){
                    var m=New();int contacts=0,last=0;
                    for(int i=0;i*step<1;i++){
                        int hit=i==0?1:i==(int)Math.Ceiling(.062/step)?second:0;
                        m.Step(i*step,origin,screen,1,0,hit,0,false);cat.Draw(cell.Clean(),m);
                        if(cat.StampNumber!=0 && cat.StampNumber!=last){
                            Assert(cat.PreviousNumber==last,"previous impact retained");
                            last=cat.StampNumber;contacts++;
                        }
                    }
                    Assert(contacts==2 && m.Tap.Number==2,"buffered double click at "+step);
                }
                var multi=New();
                for(int i=0;i<70;i++){
                    int held=i<6?1:i<11?3:1;
                    multi.Step(i*.016,origin,screen,1,held,0,0,false);
                }
                Assert(multi.Tap.Number==2,"no replay on releasing second button");
                foreach(bool quiet in new[]{false,true}){
                    var m=New();
                    for(int i=0;i<32;i++){
                        m.Quiet=quiet && i<9;
                        m.Step(i*.016,origin,screen,1,0,i==0?1:0,0,!quiet && i<9);
                        cat.Draw(cell.Clean(),m);
                        Assert(cat.StampNumber==0,"no deferred flash after text selection or effects off");
                        if(i==7)Assert(m.Pat>.95,"retain gesture without flash");
                    }
                }
                var wake=New();Sim(wake,13);
                for(int i=0;i<40;i++){
                    wake.Step(13+i*.016,origin,screen,1,0,i==0?2:0,0,false);
                    cat.Draw(cell.Clean(),wake);
                    if(i<17)Assert(wake.Pat==0,"let cat emerge before the stroke");
                }
                Assert(!wake.Maiden && cat.StampNumber==1,"waking click is delivered");
            }
            Pass("paw height, pads, support, contact, two palettes, spring, double click, drag, wake, text suppression");
        }
        static void PounceEdges(){
            var monitor=new Rectangle(-1920,-180,1920,1080);
            using(var painter=new Renderer())
            foreach(double z in new[]{.74,1.56,2.5})
            foreach(int key in new[]{1,2,4})
            foreach(int side in new[]{-1,1}){
                var p=new V(side<0?monitor.Left:monitor.Right-1,monitor.Bottom-1);
                var m=new Motion();m.Reset(0,p,monitor,z);painter.Clear();
                foreach(int ms in new[]{0,67,96,125,168,196,231,311,354}){
                    m.Step(ms*.001,p,monitor,z,0,ms==0?key:0,0,false);
                    using(Bitmap b=painter.Frame(m).Snapshot()){
                        Rectangle v=Visible(b);
                        Assert(v.Left>0 && v.Top>0 && v.Right<b.Width && v.Bottom<b.Height,"unclipped paw light");
                        v.Offset((int)Math.Round(m.Pos.X)-b.Width/2,(int)Math.Round(m.Pos.Y)-(int)Math.Ceiling(290*m.Scale)-2);
                        Assert(monitor.Contains(v),"paw light monitor "+v+" z="+z+" key="+key+" t="+ms);
                    }
                }
            }
            Pass("screen-edge swings and flashes at 3 scales, both directions, negative origin");
        }
        static Rectangle Visible(Bitmap b){
            int minX=b.Width,minY=b.Height,maxX=-1,maxY=-1;
            var data=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
            try{
                byte[] row=new byte[b.Width*4];
                for(int y=0;y<b.Height;y++){
                    Marshal.Copy(IntPtr.Add(data.Scan0,y*data.Stride),row,0,row.Length);
                    for(int x=0;x<b.Width;x++){
                        if(row[x*4+3]<6)continue;
                        minX=Math.Min(minX,x);minY=Math.Min(minY,y);maxX=Math.Max(maxX,x);maxY=Math.Max(maxY,y);
                    }
                }
            }finally{b.UnlockBits(data);}
            return Rectangle.FromLTRB(minX,minY,maxX+1,maxY+1);
        }
        static bool SamePixels(Bitmap a,Bitmap b){
            if(a.Size!=b.Size)return false;
            Rectangle rect=new Rectangle(Point.Empty,a.Size);
            var first=a.LockBits(rect,ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
            try {
                var next=b.LockBits(rect,ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
                try {
                    var left=new int[a.Width];var right=new int[a.Width];
                    for(int row=0;row<a.Height;row++){
                        Marshal.Copy(IntPtr.Add(first.Scan0,row*first.Stride),left,0,a.Width);
                        Marshal.Copy(IntPtr.Add(next.Scan0,row*next.Stride),right,0,a.Width);
                        for(int j=0;j<left.Length;j++)if(left[j]!=right[j])return false;
                    }
                    return true;
                } finally {b.UnlockBits(next);}
            } finally {a.UnlockBits(first);}
        }
        static void Continuity(){
            int trials=0;
            using(var renderer=new Renderer()){
                foreach(bool mirror in new[]{false,true})
                foreach(double phase in new[]{.08,.34,.64,.82,.95,1.021,1.26,1.48,1.54,2.23,3.55,6.12,10.38})
                foreach(int action in new[]{0,1,2}){
                    var m=New();V start=mirror?new V(1783,531):origin;
                    m.Reset(0,start,screen,1);m.Quiet=trials%5==2;
                    Sim(m,10);Sim(m,10+phase);
                    Assert(m.Maiden && m.StageSide==(mirror?-1:1),"entrance direction");
                    var pos=m.Pos;double end=m.T+.016;
                    V point=start+(action==0?new V(39,-7):new V());
                    using(var before=renderer.Frame(m).Snapshot()){
                        m.Step(end,point,screen,1,0,action==1?1:0,action==2?120:0,false);
                        Assert(!m.Maiden && m.ReturnAge==0,"return starts on input");
                        Assert((pos-m.Pos).Length<.01,"initial return stays anchored");
                        using(var after=renderer.Frame(m).Snapshot())
                            Assert(SamePixels(before,after),"initial return pixels at "+phase);
                    }
                    for(int j=1;j<=5;j++){
                        Sim(m,end+j*.102);
                        using(var next=renderer.Frame(m).Snapshot()){
                            var area=Visible(next);
                            Assert(area.Width>20 && area.Height>20,"no blank return frame");
                            if(j==5)Assert(area.Width<177 && area.Height<174,"dream cleared on return");
                        }
                    }
                    trials++;
                }
            }
            Pass(trials+" interrupted entrances and poses, first return frame pixel-identical, no empty frames");
        }
        static void SleepScene(){
            using(var renderer=new Renderer()){
                foreach(bool right in new[]{false,true}) {
                    var m=New();
                    V anchor=right?new V(1789,540):origin;
                    m.Reset(0,anchor,screen,1);
                    m.AutoGirl=false;
                    Sim(m,8);
                    Assert(m.Sleep>.995 && m.Loaf>.995 && m.Pillow>.995,"settled on pillow");
                    V home=m.Pos;
                    // A twitch across a text boundary must leave the sleeping
                    // pose and anchor alone, even before the ten second mark.
                    for(int i=1;i<=96;i++){
                        V p=anchor+(i%2==0?new V(6,0):new V(-4,4));
                        m.Step(8+i/60.0,p,screen,1,0,0,0,i%2==0);
                        Assert((m.Pos-home).Length<.11 && m.Sleep>.995,"still while sleeping");
                    }
                    m.AutoGirl=true;
                    Sim(m,9.999);Assert(!m.Maiden,"still a cat at 9999 ms");
                    Sim(m,10);
                    Assert(m.Maiden && (m.Pos-home).Length<.11,"sleep begins at the old pillow");
                    double growth=-1;
                    V prev=m.Pos;
                    for(int i=0;i<=145;i++){
                        double t=10+i/60.0;
                        Sim(m,t);
                        double size=Motion.Growth(m.MagicAge);
                        Assert(size>=growth && size<=1,"monotone growth");
                        Assert(m.Maiden && m.Sleep>.995 && m.Pillow>.995 && m.Loaf>.995,"never wakes in dream");
                        Assert((m.Pos-prev).Length<1.12 && m.StageSide==(right?-1:1),"no jump or flip");
                        if(i%4==0)using(var frame=renderer.Frame(m).Snapshot()){
                            var area=Visible(frame);
                            Assert(area.Width>=68 && area.Height>=48,"solid entrance "+i);
                        }
                        growth=size;prev=m.Pos;
                    }
                    Assert(growth==1 && m.Shift==1 && Math.Abs(m.Pos.Y-home.Y+7)<.01,"arrives on cloud");
                    m.Quiet=true;
                    using(var a=renderer.Frame(m).Snapshot()){
                        Sim(m,13.88);
                        using(var b=renderer.Frame(m).Snapshot()){
                            Assert(!SamePixels(a,b),"quiet mode still breathes");
                            var rect=Visible(b);
                            Assert(rect.Width>=234 && rect.Height>=158,"sleeping figure visible");
                        }
                    }
                    var manual=New();manual.AutoGirl=false;
                    manual.Trick("moon",0);
                    Sim(manual,.81);
                    Assert(manual.Maiden && manual.Sleep>.97 && manual.Loaf>.97 && manual.Pillow>.99,
                        "tray first folds down into sleep");
                    Sim(manual,2.22);
                    Assert(manual.Sleep>.999 && manual.Maiden,"tray does not reopen eyes");
                }
            }
            Pass("closed eyes, star pillow, quiet breathing, manual sleep, continuous growth on both sides");
        }
        static void Edges(){
            using(var renderer=new Renderer()){
                foreach(var monitor in new[]{screen,new Rectangle(-1280,-290,1280,720)})
                foreach(double d in new[]{.74,1.25,1.95,2.5}){
                    V[] p={new V(monitor.Left,monitor.Top),new V(monitor.Right-1,monitor.Top),
                          new V(monitor.Left,monitor.Bottom-1),new V(monitor.Right-1,monitor.Bottom-1)};
                    foreach(var v in p){
                        var m=new Motion();
                        m.Reset(0,v,monitor,d);
                        Assert(m.Scale<=d && m.Scale*328<=Math.Min(monitor.Width,monitor.Height)+.0001,"fit largest scene");
                        for(int i=1;i<=300;i++){
                            m.Step(i*.05,v,monitor,d,0,0,0,false);
                            if(i!=46 && i!=140 && i!=206 && i!=212 && i!=216 && i!=219 &&
                                i!=224 && i!=226 && i!=238 && i!=245 && i!=268 && i!=300)continue;
                            bool wide=m.NeedWide;
                            using(Bitmap b=renderer.Frame(m).Snapshot()) {
                                Rectangle visible=Visible(b);
                                Assert(visible.Width>20 && visible.Height>20,"nonempty layer");
                                Assert(visible.X>0 && visible.Y>0 && visible.Right<b.Width && visible.Bottom<b.Height,"layer borders");
                                visible.Offset((int)Math.Round(m.Pos.X)-b.Width/2,
                                    (int)Math.Round(m.Pos.Y)-(int)Math.Ceiling((wide?290:148)*m.Scale)-2);
                                Assert(monitor.Contains(visible),"monitor bounds "+monitor+" art="+visible+" scale="+d+" at "+i*.05);
                            }
                        }
                    }
                }
            }
            Pass("four corners, negative monitor offsets, four sizes, transparent layer");
        }
        [DllImport("user32.dll")] static extern bool DestroyCursor(IntPtr handle);
        [DllImport("user32.dll")] static extern bool GetIconInfo(IntPtr h,out IconData data);
        [DllImport("user32.dll")] static extern int GetGuiResources(IntPtr h,uint flags);
        [StructLayout(LayoutKind.Sequential)] struct IconData{public int Type,X,Y;public IntPtr Mask,Color;}
        static int BluePixels(Bitmap b,Rectangle rect) {
            int count=0;
            for(int y=rect.Top;y<rect.Bottom;y++)for(int x=rect.Left;x<rect.Right;x++) {
                Color pixel=b.GetPixel(x,y);
                if(pixel.A>180 && pixel.B>127 && pixel.B-pixel.R>66)count++;
            }
            return count;
        }
        static void CoatAndPose(){
            using(var art=Puppet.Load("Ragdoll.png")) {
                Assert(art.Width==1536 && art.Height==1024 && art.GetPixel(0,0).A==0,"transparent sleeping art");
                Color middle=art.GetPixel(374,328),ear=art.GetPixel(474,151);
                Assert(middle.A>=248 && middle.R>200 && ear.A>=248 && ear.B>ear.R,"ivory fringe and blue ear");
            }
            foreach(double z in new[]{.74,1,1.25,2.5})using(var cell=new Cell(z)) {
                var cat=new Kitten();
                var m=New();
                foreach(double age in new[]{1.25,5,8}) {
                    Sim(m,age);m.Face=0;
                    cat.Draw(cell.Clean(),m);
                    cell.Pixels();
                    int x=cell.X+(int)Math.Round(cat.LastHead.X*z);
                    int y=cell.Y+(int)Math.Round(cat.LastHead.Y*z);
                    // The head tilts toward the pillow. Sample across the
                    // centre of the forehead to accommodate subpixel rotation.
                    int pale=0;
                    for(int j=-(int)Math.Ceiling(5*z);j<=(int)Math.Ceiling(5*z);j++){
                        Color blaze=cell.Pic.GetPixel(x+j,y-(int)Math.Round(4*z));
                        if(blaze.R>216 && blaze.G>216 && blaze.A==255)pale++;
                    }
                    Assert(pale>=2*z,"ivory blaze at "+age+", "+z+" n="+pale);
                    int w=(int)Math.Ceiling(16*z),h=(int)Math.Ceiling(11*z);
                    foreach(int j in new[]{-1,1}){
                        int n=BluePixels(cell.Pic,new Rectangle(j<0?x-w:x,y-h,w,2*h));
                        Assert(age<7?n>5*z*z:n==0,"blue iris or closed lid at "+age+", "+z+", side "+j+" n="+n);
                    }
                }
                using(var figure=new Puppet()){
                    figure.Prepare(z);
                    foreach(int side in new[]{1,-1}){
                        var save=cell.G.Save();cell.G.ScaleTransform(side,1);
                        int[] first=null;
                        foreach(double t in new[]{2.52,3.5,4.44,6.02,7.9,10.8,13.8,16.88}){
                            cell.Clean();figure.Draw(cell,t,false);
                            int[] pixels=cell.Pixels();
                            // Follow the visible hand continuously to the shoulder.
                            // The hand and cuff rest on the cushion even as the
                            // chest rises and both ears flick independently.
                            PointF[] joints={new PointF(288,705),new PointF(365,707),new PointF(408,733),
                                new PointF(460,747),new PointF(518,781),new PointF(644,830),
                                new PointF(717,724),new PointF(718,562)};
                            for(int i=1;i<joints.Length;i++){
                                for(int k=0;k<=9;k++){
                                    double u=k/9.0;
                                    double px=Ease.Mix(joints[i-1].X,joints[i].X,u);
                                    double py=Ease.Mix(joints[i-1].Y,joints[i].Y,u);
                                    int x=(int)Math.Floor(cell.X+side*(px*Puppet.Unit-93)*z);
                                    int y=(int)Math.Floor(cell.Y+(py*Puppet.Unit-118)*z);
                                    int off=x+cell.W*y;
                                    Assert((uint)pixels[off]>>24>=245,"solid arm at "+i+", z="+z);
                                    if(i>=2 && i<=5 && first!=null)
                                        Assert(pixels[off]==first[off],"stable wrist at "+px+", z="+z);
                                }
                            }
                            if(first==null)first=(int[])pixels.Clone();
                        }
                        cell.G.Restore(save);
                    }
                }
            }
            Pass("bicolour face, open and sleeping eyes, mirrored shoulder-to-hand continuity and anchored wrist at 4 scales");
        }
        static void AllLooks(){
            int poses=0,breaks=0;
            Rectangle work=new Rectangle(-1440,-227,1440,900);
            using(var render=new Renderer()) {
                foreach(Dream d in Enum.GetValues(typeof(Dream)))
                foreach(double factor in new[]{.74,1.25,2.5})
                foreach(Pet p in Enum.GetValues(typeof(Pet)))
                foreach(int edge in new[]{0,1,2,3}){
                    var v=new V((edge&1)==0?work.Left:work.Right-1,(edge&2)==0?work.Top:work.Bottom-1);
                    var m=new Motion{Companion=p,Scene=d,Quiet=edge==3};
                    render.Clear();m.Reset(0,v,work,factor);
                    string info=p+"/"+d+" "+factor+" edge="+edge;
                    double end=edge==0?11.08:edge==1?10.66:edge==2?12.6:15.0;
                    foreach(double time in new[]{.64,7.12,10.0,10.36,10.64,10.86,11.13,11.48,12.38,end}){
                        if(time>end)continue;
                        while(m.T<time)m.Step(Math.Min(time,m.T+.05),v,work,factor,0,0,0,false);
                        Assert(m.Maiden==(time>=10),"trigger "+info);
                        using(var frame=render.Frame(m).Snapshot()){
                            Rectangle ink=Visible(frame);
                            Assert(ink.Width>22 && ink.Height>20,"visible "+info);
                            Assert(ink.X>0 && ink.Y>0 && ink.Right<frame.Width && ink.Bottom<frame.Height,"no layer clipping "+info+" "+time);
                            ink.Offset((int)Math.Round(m.Pos.X)-frame.Width/2,
                                (int)Math.Round(m.Pos.Y)-(int)Math.Ceiling((frame.Height>250*m.Scale?290:148)*m.Scale)-2);
                            Assert(work.Contains(ink),"monitor fit "+info+" t="+time+" "+ink);
                            poses++;
                            if(time==end) {
                                m.Step(end+.015,v,work,factor,0,1,0,false);
                                using(var exit=render.Frame(m).Snapshot())Assert(SamePixels(frame,exit),"smooth interruption "+info);
                                breaks++;
                            }
                        }
                    }
                    for(int n=1;n<=5;n++){
                        m.Step(end+.015+.082*n,v,work,factor,0,0,0,false);
                        using(var f=render.Frame(m).Snapshot())Assert(Visible(f).Width>20,"return visible "+info);
                    }
                }
            }
            Pass(poses+" poses and "+breaks+" interruptions, both cats, four dreams, four corners, three scales");
        }
        static void Preferences(){
            string dir=Path.Combine(Path.GetTempPath(),"MoTuan.Profile."+Guid.NewGuid().ToString("N"));
            string path=Path.Combine(dir,"preferences.ini");
            Directory.CreateDirectory(dir);
            try {
                File.WriteAllText(path,"Dot=1\nMagic=0\nEffects=0\nHideFull=1\nSize=0\nTolerance=6\n");
                Prefs.ReadFrom(path);
                Assert(Prefs.Companion==Pet.Ragdoll && Prefs.Scene==Dream.Cloud && Prefs.Size==0 && !Prefs.Magic && !Prefs.Effects,"import 3.2.1 preferences");
                foreach(Pet p in Enum.GetValues(typeof(Pet)))foreach(Dream d in Enum.GetValues(typeof(Dream))){
                    Prefs.Companion=p;Prefs.Scene=d;Prefs.Magic=d!=Dream.Raven;
                    Assert(Prefs.SaveTo(path),"atomic save");Prefs.ReadFrom(path);
                    Assert(Prefs.Scene==d && Prefs.Companion==p && Prefs.Magic==(d!=Dream.Raven),"roundtrip "+p+" "+d);
                    Assert(Prefs.Size==0 && Prefs.Tolerance==6 && !Prefs.Effects && Prefs.HideFull && Prefs.Dot,"keep all settings");
                }
                File.WriteAllText(path,"Pet=99\nDream=Raven, Yue\nSize=44\nTolerance=-1");
                Prefs.ReadFrom(path);
                Assert(Prefs.Companion==Pet.Ragdoll && Prefs.Scene==Dream.Cloud && Prefs.Size==1 && Prefs.Tolerance==6,"invalid settings safe");
                Assert(!Prefs.SaveTo(dir),"failed save is reported");
                using(var bus=new LocalChannel(@"Local\MoTuan.Test."+Guid.NewGuid().ToString("N"),true)){
                    bus.Send(Command.Studio);Assert(bus.Take()==Command.Studio && bus.Take()==Command.None,"single command");
                    bus.Report(11,false,2,0,-1,false,true);
                    Assert(bus.Status().Contains("state=studio") && bus.Status().Contains("studio=1"),"studio diagnostics");
                }
            }finally{File.Delete(path);Directory.Delete(dir);}
            Pass("old, corrupt and all new settings, write failure, command and status");
        }
        // Exercise the form's event handlers on an invisible handle. No
        // SendInput, cursor warping or changes to the real preference file.
        static void Touch(StudioForm f,Pick id,MouseButtons button) {
            RectangleF r=StudioView.Areas[(int)id];
            int x=(int)((r.Left+r.Width*.5)*f.ClientSize.Width/StudioView.Width);
            int y=(int)((r.Top+r.Height*.5)*f.ClientSize.Height/StudioView.Height);
            MouseEventArgs e=new MouseEventArgs(button,1,x,y,0);
            foreach(string name in new[]{"OnMouseDown","OnMouseUp"})
                typeof(StudioForm).GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic).Invoke(f,new object[]{e});
        }
        static void Portraits() {
            using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Cards.png"))
            using(var original=new Bitmap(stream))
            using(var loaded=Puppet.Load("Cards.png")){
                Assert(loaded.Width==1216 && loaded.Height==304,"four portrait tiles");
                for(int n=0;n<4;n++){
                    int opaque=0;
                    for(int y=5;y<304;y+=17)for(int x=304*n+4;x<304*(n+1);x+=17){
                        var expected=original.GetPixel(x,y);
                        if(expected.A<240)continue;
                        opaque++;
                        // Converting to premultiplied alpha can round by one.
                        Color actual=loaded.GetPixel(x,y);
                        Assert(actual.A==expected.A && Math.Abs(actual.R-expected.R)<=1 &&
                            Math.Abs(actual.G-expected.G)<=1 && Math.Abs(actual.B-expected.B)<=1,
                            "portrait sample "+n+" at "+x+","+y+" expected "+expected+" actual "+actual);
                    }
                    Assert(opaque>100,"nonempty portrait "+n);
                }
                foreach(int dpi in new[]{96,120,144,192}) {
                    using(var target=new Bitmap(1216,304,PixelFormat.Format32bppPArgb)){
                        target.SetResolution(dpi,dpi);
                        using(var canvas=Graphics.FromImage(target))Ink.Blit(canvas,original,0,0);
                        Assert(SamePixels(loaded,target),"pixel mapping at "+dpi+" DPI");
                    }
                }
            }
            Pass("four exact portrait crops, 100 / 125 / 150 / 200% DPI");
        }
        static void Studio() {
            int changes=0;
            Func<Pet,Dream,bool,bool> update=delegate(Pet pet,Dream scene,bool magic){++changes;return true;};
            var proc=Process.GetCurrentProcess();
            int baseline=-1;
            for(int run=0;run<5;run++) {
                using(var f=new StudioForm(update)){
                    f.Sync(Pet.Ragdoll,Dream.Cloud,true,false);
                    var v=f.View;
                    var h=f.Handle;
                    Assert(!f.Visible && h!=IntPtr.Zero,"test form stays hidden");
                    var tick=typeof(StudioForm).GetMethod("UpdateScene",BindingFlags.NonPublic|BindingFlags.Instance);
                    f.SuspendPreview(true);
                    tick.Invoke(f,new object[]{null,EventArgs.Empty});
                    Assert(v.Live.Clock==0,"locked preview ignores pending tick");
                    f.SuspendPreview(false);
                    tick.Invoke(f,new object[]{null,EventArgs.Empty});
                    Assert(v.Live.Clock>0 && v.Live.Clock<=.091,"preview resumes with bounded elapsed time");
                    int prior=changes;
                    using(var picture=new Bitmap(f.ClientSize.Width,f.ClientSize.Height)){
                        f.DrawToBitmap(picture,f.ClientRectangle);
                        Assert(picture.GetPixel(picture.Width/2,picture.Height/2).A==255,"paint actual form");
                    }
                    Touch(f,Pick.Black,MouseButtons.Left);
                    Assert(v.Pet==Pet.Black && v.Dream==Dream.Cloud && changes==prior+1,"change cat only");
                    Touch(f,Pick.Magic,MouseButtons.Left);
                    Assert(!v.Magic && v.Live.Mode==PreviewMode.Doze,"sleep only");
                    v.Live.Advance(11);
                    Assert(!v.Live.Pose.Maiden && v.Live.Pose.Sleep>.98,"no automatic dream");
                    Touch(f,Pick.Moon,MouseButtons.Left);
                    v.Live.Advance(3);
                    Assert(v.Live.Pose.Maiden && !v.Magic && changes==prior+2,"manual preview independent");
                    Touch(f,Pick.Stage,MouseButtons.Right);
                    Assert(v.Live.LastPaw==2 && !v.Live.Pose.Maiden,"right preview");
                    Touch(f,Pick.Pat,MouseButtons.Left);
                    Assert(v.Live.LastPaw==1 && changes==prior+2,"left preview");
                    Touch(f,Pick.Nap,MouseButtons.Left);v.Live.Advance(2);
                    Assert(!v.Live.Pose.Maiden && v.Live.Pose.Sleep>.98,"try nap");
                    for(int j=0;j<4;j++){
                        Touch(f,(Pick)(j+2),MouseButtons.Left);
                        Assert(v.Dream==(Dream)j && v.Pet==Pet.Black && v.Magic,"pick dream "+j);
                        v.Live.Advance(2.9);
                        Assert(v.Live.Pose.Maiden && v.Live.Pose.Scene==v.Dream,"play dream "+j);
                        if(run==0)using(var b=new Bitmap(1145,745))using(var g=Graphics.FromImage(b))v.Draw(g,1.25);
                    }
                    Assert(changes==prior+6 && !v.SaveFailed,"one save per change");
                    v.Select(Pick.Ragdoll,delegate{return false;});
                    Assert(v.SaveFailed && v.Pet==Pet.Ragdoll,"warn about write failure");
                    v.Select(Pick.Ragdoll,update);
                    Assert(!v.SaveFailed && changes==prior+7,"retry save");
                    f.Sync(Pet.Black,Dream.Yue,false,true);
                    Assert(v.Paused && v.Pet==Pet.Black && v.Dream==Dream.Yue && !v.Magic,"external state sync");
                    Touch(f,Pick.Close,MouseButtons.Left);
                    Assert(f.IsDisposed,"close via X");
                }
                if(run==0)baseline=GetGuiResources(proc.Handle,0);
            }
            int delta=GetGuiResources(proc.Handle,0)-baseline;
            Assert(delta<=8,"studio GDI leak "+delta);
            Pass("5 open / close cycles, real form paint, selection, left and right, preview, lock, pause and retry, GDI delta "+delta);
        }
        static void Platform(){
            for(int n=32;n<=96;n+=8){
                IntPtr h=PointerStyle.NativeDot(n);
                IconData data;
                Assert(GetIconInfo(h,out data),"cursor resource");
                Assert(data.Type==0 && data.X==n/2 && data.Y==n/2,"dot hotspot");
                Win.DeleteObject(data.Color);Win.DeleteObject(data.Mask);DestroyCursor(h);
            }
            foreach(int n in new[]{16,20,24,32,40,48,64,96,128})
            using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream("MoTuan.ico"))
            using(var i=new Icon(s,new Size(n,n)))
            using(var clone=(Icon)i.Clone())
            using(var b=clone.ToBitmap()){
                Assert(i.Handle!=IntPtr.Zero && b.Width==n,"tray icon "+n);
                var fur=b.GetPixel(n/2,n/2);
                Assert(fur.A>245 && fur.R>195 && fur.G>190 && b.GetPixel(0,0).A==0,"ivory tray blaze "+n);
                int blue=BluePixels(b,new Rectangle(0,n/2,n,n/4+1));
                Assert(blue>=2,"tray blue eyes "+n);
            }
            using(var bus=new LocalChannel(@"Local\MoTuan.Test."+Guid.NewGuid().ToString("N"),true))
            using(var win=new Desktop(bus))
            using(var painter=new Renderer()){
                IntPtr h=win.Handle;
                int flags=Win.GetWindowLong(h,-20);
                int need=0x80000|0x20|0x80|0x08000000|0x8;
                Assert((flags&need)==need,"layered, transparent, no activate, topmost window");
                Assert(Win.MouseEvents(h,true),"register mouse");
                Assert(Win.MouseEvents(h,false),"unregister mouse");
                var m=New();Sim(m,1.1);
                Assert(painter.Frame(m).Present(h,m),"UpdateLayeredWindow cat");
                Sim(m,10.96);
                Assert(painter.Frame(m).Present(h,m),"UpdateLayeredWindow dream");
                Assert(!win.Visible,"no visible test window");
            }
            Pass("nine cursor sizes, tray, native click-through, raw mouse, hidden UpdateLayeredWindow");
        }
        static void Performance(){
            using(var process=Process.GetCurrentProcess())
            using(var painter=new Renderer()){
                Motion m=New();
                m.Reset(0,origin,screen,1.25);painter.Frame(m);
                int count=GetGuiResources(process.Handle,0);
                var watch=Stopwatch.StartNew();
                double milli=0;
                for(int j=1;j<=840;j++){
                    double t=j*.016;
                    var p=origin+(t<2?new V(155*Math.Sin(t*3),41*Math.Cos(t*3)):new V());
                    int tap=j<125 && j%11==1?(j%2==0?1:2):0;
                    m.Step(t,p,screen,1.25,0,tap,0,false);
                    painter.Frame(m);
                    if(j==520)milli=watch.Elapsed.TotalMilliseconds;
                }
                watch.Stop();GC.Collect();GC.WaitForPendingFinalizers();
                int increase=GetGuiResources(process.Handle,0)-count;
                Assert(increase<10,"GDI handles delta="+increase);
                Assert(m.Maiden,"long real rendering simulation");
                Console.WriteLine("PASS 840 frames, average {0:N2} ms/frame (cat {1:N2}), GDI delta {2}",
                    watch.Elapsed.TotalMilliseconds/840,milli/520,increase);
                double then=m.T;
                watch.Restart();
                for(int j=1;j<=300;j++){
                    m.Step(then+j/30.0,origin,screen,1.25,0,0,0,false);
                    painter.Frame(m);
                }
                watch.Stop();GC.Collect();GC.WaitForPendingFinalizers();
                increase=GetGuiResources(process.Handle,0)-count;
                Assert(m.Maiden && increase<10,"dream loop resources "+increase);
                Console.WriteLine("PASS 300 sleeping frames at 125%, average {0:N2} ms/frame, GDI delta {1}",
                    watch.Elapsed.TotalMilliseconds/300,increase);
            }
        }
        static void TimedRun() {
            using(var channel=new LocalChannel(@"Local\MoTuan.Clock."+Guid.NewGuid().ToString("N"),true))
            using(var win=new Desktop(channel))
            using(var painter=new Renderer())
            using(var ctx=new ApplicationContext())
            using(var timer=new System.Windows.Forms.Timer())
            using(var process=Process.GetCurrentProcess()) {
                var m=New();
                IntPtr h=win.Handle;
                m.Reset(0,origin,screen,1.25);
                Assert(painter.Frame(m).Present(h,m),"initialize hidden layer");
                int frames=0;
                double trigger=-1,returnAt=-1;
                Exception failure=null;
                long cpu=process.TotalProcessorTime.Ticks;
                var clock=Stopwatch.StartNew();
                timer.Interval=14;
                timer.Tick+=delegate{
                    try{
                        double t=clock.Elapsed.TotalSeconds;
                        V shake=frames%2==0?new V(-3,2):new V(3,-2);
                        V input=origin+(t<14.55?shake:new V(14,0));
                        bool overText=t<14.55;
                        m.Step(t,input,screen,1.25,0,0,0,overText);
                        if(overText && t>.75)Assert(Math.Abs(m.Light-.49)<.002,"timed text opacity");
                        if(t>=15.05)Assert(m.Light>.999,"timed exit from text");
                        Assert(painter.Frame(m).Present(h,m),"native update");
                        if(m.Maiden && trigger<0)trigger=t;
                        if(trigger>0 && !m.Maiden && returnAt<0)returnAt=t;
                        frames++;
                        int interval=t<1.2 || (t>9.85 && t<12.65) || t>=14.55?14:m.Maiden?31:30;
                        if(timer.Interval!=interval)timer.Interval=interval;
                        if(t>=15.1){timer.Stop();ctx.ExitThread();}
                    }catch(Exception e){failure=e;timer.Stop();ctx.ExitThread();}
                };
                timer.Start();Application.Run(ctx);
                if(failure!=null)throw failure;
                process.Refresh();
                double percent=(process.TotalProcessorTime.Ticks-cpu)/(1e5*clock.Elapsed.TotalSeconds*Environment.ProcessorCount);
                Console.WriteLine("Measured {0} native frames, {1:F3}s onset, {2:F3}s wake, {3:F2}% total CPU",frames,trigger,returnAt,percent);
                Assert(trigger>=10 && trigger<10.15,"real time activation");
                Assert(returnAt>=14.55 && returnAt<14.71,"real time return");
                Assert(!m.Maiden && m.ReturnAge>.43,"finished native return");
                Assert(!Win.IsWindowVisible(h),"timed test did not show a desktop overlay");
                Pass("Windows Forms clock and native layered surface");
            }
        }
        [STAThread] internal static int Main(string[] args){
            try{
                Application.EnableVisualStyles();
                Preferences();Portraits();Studio();AllLooks();
                Timing();TextOpacity();Interaction();Pounces();PounceEdges();CoatAndPose();Continuity();SleepScene();Edges();Platform();Performance();
                if(Environment.GetEnvironmentVariable("MOTUAN_REALTIME")=="1")TimedRun();
                Console.WriteLine("PASS "+checks+" checks.");
                if(args.Length>=2 && args[0]=="--preview")using(var p=new Preview())p.Write(args[1],Environment.GetEnvironmentVariable("MOTUAN_FFMPEG"));
                return 0;
            }catch(Exception ex){Console.Error.WriteLine(ex.ToString());return 1;}
        }
    }
}
