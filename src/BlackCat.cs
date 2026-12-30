using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace MoTuan {
    // Use one skeleton and the same swept contours for both coats. A dark
    // coat picks up lavender rim light, especially along the returning tail.
    internal sealed partial class Kitten {
        const int Lilac=0xaba0d5;
        bool black;
        internal static GraphicsPath OnyxSkull(double turn,double ear) {
            double yaw=Sin(turn);
            V a=P(-22.25,-1.5),b=P(-20.78,-23.8+ear*.6),c=P(-16.85,-25.7+ear*.65);
            V d=P(-7.98-yaw*1.3,-16.88),e=P(7.77-yaw*1.3,-16.88);
            V f=P(16.6,-25.84+ear),h=P(20.76,-23.97+ear),j=P(22.36,-1.35);
            V chin=P(yaw*2.7,18.2);
            var p=new GraphicsPath();
            p.AddBezier(a,P(-22.19,-7.6),P(-22.15,-18.2+ear*.5),b);
            p.AddBezier(b,b+P(.68,-2.76),c-P(1.92,1.08),c);
            p.AddBezier(c,c+P(3.86,2.2),d-P(2.48,2.88),d);
            p.AddBezier(d,d+P(4.28,-1.4),e+P(-4.32,-1.36),e);
            p.AddBezier(e,e+P(2.75,-2.97),f-P(3.8,-2.28),f);
            p.AddBezier(f,f+P(2.29,-1.37),h-P(.63,2.67),h);
            p.AddBezier(h,P(22.14,-18.2+ear),P(22.4,-8),j);
            p.AddBezier(j,P(22.28,12.27),chin+P(12.4,0),chin);
            p.AddBezier(chin,chin-P(12.41,0),P(-22.43,12.14),a);
            p.CloseFigure();return p;
        }
        static void AmberEye(Graphics g,V p,double rx,double open,double happy,double dizzy,double t,double look) {
            if(rx<.29)return;
            if(dizzy>.32) {
                PointF[] a=new PointF[30];
                for(int k=0;k<a.Length;k++){double u=k/29.0,w=11.3*u+t*4;
                    a[k]=p+P(Cos(w)*rx*1.05*u,Sin(w)*5.1*u);}
                using(Pen pen=Ink.Rounded(Ink.C(Gold),1.1))g.DrawLines(pen,a);
                return;
            }
            double lid=1-Ease.Ramp(open,.11,.55);
            if(lid>.005) {
                double h=Ease.Mix(2.29,-3.6,happy);
                Ink.Curve(g,p+P(-rx,0),p+P(-rx*.51,h),p+P(rx*.51,h),p+P(rx,0),0xffdb9a,lid,1.66);
            }
            if(open<=.12)return;
            double height=6.31*open,alpha=1-lid;
            Ink.Ellipse(g,p,rx+.71,height+.74,0x0c0813,.91*alpha);
            using(Brush glow=new LinearGradientBrush(new PointF(0,(float)(p.Y-height-.2)),
                 new PointF(0,(float)(p.Y+height+.12)),Ink.C(0xdf8648,alpha),Ink.C(0xffed92,alpha)))g.FillEllipse(glow,Ink.Box(p,rx,height));
            double pupilWidth=Math.Max(.15,rx*.696);
            Ink.Ellipse(g,p+P(look*.65,-.57*open),pupilWidth,height*.78,0x1b1022,alpha);
            if(rx>1.86 && alpha>.07) {
                Ink.Ellipse(g,p+P(-rx*.39,-height*.46),rx*.221,1.37*open,0xfffcec,alpha);
                Ink.Ellipse(g,p+P(rx*.45,height*.37),rx*.11,.64*open,0xffefa1,alpha*.94);
            }
        }
        void OnyxFace(Graphics g,Motion m) {
            double back=Ease.Ramp(Math.Abs(turn),1.46,2.08);
            Ink.Curve(g,P(-17.56,10),P(-8,20.8),P(8,20.4),P(17,10),Lilac,.34*(1-back),.85);
            for(int j=-1;j<=1;j+=2){
                double flick=ear*(j==1?1:.63);
                V a=P(j*19.4,-12.8),b=P(j*18.37,-22.2+flick),c=P(j*11.9,-16.3);
                using(var p=new GraphicsPath()){
                    p.AddBezier(a,P(j*19.99,-16.22),P(j*19.68,-23.05+flick),b);
                    p.AddBezier(b,P(j*16.72,-21.96+flick),P(j*13.3,-18.43),c);
                    p.AddBezier(c,P(j*14.12,-16.2),P(j*17.68,-14.9),a);
                    p.CloseFigure();
                    Ink.Fill(g,p,0xe890ad,.71*(1-back));
                }
                Ink.Curve(g,P(j*20.48,-12.94),P(j*20.65,-16.33),P(j*20.16,-20.73+flick),P(j*19.24,-23.9+flick),Lilac,.56,.81);
                Ink.Curve(g,P(j*12.9,-13.85),P(j*10.31,-15.96),P(j*6.9,-16.43),P(j*5.28,-15.97),Lilac,.24,.87);
            }
            double blink=Ease.Pulse(Ease.Wave(clock+1.3,4.27),0,.06,.088,.172);
            double blink2=Ease.Pulse(Ease.Wave(clock+3.2,10.8),0,.075,.11,.215);
            double lid=1-Math.Max(Math.Max(blink,blink2),Math.Max(love,Math.Max(asleep,stretch*.94)));
            lid=Math.Min(lid,1-beat.Shut);
            double up=match*-3.2+loaf*.72+Cos(turn)*.4-3.25*Math.Max(crouch,reach);
            double pane=m==null?0:Math.Atan2(m.Relative.X-head.X,95);
            for(int eye=-1;eye<=1;eye+=2){
                double lng=turn+.456*eye;
                if(Math.Abs(lng)>=1.76)continue;
                double x=19.78*Sin(lng),y=1.48+up-.38*Math.Abs(x/18);
                double width=5.75*Math.Pow(Ease.Saturate((Cos(lng)+.15)/1.06),.62);
                AmberEye(g,P(x,y),width,lid,Math.Max(love,beat.Shut),diz,clock,pane);
                double blush=(.34+.41*love+.31*asleep)*Ease.Ramp(width,1,4.6)*
                    (1-Ease.Ramp(Math.Abs(x+eye*3.1),15,19.5));
                Ink.Ellipse(g,P(x+eye*3.1,8.19+up),2.41,.98,0xff959b,blush);
            }
            double mouth=1-Ease.Ramp(Math.Abs(turn),.81,1.37);
            if(mouth>.005) {
                double cx=Sin(turn)*20.48,y=7.47+up;
                Ink.Ellipse(g,P(cx,y-1.65),1.04,.63,0xffbdab,mouth*.93);
                for(int j=-1;j<=1;j+=2) {
                    Ink.Curve(g,P(cx,y-.63),P(cx+j*.14,y+1.2),P(cx+1.63*j,y+1.32),P(cx+2.19*j,y-.18),0xffd7aa,mouth*.91,.87);
                }
            }
            V clip=P(8.01*side+Sin(turn)*3.5,-10.83);
            double show=1-Ease.Ramp(Math.Abs(turn),1.19,2.13);
            MoonPin(g,clip,3.19,show);
            Ink.Star(g,clip+P(4.39*side,1.09),1.57+.29*match,show,.2,Gold);
            if(m!=null && (m.Shift>.01 || love>.1 || match>.1))
                Ink.Star(g,clip+P(1.45,-2.29),2.55,Math.Max(love,Math.Max(match,m.Shift)),clock,0xfff2bf,true);
        }
        internal static void BlackPortrait(Graphics g){
            var cat=new Kitten{black=true,side=1,clock=1.72};
            using(var shape=OnyxSkull(0,0)){
                Ink.Stroke(g,shape,Milk,.94,3.52);
                Ink.Stroke(g,shape,Line,1,1.68);
                Wash(g,shape,P(0,-27),P(0,19),0x3d3555,0x151226);
            }
            cat.OnyxFace(g,null);
        }
        void DarkSaddle(Graphics g,GraphicsPath body){
            var s=g.Save();g.SetClip(body,CombineMode.Intersect);
            V centre=V.Lerp(chest,hip,.63);
            g.TranslateTransform((float)centre.X,(float)centre.Y);g.ScaleTransform(side,1);
            Lock(g,P(-15,-9),P(-4,-19),P(13,-20),P(20,-10),3.71,0x988aca,.3);
            Lock(g,P(2,-10),P(9,-13),P(15,-10),P(18,-5),1.96,0xb8a3e2,.26);
            g.Restore(s);
        }
        void NightBell(Graphics g){
            double visible=(1-Ease.Ramp(loaf,.06,.62))*(1-roll)*(1-diz)*(1-Ease.Ramp(Math.Abs(turn),1.18,1.87));
            if(visible<.01)return;
            V pivot=V.Lerp(head,chest,.2)+P(0,11.4);
            V offset=P(1.85*Sin(turn),.83*walk*Sin(clock*5.3));
            var s=g.Save();
            g.TranslateTransform((float)pivot.X,(float)pivot.Y);
            g.RotateTransform((float)(tilt*48));
            Ink.Curve(g,P(-12,0),P(-10,7.93),P(9,8.22),P(12,0),0x894260,visible,2.56);
            Ink.Curve(g,P(-12,0),P(-10,7.63),P(9,7.88),P(12,0),0xf1898e,visible,.96);
            V bell=P(0,8.7)+offset;
            Ink.Ellipse(g,bell,3.52,3.65,0x9f6740,visible);
            Ink.Ellipse(g,bell,3.13,3.21,Gold,visible);
            Ink.Ellipse(g,bell+P(0,1),.78,.85,0x653958,visible);
            Ink.Line(g,bell+P(0,1),bell+P(0,3.06),0x653958,visible,.55);
            Ink.Ellipse(g,bell+P(-1.13,-1.42),.86,.67,Milk,visible);
            g.Restore(s);
        }
    }
}
