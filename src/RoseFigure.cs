using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using Part=MoTuan.Puppet.Part;

namespace MoTuan {
    // A cut-out puppet. The pivots and outlines are in the illustration's local
    // coordinates. Each bone gets a rigid rotation with its own delay and range.
    internal sealed class RoseFigure:IDisposable {
        internal const double Unit=224.0/1536;
        static V P(double x,double y){return new V(x,y);}
        static double Sin(double t){return Math.Sin(t);}
        static double Cos(double t){return Math.Cos(t);}
        internal static V Turn(V v,V pivot,double deg){return pivot+(v-pivot).Turn(deg*Ease.Pi/180.0);}
        static readonly V Base=P(-60,-91),Neck=P(582,305),Pelvis=P(586,749),Hip=P(564,729);
        static readonly V Elbow=P(403,580),Wrist=P(438,349),Joint=P(126,1194);
        static readonly V Brow=P(619,95),Pony=P(666,115),EarGem=P(625,213);
        internal V Fingertip,EyeLine,Lips,Flower,Pendant;
        Part torso,skirt,head,locks,arm,hand,heel;
        Bitmap source;
        double ratio;
        internal void Prepare(double resolution){
            double r=Ease.Limit(Unit*resolution*1.34,.22,1);
            if(source!=null && Math.Abs(r-ratio)<.00001)return;
            Release();ratio=r;
            if(source==null)source=Puppet.Load("Rouge.png");
            // Back hair, upper silhouette, then the folded legs. The waving tail,
            // stray locks, lids, light on the jewels and arm joint are drawn live.
            locks=Slice(604,18,1024,18,1024,619,952,626,886,627,814,691,798,590,777,534,
                783,469,786,417,776,383,761,362,738,355,702,365,672,369,657,343,645,305,
                652,260,659,218,626,178,620,112);
            head=Slice(309,0,666,0,702,93,690,163,658,216,654,292,629,297,636,324,
                605,332,567,326,530,295,501,291,465,317,443,311,449,264,384,251,309,210);
            torso=Slice(452,374,473,284,530,292,552,301,575,313,624,308,637,313,645,349,675,374,
                700,362,733,357,743,357,759,362,777,388,783,416,784,463,778,508,773,536,770,620,
                796,730,811,842,826,900,839,936,1024,910,1024,1030,817,1035,797,953,781,899,
                753,831,734,780,714,722,705,684,704,653,674,693,667,734,678,758,565,739,486,742,382,725,409,675,
                441,620,455,595,414,619,396,617,391,580,430,435);
            arm=Slice(422,345,447,345,459,348,457,372,449,430,445,485,447,539,450,568,447,585,
                439,598,408,626,394,635,368,628,327,562,337,471);
            hand=Slice(287,215,394,211,410,258,449,266,442,301,462,320,464,350,454,365,418,365,396,348,313,334);
            // Crossed legs move from one hip pivot. Only the free ankle flexes.
            skirt=Slice(42,621,240,576,365,632,399,703,496,656,676,688,666,728,697,794,
                716,828,733,885,740,921,739,954,755,1150,357,1536,79,1536,87,1430,
                117,1396,137,1320,156,1208,149,1181,62,1159);
            heel=Slice(61,1154,99,1156,151,1176,161,1184,161,1229,149,1253,135,1308,122,1383,
                118,1422,70,1449,0,1449,0,1202);
        }
        Part Slice(params int[] corners) {
            return new Part(source,ratio,corners);
        }
        void Release(){torso=skirt=head=locks=arm=hand=heel=null;}
        public void Dispose(){Release();if(source!=null)source.Dispose();source=null;}
        static void ShadowLine(Graphics g,V a,V b,V c,V d,double ra,double rb,int color) {
            using(var p=Ink.Ribbon(a,b,c,d,ra,rb,16))Ink.Fill(g,p,color);
        }
        // Sample offsets from the actual spine. A single tangent at the ring
        // keeps the curled tip continuous, even when the tail flicks back.
        static void Sheen(Graphics g,V a,V b,V c,V d,double start,double end,double u0,double u1,
            int color,double opacity,double width) {
            PointF[] arc=new PointF[17];
            for(int j=0;j<arc.Length;j++){
                double u=Ease.Mix(u0,u1,j/16.0),r=1-u;
                V n=((b-a)*(r*r)+(c-b)*(2*r*u)+(d-c)*(u*u)).Unit.Normal;
                arc[j]=Ink.Bezier(a,b,c,d,u)+n*(Ease.Mix(start,end,u)+1.65*Sin(u*7));
            }
            using(Pen p=Ink.Rounded(Ink.C(color,opacity),width))g.DrawLines(p,arc);
        }
        static void Tail(Graphics g,double t,double settle) {
            double wag=Sin(t*1.52-.6),tip=Sin(t*1.68-1.03);
            V a=P(645,928),b=P(872+52*wag,971-40*wag);
            V end=P(949+43*wag,678+48*tip-107*settle);
            V c=P(1067+10*wag,802+16*tip-69*settle);
            V d=P(819+28*Cos(t*1.75),725+60*tip-147*settle+12*Sin(t*3.1));
            V f=(c-end).Unit,n=f.Normal;
            V p1=end-f*Ease.Limit((end.X-d.X)*.69,54,98),p2=d+P(19-13*wag,-68+16*wag);
            for(int i=0;i<4;i++){
                double w=i==0?26:i==1?23:i==2?19:13;
                int col=i==0?0x6e3141:i==1?0x331c2d:i==2?0x211626:0x130f1d;
                ShadowLine(g,a,b,c,end,w-5,w,col);
                ShadowLine(g,end,p1,p2,d,w,w*.77,col);
            }
            Sheen(g,a,b,c,end,-15,-21,.14,.82,0xffaa8f,.62,3.7);
            Sheen(g,a,b,c,end,-11,-13,.36,.69,0xcf6684,.38,2.67);
            Sheen(g,a,b,c,end,13,16,.62,.995,0xa05d8b,.46,4.9);
            Sheen(g,end,p1,p2,d,19,14,0,.94,0xe594ab,.75,4.4);
            Sheen(g,end,p1,p2,d,11,8,.37,.84,0xffb4b1,.37,3);
            Sheen(g,end,p1,p2,d,-17,-12,.18,.93,0xa65277,.34,2.45);
            Ink.Line(g,end+n*23,end-n*23,0x71301e,1,16);
            Ink.Line(g,end+n*22,end-n*22,0xe6913d,1,12);
            Ink.Line(g,end-f*4+n*22,end-f*4-n*22,0xffeda8,1,3.8);
            Ink.Line(g,end+f*4+n*19,end+f*4-n*20,0xffc264,1,2.6);
            Ink.Ellipse(g,end-n*5,10,10,0xffce78);
            Ink.Ellipse(g,end-n*5,7.1,7.1,0xc20f42);
            Ink.Ellipse(g,end-n*8-f*2,2.9,2.9,0xffebe0);
            Ink.Star(g,end+n*20,11,.65+.23*wag,.23,0xffcf88);
        }
        static void Lash(Graphics g,V eye,double width,double shut,bool left,double gleam) {
            var saved=g.Save();
            g.TranslateTransform((float)eye.X,(float)eye.Y);g.RotateTransform(left?-25:-21);
            double r=width;
            if(shut>.018) {
                // Upper lid curves down with the lash line. The gold iris stays
                // visible through the narrow opening until the final instant.
                double y=Ease.Mix(-7.4,5.2,shut);
                using(var p=new GraphicsPath()) {
                    p.AddBezier(P(-r,-2),P(-r*.37,-17),P(r*.42,-17),P(r,-3));
                    p.AddBezier(P(r,-3),P(r*.49,y*1.48),P(-r*.49,y*1.48),P(-r,-2));
                    p.CloseFigure();
                    using(var b=new LinearGradientBrush(new PointF(-7,-13),new PointF(3,10),
                        Ink.C(left?0x773231:0xac5354),Ink.C(left?0xf3a283:0xffc1a3)))g.FillPath(b,p);
                }
                double alpha=Ease.Ramp(shut,0,.28);
                Ink.Curve(g,P(-r,-2),P(-r*.50,y*1.5),P(r*.44,y*1.5),P(r,-3),
                    0x2a1016,alpha,4.55);
                double sign=left?-1:1;
                Ink.Curve(g,P(.59*r*sign,y*.64),P(.87*r*sign,y*.33),P(1.02*r*sign,-1),P(1.22*r*sign,-8),0x240f18,alpha,3.8);
                Ink.Curve(g,P(.68*r*sign,y*.56),P(r*.85*sign,y*.21),P(r*sign,-.2),P(r*1.09*sign,-7),0x31101a,alpha,2.25);
            }
            double a=(1-shut)*gleam;
            Ink.Glow(g,P(0,1),15,6,0xff9b20,.43*a);
            Ink.Ellipse(g,P(-3,-1),2.5,1.94,0xfff7d6,a);
            g.Restore(saved);
        }
        internal static double Cycle(double age){return Ease.Wave(age-1.35,8.65);}
        internal static double Gesture(double age){
            return Ease.Pulse(Cycle(age),.86,1.995,2.55,3.65)*Ease.Ramp(age,1.35,1.6);
        }
        internal void Draw(Cell buffer,double age) {
            Graphics g=buffer.G;
            double t=age-1.1,beat=Cycle(age);
            double land=1-Ease.Glide(age,.83,1.87);
            double toss=Ease.Pulse(age,.95,1.44,1.6,2.82);
            double reach=Gesture(age);
            double curl=Ease.Pulse(beat,1.06,2.25,2.46,3.18);
            double release=Ease.Pulse(beat,2.54,3.45,3.55,4.89);
            double breathe=Sin(t*1.64-.64);
            double breeze=Sin(t*1.47+.35)+.34*Sin(t*2.51);
            double lowerAngle=4.1*land-2.3*toss+.83*Sin(t*1.12)-1.28*reach+1.52*Sin(t*1.85-.63);
            double tilt=-1.05*breathe+.62*Sin(t*1.14+.38)-3.45*reach+4.7*land+1.3*release;
            double look=-11.3*land+3.64*toss+2.05*Sin(t*1.56)+2.65*reach-2.85*release;
            double gesture=-17.5*land-2.85+7.87*reach-14.5*release-2.94*breeze;
            double softWrist=-15*land+7*reach-14*release+4.85*Sin(t*2.1-.8);
            double leftFoot=-4.9*toss+4.52*Sin(t*1.85-.59)-3.5*reach;
            var scene=g.Save();
            g.TranslateTransform((float)Base.X,(float)Base.Y);g.ScaleTransform((float)Unit,(float)Unit);
            g.InterpolationMode=InterpolationMode.Bilinear;
            Tail(g,t,land);
            var upper=Puppet.Pivot(g,Pelvis,tilt);
            // A fan beneath the loose ponytail keeps the nape in shadow.
            using(var fan=new GraphicsPath()){
                fan.AddBezier(P(582,128),P(701,78),P(737,141),P(775,258));
                fan.AddBezier(P(775,258),P(790,333),P(777,359),P(752,396));
                fan.AddBezier(P(752,396),P(660,395),P(606,349),P(592,277));
                fan.CloseFigure();Ink.Fill(g,fan,0x281629);
                Ink.Curve(g,P(650,161),P(708,280),P(621,322),P(719,385),0xa74d5a,.64,4.28);
                Ink.Curve(g,P(658,183),P(729,288),P(645,313),P(741,384),0x91485d,.58,3.7);
            }
            double sweep=.76*look+7.1*land-6.8*toss+4.08*breeze-4.45*release;
            var hair=Puppet.Pivot(g,Pony,sweep);
            locks.Draw(buffer);
            var wav=Sin(2.3*t-.5);
            Ink.Curve(g,P(699,131),P(902,187+64*wav),P(840,361),P(1006,358+39*wav),0xf08a8e,.76,2.85);
            Ink.Curve(g,P(692,141),P(861,197+62*wav),P(862,349),P(991,352+40*wav),0x452242,.83,4.8);
            Ink.Curve(g,P(751,290),P(830,329+54*wav),P(812,524-22*wav),P(968+23*wav,503),0xb65875,.61,2.86);
            g.Restore(hair);
            // The inside of the elbow remains visible when she opens her hand.
            ShadowLine(g,P(503,404),P(483,480),P(427,564),P(404,578),41,35,0xb7675c);
            ShadowLine(g,P(503,404),P(483,480),P(427,564),P(404,578),38,32,0xda8771);
            torso.Draw(buffer);
            using(var n=new GraphicsPath()){
                n.AddPolygon(new PointF[]{P(521,273),P(622,253),P(635,324),P(597,331),P(566,320)});
                using(var b=new LinearGradientBrush(new PointF(561,270),new PointF(583,334),
                    Ink.C(0x833c35),Ink.C(0xefad93)))g.FillPath(b,n);
            }
            var skull=Puppet.Pivot(g,Neck,look);
            head.Draw(buffer);
            double close=Math.Max(1-Ease.Ramp(age,1.37,1.75),Ease.Pulse(beat,5.92,6.024,6.089,6.271));
            double wink=Ease.Pulse(beat,1.86,2.095,2.32,2.56);
            double gem=.65+.31*Sin(t*2.24);
            Lash(g,P(479,207),17.7,Math.Max(wink,close),true,gem);
            Lash(g,P(541,174),24.5,Math.Max(.12*curl,close),false,gem);
            Ink.Ellipse(g,P(519,242),4.6,1.9,0xffebcd,.5+.36*reach);
            Ink.Star(g,Brow+P(22,5),9+7*gem,.73+.22*gem,t*.2,0xffd597,true);
            Ink.Star(g,EarGem+P(7,47),6+4*gem,.74*toss+.63*reach,.2,0xff88a2,true);
            g.Restore(skull);
            var forearm=Puppet.Pivot(g,Elbow,gesture);
            arm.Draw(buffer);
            var palm=Puppet.Pivot(g,Wrist,softWrist);
            hand.Draw(buffer);
            g.Restore(palm);
            Ink.Curve(g,P(422,363),P(428,370),P(448,375),P(456,368),0x903720,.92,5.6);
            Ink.Curve(g,P(422,362),P(430,368),P(449,373),P(456,367),0xffda80,.96,3.42);
            Ink.Star(g,P(431,368),8.25,gem,0,0xffdf94,true);
            g.Restore(forearm);
            Ink.Star(g,P(620,360),7.3+3.8*breathe,.86*gem,.2,0xffc392,true);
            g.Restore(upper);
            var bottom=Puppet.Pivot(g,Hip,lowerAngle);
            skirt.Draw(buffer);
            // Tiny double cable follows the oblique seam of the satin.
            Ink.Curve(g,P(461,682),P(497,708),P(601,731),P(667,721),0x5c2429,.79,4.8);
            Ink.Curve(g,P(461,681),P(497,707),P(601,729),P(667,720),0xffcc83,.86,2.47);
            Ink.Curve(g,P(462,681),P(487,731),P(588,754),P(664,720),0xcf853f,.79,1.8);
            Ink.Star(g,P(564,716),6,gem,.49,0xffdfa5);
            Ink.Star(g,P(506,713),4,1-gem,.13,0xfffaea);
            var shoe=Puppet.Pivot(g,Joint,leftFoot);
            heel.Draw(buffer);
            Ink.Star(g,P(102,1176),7+4*gem,gem,t*.4,0xffe299,true);
            g.Restore(shoe);
            g.Restore(bottom);
            g.Restore(scene);
            Fingertip=Base+Turn(Turn(Turn(P(372,246),Wrist,softWrist),Elbow,gesture),Pelvis,tilt)*Unit;
            EyeLine=Base+Turn(Turn(P(508,192),Neck,look),Pelvis,tilt)*Unit;
            Lips=Base+Turn(Turn(P(511,243),Neck,look),Pelvis,tilt)*Unit;
            Flower=Base+Turn(Turn(P(638,106),Neck,look),Pelvis,tilt)*Unit;
            Pendant=Base+Turn(P(619,361),Pelvis,tilt)*Unit;
        }
    }
}
