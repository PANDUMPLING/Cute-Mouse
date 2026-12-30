using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace MoTuan {
    // A descending streak is attached to the wrist. Once the paw lands the
    // light belongs to the floor, even when the mouse moves across a window.
    internal sealed partial class Kitten {
        struct Print {
            internal V At,Crown;
            internal double Born;
            internal int Side,Key,Id;
        }
        Print latest,echo;
        Pounce source;
        int suppressed;
        internal int StampNumber {get{return latest.Id;}}
        internal V StampAt {get{return latest.At;}}
        internal int PreviousNumber {get{return echo.Id;}}
        internal void ForgetPrints(){latest=echo=new Print();source=null;suppressed=0;}
        static void Streak(Graphics g,V a,V b,V c,V d,double width,int tint,int rim,double k) {
            if(k<.012 || (a-d).Length<.55)return;
            using(var ribbon=Ink.Ribbon(a,b,c,d,.09,width,14)) {
                Ink.Stroke(g,ribbon,rim,.59*k,1.38);
                Ink.Fill(g,ribbon,tint,k);
            }
            Ink.Curve(g,a,b,c,d,0xfffcec,k*.94,width*.52);
        }
        static V Within(V vertex,int side,double room) {
            return new V(-side*Math.Min(-side*vertex.X,room),vertex.Y);
        }
        static void SwingTrail(Graphics g,V high,V low,int side,bool blue,double amount,double strength,double room) {
            if(strength<.01)return;
            // A curved fan opening outside the cheek, with unequal tips.
            int shade=blue?0x3751b3:0xc56527,colour=blue?0x68deff:0xffb340;
            double h=(low-high).Length;
            for(int i=0;i<3;i++) {
                double outside=(blue?20:16)+i*5.3;
                V a=high+P(-side*(3+i*.73),-6+5*i);
                V b=a+P(-side*outside,h*.16);
                V c=low+P(-side*(outside+4),-h*(.31+.11*i));
                V d=low+P(-side*(4+5.1*i),-1-i*3.23);
                a=Within(a,side,room-4);b=Within(b,side,room-3);
                c=Within(c,side,room-3);d=Within(d,side,room-4);
                double to=Ease.Saturate(amount-.079*i*(1-amount));
                double from=Ease.Saturate((amount-1.0)*1.54+.059*i);
                if(to<=from)continue;
                V p=Ink.Bezier(a,b,c,d,from),q=Ink.Bezier(a,b,c,d,to);
                V u=(b-a)*((1-from)*(1-from))+(c-b)*(2*from*(1-from))+(d-c)*(from*from);
                V v=(b-a)*((1-to)*(1-to))+(c-b)*(2*to*(1-to))+(d-c)*(to*to);
                Streak(g,p,p+u*(to-from),q-v*(to-from),q,(i==0?2.76:i==1?1.45:.81)*(blue?1.14:1),
                    i==1?0xfff6da:colour,shade,strength*(1-.16*i));
            }
        }
        static void Spark(Graphics g,V p,double r,double a,double rot,int tint,int edge) {
            if(a<.015 || r<.23)return;
            Ink.Star(g,p,r*1.23,a*.81,rot,edge);
            Ink.Star(g,p,r,a,rot,tint);
            Ink.Star(g,p,r*.57,a,rot,0xffffef);
        }
        static void PawSeal(Graphics g,V at,double scale,double opacity,double angle,int tint,int edge) {
            if(scale<.04 || opacity<.012)return;
            var s=g.Save();g.TranslateTransform((float)at.X,(float)at.Y);g.RotateTransform((float)angle);
            g.ScaleTransform((float)scale,(float)scale);
            using(var p=new GraphicsPath(FillMode.Winding)) {
                p.AddBezier(-4.9f,3.21f,-4.9f,1.24f,-2.73f,-1.46f,0f,-1.46f);
                p.AddBezier(0f,-1.46f,2.7f,-1.46f,4.9f,1.35f,4.9f,3.21f);
                p.AddBezier(4.9f,3.21f,4.9f,6.76f,1.92f,4.98f,0f,4.98f);
                p.AddBezier(0f,4.98f,-1.8f,4.98f,-4.9f,6.69f,-4.9f,3.21f);
                p.CloseFigure();
                for(int j=-1;j<=1;j++)p.AddEllipse(Ink.Box(P(j*5.39,-5.85+2.24*Math.Abs(j)),2.03,2.48));
                Ink.Stroke(g,p,edge,.8*opacity,2.28);
                Ink.Stroke(g,p,0xffffed,opacity,1.1);
                Ink.Fill(g,p,tint,opacity);
            }
            Ink.Ellipse(g,P(-1.58,.79),1.26,.67,0xffffed,opacity*.87);
            g.Restore(s);
        }
        static void Ripple(Graphics g,V p,double u,double a,int main,int edge,bool front) {
            if(a<.016 || u<=0 || u>=1)return;
            double r=9+34*(1-(1-u)*(1-u)),rise=1.4+r*.19;
            double start=front?9:194,sweep=front?153:147;
            double width=(1-u)*1.93+.47;
            a*=1-Ease.Ramp(u,.18,1);
            Ink.Arc(g,p,r,rise,start,sweep,edge,a*.73,width+1.33);
            Ink.Arc(g,p,r,rise,start,sweep,main,a,width+.23);
            Ink.Arc(g,p,r,rise,start+32,sweep*.49,0xffffef,a,width*.65);
        }
        static void Flash(Graphics g,Motion m,Print print,bool front,bool previous) {
            if(print.Id==0)return;
            double t=m.T-print.Born;
            if(t<0 || t>=.456)return;
            V at=(print.At-m.Pos)/m.Scale;
            // A fast drag fades the lingering print before it reaches the edge
            // of either the wide surface or the smaller dream transition cell.
            double fade=1-Ease.Ramp(Math.Abs(at.X),72,95);
            fade*=1-Ease.Ramp(at.Y,13,32);
            fade*=1-Ease.Ramp(-at.Y,98,131);
            if(previous)fade*=.44;
            if(fade<.012)return;
            int side=print.Side;
            bool blue=print.Key<0;
            int edge=blue?0x3a5bbb:0xbc572a,main=blue?0x65daff:0xffb23d,hot=blue?0xd4fbff:0xffed8b;
            double power=blue?1.19:1;
            double room=m.Room(side)+side*at.X;
            if(!front && t<.093 && !previous)SwingTrail(g,(print.Crown-m.Pos)/m.Scale,at-P(0,5),side,blue,
                1+t/.139,fade*(1-Ease.Ramp(t,.012,.093)),m.Room(side));
            // Keep the burst centred on contact. Compress the light only near
            // a screen boundary so the arcs and the paw print remain legible.
            double sx=Ease.Limit((room-2)/60,.18,1);
            double sy=Ease.Limit((m.FloorRoom-at.Y-2)/(24*power),.24,1);
            GraphicsState projection=null;
            if(sx<1 || sy<1) {
                projection=g.Save();
                g.TranslateTransform((float)at.X,(float)at.Y);
                g.ScaleTransform((float)sx,(float)sy);
                g.TranslateTransform((float)-at.X,(float)-at.Y);
            }
            Burst(g,at,t,side,blue,front,fade,power,main,hot,edge);
            if(projection!=null)g.Restore(projection);
            if(front)return;
            double seal=Ease.Pulse(t,.081,.161,.267,.43);
            if(!previous && seal>.002) {
                double z=Ease.Saturate((t-.081)/.349);
                V place=at+P(-side*Math.Min(20+8*z,room-16),-13-16*z);
                double lift=seal*(1+.16*Sin(z*Ease.Tau));
                PawSeal(g,place,lift*power,fade*seal,side*(-29+32*z),main,edge);
                Spark(g,Within(place+P(-side*11,-6),side,m.Room(side)-7),3.1*lift,fade*seal,z*2.1,hot,edge);
            }
        }
        static void Burst(Graphics g,V at,double t,int side,bool blue,bool front,double fade,
                          double power,int main,int hot,int edge) {
            double burst=(1-Ease.Ramp(t,.023,.157))*fade;
            V centre=at-P(0,1);
            if(!front){
                if(burst>.005) {
                    Ink.Glow(g,centre,39*power,24*power,main,burst*.94);
                    Ink.Glow(g,centre,22,14,hot,burst);
                    double expand=1-Math.Pow(1-Ease.Saturate(t/.135),3);
                    // Broad light wedges alternate with finer splinters.
                    for(int i=0;i<8;i++){
                        double angle=i<5?-.12+.266*i:2.68+(i-5)*.31;
                        V dir=P(-side*Cos(angle),-Sin(angle)*.88);
                        double size=i<5?(i%2==0?32.6:20.6)+(i%3)*3.4:21+(i%2)*7;
                        V tip=dir*(size*power*(.63+.65*expand));
                        V root=dir*(3+11*expand);
                        double w=(i%2==0?5.08:2.72)*(1-.59*expand);
                        using(var ray=new GraphicsPath()){
                            V q=centre+root,d=centre+tip;
                            ray.AddBezier(q-dir.Normal*w,q+dir*6-dir.Normal*w*.31,d-dir*2.6,d);
                            ray.AddBezier(d,d-dir*3.1,q+dir*6+dir.Normal*w*.31,q+dir.Normal*w);
                            ray.CloseFigure();
                            Ink.Stroke(g,ray,edge,burst*.67,1.55);
                            Ink.Fill(g,ray,main,burst);
                            Ink.Line(g,q,V.Lerp(q,d,.62),hot,burst,w*.66);
                        }
                    }
                }
            }
            Ripple(g,at,t/(.24*power)+.046,fade,main,edge,front);
            if(blue)Ripple(g,at,(t-.047)/.254,fade*.72,hot,edge,front);
            double ring=Ease.Pulse(t,-.01,.027,.10,.32);
            // No bloom over the eyes or the centre of the cursor.
            for(int i=0;i<6;i++) {
                if(front!=(i==4))continue;
                double u=Ease.Saturate((t+.012)/(.255+.031*(i%3)));
                double far=1-(1-u)*(1-u);
                double angle=.085+i*.31;
                V v=P(-side*Cos(angle),-Sin(angle));
                double length=(23+i%3*5.6)*power;
                V pos=at+v*(13+length*far)+P(-side*(6+8*far),11*u*u);
                if(i>=4)pos=at+P(side*(9+(i-4)*10+12*far),i==4?5+6*far:-3+8*far);
                double k=ring*fade*(1-u*u);
                if(i%2==0)Spark(g,pos,(5.1-i*.39)*k,fade*ring,.28+i*.63+2.6*u,i==4?hot:main,edge);
                else {
                    Ink.Ellipse(g,pos,1.98*k,1.98*k,edge,fade*.73);
                    Ink.Ellipse(g,pos,1.47*k,1.47*k,hot,fade);
                }
            }
        }
        void LightBefore(Graphics g,Motion m) {
            Pounce p=m.Tap;
            if(source!=p){ForgetPrints();source=p;}
            if(!p.Live || m.Maiden){ForgetPrints();return;}
            if(m.Quiet || m.TextZone) {
                latest=echo=new Print();suppressed=p.Number;return;
            }
            if(suppressed==p.Number)return;
            bool blue=p.Paw<0;
            if(p.Age<0 && p.Phase>.28 && pat>.02) {
                double a=Ease.Ramp(p.Phase,.28,.51);
                V halo=StrikePoint+P(-side*7,-7);
                Spark(g,Within(halo+P(-side*3,-3),side,m.Room(side)-8),4.68*a,a,.16+p.Phase,
                    blue?0x78deff:0xffc350,blue?0x2c48ad:0xc96e32);
                if(p.Phase>.55) {
                    double progress=Ease.Saturate((StrikePoint.Y-HighPoint.Y+3)/(landing.Y-HighPoint.Y+3));
                    SwingTrail(g,HighPoint,landing,side,blue,progress,a,m.Room(side));
                }
            }
            if(p.Age>=0 && p.Age<.14 && p.Number!=latest.Id && pat>.01) {
                echo=latest;
                latest=new Print{Born=m.T-p.Age,Id=p.Number,Key=p.Paw,Side=side,
                    At=m.Pos+(StrikePoint+P(0,5.04))*m.Scale,Crown=m.Pos+HighPoint*m.Scale};
            }
            Flash(g,m,echo,false,true);Flash(g,m,latest,false,false);
        }
        void LightAfter(Graphics g,Motion m) {
            if(source==null)return;
            Flash(g,m,echo,true,true);Flash(g,m,latest,true,false);
        }
    }
}
