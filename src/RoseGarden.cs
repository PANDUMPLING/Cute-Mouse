using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace MoTuan {
    // World units are desktop pixels at 96 dpi. All moving parts share the same
    // time source. No frame counter is used to time a blink or an entrance.
    internal sealed class RoseGarden:SkyDream {
        const int Honey=0xffc270,Cream=0xffedba,Rose=0xff5674;
        readonly RoseFigure figure=new RoseFigure();
        Sprite moon,halo;
        int[] haze;
        int hazeSide;
        static readonly RectangleF MoonRect=new RectangleF(-129,-134,238,238);
        static readonly RectangleF HaloRect=new RectangleF(-144,-145,288,279);
        public override void Prepare(double scale) {
            if(film!=null && Math.Abs(film.Scale-scale)<.0001)return;
            Release();
            figure.Prepare(scale);film=new Veil(scale,true);
            using(Bitmap src=Puppet.Load("Camellia.png"))
                moon=NightGarden.Cached(scale*1.08,MoonRect,delegate(Graphics g){g.DrawImage(src,MoonRect);});
            halo=NightGarden.Cached(Math.Min(1,scale),HaloRect,delegate(Graphics g) {
                Ink.Glow(g,P(1,-11),143,131,0x2b102c,.84);
                Ink.Glow(g,P(-26,-29),110,109,0x821638,.52);
                Ink.Glow(g,P(34,-41),100,91,0xc33359,.49);
                Ink.Glow(g,P(-72,37),70,70,0xff4922,.45);
                Ink.Glow(g,P(23,-61),76,70,0xffba6a,.50);
                Ink.Glow(g,P(-39,54),82,72,0x76153f,.44);
                Ink.Glow(g,P(-99,-48),43,56,0xffb650,.48);
                Ink.Glow(g,P(-26,-117),26,26,0xffaf63,.66);
            });
        }
        void Release() {
            if(film!=null)film.Dispose();film=null;
            moon=halo=null;haze=null;hazeSide=0;
        }
        public override void Dispose(){Release();figure.Dispose();}
        static void Pendant(Graphics g,V from,double length,double angle,double alpha,bool ruby) {
            var s=g.Save();g.TranslateTransform((float)from.X,(float)from.Y);g.RotateTransform((float)angle);
            V end=P(0,length);
            Ink.Line(g,P(0,0),end,0x742330,.85*alpha,1.46);
            Ink.Line(g,P(0,0),end,Honey,.96*alpha,.79);
            for(int j=0;j<3;j++)Ink.Ellipse(g,end*(.22+j*.27),1.04,1.36,Cream,alpha);
            if(ruby) {
                using(var p=new GraphicsPath()){
                    p.AddBezier(end+P(0,-3.4),end+P(1,0),end+P(7.6,3.6),end+P(0,9.4));
                    p.AddBezier(end+P(0,9.4),end+P(-7.6,3.6),end+P(-1,0),end+P(0,-3.4));
                    Ink.Fill(g,p,0x93022f,alpha);Ink.Stroke(g,p,Honey,.92*alpha,1.16);
                }
                Ink.Ellipse(g,end+P(-1,1.34),.85,1.47,0xffcaa7,alpha);
                Ink.Ellipse(g,end+P(.72,5.26),1.11,1.88,0xff214b,alpha);
            } else Ink.Star(g,end,4.86,alpha,.02,Cream,true);
            g.Restore(s);
        }
        static void Sky(Graphics g,double t,double alpha,bool quiet) {
            if(quiet || alpha<.01)return;
            // Concentric broken arcs leave the cheek and silhouette clear.
            V centre=P(-9,-16);
            Ink.Arc(g,centre,117,116,191,79,0xffbb7a,.56*alpha,.7);
            Ink.Arc(g,centre,118,118,273,76,0xffbb7a,.32*alpha,.51);
            Ink.Arc(g,centre,115,115,2,98,0xffad75,.56*alpha,.71);
            Ink.Arc(g,centre,121,121,25,49,0xf57f57,.37*alpha,.57);
            for(int i=0;i<25;i++){
                double phase=i*2.3999,angle=phase+t*(i%2==0?.054:-.072);
                double blink=.49+.51*Sin(t*(1.64+i%3*.33)+phase*7);
                double k=i%4==0?117:78+44*Cos(i*7.721);
                V pt=centre+P(k*Cos(angle),k*Sin(angle));
                if(i%3==0)Ink.Ellipse(g,pt,.96,1.04,Honey,alpha*(.57+.40*blink));
                else Ink.Star(g,pt,1.12+2.63*blink,(.39+.59*blink)*alpha,t*.42+phase,i%2==0?Cream:0xff9969);
            }
        }
        // The soft light stays still behind the swaying moon. Cache the
        // feathered result at screen DPI and mirror it only on a side change.
        Graphics BeginScene(double t,int side) {
            var scene=film.Scene;
            double opacity=Ease.Ramp(t,.572,1.068);
            if(opacity<.001)return scene.Clean();
            if(haze==null || hazeSide!=side){
                if(haze==null)haze=new int[scene.W*scene.H];
                Graphics g=scene.Clean();
                var s=Place(g,P(0,-116),side,0);
                halo.Place(scene);
                g.Restore(s);
                Array.Copy(scene.Pixels(),haze,haze.Length);
                hazeSide=side;
            }
            int[] dst=scene.Pixels();
            if(opacity>=.999)Array.Copy(haze,dst,haze.Length);
            else Sprite.Dim(haze,dst,opacity);
            return scene.G;
        }
        void Backdrop(Graphics g,double t,bool quiet) {
            double alpha=Ease.Ramp(t,.572,1.068);
            if(alpha<=.001)return;
            double open=Ease.Glide(t,.40,1.18),ease=1-open;
            double drift=Sin(1.56*t-.12),land=Ease.Pulse(t,1,1.44,1.49,2.2);
            Sky(g,t,alpha,quiet);
            var s=g.Save();
            g.TranslateTransform((float)(-5*ease),(float)(15*ease+2.3*land));
            g.RotateTransform((float)(-26*ease+2*land));
            if(!quiet) {
                Silk.Sash(g,P(-75,42),P(-133,93),P(-76,90+22*drift),P(-124,116+7*Cos(2.4*t)),9.67,.9*alpha,t*2);
                Silk.Sash(g,P(-113,75),P(-82,38+14*drift),P(70,142),P(128,12+34*drift),5.9,.79*alpha,t*1.81);
                Pendant(g,P(-47,-111),24,8*Sin(2.25*t)+26*ease,alpha,false);
                Pendant(g,P(-75,62),38,9*Sin(t*2.04-1.31)+28*ease,alpha,true);
                Pendant(g,P(67,49),15,-8*Sin(1.82*t-.82)+27*ease,alpha,false);
            }
            moon.Place(film.Scene,alpha);
            Ink.Star(g,P(-26,-118),5.52+1.67*drift,alpha,.15,Honey,true);
            Ink.Star(g,P(99,-5),3.92+1.28*Cos(t*1.52),alpha,.04,Cream,true);
            Ink.Star(g,P(-56,72),4+1.72*Sin(t*3.13),alpha,.2,Cream,true);
            Ink.Star(g,P(-104,-31),3.34+1.25*drift,alpha,.26,Cream);
            g.Restore(s);
        }
        static void Blooms(Graphics g,double t,bool quiet) {
            if(quiet || t<.56)return;
            double opening=Ease.Ramp(t,.56,1.54);
            double burst=Ease.Pulse(t,.47,.85,1.18,2.27);
            if(burst>.006) {
                for(int j=0;j<12;j++) {
                    double r=j*2.399+1.61*(t-.5);
                    double u=Ease.Limit((t-.526-.012*j)/1.294,0,1.27);
                    double distance=18+102*(1-(1-u)*(1-u));
                    V pt=P(distance*Cos(r),-32+45*u*u+distance*.68*Sin(r));
                    double f=Ease.Ramp((pt-P(0,-64)).Length,29,48);
                    Silk.Petal(g,pt,3+(j%3)*1.6,r+u*4,r+u*8,burst*.89*f);
                }
            }
            for(int i=0;i<11;i++) {
                double f=Ease.Wave(t*.179+i*.618033,1);
                double yaw=5.1*i+t*(1.32+.21*(i%3));
                double lateral=i%2==0?1:-1;
                V pt=P(lateral*(60+40*Cos(i*7.61)+22*Sin(f*5.21+i)+13*Sin(yaw)),
                    -127+252*f+4*Cos(yaw));
                double a=opening*Ease.Pulse(f,.01,.16,.78,.99);
                a*=Ease.Ramp(Math.Abs(pt.X),27,69);
                Silk.Petal(g,pt,3.6+2.9*(.5+.5*Cos(5.51*i)),yaw,f*13+i*2.3,.94*a);
            }
        }
        static V Entrance(double t,V rest) {
            if(t<.27)return Ink.Bezier(P(-31,-35),P(-39,-54),P(-18,-72),P(-6,-75),Ease.Ramp(t,0,.27));
            if(t<.88)return Ink.Bezier(P(-6,-75),P(-40,-103),P(-36,-225),P(-9,-229),Ease.Ramp(t,.27,.88));
            return Ink.Bezier(P(-9,-229),P(19,-254),P(-72,-219),rest,Ease.Ramp(t,.88,1.96));
        }
        // The two sweeping passes share tangent directions at their joins.
        static V Orbit(double beat,V palm) {
            double f=Ease.Saturate((beat-2.52)/5.85);
            if(f<.25)
                return Ink.Bezier(palm,P(-45,-125),P(-113,-100),P(-112,-42),f*4);
            if(f<.56)
                return Ink.Bezier(P(-112,-42),P(-111,34),P(-74,108),P(30,85),(f-.25)/.31);
            if(f<.83)
                return Ink.Bezier(P(30,85),P(122,65),P(127,-54),P(74,-97),(f-.56)/.27);
            return Ink.Bezier(P(74,-97),P(42,-123),P(-69,-108),palm,(f-.83)/.17);
        }
        void Butterfly(Graphics g,double t,int side,V centre,double roll,V settle,bool quiet) {
            double a=Ease.Ramp(t,.002,.148);
            if(a<.002)return;
            var h=g.Save();g.ScaleTransform(side,1);
            V hand=figure.Fingertip+settle+P(-2.2,-5.6);
            V target=centre+hand.Turn(roll*Ease.Pi/180);
            if(t<1.96) {
                V p=Entrance(t,target);
                double r=Ease.Pulse(t,.20,.59,1.12,1.96);
                if(!quiet) {
                    for(int i=1;i<9;i++) {
                        double age=t-.023*i;
                        V b=Entrance(age,target)+P(2.6*Cos(i+t*5),2.64*Sin(i+t*6));
                        Ink.Star(g,b,2.4-i*.17,r*.86*(1-i*.085),i+t,Honey);
                    }
                }
                Silk.Moth(g,p,t,.66+.36*r,-21+Sin(t*10)*23,a,r);
            } else {
                g.TranslateTransform((float)centre.X,(float)centre.Y);g.RotateTransform((float)roll);
                double phase=RoseFigure.Cycle(t),f=Ease.Saturate((phase-2.52)/5.85);
                double flying=Ease.Pulse(phase,2.52,2.98,7.94,8.37);
                double lift=Ease.Pulse(phase,1.57,2.27,2.45,2.87);
                V beckon=hand+P(-3.4*lift,-1.84*lift);
                V pos=Orbit(phase,beckon)+P(2.1,-3.25)*Sin(11*t)*flying;
                double kiss=Ease.Pulse(phase,2.24,2.51,2.64,2.96);
                if(!quiet && kiss>.01) {
                    V lip=figure.Lips+settle;
                    V tip=V.Lerp(lip,beckon,Ease.Ramp(phase,2.25,2.92));
                    Ink.Glow(g,tip,10,8,0xff6380,kiss*.53);
                    Ink.Heart(g,tip+P(-3.8,-.65),2.74*kiss,kiss,-17);
                    Ink.Star(g,lip+P(-1.06,.32),2.04,kiss,.06,0xffd2ac);
                }
                if(!quiet && flying>.04) {
                    for(int j=1;j<=10;j++) {
                        V dust=Orbit(phase-.026*j,beckon)+P(3*Cos(j*1.42+t*2.3),2.25*Sin(j*2.86+t*2.9));
                        Ink.Star(g,dust,2.57-.168*j,flying*(1-.089*j),j*.16+t*.65,j%3==0?Rose:Honey);
                    }
                }
                double depth=.72+.3*flying+.18*Sin(f*Ease.Tau)*flying;
                Silk.Moth(g,pos,t,depth,-18+flying*(47*Sin(f*5.3-.8)+11*Sin(t*5.78)),a,flying);
            }
            g.Restore(h);
        }
        protected override V Centre(double t){return P(1.42*Sin(1.08*t),-116+2.61*Sin(t*1.78-.41));}
        protected override double Angle(double t){return .95*Sin(1.31*t-.47)+.49*Sin(t*2.1);}
        protected override Graphics Background(double t,int side,V centre,double roll,bool quiet) {
            Graphics g=BeginScene(t,side);
            var h=Place(g,centre,side,roll);
            Backdrop(g,t,quiet);
            g.Restore(h);
            return g;
        }
        protected override void Figure(Cell target,double t){figure.Draw(target,t);}
        protected override void Foreground(Graphics g,double t,int side,V centre,double roll,V settle,bool quiet) {
            var h=Place(g,centre,side,roll);
            Blooms(g,t,quiet);
            g.Restore(h);
            Butterfly(g,t,side,centre,roll,settle,quiet);
        }
    }
}
