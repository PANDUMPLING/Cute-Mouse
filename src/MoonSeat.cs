using System;
using System.Drawing;

namespace MoTuan {
    internal sealed class MoonSeat:SkyDream {
        const int Gold=0xffc250,Milk=0xffefa9,Ice=0x9bdffc;
        Sprite portrait,seat,sky;
        double width;
        public override void Prepare(double scale) {
            if(film!=null && Math.Abs(film.Scale-scale)<.0001)return;
            Dispose();
            film=new Veil(scale,true);
            using(var img=Puppet.Load("Yue.png")){
                width=184.0*img.Width/img.Height;
                var rect=new RectangleF((float)(-width/2),-103,(float)width,184);
                portrait=NightGarden.Cached(1.44*scale,rect,delegate(Graphics g){g.DrawImage(img,rect);});
            }
            seat=NightGarden.Cached(1.28*scale,new RectangleF(-105,-106,210,197),delegate(Graphics g){
                Moonlight.Crescent(g,new V(),.98,1,0);
            });
            sky=NightGarden.Cached(Math.Min(1,scale),new RectangleF(-143,-137,282,260),delegate(Graphics g){
                Ink.Glow(g,P(-4,-9),129,112,0x292545,.69);
                Ink.Glow(g,P(-18,1),105,102,0x908eff,.49);
                Ink.Glow(g,P(-36,-24),77,77,0xffdd88,.38);
                Ink.Glow(g,P(60,-76),47,51,0xffc04a,.37);
            });
        }
        public override void Dispose(){
            if(film!=null)film.Dispose();film=null;
            portrait=seat=sky=null;
        }
        protected override V Centre(double t){return P(1.35*Sin(t*1.32),-106+3.1*Sin(t*1.83));}
        protected override double Angle(double t){return 1.14*Sin(t*1.32);}
        void Constellation(Graphics g,V centre,double t,double a) {
            var v=new V[6];
            for(int j=0;j<6;j++) {
                double u=-.1+j*.67;
                V p=centre+P(Cos(u)*105,Sin(u)*56).Turn(-.34);
                p.Y+=3*Sin(.9*t+j*.77);v[j]=p;
                if(j>0)Ink.Line(g,v[j-1],v[j],0xd9ac68,a*.6,.74);
            }
            for(int j=0;j<6;j++){
                double k=.72+.26*Sin(t*3.6+j*5);
                Ink.Star(g,v[j],(j%2==1?4.2:2.5)*k,a,.2*j,j%2==0?Ice:Gold,true);
            }
            for(int i=0;i<11;i++) {
                double phi=i*2.4+t*.11;
                V p=centre+P(Cos(phi)*(84+8*Sin(i)),Sin(phi)*84);
                double w=Sin(i*3.53+t*2)*.38+.57;
                Ink.Star(g,p,1+1.45*w,w*a,phi,0xffd482);
            }
        }
        protected override Graphics Background(double t,int side,V centre,double roll,bool quiet) {
            Graphics g=film.Scene.Clean();
            double a=Ease.Ramp(t,.49,1.18);
            if(a>.001){
                var stage=Place(g,centre,side,roll);
                sky.Place(film.Scene,a);
                if(!quiet)Constellation(g,new V(),t,a);
                double u=Ease.Glide(t,.33,1.26);
                g.RotateTransform((float)(-21*(1-u)));
                seat.Place(film.Scene,a);
                g.Restore(stage);
            }
            return g;
        }
        protected override void Figure(Cell target,double t){portrait.Place(target);}
        protected override void Foreground(Graphics g,double t,int side,V centre,double roll,V settle,bool quiet) {
            var stage=Place(g,centre,side,roll);
            double a=Ease.Ramp(t,.92,1.33),u=Ease.Glide(t,.33,1.26);
            if(t<1.31) {
                double path=Ease.Glide(t,0,1.31);
                V spark=Ink.Bezier(P(-27,75),P(-110,-93),P(12,-163),P(60,-83),path);
                Ink.Star(g,spark,6.5+2.2*Sin(path*Ease.Tau),Ease.Pulse(t,0,.22,.98,1.31),path*3,Gold,true);
            }
            V hang=P(-70.4,46);
            V gem=hang+P(0,32).Turn(.20*Sin(t*2.75)+.25*(1-u));
            Moonlight.Thread(g,hang,gem,a,.81,t);
            Ink.Star(g,gem,4.2,a,Sin(t*2)*.2,Gold,true);

            V palm=P(width*.35,-67);
            V star=palm+P(3.5*Cos(t*1.6),-17+4*Sin(t*2.55));
            double tw=.5+.5*Sin(t*4.31);
            Ink.Glow(g,star,21,21,0xffc45c,.59*a);
            Ink.Arc(g,star,15,5,152+t*37,249,0xe8a453,.76*a,.85);
            Ink.Star(g,star,7.3+1.1*tw,a,t*.34,Gold,true);
            if(!quiet)for(int i=0;i<3;i++) {
                V tiny=star+P(15*Cos(t*2+2.1*i),4.7*Sin(t*2+2.1*i));
                Ink.Star(g,tiny,1.79,a,t, i==2?Ice:Gold);
            }
            Ink.Star(g,P(4,-48),1.64+1.52*tw,a*.96,.33,Milk,true);
            Ink.Star(g,P(-17,-74),1.02+1.3*(1-tw),a,.2,0xffe09f);
            Ink.Glow(g,palm,17,5,0xffc77a,.33*a);
            // Light travels along the rim; the illustration remains rigid on its seat.
            double v=Ease.Wave(t+.67,4.86)/4.86;
            V glint=Ink.Bezier(P(-61,57),P(-21,96),P(56,80),P(84,16),v)*.98;
            Ink.Star(g,glint,4*a,Math.Sin(v*Ease.Pi)*a,t*.17,0xfff7d0,true);

            g.Restore(stage);
        }
    }
}
