using System;
using System.Drawing;
using System.Drawing.Text;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.IO;

namespace MoTuan {
    // The preview is a real-time input script for the same model and renderer.
    internal sealed class Preview : IDisposable {
        const int W=1280,H=720,Fps=30;
        const double S=2.055,Still=9.6;
        static readonly Rectangle screen=new Rectangle(0,0,W,H);
        static V At(double x,double y){return new V(x,y);}
        readonly Bitmap bg=new Bitmap(W,H,PixelFormat.Format32bppPArgb);
        readonly Bitmap sheet=new Bitmap(W,H,PixelFormat.Format32bppPArgb);
        readonly Moonlight art=new Moonlight();
        readonly Motion cat=new Motion();
        readonly List<V> trace=new List<V>();
        readonly Font logo=new Font("KaiTi",43,FontStyle.Bold,GraphicsUnit.Pixel);
        readonly Font headline=new Font("KaiTi",73,FontStyle.Bold,GraphicsUnit.Pixel);
        readonly Font text=new Font("Microsoft YaHei UI",23,FontStyle.Regular,GraphicsUnit.Pixel);
        readonly Font small=new Font("Microsoft YaHei UI",17,FontStyle.Regular,GraphicsUnit.Pixel);
        readonly Font number=new Font("Consolas",24,FontStyle.Regular,GraphicsUnit.Pixel);
        const int Vanilla=0xfff3d4,Gold=0xffcf7b,White=0xfffaf4,Muted=0xc9c5e5;
        bool fishing,love,slept,changed,returned;
        V touch;
        double onset=-1;
        static void Letter(Graphics g,string s,Font f,double x,double y,int color,double alpha=1) {
            using(var b=new SolidBrush(Ink.C(color,alpha)))
                g.DrawString(s,f,b,(float)x,(float)y,StringFormat.GenericTypographic);
        }
        public Preview(){
            using(var g=Graphics.FromImage(bg)){
                Ink.Setup(g);g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
                using(var b=new LinearGradientBrush(new PointF(0,0),new PointF(W,H),Ink.C(0x101027),Ink.C(0x241e41))){
                    g.FillRectangle(b,0,0,W,H);
                }
                Ink.Glow(g,At(1000,290),729,628,0x7656b5,.35);
                Ink.Glow(g,At(1260,690),1100,335,0x80629a,.27);
                Ink.Glow(g,At(268,476),460,417,0x303662,.36);
                var rand=new Random(777);
                for(int i=0;i<410;i++){
                    var p=At(rand.NextDouble()*W,rand.NextDouble()*H);
                    double r=.37+rand.NextDouble()*.80;
                    Ink.Ellipse(g,p,r,r,i%4==0?0xffdfaf:0xdad8ff,(.17+rand.NextDouble()*.48)*(p.X<492?.32:1));
                }
                Ink.Arc(g,At(962,344),458,458,122,153,0xffdb9a,.094,1.15);
                Ink.Arc(g,At(962,344),468,468,165,138,0xb8c3ff,.11,.9);
                Ink.Arc(g,At(962,344),458,458,5,114,0xffdb9a,.1,1);
                Ink.Star(g,At(503,344),5.7,.8,.03,Gold,true);
                Ink.Star(g,At(530,171),4.1,.76,.34,Gold,true);
                for(int i=0;i<9;i++){
                    var p=At(962,344)+At(458,0).Turn(2.77+i*.034);
                    Ink.Ellipse(g,p,i==4?3:1.2,i==4?3:1.2,Gold,.46);
                }
                using(Stream s=System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("MoTuan.ico"))
                using(Icon icon=new Icon(s,96,96))
                using(Bitmap pic=icon.ToBitmap())g.DrawImage(pic,new Rectangle(76,65,55,55));
                Letter(g,"墨团",logo,144,72,Vanilla);
                Ink.Line(g,At(255,82),At(255,108),Muted,.35,1);
                Letter(g,"布偶猫鼠标",small,274,84,Muted);
            }
            cat.Reset(0,PathAt(0),screen,S);
            art.Prepare(S);
        }
        static V PathAt(double t) {
            if(t<1.05)return Ink.Bezier(At(773,562),At(968,537),At(998,322),At(1130,452),Ease.Smooth(t/1.05));
            if(t<2.2)return Ink.Bezier(At(1130,452),At(1080,605),At(884,602),At(765,535),Ease.Ramp(t,1.05,2.2));
            if(t<2.8)return At(765,535);
            if(t<3.96){
                double a=Math.PI+Ease.Tau*(t-2.8)/1.16;
                return At(877+112*Math.Cos(a),535+107*Math.Sin(a));
            }
            if(t<7.9)return At(765,535);
            if(t<8.6)return V.Lerp(At(765,535),At(953,567),Ease.Ramp(t,7.9,8.6));
            if(t<Still)return V.Lerp(At(953,567),At(711,515),Ease.Ramp(t,8.6,Still));
            if(t<20.8)return At(711,515);
            if(t<22.5)return At(711+4*Math.Sin((t-20.8)*11),515+1.7*Math.Sin((t-20.8)*23));
            if(t<30.3)return At(711,515);
            if(t<31.32)return Ink.Bezier(At(711,515),At(851,535),At(921,360),At(1112,477),Ease.Ramp(t,30.3,31.32));
            return Ink.Bezier(At(1112,477),At(1063,610),At(826,571),At(773,562),Ease.Ramp(t,31.32,32.41));
        }
        void Caption(Graphics g,double t) {
            string label="追着光跑",line="移动鼠标，尾巴会洒下星尘。",line2="左键拍出金星，右键重拍出蓝光。";
            if(t>=2.74){label="月牙捞星";line="用鼠标画一个圈。";line2="顺时针、逆时针都可以。";}
            if(t>=6.84){label="摸摸脑袋";line="轻轻扫过小猫的头顶。";line2="它会眯起眼睛，冒出爱心。";}
            if(t>=7.99){label="翻个跟头";line="滚一下滚轮，墨团也跟着滚。";line2="左右快摇几下，还会眼冒金星。";}
            if(t>=Still){label="等月亮来";line="放下鼠标，静静等 10 秒。";line2="轻微晃动不会打断倒计时。";}
            if(t>=Still+3.45){label="蜷成一团";line="墨团收起爪子，尾巴绕到身前。";line2="再过一会儿，它就睡着了。";}
            if(t>=Still+6.18){label="星星枕头";line="看，爪子底下亮起了一颗星。";line2="轻微晃动鼠标，它也睡得很香。";}
            if(cat.Maiden){
                label="云绒入梦";line="星光从枕边漫过耳尖和尾巴。";
                line2="猫耳娘还在梦里，抱着同一颗星。";
                if(cat.MagicAge>=2.26)line="她睡得正香，耳尖偶尔动一下。";
                if(cat.MagicAge>=3.55){line="一条小金鱼游进了她的梦。";line2="猫耳娘抱着星星，尾尖轻轻晃。";}
                if(cat.MagicAge>=7.92){line="想把布偶猫叫回来？";line2="移出防抖范围、轻点或滚动鼠标就好。";}
            }
            if(t>=30.3 && !cat.Maiden){label="又见墨团";line="鼠标一动，它又跟上来了。";line2="双击托盘里的猫头可暂停或继续。";}
            Letter(g,label,headline,72,264,Vanilla);
            Letter(g,line,text,79,374,White);
            Letter(g,line2,small,80,423,Muted);
            if(t>=Still && t<30.3) {
                double cur=cat.Maiden?10:Math.Min(10,cat.Idle);
                Letter(g,cur.ToString("00.0",System.Globalization.CultureInfo.InvariantCulture)+" / 10.0 s",number,81,521,Gold);
                Ink.Line(g,At(83,564),At(392,564),Muted,.40,2.2);
                Ink.Line(g,At(83,564),At(83+309*cur/10,564),Gold,1,2.8);
                for(int j=0;j<=10;j++)Ink.Ellipse(g,At(83+30.9*j,564),2.5,2.5,j<=cur?Gold:Muted,.86);
                Ink.Star(g,At(83+309*cur/10,564),7,1,t*.4,Gold,true);
            }else{
                for(int n=0;n<5;n++){
                    int active=t>=30.3?4:t>=7.99?3:t>=6.84?2:t>=2.74?1:0;
                    V p=At(87+32*n,548);
                    if(active==n)Ink.Star(g,p,7.1,1,.27,Gold,true);
                    else Ink.Ellipse(g,p,2.5,2.5,Muted,.53);
                }
            }
            Ink.Line(g,At(81,648),At(128,648),Gold,.68,1.25);
            Letter(g,"静止 10 秒化形   ·   默认防抖 6 像素",small,145,636,Muted,.86);
        }
        void Frame(int k) {
            double t=k/(double)Fps;
            V p=PathAt(t);
            if(k==210)touch=cat.Pos+cat.Head*S;
            if(t>=7 && t<7.16)p=V.Lerp(At(765,535),touch,(t-7)/.16);
            if(t>=7.16 && t<7.76)p=touch+At(S*10*Math.Sin((t-7.16)*19.6),2);
            if(t>=7.76 && t<7.9)p=V.Lerp(touch,At(765,535),Ease.Ramp(t,7.76,7.9));
            int click=k==69?1:k==(int)(Still*Fps)?2:0;
            cat.Step(t,p,screen,S,0,click,k==250?120:0,false);
            if(cat.Play>.75)fishing=true;
            if(cat.Cuddle>.8 && t>=7.2 && t<8.2)love=true;
            if(cat.Sleep>.9)slept=true;
            if(cat.Maiden){
                changed=true;
                if(onset<0)onset=t;
            }else if(changed)returned=true;
            using(var g=Graphics.FromImage(sheet)) {
                Ink.Setup(g);g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
                g.DrawImageUnscaled(bg,0,0);
                for(int i=0;i<20;i++){
                    double a=.54+.40*Math.Sin(3.41*i+t*2.1),r=1+1.68*a;
                    Ink.Star(g,At(544+((i*139+53)%689),40+((i*261+67)%632)),r,a,i*.96,0xffdc95);
                }
                Caption(g,t);
                if(t>=2.8 && t<=3.96)trace.Add(p);
                if(t>=2.8 && t<=4.34 && trace.Count>1){
                    for(int i=1;i<trace.Count;i++)
                        Ink.Line(g,trace[i-1],trace[i],Gold,.74*(1-Ease.Ramp(t,3.96,4.34))*i/trace.Count,2);
                }
                var state=g.Save();g.TranslateTransform((float)cat.Pos.X,(float)cat.Pos.Y);g.ScaleTransform((float)S,(float)S);
                art.Draw(g,cat,S);g.Restore(state);
                Ink.Ellipse(g,p,4.30*S,4.30*S,0xffffff);Ink.Ellipse(g,p,3.15*S,3.15*S,0x0c0c0c);
            }
        }
        void Inspect() {
            if(!fishing || !love || !slept || !changed || !returned || Math.Abs(onset-(Still+10))>.04)
                throw new InvalidDataException("Preview: fishing="+fishing+" love="+love+" slept="+slept+" transformed="+onset+" returned="+returned);
            Console.WriteLine("PASS preview 10 seconds in real time, moon appears at "+onset.ToString("0.00"));
        }
        internal void Write(string directory,string ffmpeg) {
            Process proc=null;
            byte[] pixels=new byte[W*H*4];
            if(!string.IsNullOrEmpty(ffmpeg)){
                string clip=Path.Combine(directory,"墨团 · 动画预览.mp4");
                proc=Process.Start(new ProcessStartInfo(ffmpeg,"-hide_banner -loglevel error -y -f rawvideo -pixel_format bgra -video_size 1280x720 -framerate 30 -i pipe:0 -an -vcodec libx264 -preset veryfast -crf 16 -pix_fmt yuv420p -movflags +faststart \""+clip+"\"")
                    {UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true});
            }
            string study=Environment.GetEnvironmentVariable("MOTUAN_FRAMES");
            try {
                for(int k=0;k<33*Fps;k++){
                    Frame(k);
                    if(k==722)sheet.Save(Path.Combine(directory,"墨团 · 云绒入梦.png"),ImageFormat.Png);
                    if(study!=null && (k%24==0 || k==722))
                        sheet.Save(Path.Combine(study,"frame"+k.ToString("000")+".png"),ImageFormat.Png);
                    if(proc!=null){
                        var locked=sheet.LockBits(screen,ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
                        try{Marshal.Copy(locked.Scan0,pixels,0,pixels.Length);}finally{sheet.UnlockBits(locked);}
                        proc.StandardInput.BaseStream.Write(pixels,0,pixels.Length);
                    }
                }
            } finally {
                if(proc!=null){
                    proc.StandardInput.Close();proc.WaitForExit();
                    if(proc.ExitCode!=0)throw new Exception("Encoder exited "+proc.ExitCode);
                    proc.Dispose();
                }
            }
            Inspect();
            using(var portrait=new Portrait())portrait.Write(directory,ffmpeg);
            using(var film=new PounceFilm())film.Write(directory,ffmpeg);
            StudioFilm.Write(directory,ffmpeg);
        }
        public void Dispose() {
            sheet.Dispose();bg.Dispose();art.Dispose();logo.Dispose();headline.Dispose();text.Dispose();small.Dispose();number.Dispose();
        }
    }
    // A companion film using the same motion, painter and input rules as the
    // desktop. Only its opening seven seconds of uninterrupted rest are omitted.
    internal sealed class Portrait:IDisposable {
        const int W=1080,H=1080,Fps=60;
        const double Scale=3.20,From=7.0,Wake=21.36;
        static readonly Rectangle screen=new Rectangle(0,0,W,H);
        static V P(double x,double y){return new V(x,y);}
        readonly V stop=P(201,766);
        readonly Motion m=new Motion();
        readonly Moonlight world=new Moonlight();
        readonly Bitmap bg=new Bitmap(W,H,PixelFormat.Format32bppPArgb);
        readonly Bitmap buffer=new Bitmap(W,H,PixelFormat.Format32bppPArgb);
        readonly byte[] pixels=new byte[W*H*4];
        internal Portrait(){
            using(var g=Graphics.FromImage(bg)){
                Ink.Setup(g);
                using(var dark=new LinearGradientBrush(P(-2,-2),P(W+2,H+2),Ink.C(0x14132e),Ink.C(0x0d0c1e)))
                    g.FillRectangle(dark,screen);
                Ink.Glow(g,P(630,490),840,770,0x6449a8,.47);
                Ink.Glow(g,P(75,850),700,480,0x41356f,.31);
                Ink.Glow(g,P(920,127),572,445,0x635aa9,.25);
                Ink.Arc(g,P(552,553),580,580,28,265,0xffdb92,.146,1.2);
                Ink.Arc(g,P(552,553),595,595,128,236,0xc5c1ff,.116,1.6);
                var random=new Random(249);
                for(int i=0;i<465;i++){
                    V p=P(random.NextDouble()*W,random.NextDouble()*H);
                    double r=.37+random.NextDouble()*1.34;
                    double dim=.31+.69*Ease.Ramp((p-P(540,540)).Length,247,495);
                    Ink.Ellipse(g,p,r,r,i%3==0?0xffdfaf:0xcfcfff,dim*(.13+random.NextDouble()*.53));
                    if(i%23==0)Ink.Glow(g,p,10*r,10*r,0xd0adff,.13*dim);
                }
            }
            m.Reset(0,stop,screen,Scale);
            for(int j=1;j<From*Fps;j++)m.Step(j/(double)Fps,stop,screen,Scale,0,0,0,false);
            world.Prepare(Scale);
        }
        void Paint(int frame){
            double offset=frame/(double)Fps,t=From+offset;
            V p=stop;
            if(t>Wake)p=Ink.Bezier(stop,P(306,733),P(502,401),P(748,573),Ease.Glide(t,Wake,Wake+.99));
            m.Step(t,p,screen,Scale,0,0,0,false);
            if(frame==(Motion.Delay-From)*Fps && (!m.Maiden || m.MagicAge>1e-6))throw new Exception("Portrait onset");
            if(frame==(Motion.Delay-From)*Fps-1 && m.Maiden)throw new Exception("Early onset");
            using(var g=Graphics.FromImage(buffer)){
                Ink.Setup(g);g.DrawImageUnscaled(bg,0,0);
                for(int j=0;j<29;j++) {
                    V pt=P((138.23+j*271.21)%W,(732+j*431.44)%H);
                    double f=.44+.40*Math.Sin(t*2.75+j*7.43);
                    Ink.Star(g,pt,1.26+3.2*f,f,j*.92,0xffd195);
                }
                // Track the resting kitten for the close-up only. The vector
                // view returns to native scale before the first dream surface.
                double lens=1+1.08*(1-Ease.Glide(t,From+.52,Motion.Delay));
                double tracking=1-Ease.Glide(t,Motion.Delay+.12,Motion.Delay+2.17);
                V anchor=V.Lerp(m.Pos,P(W*.5,H*.5+lens*Scale*27.6),tracking);
                var s=g.Save();g.TranslateTransform((float)anchor.X,(float)anchor.Y);
                g.ScaleTransform((float)(Scale*lens),(float)(Scale*lens));world.Draw(g,m,Scale);g.Restore(s);
                double cursor=Ease.Glide(t,Wake-.70,Wake-.34);
                Ink.Ellipse(g,p,4.25*Scale,4.25*Scale,0xffffff,cursor);
                Ink.Ellipse(g,p,3.17*Scale,3.17*Scale,0x0b090d,cursor);
            }
        }
        internal void Write(string directory,string ffmpeg) {
            Process proc=null;
            if(!string.IsNullOrEmpty(ffmpeg)){
                string clip=Path.Combine(directory,"墨团 · 化形近景.mp4");
                string options="-hide_banner -loglevel error -y -f rawvideo -pixel_format bgra -video_size 1080x1080 -framerate 60 -i pipe:0 -an -vcodec libx264 -preset veryfast -crf 15 -pix_fmt yuv420p -movflags +faststart ";
                proc=Process.Start(new ProcessStartInfo(ffmpeg,options+"\""+clip+"\"")
                    {UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true});
            }
            try {
                for(int j=0;j<16*Fps;j++){
                    Paint(j);
                    if(j==445)buffer.Save(Path.Combine(directory,"墨团 · 化形近景.png"),ImageFormat.Png);
                    if(proc!=null){
                        var bits=buffer.LockBits(screen,ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
                        try{Marshal.Copy(bits.Scan0,pixels,0,pixels.Length);}finally{buffer.UnlockBits(bits);}
                        proc.StandardInput.BaseStream.Write(pixels,0,pixels.Length);
                    }
                }
            }finally{
                if(proc!=null){
                    proc.StandardInput.Close();proc.WaitForExit();
                    int code=proc.ExitCode;proc.Dispose();
                    if(code!=0)throw new Exception("Portrait encoder exited "+code);
                }
            }
            if(m.Maiden || m.ReturnAge<1)throw new InvalidDataException("Portrait return");
            Console.WriteLine("PASS portrait, 960 frames, live trigger and complete return");
        }
        public void Dispose(){world.Dispose();bg.Dispose();buffer.Dispose();}
    }
}
