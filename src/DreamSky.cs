using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace MoTuan {
    // Drawn in the same local coordinates as the sleeping figure.
    internal static class DreamSky {
        const int Cream=0xffefbc,Gold=0xffbf55,Lilac=0xd5c1ff;
        static V P(double x,double y){return new V(x,y);}
        static double Sin(double x){return Math.Sin(x);}
        static double Cos(double x){return Math.Cos(x);}

        // A scalloped silhouette in three values, with the darkest folds
        // immediately under the body and warmer light along the leading edge.
        internal static void Cloud(Graphics g) {
            using(var p=new GraphicsPath()){
                p.AddBezier(-114f,-5f,-123f,-18f,-111f,-28f,-101f,-26f);
                p.AddBezier(-101f,-26f,-104f,-44f,-82f,-51f,-70f,-35f);
                p.AddBezier(-70f,-35f,-37f,-42f,42f,-51f,72f,-35f);
                p.AddBezier(72f,-35f,82f,-57f,108f,-46f,105f,-27f);
                p.AddBezier(105f,-27f,127f,-29f,128f,-4f,113f,-2f);
                p.AddBezier(113f,-2f,112f,9f,96f,14f,84f,7f);
                p.AddBezier(84f,7f,75f,19f,61f,20f,52f,15f);
                p.AddBezier(52f,15f,45f,24f,24f,25f,15f,19f);
                p.AddBezier(15f,19f,8f,26f,-17f,27f,-24f,18f);
                p.AddBezier(-24f,18f,-38f,26f,-55f,21f,-61f,14f);
                p.AddBezier(-61f,14f,-75f,21f,-93f,14f,-96f,6f);
                p.AddBezier(-96f,6f,-109f,9f,-121f,3f,-114f,-5f);
                p.CloseFigure();
                Ink.Stroke(g,p,0x64568c,.83,2.6);
                using(var br=new LinearGradientBrush(new PointF(0,-48),new PointF(0,26),Ink.C(0xffefe9),Ink.C(0x8376bc))){
                    br.InterpolationColors=new ColorBlend {
                        Positions=new float[]{0,.25f,.54f,.78f,1},
                        Colors=new Color[]{Ink.C(0xfff4ec),Ink.C(0xeddffb),Ink.C(0xafa3e2),Ink.C(0xcdbded),Ink.C(0x8e82cd)}
                    };
                    g.FillPath(br,p);
                }
                var clip=g.Save();
                g.SetClip(p,CombineMode.Intersect);
                Ink.Glow(g,P(-93,-18),40,32,0xffc990,.83);
                Ink.Glow(g,P(101,-20),36,37,0xffefe0,.79);
                Ink.Glow(g,P(0,3),115,14,0x41325e,.8);
                Ink.Glow(g,P(15,18),102,7,0xceeeff,.46);
                Ink.Glow(g,P(-64,9),54,14,0xffc07c,.50);
                g.Restore(clip);
                Ink.Stroke(g,p,0xfff2de,.97,1.32);
            }
            Ink.Curve(g,P(-115,-6),P(-111,-12),P(-104,-11),P(-101,-8),0xfff6e9,.85,1.03);
            Ink.Curve(g,P(-101,-25),P(-95,-24),P(-93,-21),P(-93,-18),Cream,.92,.97);
            Ink.Curve(g,P(105,-27),P(99,-26),P(97,-21),P(98,-18),0xfffaef,.90,1.1);
            Ink.Curve(g,P(96,6),P(106,4),P(106,-7),P(99,-5),0xfff7f1,.84,.96);
            Ink.Curve(g,P(-68,13),P(-37,18),P(47,17),P(71,9),0xfff6f5,.5,.78);
            Ink.Curve(g,P(-64,14),P(-46,19),P(-21,19),P(-13,18),Cream,.79,.63);
            for(int i=0;i<9;i++){
                double x=i*17.1-70;V v=P(x,13.77-x*x*.001+.61*Sin(i*3.27));
                if(i%3==0)Ink.Star(g,v,2.22,.89,.2,Cream);
                else Ink.Ellipse(g,v,.89,.72,0xfff9ce,.88);
            }
        }

        // A small star sways below the cloud. The pendulum is attached to
        // the same point regardless of desktop scale or horizontal reflection.
        internal static void Charm(Graphics g,double t,double alpha) {
            var save=g.Save();g.TranslateTransform(66f,14.8f);
            g.RotateTransform((float)(7.2*Sin(1.85*t)+3*Sin(t*.76)));
            Ink.Line(g,P(0,0),P(0,11),0x794c65,.72*alpha,1.62);
            Ink.Line(g,P(0,0),P(0,11),Cream,.98*alpha,.85);
            Ink.Ellipse(g,P(0,5),1.29,1.29,Gold,alpha);
            Ink.Star(g,P(0,12),4.65,alpha,0,Gold,true);
            g.Restore(save);
        }
        // Bubbles rise from the pillow like a sleeping cat's quiet purr.
        internal static void Bubbles(Graphics g,double t,double a) {
            if(a<.004)return;
            for(int j=0;j<3;j++) {
                double u=Ease.Wave(t*.169+j/3.0,1);
                double f=Ease.Pulse(u,.01,.2,.62,.97)*a;
                if(f<.01)continue;
                V p=P(-95-21*u-4*Sin(6*u+j*2.6),-40-71*u);
                double r=2.12+u*3.83;
                Ink.Ellipse(g,p,r,r,0x9f86e9,.24*f);
                Ink.Arc(g,p,r,r,104,262,0xfff8ec,.9*f,.73);
                Ink.Arc(g,p,r-1,r-1,214,48,0xfff5d2,f,.89);
                if(j==1)Ink.Star(g,p+P(0,.29),r*.56,f,.2,Gold);
            }
        }
        internal static void Stars(Graphics g,double t,double a) {
            if(a<.004)return;
            for(int i=0;i<19;i++) {
                double beta=i*.151+.16+.042*Sin(t*.51+i);
                V p=P(-121*Cos(beta),-48-98*Sin(beta));
                double blink=.5+.5*Sin(1.49*t+i*10.18);
                p+=P(6*Sin(5.34*i+.41*t),12*Cos(6.84*i+t*.38));
                if(i%3==0) {
                    Ink.Star(g,p,1.5+2.36*blink,(.65+.35*blink)*a,.18*Sin(i+t),i%2==0?Gold:Lilac,true);
                } else {
                    double r=.68+blink*.57;
                    Ink.Ellipse(g,p,r,r,i%2==0?0xfed683:0xc4a8f4,(.45+.5*blink)*a);
                }
            }
        }
        // The goldfish swims in a short continuous arc over the sleeper's back.
        // Tail, fins, and spine turn around their individual attachment points.
        internal static void Minnow(Graphics g,double t,double alpha) {
            double u=Ease.Wave(t-2.55,12.34)/6.3;
            alpha*=Ease.Pulse(u,0,.141,.72,1);
            if(alpha<.004)return;
            double tail=Sin(7.48*t+.2);
            V p=Ink.Bezier(P(116,-52),P(100,-90),P(61,-104),P(-3,-117),u);
            for(int j=1;j<9;j++){
                double v=Math.Max(0,u-.016*j);
                V crumb=Ink.Bezier(P(116,-52),P(100,-90),P(61,-104),P(-3,-117),v);
                V glimmer=crumb+P(7+2*Sin(j*16.74),1.7*Sin(t*6.9-j*.91)+j*.48);
                Ink.Star(g,glimmer,2.21-.149*j,alpha*(.82-.083*j),t+j,Cream);
            }
            var s=g.Save();g.TranslateTransform((float)p.X,(float)p.Y);
            g.RotateTransform((float)(39-34*u+7.72*Sin(t*3.74)));
            Ink.Glow(g,P(0,0),24,17,0xffbf60,.56*alpha);
            var fin=g.Save();
            g.TranslateTransform(5,0);g.RotateTransform((float)(tail*23));
            using(var path=new GraphicsPath()){
                path.AddBezier(-2f,0f,1f,-.6f,2f,-5f,8.6f,-5.1f);
                path.AddBezier(8.6f,-5.1f,7f,-4f,7f,-1.3f,5.4f,0f);
                path.AddBezier(5.4f,0f,7f,1.1f,7f,4f,8.6f,5.1f);
                path.AddBezier(8.6f,5.1f,2f,5f,1f,.6f,-2f,0f);
                Ink.Fill(g,path,0xffac53,.94*alpha);Ink.Stroke(g,path,Cream,.94*alpha,.89);
            }
            g.Restore(fin);
            using(var body=new GraphicsPath()){
                body.AddBezier(-7f,0f,-5f,-6.4f,2.6f,-4.76f,6f,0f);
                body.AddBezier(6f,0f,1f,5.26f,-5.22f,5.94f,-7f,0f);
                Ink.Stroke(g,body,0xb36a57,.88*alpha,1.24);
                using(var brush=new LinearGradientBrush(new PointF(0,-4),new PointF(0,5),
                       Ink.C(0xffbb50,alpha),Ink.C(0xfff4bc,alpha)))g.FillPath(brush,body);
                Ink.Stroke(g,body,Cream,alpha,.66);
            }
            Ink.Ellipse(g,P(-3.95,-.17),.93,.95,0x6a3456,.94*alpha);
            Ink.Curve(g,P(-.5,.8),P(1,2),P(1.3,3.27+.7*tail),P(3.1,2.9+.9*tail),0xff9553,alpha,1.64);
            Ink.Star(g,P(.22,-2.2),1.55,alpha,.14,0xfffeda);
            g.Restore(s);
        }
        internal static void Sweep(Graphics g,double front,double phase,double a,bool quiet) {
            if(a<.005)return;
            for(int i=0;i<22;i++) {
                double y=5.2-i*5.52+2*Sin(phase+i*3.1);
                double x=Veil.Edge(y,front,phase);
                double opacity=a*(1-Ease.Ramp(Math.Abs(x),83,118));
                if(opacity<.01)continue;
                if(i%4==0)Ink.Glow(g,P(x,y),30,28,i%8==0?0xffda97:0xffc7b3,.41*opacity);
                if(quiet)continue;
                double k=.5+.5*Sin(i*7.26+phase*2.74);
                V pos=P(x+15*Cos(i*5.08+phase*.81),y);
                if(i%2==0)Ink.Star(g,pos,1.52+3.62*k,(.63+.37*k)*opacity,phase*.46+i,i%4==0?Cream:Gold);
                else Ink.Ellipse(g,pos,1.12,1.13,0xfff8dd,.94*opacity);
            }
        }
    }
}
