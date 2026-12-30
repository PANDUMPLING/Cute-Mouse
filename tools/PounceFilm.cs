using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace MoTuan {
    // Only the camera, labels and background differ from the desktop layer.
    // The slow section samples the same simulation every 5 ms.
    internal sealed class PounceFilm:IDisposable {
        const int W=1280,H=720,Fps=60,Frames=11*Fps;
        const int Gold=0xffcd72,Ice=0x84e3ff,White=0xfff4df,Dim=0xc2c2e3;
        static readonly Rectangle view=new Rectangle(0,0,W,H);
        static V P(double x,double y){return new V(x,y);}
        sealed class Player:IDisposable {
            readonly Motion m=new Motion();
            readonly Moonlight scene=new Moonlight();
            readonly Rectangle screen=new Rectangle(0,0,1920,1080);
            readonly V point;
            internal double Pressed=-20;
            internal int Button,Hits;
            internal Player(bool faceRight){
                point=P(faceRight?1800:660,550);
                m.Reset(0,point,screen,1);
                for(int i=1;i<=90;i++)m.Step(i/60.0,point,screen,1,0,0,0,false);
            }
            internal void Paint(Graphics g,double t,int hit,V place,double z) {
                if(hit!=0){Pressed=t;Button=hit;Hits++;}
                int down=t-Pressed<.067?Button:0;
                m.Step(1.5+t,point,screen,1,down,hit,0,false);
                var save=g.Save();
                g.TranslateTransform((float)place.X,(float)place.Y);
                g.ScaleTransform((float)z,(float)z);
                scene.Draw(g,m,z);
                Ink.Ellipse(g,m.Relative,4.30,4.30,0xffffff);
                Ink.Ellipse(g,m.Relative,3.15,3.15,0x0c0c0c);
                g.Restore(save);
                if(!m.Tap.Live && hit!=0)throw new InvalidDataException("Preview missed an input");
            }
            public void Dispose(){scene.Dispose();}
        }
        readonly Player left=new Player(true),right=new Player(false),solo=new Player(false);
        readonly Font title=new Font("KaiTi",45,FontStyle.Bold,GraphicsUnit.Pixel);
        readonly Font button=new Font("Microsoft YaHei UI",27,FontStyle.Bold,GraphicsUnit.Pixel);
        readonly Font small=new Font("Microsoft YaHei UI",22,FontStyle.Regular,GraphicsUnit.Pixel);
        readonly Font marker=new Font("Consolas",20,FontStyle.Bold,GraphicsUnit.Pixel);
        readonly Bitmap bg=new Bitmap(W,H,PixelFormat.Format32bppPArgb);
        readonly Bitmap frame=new Bitmap(W,H,PixelFormat.Format32bppPArgb);
        static void Setup(Graphics g){
            Ink.Setup(g);g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
        }
        static void Label(Graphics g,V at,string s,Font f,int ink,double alpha=1) {
            using(var fmt=(StringFormat)StringFormat.GenericTypographic.Clone())
            using(var b=new SolidBrush(Ink.C(ink,alpha))){
                fmt.Alignment=fmt.LineAlignment=StringAlignment.Center;
                g.DrawString(s,f,b,(PointF)at,fmt);
            }
        }
        static void Sky(Graphics g,int w,int h) {
            Setup(g);
            using(var b=new LinearGradientBrush(P(-1,-1),P(w+1,h+1),Ink.C(0x10112b),Ink.C(0x211d40)))
                g.FillRectangle(b,0,0,w,h);
            Ink.Glow(g,P(w*.18,h*.65),w*.52,h*.79,0x914c70,.35);
            Ink.Glow(g,P(w*.84,h*.49),w*.53,h*.84,0x3466bb,.38);
            Ink.Glow(g,P(w*.5,h*.11),w*.34,h*.63,0x6758b1,.26);
            var rand=new Random(689);
            for(int i=0;i<w*h/2050;i++){
                V p=P(rand.NextDouble()*w,rand.NextDouble()*h);
                if(p.Y<111)continue;
                double r=.32+rand.NextDouble()*1.04;
                Ink.Ellipse(g,p,r,r,i%3==0?Gold:0xc9ceff,.12+.40*rand.NextDouble());
                if(i%22==0)Ink.Star(g,p,r*2.54,.38,i*.118,White,true);
            }
            Ink.Arc(g,P(.52*w,h*1.44),w*.73,h*1.227,199,122,0xc9c2ff,.088,1.3);
            Ink.Arc(g,P(.52*w,h*1.44),w*.73,h*1.246,199,122,0xc9c2ff,.061,1.0);
        }
        static void Mouse(Graphics g,V at,int key,double active,double z) {
            var state=g.Save();
            g.TranslateTransform((float)at.X,(float)at.Y);
            g.ScaleTransform((float)(key==1?-z:z),(float)z);
            int ink=key==1?Gold:Ice;
            Ink.Glow(g,P(0,-6),40,43,ink,.61*active);
            using(var p=new GraphicsPath()){
                p.AddArc(-17,-24,34,34,180,180);
                p.AddArc(-17,-10,34,34,0,180);
                p.CloseFigure();
                Ink.Fill(g,p,0x171831);
                Ink.Stroke(g,p,ink,.88,1.86);
            }
            using(var p=new GraphicsPath()){
                p.AddArc(-15,-22,30,30,274,86);
                p.AddLine(15,-7,15,-3);p.AddLine(15,-3,1,-3);
                p.CloseFigure();
                Ink.Fill(g,p,ink,.53+.46*active);
            }
            Ink.Line(g,P(-17,-1),P(17,-1),ink,.75,1.3);
            Ink.Line(g,P(0,-24),P(0,-1),ink,.77,1.38);
            Ink.Line(g,P(0,-14),P(0,-9),0x171831,1,6);
            Ink.Line(g,P(0,-14),P(0,-9),White,.95,2.8);
            if(active>0)for(int j=0;j<3;j++){
                V vec=P(1,0).Turn(-1.2+j*.5);
                Ink.Line(g,P(7,-12)+vec*16,P(7,-12)+vec*(16+9*active),ink,active,2.1);
            }
            g.Restore(state);
        }
        void Heading(Graphics g,int w) {
            Ink.Star(g,P(66,62),11,.97,.17,Gold,true);
            Label(g,P(141,63),"墨团",title,White);
            Ink.Line(g,P(212,48),P(212,78),Dim,.58,1);
            Label(g,P(297,64),"星爪连拍",button,White);
            Ink.Line(g,P(58,109),P(w-58,109),Dim,.18,1.2);
        }
        internal PounceFilm(){
            using(var g=Graphics.FromImage(bg)){
                Sky(g,W,H);Heading(g,W);
                Ink.Glow(g,P(300,523),302,48,Gold,.15);
                Ink.Glow(g,P(980,523),302,48,Ice,.15);
            }
        }
        void Button(Graphics g,int key,Player player,double t,double x){
            double dt=t-player.Pressed;
            double active=player.Button==key?1-Ease.Ramp(dt,.073,.28):0;
            int ink=key==1?Gold:Ice;
            Mouse(g,P(x-115,633+2*active),key,active,1);
            Label(g,P(x-48,633),key==1?"左键":"右键",small,Dim);
            Ink.Ellipse(g,P(x-3,634),2.5,2.5,ink);
            Label(g,P(x+79,633),key==1?"金星快拍":"冰蓝重拍",button,ink);
            Ink.Line(g,P(x-139,676),P(x+139,676),ink,.13,1.4);
            if(active>0)Ink.Line(g,P(x-139,676),P(x+139,676),ink,active,2);
        }
        static readonly int[] combo={440,455,470,485,523,535,547,559,571,583,595,607};
        void Paint(int i) {
            bool slow=i>=180 && i<420,pair=i<420;
            double t=i<180?i/60.0:pair?3+(i-180)*.005:(i-420)/60.0;
            using(var g=Graphics.FromImage(frame)) {
                Setup(g);g.DrawImageUnscaled(bg,0,0);
                Label(g,P(1114,64),slow?"慢放   × 0.30":pair?"原速   × 1.00":"交替连拍   × 1.00",small,White);
                for(int j=0;j<14;j++){
                    double a=.41+.38*Math.Sin(i*.032+j*1.77);
                    Ink.Star(g,P(37+(117+j*427)%1190,151+(173*j)%400),1.5+a*2,a,.17+j*.25,j%2==0?Gold:Ice);
                }
                if(pair) {
                    bool both=i==112 || i==204 || i==319;
                    left.Paint(g,t,i==18 || both?1:0,P(289,510),3.46);
                    right.Paint(g,t,i==65 || both?2:0,P(991,510),3.46);
                    Ink.Star(g,P(640,290),6.8,.75,.15,White,true);
                    Ink.Line(g,P(640,245),P(640,274),Dim,.35,1);
                    Ink.Line(g,P(640,306),P(640,335),Dim,.35,1);
                }else{
                    int idx=Array.IndexOf(combo,i);
                    solo.Paint(g,t,idx<0?0:1+(idx&1),P(677,532),4.04);
                }
                Button(g,1,pair?left:solo,t,319);
                Button(g,2,pair?right:solo,t,961);
            }
        }
        void Storyboard(string directory){
            const int w=1600,h=876;
            using(var b=new Bitmap(w,h,PixelFormat.Format32bppPArgb))
            using(var g=Graphics.FromImage(b)){
                Sky(g,w,h);Heading(g,w);
                Label(g,P(w-196,64),"扬爪到回弹的四个瞬间",small,Dim);
                string[] parts={"举爪","挥下","拍中","回弹"};
                for(int j=0;j<4;j++){
                    int x=409+333*j;
                    Label(g,P(x-56,160),"0"+(j+1),marker,0xaaa9d2);
                    Label(g,P(x+17,158),parts[j],button,White);
                    if(j<3){
                        Ink.Line(g,P(x+91,160),P(x+214,160),Dim,.3,1.15);
                        Ink.Star(g,P(x+213,160),4,.68,0,White);
                    }
                }
                Ink.Line(g,P(58,528),P(w-58,528),Dim,.15,1.06);
                for(int key=1;key<=2;key++){
                    double y=key==1?443:771,impact=key==1?.107:.141;
                    int ink=key==1?Gold:Ice;
                    Mouse(g,P(95,y-110),key,1,.98);
                    Label(g,P(163,y-110),key==1?"左键":"右键",small,Dim);
                    Label(g,P(134,y-48),key==1?"金星快拍":"冰蓝重拍",button,ink);
                    double[] moments={impact*.52,impact*.886,impact+.037,impact+.186};
                    using(var player=new Player(false)){
                        double tick=0;int hit=key;
                        foreach(double moment in moments){
                            int j=Array.IndexOf(moments,moment);
                            while(tick+.009<moment){
                                player.Paint(g,tick,hit,P(-880,-880),1);hit=0;tick+=.009;
                            }
                            tick=moment;
                            double x=421+333*j;
                            Ink.Glow(g,P(x,y),153,34,ink,.22);
                            player.Paint(g,moment,0,P(x,y),2.06);
                        }
                    }
                }
                b.Save(Path.Combine(directory,"墨团 · 星爪连拍.png"),ImageFormat.Png);
            }
        }
        internal void Write(string directory,string ffmpeg){
            Storyboard(directory);
            if(string.IsNullOrEmpty(ffmpeg))return;
            string file=Path.Combine(directory,"墨团 · 星爪连拍.mp4");
            string args="-hide_banner -loglevel error -y -f rawvideo -pixel_format bgra -video_size 1280x720 -framerate 60 -i pipe:0 -an -vcodec libx264 -preset veryfast -crf 15 -pix_fmt yuv420p -movflags +faststart ";
            byte[] pixels=new byte[W*H*4];
            using(var proc=Process.Start(new ProcessStartInfo(ffmpeg,args+"\""+file+"\""){
                UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true})) {
                try{
                    for(int i=0;i<Frames;i++){
                        Paint(i);
                        var bits=frame.LockBits(view,ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
                        try{Marshal.Copy(bits.Scan0,pixels,0,pixels.Length);}finally{frame.UnlockBits(bits);}
                        proc.StandardInput.BaseStream.Write(pixels,0,pixels.Length);
                    }
                }finally{proc.StandardInput.Close();proc.WaitForExit();}
                if(proc.ExitCode!=0)throw new InvalidDataException("Pounce encoder returned "+proc.ExitCode);
            }
            if(left.Hits!=4 || right.Hits!=4 || solo.Hits!=combo.Length)
                throw new InvalidDataException("Pounce sequence incomplete");
            Console.WriteLine("PASS 660 frames, 60 fps, normal speed, 0.30x and alternating buttons");
        }
        public void Dispose(){
            left.Dispose();right.Dispose();solo.Dispose();title.Dispose();button.Dispose();
            small.Dispose();marker.Dispose();bg.Dispose();frame.Dispose();
        }
    }
}
