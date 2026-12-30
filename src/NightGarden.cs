using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace MoTuan {
    // World units are desktop pixels at 96 dpi. All moving parts share the same
    // time source. No frame counter is used to time a blink or an entrance.
    internal sealed class NightGarden:IDream {
        static V P(double x,double y){return new V(x,y);}
        static double Sin(double x){return Math.Sin(x);}
        readonly Puppet figure;
        internal NightGarden(bool raven=false){figure=new Puppet(raven);}
        Veil film;
        Sprite cloud,sky,moon;
        static readonly RectangleF CloudRect=new RectangleF(-125,-52,254,83);
        static readonly RectangleF SkyRect=new RectangleF(-143,-173,286,213);
        static readonly RectangleF MoonRect=new RectangleF(-32,-33,64,66);
        internal static Sprite Cached(double scale,RectangleF where,Action<Graphics> paint) {
            using(var b=new Bitmap((int)Math.Ceiling(where.Width*scale),(int)Math.Ceiling(where.Height*scale),PixelFormat.Format32bppPArgb)){
                using(var g=Graphics.FromImage(b)) {
                    Ink.Setup(g);g.ScaleTransform(b.Width/where.Width,b.Height/where.Height);
                    g.TranslateTransform(-where.Left,-where.Top);paint(g);
                }
                return new Sprite(b,where);
            }
        }
        public void Prepare(double scale) {
            if(film!=null && Math.Abs(film.Scale-scale)<.0001)return;
            Release();
            figure.Prepare(scale);film=new Veil(scale);
            cloud=Cached(scale*1.22,CloudRect,DreamSky.Cloud);
            moon=Cached(scale*1.42,MoonRect,delegate(Graphics g) {
                Ink.Glow(g,P(-2,1),30,30,0xffcf75,.55);
                Moonlight.Crescent(g,P(0,0),.221,1,-9);
                Ink.Star(g,P(4,-9),3.75,1,.22,0xffcd62,true);
            });
            sky=Cached(Math.Min(1,scale),SkyRect,delegate(Graphics g) {
                Ink.Glow(g,P(-2,-60),138,98,0x302750,.77);
                Ink.Glow(g,P(-19,-62),114,91,0x624e9d,.66);
                Ink.Glow(g,P(44,-82),88,88,0x726ad3,.45);
                Ink.Glow(g,P(-55,-32),74,69,0xffc06e,.63);
                Ink.Glow(g,P(-53,-93),63,68,0xb892ff,.52);
                Ink.Glow(g,P(78,-19),64,56,0xd7a7ff,.53);
                Ink.Glow(g,P(2,-6),127,45,0x745cb8,.63);
                Ink.Glow(g,P(4,4),107,34,0xb6abff,.48);
            });
        }
        public void Clear(){if(film!=null)film.Saved=false;}
        void Release() {
            if(film!=null)film.Dispose();film=null;
            moon=sky=cloud=null;
        }
        public void Dispose(){Release();figure.Dispose();}
        static GraphicsState Local(Graphics g,int side,double ratio) {
            var s=g.Save();g.ScaleTransform((float)(side*ratio),(float)ratio);return s;
        }
        void Bed(Graphics g,double t,bool quiet) {
            double alpha=Ease.Ramp(t,.28,1.62);
            if(alpha<.002)return;
            double soft=Ease.Glide(t,.29,1.64);
            sky.Place(film.Scene,alpha);
            if(!quiet)DreamSky.Stars(g,t,soft);
            var luna=g.Save();
            g.TranslateTransform((float)(36+2.2*Sin(t*.86)),(float)(-127+14*(1-soft)+2.5*Sin(t*1.13)));
            g.RotateTransform((float)(-18*(1-soft)+3.6*Sin(t*.94)));
            moon.Place(film.Scene,soft);
            g.Restore(luna);
            var lift=g.Save();
            g.TranslateTransform(0,(float)(7*(1-soft)+.6*Sin(t*1.44)));
            cloud.Place(film.Scene,alpha);
            if(!quiet)DreamSky.Charm(g,t,soft);
            g.Restore(lift);
            if(!quiet) {
                DreamSky.Bubbles(g,t,soft);
                DreamSky.Minnow(g,t,soft);
            }
        }
        const double CatRatio=2.328;
        public void Draw(Graphics dest,Motion m,Kitten kitten,double scale) {
            Prepare(scale);
            double t=m.MagicAge;
            int side=m.StageSide;
            // Both poses share the same contact plane. Anchor the raised paw,
            // pillow and eyelids to one another as the bed opens underneath.
            double size=Ease.Mix(1/CatRatio,1,Motion.Growth(t));
            Graphics g=film.Scene.Clean();
            var world=Local(g,side,size);
            Bed(g,t,m.Quiet);
            g.Restore(world);
            bool mix=t<1.99;
            if(mix) {
                Graphics cat=film.Cat.Clean();
                var pose=Local(cat,1,size*CatRatio);
                Ink.Glow(cat,P(0,2),41,7.6,0x2e2432,.24*(1-Ease.Ramp(t,.21,.81)));
                kitten.Draw(cat,m);
                Moonlight.Doze(cat,m,kitten.LastHead,1-Ease.Ramp(t,.07,.61));
                cat.Restore(pose);
            }
            if(t>=.60) {
                Cell layer=mix?film.Body:film.Scene;
                if(mix)layer.Clean();
                var pose=Local(layer.G,side,size);
                figure.Draw(layer,t,m.Quiet);
                layer.G.Restore(pose);
            }
            if(mix) {
                double front=Ease.Mix(-163,178,Ease.Saturate((t-.6)/1.39));
                double phase=t*5;
                if(t>=.6)film.Weave(film.Body,front,phase,side,size,45,1,.89);
                var c=film.Cat.G;
                var pose=Local(c,side,size);
                double glow=Ease.Pulse(t,.005,.54,.79,1.38);
                V star=P(-72,-16);
                Ink.Glow(c,star,49,43,0xffce78,.77*glow);
                Ink.Star(c,star,4+9*glow,glow,t-.6,0xfff7c4);
                if(!m.Quiet) {
                    for(int i=0;i<7;i++) {
                        double u=Ease.Saturate((t-.04*i)/1.165),angle=3.46+i*.36+.39*u;
                        V pos=star+P(Math.Cos(angle)*39,Sin(angle)*71)*u;
                        Ink.Star(c,pos,2.2+2*Sin(u*Ease.Pi),glow*.9,angle+t,0xffdc91);
                    }
                }
                DreamSky.Sweep(c,front,phase,Ease.Pulse(t,.68,.98,1.61,1.95),m.Quiet);
                c.Restore(pose);
                film.Cat.Stamp(g,new V());
            }
            film.Scene.Stamp(dest,new V());
            film.Saved=true;
        }
        public bool Rewind(Graphics dest,Motion m,Kitten kitten,double scale) {
            if(film==null || !film.Saved || Math.Abs(film.Scale-scale)>.001)return false;
            if(m.ReturnAge<=0) {film.Scene.Stamp(dest,new V());return true;}
            double amount=Ease.Ramp(m.LeavePhase,.16,1.03);
            double duration=.17+.241*amount;
            if(m.ReturnAge>=duration){film.Saved=false;return false;}
            double t=m.ReturnAge/duration;
            // Preserve the last displayed frame, including partial changes.
            // The light then folds in from the tail toward the cushion.
            var c=film.Cat.Clean();
            Ink.Glow(c,P(0,2),41,7.6,0x2e2432,.24*Ease.Ramp(t,.39,.91));
            kitten.Draw(c,m);
            double front=Ease.Mix(237,-224,Ease.Ramp(t,-.13,.924));
            double phase=t*4.18;
            double alpha=1-Ease.Ramp(t,.045,.79);
            film.Weave(film.Scene,front,phase,m.StageSide,1,74,alpha,.82*amount);
            var s=Local(c,m.StageSide,1);
            DreamSky.Sweep(c,front,phase,.76*amount*Ease.Pulse(t,.13,.34,.46,.72),m.Quiet);
            if(!m.Quiet && amount>.005)for(int j=0;j<11;j++) {
                double angle=.24+j*2.4+t*1.23;
                double d=1-Ease.Glide(t,0,1);
                V point=P((18+78*d)*Math.Cos(angle),-30-34*d+(13+36*d)*Sin(angle));
                Ink.Star(c,point,2.3+.98*(j%3),amount*Ease.Pulse(t,.05,.29,.53,.98),angle,0xffda93);
            }
            c.Restore(s);
            film.Cat.Stamp(dest,new V());
            return true;
        }
    }
}
