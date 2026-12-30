using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

namespace MoTuan {
    internal sealed partial class StudioView {
        static void Horizon(Graphics g,float y,int color,float phase,double opacity) {
            using(var p=new GraphicsPath()){
                p.AddBezier(14,y,81,y-48+phase,143,y+63,237,y+23);
                p.AddBezier(237,y+23,348,y-31-phase,354,y+18,451,y-16);
                p.AddLine(451,y-16,451,590);p.AddLine(451,590,14,590);
                p.CloseFigure();Ink.Fill(g,p,color,opacity);
            }
        }
        static void Garland(Graphics g,double x,double end,double size,bool gem) {
            Ink.Line(g,P(x,72),P(x,end-5),Gold,.44,.8);
            Ink.Ellipse(g,P(x,end-16),1.45,1.45,Gold,.9);
            if(gem)Ink.Star(g,P(x,end),size,.94,.05,Gold,true);
            else Moonlight.Crescent(g,P(x,end),size*.01,1,-14);
        }
        static void Landscape(Graphics g){
            var s=g.Save();
            using(var mask=Round(Stage,20)){
                g.SetClip(mask,CombineMode.Intersect);
                using(var b=new LinearGradientBrush(new PointF(0,69),new PointF(0,577),Color.Black,Color.White)){
                    b.InterpolationColors=new ColorBlend{
                        Colors=new[]{Ink.C(0x1c1a3c),Ink.C(0x373260),Ink.C(0x716198),Ink.C(0xc18da5),Ink.C(0x48365d),Ink.C(0x1c192f)},
                        Positions=new[]{0f,.4f,.62f,.7f,.81f,1f}
                    };
                    g.FillRectangle(b,Stage);
                }
                Ink.Glow(g,P(131,260),255,208,0x7866da,.53);
                Ink.Glow(g,P(308,340),251,115,0xffb69e,.35);
                Ink.Glow(g,P(315,161),204,159,0x434f9c,.6);
                var rng=new Random(546);
                for(int i=0;i<180;i++) {
                    V p=P(26+413*rng.NextDouble(),73+335*rng.NextDouble());
                    double radius=.35+1.05*Math.Pow(rng.NextDouble(),3);
                    Ink.Ellipse(g,p,radius,radius,0xfff6db,.16+.79*rng.NextDouble());
                }
                for(int i=0;i<3;i++){
                    V a=P(246+76*i,102+21*i);
                    Ink.Line(g,a,a+P(-64,32),Ivory,.12,.9);
                    Ink.Star(g,a+P(-64,32),1.68,.76,0,Ivory);
                }
                Horizon(g,383,0x826b99,22,.63);
                Horizon(g,400,0x5a507e,-14,.8);
                Horizon(g,418,0x3d365f,15,1);
                Horizon(g,441,0x27243e,-32,1);
                using(var fade=new LinearGradientBrush(new PointF(0,406),new PointF(0,580),Ink.C(0x211e35,0),Ink.C(0x19172c)))
                    g.FillRectangle(fade,24,407,416,168);
                Ink.Glow(g,P(232,377),177,37,0xffd394,.35);
                Garland(g,353,126,5,true);Garland(g,389,152,14,false);Garland(g,415,111,4.5,true);
                Garland(g,56,172,5.4,true);Garland(g,82,140,3.3,true);
                g.Restore(s);Ink.Stroke(g,mask,0xd8c1ee,.38,1);
            }
        }
        void Backdrop(Graphics g,double scale){
            int width=(int)Math.Round(Width*scale),height=(int)Math.Round(Height*scale);
            if(backdrop==null || backdrop.Width!=width || backdrop.Height!=height) {
                if(backdrop!=null)backdrop.Dispose();
                backdrop=new Bitmap(width,height,PixelFormat.Format32bppPArgb);
                using(var h=Graphics.FromImage(backdrop)){
                    h.Clear(Ink.C(0x191828));Ink.Setup(h);
                    h.ScaleTransform((float)scale,(float)scale);
                    Ink.Glow(h,P(274,0),620,386,0x5e4e8f,.24);
                    Ink.Glow(h,P(742,598),552,304,0x473352,.15);
                    Landscape(h);
                    using(var p=new Pen(Ink.C(0x8f87ba,.4),1))
                        h.DrawRectangle(p,.5f,.5f,Width-1,Height-1);
                }
            }
            Ink.Blit(g,backdrop,0,0);
        }
        static readonly string[] Modes={"试拍","打盹","化形"};
        void StageButtons(Graphics g){
            for(int i=0;i<3;i++){
                Pick id=(Pick)(i+7);var r=Areas[(int)id];
                bool selected=(int)Live.Mode==i,hover=Hot==id;
                int tint=selected?0x362a43:Ivory;
                Box(g,r,12,selected?Gold:hover?0x5a537a:0x3b3753,Pressed==id?.7:1,Ivory,selected?0:.21);
                if(i==0)Paw(g,r.X+34,506,.95,tint);
                if(i==1){
                    Ink.Arc(g,P(r.X+33,505),8,8,50,208,tint,1,1.8);
                    Ink.Curve(g,P(r.X+31,497),P(r.X+29,505),P(r.X+35,509),P(r.X+38,511),tint,1,1.55);
                    Ink.Star(g,P(r.X+39,501),3.4,1,0,tint);
                }
                if(i==2){
                    Ink.Star(g,P(r.X+33,507),7.7,1,0,tint);
                    Ink.Star(g,P(r.X+40,500),3.1,1,.15,tint);
                }
                TextAt(g,Modes[i],label,r.X+52,506,tint);
            }
            TextAt(g,"在画面里按左键或右键，试试两种拍击",small,232,548,0xd6d1e7,1,true);
        }
        void Theatre(Graphics g,double scale){
            double t=Live.Clock;
            var s=g.Save();
            using(var clip=Round(Stage,20))g.SetClip(clip,CombineMode.Intersect);
            for(int i=0;i<16;i++){
                double x=48+(i*119.1)%359,y=118+(i*89.4)%280+4*Math.Sin(i+.53*t);
                double k=.54+.41*Math.Cos(1.7*t+5*i);
                Ink.Star(g,P(x,y),1.6+2.05*k,k,.07,i%3==0?Gold:Ivory);
            }
            Live.Draw(g,scale,232,270);
            g.Restore(s);
            Box(g,new RectangleF(43,90,103,29),14,0x15132c,.72,0xc9b9fd,.28);
            Ink.Ellipse(g,P(59,105),3.3,3.3,0x8ce5c7);
            TextAt(g,"实时预览",small,71,104.5f,Ivory);
            StageButtons(g);
        }
        internal void Draw(Graphics g,double scale,bool liveOnly=false){
            var s=g.Save();Ink.Setup(g);g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            Backdrop(g,scale);
            g.ScaleTransform((float)scale,(float)scale);
            if(!liveOnly){Header(g);Choices(g);}
            Theatre(g,scale);
            if(Focus!=Pick.None){
                var r=Areas[(int)Focus];
                r.Inflate(3,3);
                using(var outline=Round(r,Focus==Pick.Stage?21:15))Ink.Stroke(g,outline,0xb0e6ff,.98,1.6);
            }
            g.Restore(s);
        }
    }
}
