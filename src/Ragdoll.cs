using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace MoTuan {
    // The desktop face and Explorer icons use the same drawing. Facial
    // markings move with yaw, while the pin stays attached to the skull.
    internal sealed partial class Kitten {
        const int Line=0x463d5e,Milk=0xfffaf1,Frost=0xebe7f6,Blue=0x747999;
        static void Wash(Graphics g,GraphicsPath shape,V a,V d,int top,int bottom,double amount=1) {
            using(var gradient=new LinearGradientBrush(a,d,Ink.C(top,amount),Ink.C(bottom,amount))) {
                gradient.WrapMode=WrapMode.TileFlipXY;
                g.FillPath(gradient,shape);
            }
        }
        // A tapered lock of long hair lying along a cubic. Unlike a stroked
        // line it has a soft inner root and a sharp, tangential outer tip.
        static void Lock(Graphics g,V a,V b,V c,V d,double width,int colour,double alpha) {
            if(alpha<=.006)return;
            V n=(c-a).Unit.Normal*width,m=(d-b).Unit.Normal*width;
            using(var p=new GraphicsPath()){
                p.AddBezier(a,b+n,c+m*.32,d);
                p.AddBezier(d,c-m*.27,b-n*.63,a);
                p.CloseFigure();Ink.Fill(g,p,colour,alpha);
            }
        }
        internal static GraphicsPath Skull(double turn,double ear) {
            double yaw=Sin(turn);
            V a=P(-21.82,-2.2),b=P(-20.8,-23.68+ear*.59),c=P(-16.48,-25.72+ear*.65);
            V d=P(-8.11-yaw*1.16,-16.99),e=P(7.94-yaw*1.16,-16.99);
            V f=P(16.32,-25.88+ear),h=P(20.87,-23.67+ear),j=P(21.81,-2.2);
            V chin=P(yaw*2.8,18.78);
            var p=new GraphicsPath();
            p.AddBezier(a,P(-22.12,-9),P(-22.28,-18.93+ear*.53),b);
            p.AddBezier(b,b+P(.82,-2.75),c-P(2.09,1.02),c);
            p.AddBezier(c,c+P(3.9,1.9),d-P(2.6,3.01),d);
            p.AddBezier(d,d+P(3.73,-1.56),e+P(-4.63,-1.43),e);
            p.AddBezier(e,e+P(2.65,-3.14),f-P(3.83,-1.94),f);
            p.AddBezier(f,f+P(2.32,-1.17),h-P(.82,2.72),h);
            p.AddBezier(h,P(22.31,-18.48+ear),P(22.08,-8.76),j);
            // Gentle overlapping cheek tufts frame the much smaller muzzle.
            p.AddBezier(j,P(21.93,1.4),P(23.58,3.67),P(25.02,4.13));
            p.AddBezier(P(25.02,4.13),P(24.83,5.37),P(23.6,6.65),P(22.38,6.91));
            p.AddBezier(P(22.38,6.91),P(22.78,8.12),P(23.9,8.28),P(24.24,8.14));
            p.AddBezier(P(24.24,8.14),P(22.92,11.7),P(19.08,13.72),P(15.94,14.04));
            p.AddBezier(P(15.94,14.04),P(16.48,14.78),P(17.46,15.14),P(18.09,14.97));
            p.AddBezier(P(18.09,14.97),P(14.04,17.58),chin+P(6.5,0),chin);
            p.AddBezier(chin,chin-P(6.5,0),P(-14.04,17.58),P(-18.09,14.97));
            p.AddBezier(P(-18.09,14.97),P(-17.46,15.14),P(-16.48,14.78),P(-15.94,14.04));
            p.AddBezier(P(-15.94,14.04),P(-19.08,13.72),P(-22.92,11.7),P(-24.24,8.14));
            p.AddBezier(P(-24.24,8.14),P(-23.9,8.28),P(-22.78,8.12),P(-22.38,6.91));
            p.AddBezier(P(-22.38,6.91),P(-23.6,6.65),P(-24.83,5.37),P(-25.02,4.13));
            p.AddBezier(P(-25.02,4.13),P(-23.58,3.67),P(-21.93,1.4),a);
            p.CloseFigure();return p;
        }
        void Ears(Graphics g,double front){
            for(int j=-1;j<=1;j+=2) {
                double flick=ear*(j==1?1:.63);
                var s=g.Save();g.ScaleTransform(j,1);
                V outer=P(20.48,-9.71),tip=P(18.54,-23.28+flick),basePt=P(10.53,-15.82);
                using(var p=new GraphicsPath()){
                    p.AddBezier(outer,P(20.82,-15.87),P(20.31,-23.93+flick),tip);
                    p.AddBezier(tip,P(16.68,-22.84+flick),P(12.23,-18.68),basePt);
                    p.AddBezier(basePt,P(13.28,-14.21),P(18.43,-12.88),outer);
                    p.CloseFigure();
                    Wash(g,p,P(16,-24+flick),P(17,-12),0xd37d94,0xffddd1,front);
                }
                Ink.Curve(g,P(10.9,-16.47),P(14.49,-20.46+flick),P(17.2,-23.27+flick),tip,0x453857,.47*front,.64);
                // The very pale tufts fold over the pink ear lining.
                using(var p=new GraphicsPath()) {
                    p.AddBezier(11.11f,-15.66f,14.9f,-15.89f,15.05f,-17.77f,17.96f,-18.43f);
                    p.AddBezier(17.96f,-18.43f,17.55f,-18.1f,16.94f,-16.89f,16.92f,-16.4f);
                    p.AddBezier(16.92f,-16.4f,17.36f,-16.85f,19.03f,-17.08f,19.73f,-16.93f);
                    p.AddBezier(19.73f,-16.93f,18.29f,-16.42f,17.79f,-15.58f,17.49f,-14.83f);
                    p.AddBezier(17.49f,-14.83f,18.22f,-15.27f,19.98f,-14.55f,20.93f,-13.74f);
                    p.AddBezier(20.93f,-13.74f,19.15f,-13.82f,17.48f,-12.41f,17.25f,-10.07f);
                    p.AddBezier(17.25f,-10.07f,16.03f,-12.51f,13.74f,-14.64f,11.11f,-15.66f);
                    Wash(g,p,P(17,-18),P(15,-10),Milk,0xe4ccdb,front);
                }
                Lock(g,P(10.74,-17),P(13.22,-20.54+flick),P(17.97,-26.94+flick),P(19.45,-24.53+flick),1.13,0xdcdcf9,.62);
                Ink.Curve(g,P(20.78,-10.23),P(21.21,-14.13),P(20.96,-19.91+flick),P(19.81,-23.31+flick),0xb9bbde,.6,.61);
                g.Restore(s);
            }
        }
        // Project the ivory blaze into the same curved facial plane as the
        // eyes. Only the far half narrows when seen from the side.
        double MaskYaw {get{return Sin(Ease.Limit(turn,-1.571,1.571));}}
        void Blaze(Graphics g,double front) {
            if(front<=.002)return;
            double yaw=MaskYaw;
            V crest=P(yaw*13.23,-16.1+1.7*Math.Abs(yaw)),muzzle=P(yaw*19.67,6.1);
            using(var p=new GraphicsPath()){
                for(int j=1;j>=-1;j-=2) {
                    double w=j*(1-.71*j*yaw);
                    V blush=P(yaw*15.24+w*10.38,8.41),edge=P(24.8*j,2.83);
                    V ridge=P(muzzle.X+w*4.45,-.54);
                    V c1=crest+P(w*3.16,.97),c2=ridge-P(w*1.91,5.64);
                    V c3=ridge+P(w*1.67,3.66),c4=blush-P(w*3.61,.07);
                    V c5=blush+P(w*6.05,.13),c6=edge+P(-j*3.6,1.17);
                    if(j==1) {
                        p.AddBezier(crest,c1,c2,ridge);
                        p.AddBezier(ridge,c3,c4,blush);
                        p.AddBezier(blush,c5,c6,edge);
                        p.AddLine(edge,P(26,21));p.AddLine(26,21,-26,21);
                    } else {
                        p.AddLine(P(-26,21),edge);
                        p.AddBezier(edge,c6,c5,blush);
                        p.AddBezier(blush,c4,c3,ridge);
                        p.AddBezier(ridge,c2,c1,crest);
                    }
                }
                p.CloseFigure();
                Wash(g,p,P(0,-14),P(1,18),Milk,0xfff5e9,front);
            }
            for(int j=-1;j<=1;j+=2) {
                var s=g.Save();g.ScaleTransform(j,1);
                double w=front*(1-Ease.Ramp(yaw*j,.39,.95));
                Lock(g,P(14,8.5),P(18,8.4),P(20,5.94),P(21.9,4.8),1.82,Frost,w*.81);
                Lock(g,P(12.26,13.86),P(16.73,13.15),P(21.13,11.38),P(22.19,8.43),1.71,0xe4ddec,w*.98);
                Lock(g,P(14,15.31),P(11.18,16.82),P(6.58,17.88),P(1.1,18.12),1.36,0xe8dce4,w*.83);
                g.Restore(s);
            }
            Lock(g,crest+P(-.04,-.54),crest+P(-1.14,2.31),crest+P(-.29,4.8),crest+P(1.64,6.08),1.28,0xf4edde,.89*front);
            Lock(g,crest+P(-.27,1.68),crest+P(-1.32,3.06),crest+P(-2.73,4.32),crest+P(-3.61,6.81),.93,Milk,.76*front);
        }
        static void Eye(Graphics g,V p,double rx,double open,double happy,double dizzy,double time,double look) {
            if(rx<.27)return;
            if(dizzy>.32) {
                var a=new PointF[30];
                for(int k=0;k<a.Length;k++){double u=k/29.0,w=11.3*u+time*4;
                    a[k]=p+P(Cos(w)*rx*1.05*u,Sin(w)*5.1*u);}
                using(Pen pen=Ink.Rounded(Ink.C(0x342846),2.45))g.DrawLines(pen,a);
                using(Pen pen=Ink.Rounded(Ink.C(Gold),1.12))g.DrawLines(pen,a);
                return;
            }
            double lid=1-Ease.Ramp(open,.065,.48);
            if(lid>.005) {
                double h=Ease.Mix(2.82,-3.48,happy);
                V left=p+P(-rx,0),right=p+P(rx,0);
                Ink.Curve(g,left+P(0,.64),p+P(-rx*.58,h+.61),p+P(rx*.57,h+.61),right+P(0,.64),Milk,lid*.52,1.91);
                Ink.Curve(g,left,p+P(-rx*.58,h),p+P(rx*.57,h),right,0x33263f,lid,1.63);
            }
            if(open<=.065)return;
            double perspective=.29+.71*Ease.Ramp(rx,.32,3.25);
            open*=perspective;
            double height=6.41*open,alpha=(1-lid)*Ease.Ramp(rx,.3,1.84);
            Ink.Ellipse(g,p+P(0,-.16),rx+.79,height+.86,0x2d2542,.98*alpha);
            using(var iris=Ink.Oval(p,rx,height)) {
                Wash(g,iris,p-P(0,height),p+P(0,height),0x2f428c,0x6ee9ff,alpha);
            }
            Ink.Arc(g,p,rx*.83,height*.86,25,123,0xb3faff,.86*alpha,1.09*open);
            double pupilWidth=rx*.663;
            Ink.Ellipse(g,p+P(look*rx*.105,-.77*open),pupilWidth,height*.769,0x151833,alpha);
            if(rx>1.46 && alpha>.07) {
                Ink.Ellipse(g,p+P(-rx*.39,-height*.45),rx*.254,1.46*open,0xfffef9,alpha);
                Ink.Ellipse(g,p+P(rx*.38,height*.38),rx*.122,.78*open,0xf2ffff,alpha*.97);
                Ink.Ellipse(g,p+P(rx*.54,-height*.12),rx*.074,.36*open,0x97d7ff,alpha*.86);
            }
        }
        static void MoonPin(Graphics g,V at,double r,double opacity) {
            if(opacity<=.005)return;
            V a=at+P(-.61,-.81)*r,d=at+P(-.92,.4)*r;
            using(var p=new GraphicsPath()) {
                p.AddBezier(a,at+P(.64,-1.55)*r,at+P(1.73,.26)*r,at+P(.4,.9)*r);
                p.AddBezier(at+P(.4,.9)*r,at+P(-.1,1.15)*r,at+P(-.71,.9)*r,d);
                p.AddBezier(d,at+P(.55,1.04)*r,at+P(.94,-.74)*r,a);
                p.CloseFigure();
                Ink.Stroke(g,p,0x824630,opacity*.89,.89);
                Ink.Fill(g,p,0xffd278,opacity);
            }
        }
        void Face(Graphics g,Motion m) {
            double front=1-Ease.Ramp(Math.Abs(turn),1.48,2.21);
            double yaw=MaskYaw;
            using(var shape=Skull(turn,ear)){
                // The cheek always comes in front of the star cushion.
                Ink.Stroke(g,shape,Line,.81,1.13);
                Wash(g,shape,P(0,-26.8),P(1,18.8),0x555b82,0xa5a5c6);
                var clip=g.Save();g.SetClip(shape,CombineMode.Intersect);
                for(int j=-1;j<=1;j+=2) {
                    var s=g.Save();g.ScaleTransform(j,1);
                    Lock(g,P(.8,-16.26),P(6.52,-17.26),P(14.12,-14.04),P(16.21,-8.39),3.13,0xcdd8f8,.43);
                    Lock(g,P(3.8,-15.28),P(8.13,-14.15),P(11.39,-11.45),P(11.78,-10.49),1.02,Milk,.31);
                    Lock(g,P(17.38,-7.92),P(19.54,-3.81),P(19.62,2.17),P(23.5,3.53),1.92,0xd0cfea,.65);
                    g.Restore(s);
                }
                Ears(g,front);
                Blaze(g,front);
                double blink=Ease.Pulse(Ease.Wave(clock+1.3,4.27),0,.064,.088,.182);
                double blink2=Ease.Pulse(Ease.Wave(clock+3.2,10.8),0,.075,.11,.215);
                double lid=1-Math.Max(Math.Max(blink,blink2),Math.Max(love,Math.Max(asleep,stretch*.94)));
                lid=Math.Min(lid,1-beat.Shut);
                double up=match*-2.83+loaf*.66+Cos(turn)*.36-3.25*Math.Max(crouch,reach);
                double pane=m==null?0:Math.Atan2(m.Relative.X-head.X,95);
                for(int eye=-1;eye<=1;eye+=2) {
                    double facing=turn*eye;
                    double lng=turn+eye*(.463+.217*Ease.Ramp(Math.Abs(turn),.47,1.21));
                    double height=(1-Ease.Ramp(facing,.73,1.02))*(1-Ease.Ramp(-facing,2.01,2.27));
                    if(Math.Abs(lng)>=1.76)continue;
                    double x=19.7*Sin(lng),y=1.21+up-1.17*Math.Abs(x/19);
                    double width=5.74*Math.Pow(Ease.Saturate((Cos(lng)+.15)/1.06),.62);
                    if(height>.03)Eye(g,P(x,y),width*height,lid,Math.Max(love,beat.Shut),diz,clock,pane);
                    double blush=(.58+.28*love+.24*asleep)*front*height*Ease.Ramp(width,1,4.6)*
                        (1-Ease.Ramp(Math.Abs(x+eye*3.11),15.94,21.12));
                    V cheek=P(x+eye*3.12,9.25+up);
                    Ink.Ellipse(g,cheek,3.21,1.23,0xffadb5,blush);
                    for(int j=-1;j<=1;j+=2) {
                        V a=cheek+P(j*.9,0);
                        Ink.Line(g,a+P(-.33,.51),a+P(.26,-.58),0xe18498,blush*.87,.58);
                    }
                }
                double mouth=1-Ease.Ramp(Math.Abs(turn),1.43,1.92);
                if(mouth>.005) {
                    V n=P(yaw*19.48,5.57+up+.5*Math.Abs(yaw));
                    for(int j=-1;j<=1;j+=2) {
                        Ink.Curve(g,n+P(0,1.24),n+P(j*.14,3.33),n+P(2.29*j,3.35),n+P(2.66*j,1.58),0x613c51,mouth,1.07);
                    }
                    using(var nose=new GraphicsPath()) {
                        nose.AddBezier(n+P(-1.77,-.54),n+P(-1.21,-1.46),n+P(1.27,-1.46),n+P(1.77,-.54));
                        nose.AddBezier(n+P(1.77,-.54),n+P(1.99,-.05),n+P(.65,1.33),n+P(0,1.33));
                        nose.AddBezier(n+P(0,1.33),n+P(-.67,1.33),n+P(-1.97,-.01),n+P(-1.77,-.54));
                        Ink.Stroke(g,nose,0x995565,mouth,.52);
                        Ink.Fill(g,nose,0xf59298,mouth);
                        Ink.Ellipse(g,n+P(-.61,-.56),.54,.28,Milk,mouth*.88);
                    }
                }
                g.Restore(clip);
                Ink.Stroke(g,shape,Line,.65,.68);
            }
            V pin=P(8.17*side+yaw*3.59,-10.69);
            double show=1-Ease.Ramp(Math.Abs(turn),1.13,1.91);
            MoonPin(g,pin,3.41,show);
            Ink.Star(g,pin+P(4.94*side,.85),1.83+.23*match,show,.18,Gold);
            Ink.Star(g,pin+P(5.9*side,3.31),1.11,show,.24,0xffdd84);
            if(m!=null && (m.Shift>.01 || love>.1 || match>.1))
                Ink.Star(g,pin+P(1.45,-2.29),2.55,Math.Max(love,Math.Max(match,m.Shift)),clock,0xfff2bf,true);
        }
        internal static void Portrait(Graphics g) {
            var cat=new Kitten { side=1,clock=1.72 };
            cat.Face(g,null);
        }
    }
}
