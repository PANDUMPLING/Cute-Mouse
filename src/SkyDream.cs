using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace MoTuan {
    // Both seated scenes share the same take-off and interrupted landing.
    internal abstract class SkyDream:IDream {
        protected Veil film;
        protected static V P(double x,double y){return new V(x,y);}
        protected static double Sin(double t){return Math.Sin(t);}
        protected static double Cos(double t){return Math.Cos(t);}
        public abstract void Prepare(double scale);
        public abstract void Dispose();
        public void Clear(){if(film!=null)film.Saved=false;}
        protected abstract V Centre(double t);
        protected abstract double Angle(double t);
        protected abstract Graphics Background(double t,int side,V centre,double roll,bool quiet);
        protected abstract void Figure(Cell target,double t);
        protected abstract void Foreground(Graphics g,double t,int side,V centre,double roll,V settle,bool quiet);
        protected static GraphicsState Place(Graphics g,V centre,int side,double degrees) {
            var h=g.Save();
            g.ScaleTransform(side,1);
            g.TranslateTransform((float)centre.X,(float)centre.Y);g.RotateTransform((float)degrees);
            return h;
        }
        public void Draw(Graphics dest,Motion m,Kitten kitten,double scale) {
            Prepare(scale);
            double t=m.MagicAge;
            int side=m.StageSide;
            double fly=1-Ease.Glide(t,.69,1.355);
            double bounce=Ease.Pulse(t,1.21,1.48,1.49,2.04);
            V centre=Centre(t);
            double roll=Angle(t);
            V settle=P(-8.14*fly,-14.83*fly+3.52*bounce);
            Graphics g=Background(t,side,centre,roll,m.Quiet);
            if(t<1.54){
                var c=film.Cat.Clean();
                Ink.Glow(c,P(0,2),41,7.6,0x2e2432,.24*(1-Ease.Ramp(t,.24,.55)));
                if(!m.Quiet && t<.968) {
                    var tail=c.Save();c.ScaleTransform(side,1);Silk.Coil(c,t,false,m.Scene==Dream.Yue);c.Restore(tail);
                }
                kitten.Draw(c,m);
                if(!m.Quiet && t<.968) {
                    var tail=c.Save();c.ScaleTransform(side,1);Silk.Coil(c,t,true,m.Scene==Dream.Yue);c.Restore(tail);
                }
                if(t>=.649) {
                    var p=film.Body.Clean();
                    var body=Place(p,centre,side,roll);
                    p.TranslateTransform((float)settle.X,(float)settle.Y);
                    Figure(film.Body,t);
                    p.Restore(body);
                    double height=Ease.Mix(-280,74,Ease.Ramp(t,.674,1.628));
                    double phase=t*9.53;
                    film.Rise(film.Body,height,phase,side,40,1,0,Ease.Ramp(height,-210,-150));
                    var hem=c.Save();c.ScaleTransform(side,1);
                    double a=Ease.Pulse(t,.827,.967,1.238,1.387);
                    Silk.Sweep(c,height,phase,a,78+17*Cos(t*5.36),m.Quiet,m.Scene==Dream.Yue);
                    c.Restore(hem);
                }
                film.Cat.Stamp(g,new V());
            } else {
                var body=Place(g,centre,side,roll);
                g.TranslateTransform((float)settle.X,(float)settle.Y);
                Figure(film.Scene,t);
                g.Restore(body);
            }
            Foreground(g,t,side,centre,roll,settle,m.Quiet);
            film.Scene.Stamp(dest,new V());
            film.Saved=true;
        }
        public bool Rewind(Graphics dest,Motion m,Kitten kitten,double scale) {
            if(film==null || !film.Saved || Math.Abs(film.Scale-scale)>.001)return false;
            if(m.ReturnAge<=0) {film.Scene.Stamp(dest,new V());return true;}
            double amount=Ease.Ramp(m.LeavePhase,.19,.99);
            double duration=.15+.279*amount;
            if(m.ReturnAge>=duration){film.Saved=false;return false;}
            double t=m.ReturnAge/duration;
            // Hold the last actually displayed image, including an incomplete
            // entrance. The descending kitten is revealed from its paws upward.
            var c=film.Cat.Clean();
            Ink.Glow(c,P(0,2),41,7.6,0x2e2432,.24*Ease.Ramp(t,.54,.94));
            kitten.Draw(c,m);
            double y=Ease.Mix(88,-311,Ease.Ramp(t,.017,.845)),phase=t*5.75;
            double remaining=1-Ease.Ramp(t,.037,.582);
            double veil=1-Ease.Ramp(t,.062,.62);
            film.Rise(film.Scene,y,phase,m.StageSide,56,remaining,veil*.74);
            var s=c.Save();c.ScaleTransform(m.StageSide,1);
            double alpha=Ease.Pulse(t,.245,.414,.488,.693)*amount;
            Silk.Sweep(c,y,phase,.67*alpha,69,m.Quiet,m.Scene==Dream.Yue);
            if(!m.Quiet)for(int j=0;j<8;j++) {
                double r=j*2.4+2.15*t;
                V pt=P((43+61*t)*Cos(r),-93+65*Sin(r)+80*t*t);
                if(m.Scene==Dream.Yue)Ink.Star(c,pt,3.3+j%3,amount*Ease.Pulse(t,.04,.29,.62,.94),r,0xffdd82);
                else Silk.Petal(c,pt,4+.92*(j%3),r+3*t,j+.45*t,amount*Ease.Pulse(t,.04,.29,.62,.94));
            }
            c.Restore(s);
            film.Cat.Stamp(dest,new V());
            return true;
        }
    }
}
