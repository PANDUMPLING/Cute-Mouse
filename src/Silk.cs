using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace MoTuan {
    internal static class Silk {
        const int Honey=0xffca79,Cream=0xffefb6,Rose=0xe7244f;
        static V P(double x,double y){return new V(x,y);}
        static double Sin(double x){return Math.Sin(x);}
        static double Cos(double x){return Math.Cos(x);}
        // The near and far wings rotate in depth with a slight phase difference.
        // Broad upper lobes, swallowtails and tiny eyespots have separate contours.
        static void Wing(Graphics g,double span,double up,double a) {
            var s=g.Save();
            g.ScaleTransform((float)span,1);
            using(var hollow=new GraphicsPath()){
                hollow.AddBezier(P(.1,-.6),P(2,1.4),P(7.75,.4),P(5.8,4.4));
                hollow.AddBezier(P(5.8,4.4),P(5.2,5.7),P(4.7,5.1),P(5.05,8.23));
                hollow.AddBezier(P(5.05,8.23),P(3.4,7.7),P(.78,5.9),P(.1,-.6));
                Ink.Fill(g,hollow,0x981847,a);Ink.Stroke(g,hollow,Honey,.97*a,.54);
                Ink.Curve(g,P(.2,.55),P(1,1),P(1.46,3.6),P(4.52,4.3),0xff6780,.97*a,.82);
                Ink.Ellipse(g,P(4.4,3.1),.66,.69,Cream,a);
            }
            using(var upper=new GraphicsPath()){
                upper.AddBezier(P(.2,.56),P(.1,-3.5),P(2,-8+up),P(10,-8.75+up));
                upper.AddBezier(P(10,-8.75+up),P(10.1,-6+up),P(8.1,-4),P(9,-2.7));
                upper.AddBezier(P(9,-2.7),P(8.32,-1.26),P(6.24,2.5),P(.2,.56));
                using(var b=new LinearGradientBrush(new PointF(1,1),new PointF(5,-10),
                    Ink.C(0xff9f52,a),Ink.C(0x990036,a))) {
                    b.InterpolationColors=new ColorBlend{Positions=new float[]{0,.47f,1},
                        Colors=new Color[]{Ink.C(0xffae66,a),Ink.C(0xf30b47,a),Ink.C(0x6d0e35,a)}};
                    g.FillPath(b,upper);
                }
                Ink.Stroke(g,upper,0x69132f,.66*a,1.05);
                Ink.Stroke(g,upper,0xffce80,a,.56);
                Ink.Curve(g,P(.37,.1),P(2,-4.8),P(4.1,-4.9),P(9.3,-8+up),0xffb36c,.88*a,.49);
                Ink.Curve(g,P(.37,.1),P(4.72,-2.91),P(5.41,-3.06),P(8.97,-3.15),0xffbc72,.78*a,.41);
                Ink.Ellipse(g,P(7.03,-1.32),.62,.51,Cream,a);
                Ink.Ellipse(g,P(6.4,-5.94+up*.7),.55,.55,0xffead0,a);
            }
            g.Restore(s);
        }
        internal static void Moth(Graphics g,V v,double t,double size,double angle,double a,double hurry) {
            if(a<.008 || size<.01)return;
            var h=g.Save();g.TranslateTransform((float)v.X,(float)v.Y);
            g.RotateTransform((float)angle);g.ScaleTransform((float)size,(float)size);
            double flap=t*13.55+2.4*Sin(t*1.68)+1.15*Sin(t*3.42);
            double bend=.19+.15*hurry;
            double open=.68+.14*(1-hurry)+0.30*Sin(flap);
            Ink.Glow(g,P(0,0),21,17,0xff5d54,.35*a);
            Wing(g,-open-bend*Cos(flap)*.28,2*Sin(flap+.7),a);
            Wing(g,open+.08*Cos(flap),2*Sin(flap-.05),a);
            Ink.Line(g,P(.05,3.62),P(0,-1.62),0x5a1032,a,1.76);
            Ink.Line(g,P(.11,3.18),P(0,-2.36),Cream,a,.86);
            Ink.Curve(g,P(0,-1.64),P(1.05,-5.44),P(2.07,-6.91),P(2.2,-5.56),Cream,a,.42);
            Ink.Curve(g,P(0,-1.64),P(-1.05,-5.44),P(-2.07,-6.91),P(-2.2,-5.56),Cream,a,.42);
            Ink.Star(g,P(0,.16),1.85,a,.25,0xfff8df,true);
            g.Restore(h);
        }
        internal static void Petal(Graphics g,V v,double radius,double spin,double pitch,double alpha) {
            if(alpha<.012 || radius<.1)return;
            var s=g.Save();
            g.TranslateTransform((float)v.X,(float)v.Y);g.RotateTransform((float)(spin*180/Ease.Pi));
            g.ScaleTransform((float)radius,(float)(radius*(.17+.83*Math.Abs(Cos(pitch)))));
            using(var p=new GraphicsPath()) {
                p.AddBezier(P(-1,.16),P(-.84,-1.1),P(.44,-.79),P(1,-.41));
                p.AddBezier(P(1,-.41),P(.94,.19),P(.3,.81),P(-.52,.44));
                p.AddBezier(P(-.52,.44),P(-.73,.35),P(-.86,.23),P(-1,.16));
                var front=Sin(pitch)<.2;
                using(var b=new LinearGradientBrush(new PointF(-.27f,-.7f),new PointF(.28f,.6f),
                    Ink.C(front?0xffffa8:0xff6574,alpha),Ink.C(0x720733,alpha))) {
                    b.InterpolationColors=new ColorBlend {Positions=new float[]{0,.31f,1},
                        Colors=new Color[]{Ink.C(front?0xffac84:0xff5878,alpha),Ink.C(front?0xeb193c:0xb20a40,alpha),Ink.C(0x6e0b38,alpha)}};
                    g.FillPath(b,p);
                }
                Ink.Curve(g,P(-.91,.06),P(-.84,-.93),P(.44,-.69),P(.96,-.41),0xffc791,.77*alpha,.125);
                Ink.Curve(g,P(-.93,.09),P(-.36,-.11),P(-.1,-.22),P(.41,-.28),0xff9f76,.58*alpha,.12);
            }
            g.Restore(s);
        }
        static V CoilPoint(double u,double radius,double height) {
            double a=u*Ease.Tau;
            return P(radius*Cos(a),height-29.4*u+7.89*Sin(a)-.138*radius*Cos(a));
        }
        // A rotating filament crosses behind the back, in front of the paws,
        // then becomes the silk fold at the crown. Depth comes from the tangent.
        internal static void Coil(Graphics g,double t,bool front,bool lunar) {
            double a=Ease.Pulse(t,.274,.514,.812,.968);
            if(a<.008)return;
            double head=Ease.Mix(-.46,1.63,Ease.Ramp(t,.212,.986));
            double height=Ease.Mix(-19,-165,Ease.Ramp(t,.244,.835));
            double radius=Ease.Mix(26,45,Ease.Glide(t,.27,.851));
            V last=new V();
            for(int i=0;i<=36;i++){
                double f=i/36.0,u=head-.96*(1-f);
                V b=CoilPoint(u,radius,height);
                if(i>0 && (Sin(u*Ease.Tau)>0)==front){
                    double glow=f*f*a;
                    Ink.Line(g,last,b,lunar?0xa18ceb:0xe31d4b,.69*glow,1.41+3.7*glow);
                    Ink.Line(g,last+P(0,-.78),b+P(0,-.78),Honey,.9*a*f,.36+1.01*f);
                    if(i%5==0)Ink.Ellipse(g,b+P(0,2.71*Sin(i)),1,1,Cream,a*f);
                    if(i==36)Ink.Star(g,b,3.94,a,t*2.1,Cream,true);
                }
                last=b;
            }
        }
        static V Hem(double x,double height,double phase,double size) {
            return P(x,Veil.Hem(x,height,phase)+size);
        }
        internal static void Sweep(Graphics g,double y,double phase,double alpha,double extent,bool quiet,bool lunar) {
            if(alpha<.01)return;
            double span=extent*(.48+.52*alpha);
            int slices=42;
            PointF[] pairs=new PointF[2*slices+2];
            PointF[] edge=new PointF[slices+1],rim=new PointF[slices+1];
            for(int i=0;i<=slices;i++) {
                double f=i/(double)slices,x=(2*f-1)*span;
                double wide=Sin(Ease.Pi*f)*(4.4+2.46*Cos(x*.057+phase)+3.1*alpha);
                pairs[i]=Hem(x,y,phase,-wide);
                pairs[pairs.Length-1-i]=Hem(x,y,phase,wide*.58);
                edge[i]=Hem(x,y,phase,-wide*.13);
                rim[i]=Hem(x,y,phase,-wide);
            }
            double a=alpha*(quiet?.52:1);
            V centre=Hem(0,y,phase,0);
            Ink.Glow(g,centre,span+11,25,lunar?0xb99dff:0xfe4152,.42*a);
            using(var b=new LinearGradientBrush(new PointF((float)-span-1,0),new PointF((float)span+1,0),
                Ink.C(Rose,0),Ink.C(Rose,0))) {
                b.InterpolationColors=new ColorBlend{Positions=new float[]{0,.16f,.32f,.48f,.61f,.79f,1},
                    Colors=lunar?new Color[]{Ink.C(0x7978cd,0),Ink.C(0x888ce4,.66*a),Ink.C(0xcaa6ff,.91*a),
                    Ink.C(0xffdf89,.95*a),Ink.C(0xffca7d,a),Ink.C(0xa093f9,.81*a),Ink.C(0x8890ea,0)}:
                    new Color[]{Ink.C(0xd2145c,0),Ink.C(0xb4083c,.68*a),Ink.C(0xff3b51,.91*a),
                    Ink.C(0xffc168,.95*a),Ink.C(0xff6470,a),Ink.C(0xae1146,.81*a),Ink.C(Rose,0)}};
                g.FillPolygon(b,pairs);
            }
            using(Pen p=Ink.Rounded(Ink.C(Honey,.86*a),.91))g.DrawLines(p,rim);
            using(Pen p=Ink.Rounded(Ink.C(0xffefc7,.93*a),1.34))g.DrawLines(p,edge);
            for(int i=0;i<(quiet?3:16);i++){
                double f=Ease.Wave(i*.618+phase*.126,1),k=Sin(f*Ease.Pi);
                V at=Hem((f*2-1)*span,y,phase,(i%4-1)*4.1*Sin(3*phase+i));
                Ink.Star(g,at,1.15+3.45*(.5+.5*Cos(i*2.2+phase)),k*a,.075*i,i%2==0?Cream:Honey,i%4==1);
            }
        }
        // A silk sash draws the eye from the tip of the tail to the crescent.
        internal static void Sash(Graphics g,V a,V b,V c,V d,double size,double alpha,double phase) {
            if(alpha<=.005)return;
            int n=32;
            PointF[] path=new PointF[n*2+2],lint=new PointF[n+1],shine=new PointF[n+1];
            for(int i=0;i<=n;i++){
                double u=(double)i/n;
                V p=Ink.Bezier(a,b,c,d,u);
                V der=(b-a)*((1-u)*(1-u))+(c-b)*(2*u*(1-u))+(d-c)*(u*u);
                double width=size*Sin(Ease.Pi*u)*(.15+.85*Math.Abs(Sin(phase+u*5.1)));
                V offset=der.Normal.Unit*width;
                path[i]=lint[i]=p-offset;
                shine[i]=p-offset*(.52+.16*Sin(phase+u*7.8));
                path[path.Length-1-i]=p+offset;
            }
            using(var brush=new LinearGradientBrush(a,d,Ink.C(0xcb143e,.14*alpha),Ink.C(Rose,.25*alpha))){
                brush.InterpolationColors=new ColorBlend{Positions=new float[]{0,.21f,.46f,.65f,.87f,1},
                    Colors=new Color[]{Ink.C(0x971331,.08*alpha),Ink.C(0xf31a3c,.65*alpha),
                        Ink.C(0x7a0829,.91*alpha),Ink.C(0xff5263,.84*alpha),Ink.C(0xdc1240,.66*alpha),Ink.C(Rose,0)}};
                g.FillPolygon(brush,path);
            }
            using(Pen p=Ink.Rounded(Ink.C(0xffb65e,.72*alpha),.79))g.DrawLines(p,lint);
            using(Pen p=Ink.Rounded(Ink.C(0xff9da1,.26*alpha),.56))g.DrawLines(p,shine);
        }
    }
}
