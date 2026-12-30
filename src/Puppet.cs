using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;

namespace MoTuan {
    // A cut-out puppet. The pivots and outlines are in the illustration's local
    // coordinates. Each bone gets a rigid rotation with its own delay and range.
    internal sealed class Puppet:IDisposable {
        readonly bool raven;
        internal Puppet(bool raven=false){this.raven=raven;}
        internal const double Unit=186.0/1536;
        static V P(double x,double y){return new V(x,y);}
        static double Sin(double t){return Math.Sin(t);}
        internal static GraphicsState Pivot(Graphics g,V joint,double degrees) {
            GraphicsState s=g.Save();
            g.TranslateTransform((float)joint.X,(float)joint.Y);
            g.RotateTransform((float)degrees);
            g.TranslateTransform((float)-joint.X,(float)-joint.Y);
            return s;
        }
        internal static Bitmap Load(string name) {
            using(Stream s=Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
            using(Image source=Image.FromStream(s)) {
                Bitmap b=new Bitmap(source.Width,source.Height,PixelFormat.Format32bppPArgb);
                using(Graphics h=Graphics.FromImage(b)){
                    h.CompositingMode=CompositingMode.SourceCopy;
                    Ink.Blit(h,source,0,0);
                }
                return b;
            }
        }
        // Rasterize the clipping paths only at a DPI change. Overlap adjoining
        // pieces on the inside of each joint so no clear pixel opens in a bend.
        internal sealed class Part {
            readonly Sprite texture;
            internal Part(Bitmap source,double ratio,params int[] xy) {
                int n=xy.Length/2;
                PointF[] path=new PointF[n];
                for(int i=0;i<n;i++)path[i]=new PointF(xy[i*2],xy[i*2+1]);
                using(var outline=new GraphicsPath()){
                    outline.AddPolygon(path);
                    RectangleF box=outline.GetBounds();
                    box.Inflate((float)(2.5/ratio),(float)(2.5/ratio));
                    int w=(int)Math.Ceiling(box.Width*ratio),h=(int)Math.Ceiling(box.Height*ratio);
                    using(var image=new Bitmap(w,h,PixelFormat.Format32bppPArgb)) {
                        using(Graphics g=Graphics.FromImage(image))
                        using(ImageAttributes wrap=new ImageAttributes()){
                            Ink.Setup(g);
                            g.ScaleTransform(w/box.Width,h/box.Height);
                            g.TranslateTransform(-box.Left,-box.Top);
                            g.SetClip(outline);
                            wrap.SetWrapMode(WrapMode.TileFlipXY);
                            g.DrawImage(source,new Rectangle(0,0,source.Width,source.Height),
                                0,0,source.Width,source.Height,GraphicsUnit.Pixel,wrap);
                        }
                        texture=new Sprite(image,box);
                    }
                }
            }
            internal void Draw(Cell buffer){texture.Place(buffer);}
        }

        Part farEar,nearEar,head,back,embrace,legs,tail,tip;
        double density;
        internal void Prepare(double resolution) {
            double r=Ease.Limit(Unit*resolution*1.55,.22,1);
            if(head!=null && Math.Abs(density-r)<.00001)return;
            using(var image=Load(raven?"Raven.png":"Ragdoll.png")) {
                // The far arm is occluded by the pillow. The only exposed
                // shoulder, elbow, cuff and hand share the cushion's layer.
                farEar=new Part(image,r,-6,242, 131,244, 151,285, 180,304,
                    251,302, 247,357, 165,451, 109,501, 71,481, -6,450);
                nearEar=new Part(image,r,386,-7, 707,-7, 697,216, 685,247,
                    664,287, 532,257, 370,234, 391,159);
                // Keep the shoulder seam underneath the loose curls. The legs
                // are grounded while the back lifts independently.
                back=new Part(image,r,612,437, 912,438, 973,395, 1003,305,
                    1232,312, 1290,419, 1298,508, 1316,571, 1314,707,
                    1211,769, 703,768, 594,668);
                tail=new Part(image,r,1270,502, 1327,468, 1544,469, 1544,1032,
                    1191,1032, 1187,917, 1232,888, 1356,836, 1385,774, 1270,676);
                legs=new Part(image,r,669,819, 761,708, 810,638, 876,583,
                    948,533, 983,500, 1026,481, 1074,480, 1141,491, 1202,517,
                    1252,554, 1294,610, 1300,644, 1295,678, 1339,681, 1382,702,
                    1418,750, 1432,800, 1402,840, 1349,878, 1294,898, 1241,913,
                    1094,916, 918,955, 880,997, 674,996);
                embrace=new Part(image,r,-6,745, 63,736, 73,577, 105,550, 176,560,
                    270,598, 359,619, 443,645, 540,628, 650,553, 697,477, 762,449,
                    808,490, 828,549, 837,607, 814,665, 784,714, 779,758, 794,803,
                    732,882, 712,1029, -6,1029);
                head=new Part(image,r,-6,520, 79,488, 107,491, 152,447, 188,396,
                    209,350, 230,315, 219,321, 199,326, 184,321, 169,307, 150,279, 112,275, 118,110,
                    411,109, 393,163, 382,202, 423,201, 479,206, 541,219, 606,244,
                    657,276, 671,256, 681,204, 691,164, 1015,240, 997,385, 944,423,
                    926,451, 918,506, 895,544, 866,549, 839,535, 814,511, 826,551,
                    854,571, 895,573, 867,587, 839,577, 815,545, 804,563, 789,579,
                    762,584, 739,573, 725,541, 744,558, 765,557, 782,531, 771,488,
                    735,471, 709,479, 684,502, 645,554, 638,613, 610,644, 569,662,
                    500,671, 445,668, 406,654, 362,635, 316,632, 273,645, 248,632,
                    224,623, 202,632, 183,626, 167,607, 161,565, 141,561, 113,560,
                    98,572, 88,592, 84,627, 88,668, 99,707, 57,767, -6,768);
                tip=new Part(image,r,902,949, 910,934, 937,908, 989,884, 1044,874,
                    1088,878, 1149,891, 1212,903, 1278,895, 1322,954, 1296,1030,
                    891,1030);
            }
            density=r;
        }
        public void Dispose(){head=nearEar=farEar=embrace=back=legs=tail=tip=null;}

        static double Flick(double u){
            return Ease.Pulse(u,0,.12,.14,.36)-.32*Ease.Pulse(u,.18,.32,.39,.63);
        }
        internal void Draw(Cell b,double t,bool quiet) {
            var g=b.G;var state=g.Save();
            g.TranslateTransform(-93,-118);
            g.ScaleTransform((float)Unit,(float)Unit);
            // The chest leads. The cheek follows a fraction of a breath later,
            // pivoting where the head presses into the cushion.
            double wave=t*1.83+.16*Sin(t*.69);
            double rib=Sin(wave)+.12*Sin(2*wave-.39);
            double nod=Sin(wave-.47)+.08*Sin(2*wave-1.33);
            double u=Ease.Wave(t-3.37,7.63),v=Ease.Wave(t-5.18,11.39);
            double deep=Ease.Pulse(v,0,.88,1.02,2.64);
            double ear=quiet?0:Flick(u)+.46*Flick(u-.49);
            double turn=quiet?0:Flick(Ease.Wave(t-5.92,8.64));
            tail.Draw(b);
            var s=Pivot(g,P(1217,545),1.48*rib+.91*deep);
            g.TranslateTransform(0,(float)(-2.6*rib-1.7*deep));
            back.Draw(b);
            g.Restore(s);
            legs.Draw(b);
            embrace.Draw(b);
            s=Pivot(g,P(1257,951),.29+.93*Sin(t*1.19-.81)+
                .31*Sin(t*2.29)+1.54*Ease.Pulse(u,.39,1.05,1.11,2.46));
            tip.Draw(b);
            g.Restore(s);

            s=Pivot(g,P(455,663),.87*nod+.48*deep);
            g.TranslateTransform((float)(.77*nod),(float)(-.21*nod-.35*deep));
            Ink.Ellipse(g,P(201,351),59,49,raven?0x383047:0x8886a8);
            Ink.Ellipse(g,P(534,228),121,43,raven?0x393451:0xdfd6e3);
            var joint=Pivot(g,P(169,355),.45*nod-4.57*turn-1.21*ear);
            farEar.Draw(b);g.Restore(joint);
            joint=Pivot(g,P(539,215),-.41*nod+6.85*ear+1.47*turn);
            nearEar.Draw(b);g.Restore(joint);
            head.Draw(b);
            if(!quiet) {
                double flash=Ease.Pulse(Ease.Wave(t-2.32,5.86),0,.45,.50,1.32);
                Ink.Glow(g,P(518,297),107,95,0xffc068,.17+.08*nod+.23*flash);
                Ink.Star(g,P(543,268),24+16*flash,.91*flash,t*.49,0xfffbcd);
                Ink.Star(g,P(637,303),19,.57*flash,.13,0xfff8c9);
            }
            g.Restore(s);
            Ink.Glow(g,P(146,787),179,158,0xffef9e,.22+.13*nod);
            Ink.Star(g,P(110,822),18+7*nod,.60+.28*nod,.2,0xfffdea);
            g.Restore(state);
        }
    }
}
