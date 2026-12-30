using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace MoTuan {
    internal sealed partial class Kitten {
        // Use the actual cross sections, including the compression against
        // the hip, so stripes cannot drift through the outer contour.
        V Fibre(double at,double sideOffset) {
            int n=edgeA.Length-1,i=Math.Min(n-1,(int)(n*at));
            double f=n*at-i;
            V a=V.Lerp(edgeA[i],edgeA[i+1],f),b=V.Lerp(edgeB[n-i],edgeB[n-i-1],f);
            return V.Lerp(a,b,.5+.5*sideOffset*tailSide);
        }
        // Follow both segments at short intervals. Taper each strand at its
        // ends and keep the inside edge clear of the tightest part of the curl.
        void Strand(Graphics g,double begin,double end,double edge,double drift,double width,int colour,double alpha) {
            const int count=13;
            V[] outline=new V[2*count+1];
            for(int i=0;i<=count;i++) {
                double u=i/(double)count,at=Ease.Mix(begin,end,u),s=Sin(Math.PI*u);
                double centre=edge+drift*s-.036*u;
                double spread=s*(1.2-.4*u)*width*.048;
                outline[i]=Fibre(at,centre-spread);
                outline[2*count-i]=Fibre(at,centre+spread);
            }
            using(var p=new GraphicsPath(FillMode.Winding)){
                Trace(p,outline);p.CloseFigure();Ink.Fill(g,p,colour,alpha);
            }
        }
        void TailFur(Graphics g,GraphicsPath p) {TailFur(g,p,1);}
        void TailFur(Graphics g,GraphicsPath p,double opacity){
            var s=g.Save();
            g.SetClip(p,CombineMode.Intersect);
            if(black) {
                Strand(g,.06,.66,.19,.36,3.23,Lilac,.32*opacity*(1-loaf));
                Strand(g,.40,.94,-.44,-.21,2.72,0x0f0c1d,.62*opacity);
                Strand(g,.53,.96,.28,.24,1.9,0x8779b5,.44*opacity);
                Strand(g,.76,1,.42,-.31,1.26,0xc8baf2,.4*opacity);
                g.Restore(s);return;
            }
            Strand(g,.06,.56,.08,.41,4.05,0xc7d2f3,.38*opacity*(1-loaf));
            Strand(g,.21,.57,.41,.28,1.59,0xeae1ff,.66*opacity*(1-loaf));
            Strand(g,.23,.69,.39,-.22,2.18,0xcfcff9,.39*opacity*(1-loaf));
            Strand(g,.30,.94,-.44,-.24,3.17,0x494a70,.53*opacity);
            Strand(g,.40,.91,-.38,.29,2.18,0xaeaeda,.59*opacity);
            Strand(g,.48,.91,.11,.09,2.42,0xc3cbec,.63*opacity);
            Strand(g,.67,.95,.53,-.11,2.36,0x9297c6,.84*opacity);
            Strand(g,.66,1,-.19,.12,1.75,0x565980,.69*opacity);
            Strand(g,.77,.998,.44,-.22,1.12,0xe0dfff,.77*opacity);
            V flow=(TailTip-tailF).Unit,tip=TailTip+flow*6.07;
            Lock(g,Fibre(.92,.64),Fibre(.99,.84),tip+flow.Normal*(tailSide*4.66),tip,1.65,0xf6f2ff,.74*opacity);
            g.Restore(s);
        }
        // As the body settles, bring the same continuous plume round the hip.
        // Reusing its exact contour avoids a second edge around the tail.
        void FoldedTail(Graphics g,GraphicsPath path){
            double mix=Ease.Glide(loaf,.66,.95)*(1-roll)*(1-diz)*(1-match);
            if(mix<=.004)return;
            RectangleF box=path.GetBounds();
            var saved=g.Save();
            // The upper arc stays behind the back. The free length emerges
            // below the waist and sweeps in front of the folded hind leg.
            V a=Fibre(.51,1.09),d=Fibre(.12,-1.24);
            V b=a+P(6.14*tailSide,-1.36),c=d+P(-4.68*tailSide,3.74);
            using(var front=new GraphicsPath()){
                front.AddBezier(a,b,c,d);
                front.AddLine(d,P(tailSide*72,-47));
                front.AddLine(P(tailSide*72,-47),P(tailSide*72,36));
                front.AddLine(P(tailSide*72,36),P(tailSide*(-30),36));
                front.AddLine(P(tailSide*(-30),36),P(tailSide*(-30),-29));
                front.AddLine(P(tailSide*(-30),-29),a-P(4*tailSide,2.13));front.CloseFigure();
                g.SetClip(front,CombineMode.Intersect);
            }
            Ink.Stroke(g,path,Line,mix*.85,1.01);
            Wash(g,path,P(box.Left,box.Top-1),P(box.Left,box.Bottom+1),black?0x3d3858:0x999dc6,black?0x1c172c:0x595c82,mix);
            if(mix>.04)TailFur(g,path,mix);
            g.Restore(saved);
            Ink.Curve(g,a,b,c,d,Line,.59*mix,.62);
        }
        void Saddle(Graphics g,GraphicsPath body) {
            var s=g.Save();
            g.SetClip(body,CombineMode.Intersect);
            V centre=V.Lerp(chest,hip,.64);
            double below=Ease.Limit(Math.Abs(chest.Y-hip.Y)*.34,0,6);
            double flow=Ease.Limit((hip.X-chest.X)/12,-1,1);
            g.TranslateTransform((float)centre.X,(float)centre.Y);g.ScaleTransform(side,1);
            double skew=side*flow*3.36+below+4.7*rest*(1-loaf);
            using(var p=new GraphicsPath()) {
                p.AddBezier(P(-40,-18),P(-25,-20),P(-20,2.33),P(-6,skew+1));
                p.AddBezier(P(-6,skew+1),P(1,skew+1),P(3.24,skew+6.96),P(11.28,skew+7.44));
                p.AddBezier(P(11.28,skew+7.44),P(9.82,skew+7.02),P(8.96,skew+5.48),P(8.21,skew+4.83));
                p.AddBezier(P(8.21,skew+4.83),P(16.32,skew+10.36),P(21.3,skew+9.04),P(28.48,skew+6.85));
                p.AddBezier(P(28.48,skew+6.85),P(35,skew+5.81),P(37,-6.72),P(44,-1.25));
                p.AddLine(P(44,-1.25),P(44,-47));
                p.AddLine(44,-47,-40,-47);p.CloseFigure();
                Wash(g,p,P(-3,-18),P(1.13,12.5),0x989dbf,0xe4e0ed);
            }
            Lock(g,P(-18.04,-8.42),P(-4.28,-19.81),P(12.7,-19.24),P(18.4,-11.44),4.07,0xf3f3ff,.68);
            Lock(g,P(1.13,-10.27),P(7.76,-12.53),P(15.87,-9.71),P(18.47,-5.14),2.41,0xe2dff7,.6);
            if(rest<.99)Lock(g,P(8.92,skew+4.03),P(15.68,skew+8.59),P(21.52,skew+6.42),P(24.7,skew+4.64),2.48,0xf3eff9,.48*(1-rest));
            Lock(g,P(5.17,skew+6.16),P(7.2,skew+12.61),P(20.54,skew+14.66),P(25.82,skew+8.3),3.15,0xbbbad9,.36*(1-rest));
            g.Restore(s);
        }
        void Ruff(Graphics g) {
            double visible=(1-Ease.Ramp(loaf,.1,.67))*(1-roll)*(1-diz)*(1-Ease.Ramp(Math.Abs(turn),1.33,1.98));
            if(visible<.007)return;
            // The ruff follows the line from the jaw to the sternum. It
            // compresses on a stride and disappears under the cheek at rest.
            V bottom=V.Lerp(chest,hip,.24)+P(0,6.2);
            V axis=bottom-head;
            double height=Ease.Limit((axis.Length-12)/21,.45,1.12);
            double tilt=Ease.Limit(Math.Atan2(-axis.X,axis.Y)*.48,-.51,.51);
            var s=g.Save();
            g.TranslateTransform((float)head.X,(float)head.Y);
            g.RotateTransform((float)(tilt*180/Math.PI));
            g.TranslateTransform(0,14);g.ScaleTransform((float)(1-.24*walk*Math.Abs(Sin(yaw))),(float)height);
            using(var p=new GraphicsPath()) {
                p.AddBezier(-15.61f,-8.63f,-15.08f,3.11f,-17.64f,6.52f,-18.12f,8.14f);
                p.AddBezier(-18.12f,8.14f,-16.83f,8.83f,-15.4f,8.41f,-14.31f,7.83f);
                p.AddBezier(-14.31f,7.83f,-13.2f,12.47f,-12.52f,14.08f,-9.42f,16.53f);
                p.AddBezier(-9.42f,16.53f,-9.67f,15.31f,-9.45f,14.03f,-8.88f,13.32f);
                p.AddBezier(-8.88f,13.32f,-5.13f,19.3f,-1.2f,20.34f,1.36f,20.39f);
                p.AddBezier(1.36f,20.39f,.41f,19.1f,.22f,18.53f,.11f,17.7f);
                p.AddBezier(.11f,17.7f,5.78f,19.2f,12.97f,13.82f,14.42f,8.07f);
                p.AddBezier(14.42f,8.07f,14.66f,8.92f,15.1f,10.26f,15.06f,10.91f);
                p.AddBezier(15.06f,10.91f,18.29f,8.22f,16.89f,-1.33f,15.64f,-8.4f);
                p.CloseFigure();
                Ink.Stroke(g,p,0x817b9a,.81*visible,1.04);
                Wash(g,p,P(0,2),P(0,20),0xdcdbea,Milk,visible);
                Lock(g,P(-14.91,3.18),P(-14.31,6.46),P(-12.76,11.06),P(-9.68,11.26),2.65,Milk,.82*visible);
                Lock(g,P(-10.09,4.23),P(-9.76,9.81),P(-6.61,15.18),P(-1.67,16.78),3.41,Milk,.95*visible);
                Lock(g,P(13.75,4.58),P(13.45,9.03),P(11.54,11.28),P(7.97,13.09),2.36,Milk,.88*visible);
            }
            V clasp=P(2*Sin(turn),10.47+.52*Sin(clock*2.63)*walk);
            Ink.Curve(g,P(-13.2,2.01),P(-7.51,7.93),P(7.24,7.93),P(13.13,1.82),0x8d82b0,visible,2.43);
            Ink.Curve(g,P(-13,2.21),P(-7.44,8.14),P(7.5,8.14),P(13.17,1.91),0xcabbef,visible,1.03);
            Ink.Ellipse(g,clasp,3.6,3.76,0x926350,.93*visible);
            Ink.Ellipse(g,clasp,3.24,3.33,Gold,visible);
            Ink.Ellipse(g,clasp,2.15,2.35,0x345897,visible);
            Ink.Ellipse(g,clasp+P(.21,1.01),1.44,1.02,0x6bbdfe,visible);
            Ink.Ellipse(g,clasp+P(-.76,-1),.78,.69,Milk,visible);
            g.Restore(s);
        }
    }
}
