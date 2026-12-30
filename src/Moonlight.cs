using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MoTuan {
    internal sealed class Moonlight:IDisposable {
        const int Gold=0xffc250,Milk=0xffefa9,Ice=0x9bdffc;
        readonly Kitten kitten=new Kitten();
        IDream garden;
        Task<IDream> loading;
        Dream loadingScene;
        double loadingScale,prepared;
        // Build a fresh set of surfaces off the UI thread. The worker owns
        // the whole set until completion. Never share a Graphics in flight.
        internal void Warm(double scale) {
            if(loading!=null && loading.IsCompleted)FinishWarm();
            if(loading!=null || Math.Abs(prepared-scale)<.0001)return;
            Dream id=active;
            loadingScene=id;loadingScale=scale;
            loading=Task.Factory.StartNew(delegate{
                var ready=Looks.Create(id);
                try {ready.Prepare(scale);return ready;}
                catch{ready.Dispose();throw;}
            },System.Threading.CancellationToken.None,TaskCreationOptions.None,TaskScheduler.Default);
        }
        void FinishWarm(){
            var job=loading;loading=null;
            if(job==null)return;
            IDream loaded;
            try{loaded=job.Result;}catch(AggregateException){return;}
            if(loadingScene!=active){loaded.Dispose();return;}
            if(garden!=null)garden.Dispose();
            garden=loaded;prepared=loadingScale;
        }
        static void Drop(Task<IDream> job){
            if(job.Status==TaskStatus.RanToCompletion)job.Result.Dispose();
            else if(job.IsFaulted)GC.KeepAlive(job.Exception);
        }
        Dream active;
        Pet coat;
        internal void Choose(Pet pet,Dream dream) {
            if(garden!=null && active==dream && pet==coat)return;
            Clear();
            if(garden==null || active!=dream) {
                if(garden!=null)garden.Dispose();
                garden=Looks.Create(dream);prepared=0;
            }
            active=dream;coat=pet;
        }
        static V P(double x,double y){return new V(x,y);}
        static double Sin(double x){return Math.Sin(x);}
        static double Cos(double x){return Math.Cos(x);}
        internal void Prepare(double resolution) {
            if(garden==null)Choose(Pet.Ragdoll,Dream.Cloud);
            garden.Prepare(resolution);prepared=resolution;
        }
        internal static void Crescent(Graphics g,V at,double size,double alpha,double angle) {
            if(alpha<.01 || size<.01)return;
            GraphicsState s=g.Save();g.TranslateTransform((float)at.X,(float)at.Y);
            g.RotateTransform((float)angle);g.ScaleTransform((float)size,(float)size);
            using(GraphicsPath p=new GraphicsPath()) {
                p.AddBezier(-44f,-91f,-100f,-61f,-110f,10f,-61f,57f);
                p.AddBezier(-61f,57f,-21f,96f,56f,80f,84f,16f);
                p.AddBezier(84f,16f,50f,55f,-3f,54f,-36f,19f);
                p.AddBezier(-36f,19f,-63f,-9f,-69f,-54f,-44f,-91f);
                p.CloseFigure();
                Ink.Stroke(g,p,0xffe5a3,.22*alpha,6.0);
                using(LinearGradientBrush b=new LinearGradientBrush(new PointF(-64,-94),new PointF(19,82),Ink.C(Milk,alpha),Ink.C(Gold,alpha))) {
                    ColorBlend cb=new ColorBlend();
                    cb.Positions=new float[]{0,.25f,.48f,.72f,1};
                    cb.Colors=new Color[]{Ink.C(0xfff4c3,alpha),Ink.C(0xffdf87,alpha),Ink.C(0xffc164,alpha),Ink.C(0xf8a74f,alpha),Ink.C(0xffebb0,alpha)};
                    b.InterpolationColors=cb;g.FillPath(b,p);
                }
                Ink.Stroke(g,p,0xbe732a,.9*alpha,1.12);
                Ink.Curve(g,P(-49,-85),P(-97,-47),P(-99,6),P(-59,53),0xfffbe4,alpha,1.32);
                Ink.Curve(g,P(-59,53),P(-20,91),P(51,72),P(81,19),0xfff1c2,alpha,1.32);
                Ink.Curve(g,P(-55,-66),P(-64,-31),P(-57,-3),P(-35,20),0xfff2c5,.9*alpha,1.54);
                Ink.Curve(g,P(-35,20),P(0,55),P(53,53),P(83,17),0xfff5cc,.92*alpha,1.42);
                for(int i=0;i<20;++i) {
                    double ph=3.75-i*.146,rad=72+6*Sin(i*8.3);
                    V v=P(2+Cos(ph)*rad,-11+Sin(ph)*rad);
                    if(!p.IsVisible((PointF)v))continue;
                    if(i%4==2)Ink.Star(g,v,4.2,.94*alpha,.5,0xfff9cc);
                    else Ink.Ellipse(g,v,1,1,0xfff8ca,alpha*.8);
                }
            }
            Ink.Star(g,P(-44,-91),5.2,alpha,-.25,0xffdf81,true);
            Ink.Star(g,P(83,17),4.2,alpha,.2,0xffe7a4,true);g.Restore(s);
        }
        internal static void Thread(Graphics g,V a,V bottom,double opacity,double width,double t) {
            V sag=V.Lerp(a,bottom,.54)+P(2*Sin(t),1.7);
            Ink.Curve(g,a,V.Lerp(a,sag,.7),sag,bottom,0xad6927,opacity*.8,width*1.65);
            Ink.Curve(g,a,V.Lerp(a,sag,.7),sag,bottom,Milk,opacity,width*.78);
            for(int i=0;i<3;i++) {
                V gem=V.Lerp(a,bottom,.22+i*.24)+P(.63*Sin(t),.48);
                Ink.Ellipse(g,gem,1.12,1.3,0xffcd66,opacity);
            }
        }
        void Fishing(Graphics g,Motion m,bool front) {
            double a=m.Play;
            if(a<=.002)return;
            double t=m.PlayAge;
            V centre=P(0,-88+34*(1-a)-2.3*Sin(m.T*3.4));
            if(!front) {
                Ink.Glow(g,centre,68,66,0xfcd28d,.25*a);
                Crescent(g,centre,.624,a,6);
                return;
            }
            V crown=centre+P(-22,-59);
            double catchIt=Ease.Pulse(t,.79,1.1,1.32,1.6)+Ease.Pulse(t,1.7,2.05,2.17,2.37);
            V star=centre+P(47+10*Sin(t*5.2),-10+6*Cos(t*4.4));
            star=V.Lerp(star,m.Hand+P(3,-57),catchIt);
            V hook=centre+P(47,-49);
            Ink.Curve(g,crown,crown+P(21,-21),hook+P(-17,-11),hook,0xe9ad47,.86*a,.88);
            Ink.Star(g,hook,2.9,a,.17,Gold);
            Thread(g,hook,star,a,.77,t);
            Ink.Star(g,star,6+1.35*Sin(t*5)+catchIt*2,a,t*.92,Gold,true);
            for(int j=0;j<6;j++){
                double ph=Ease.Tau*j/6.0+t*.74;
                Ink.Star(g,star+P(Cos(ph),Sin(ph))*(10+6*catchIt),2.2,catchIt*a,ph,Milk);
            }
        }
        struct Dust {internal V At,BirthVelocity;internal double Born,Life,Radius;internal int Tint;}
        readonly List<Dust> dust=new List<Dust>(30);
        double lastSpawn=-2;
        int seed;
        void Comet(Graphics g,Motion m) {
            if(m.Maiden || !m.Sparkles || m.Quiet){dust.Clear();return;}
            if(m.Dash>.32 && m.Speed>190 && m.T-lastSpawn>.027) {
                lastSpawn=m.T;
                V start=m.Pos+kitten.TailTip*m.Scale;
                double p=++seed*2.41;
                dust.Add(new Dust{At=start,Born=m.T,Life=.29+.11*Cos(p),
                    BirthVelocity=P(28*Sin(p),-18-16*Cos(p)),Radius=1.9+m.Dash*1.55,Tint=seed%4==0?Ice:Gold});
            }
            for(int j=dust.Count-1;j>=0;j--) {
                Dust d=dust[j];double age=m.T-d.Born,z=age/d.Life;
                V v=(d.At-m.Pos)/m.Scale+d.BirthVelocity*age+P(0,65*age*age);
                if(z>=1 || Math.Abs(v.X)>155 || v.Y>46 || v.Y< -170){dust.RemoveAt(j);continue;}
                double f=(1-z)*Ease.Ramp(155-Math.Abs(v.X),0,35);
                Ink.Star(g,v,d.Radius*f,.9*f,age*4,d.Tint);
            }
        }
        internal bool HasDust {get{return dust.Count>0;}}
        internal void Clear(){kitten.ForgetPrints();if(garden!=null)garden.Clear();dust.Clear();lastSpawn=-2;}
        void Signs(Graphics g,Motion m){
            V top=kitten.LastHead;
            if(m.Cuddle>.01){
                for(int i=0;i<4;i++){
                    double u=(m.LoveAge-.16*i)/.94,side=i%2==0?-1:1;
                    if(u<0 || u>1)continue;
                    double a=Ease.Pulse(u,0,.17,.58,1);
                    V heart=top+P(side*(21+i*2+3*Sin(u*6+i)),-14-36*u);
                    Ink.Heart(g,heart,(4.5+i%2*1.7)*a,a,side*15);
                }
            }
            if(m.Dizzy>.01) {
                double a=m.Dizzy;
                for(int i=0;i<5;i++) {
                    double v=1.72*m.FaintAge+Ease.Tau*i/5;
                    V p=top+P(Cos(v)*23,-33+6*Sin(v)-6*a);
                    Ink.Star(g,p,3.8+.88*Sin(v),a,v,Gold,true);
                }
            }
            Doze(g,m,top,1);
        }
        internal static void Doze(Graphics g,Motion m,V top,double opacity) {
            if(m.Sleep*opacity>.01) {
                for(int i=0;i<2;i++) {
                    double u=Ease.Wave(m.T*.63+.5*i,1);
                    double alpha=m.Sleep*opacity*Ease.Pulse(u,0,.15,.76,1);
                    V z=top+P(m.Side*(23+u*15),-20-u*26);
                    double size=2+1.9*u;
                    for(int j=0;j<2;j++){
                        int c=j==0?0xfff9e6:0x302740;double width=j==0?3.0:1.52;
                        V p=z+P(-size,-size*.79),q=z+P(size*.65,-size*1.15),r=z+P(-size*.58,size*1.24),s=z+P(size,size*.88);
                        Ink.Line(g,p,q,c,alpha,width);Ink.Line(g,q,r,c,alpha,width);Ink.Line(g,r,s,c,alpha,width);
                    }
                }
            }
        }
        internal void Draw(Graphics g,Motion m,double scale) {
            Choose(m.Companion,m.Scene);
            Ink.Setup(g);
            if(m.Maiden){
                dust.Clear();
                if(loading!=null && loadingScene==active)FinishWarm();
                garden.Draw(g,m,kitten,scale);prepared=scale;
                return;
            }
            if(!garden.Rewind(g,m,kitten,scale)) {
                if(m.Play<.97)Ink.Glow(g,P(0,2),41+11*m.Dizzy,7.6,0x2e2432,
                    (.24-.10*m.Run)*(1-m.Play));
                Fishing(g,m,false);
                kitten.Draw(g,m);Signs(g,m);
                Fishing(g,m,true);
            }
            Comet(g,m);
        }
        public void Dispose(){
            if(loading!=null){
                if(loading.IsCompleted)Drop(loading);
                else loading.ContinueWith(Drop,TaskScheduler.Default);
                loading=null;
            }
            if(garden!=null)garden.Dispose();garden=null;
        }
    }
}
