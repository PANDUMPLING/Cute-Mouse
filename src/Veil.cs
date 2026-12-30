using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace MoTuan {
    // Physical, premultiplied surfaces. A complete image is retained for an
    // interruption, even if it happened midway through the dream.
    internal sealed class Cell:IDisposable {
        internal readonly Bitmap Pic;
        internal readonly Graphics G;
        internal readonly int X,Y,W,H;
        internal readonly double Scale;
        int[] data;
        GCHandle pinned;
        internal Cell(double scale,bool tall=false) {
            Scale=scale;X=(int)Math.Ceiling((tall?166:151)*scale);Y=(int)Math.Ceiling((tall?280:187)*scale);
            W=2*X;H=Y+(int)Math.Ceiling(48*scale);
            data=new int[W*H];
            pinned=GCHandle.Alloc(data,GCHandleType.Pinned);
            try {
                Pic=new Bitmap(W,H,W*4,PixelFormat.Format32bppPArgb,pinned.AddrOfPinnedObject());
                G=Graphics.FromImage(Pic);
                Ink.Setup(G);G.InterpolationMode=InterpolationMode.Bilinear;
                G.TranslateTransform(X,Y);G.ScaleTransform((float)scale,(float)scale);
            } catch {Dispose();throw;}
        }
        internal Graphics Clean(){G.Clear(Color.Transparent);return G;}
        internal void Stamp(Graphics g,V at) {
            PointF[] pos={at};
            using(Matrix tr=g.Transform)tr.TransformPoints(pos);
            var s=g.Save();
            g.ResetTransform();
            Ink.Blit(g,Pic,(int)Math.Round(pos[0].X)-X,(int)Math.Round(pos[0].Y)-Y);
            g.Restore(s);
        }
        internal int[] Pixels(){G.Flush(FlushIntention.Sync);return data;}
        public void Dispose(){
            if(data==null)return;
            if(G!=null)G.Dispose();
            if(Pic!=null)Pic.Dispose();
            if(pinned.IsAllocated)pinned.Free();
            data=null;
        }
    }

    internal sealed class Veil:IDisposable {
        internal readonly Cell Scene,Body,Cat;
        internal readonly double Scale;
        internal bool Saved;
        readonly double[] path;
        internal Veil(double scale,bool tall=false) {
            Scale=scale;Scene=new Cell(scale,tall);Body=new Cell(scale,tall);Cat=new Cell(scale,tall);
            if(tall)path=new double[Cat.W];
        }
        internal static double Hem(double x,double height,double phase) {
            return height-.184*x+7.6*Math.Sin(.037*x+phase);
        }
        // The leading edge leaves the pillow first, then reaches the high ear.
        // Units are in the fully grown figure's local coordinate system.
        internal static double Edge(double y,double front,double phase) {
            double d=y+41;
            return front+.16*d-.00035*d*d+3.65*Math.Sin(y*.081+phase);
        }
        // Interpolate alpha together with colour to avoid a dark seam on white
        // and a glowing rectangular edge on a transparent layered window.
        static int Mix(int a,int b,uint k) {
            unchecked {
                uint u=(uint)a,v=(uint)b,j=256-k;
                uint rb=(((u&0xff00ff)*j+(v&0xff00ff)*k+0x800080)>>8)&0xff00ff;
                uint ag=((((u>>8)&0xff00ff)*j+((v>>8)&0xff00ff)*k+0x800080)&0xff00ff00);
                return (int)(rb|ag);
            }
        }
        static int Gleam(int pixel,double weight,double heat) {
            uint a=(uint)pixel>>24;
            if(a==0 || weight<.006)return pixel;
            uint lamp=(a<<24)|(a<<16)|((a*226/255)<<8)|(a*182/255);
            return Mix(pixel,(int)lamp,(uint)(weight*heat*240));
        }
        // The same curved wave draws the dust motes and reveals the next pose.
        // Sample coverage in real pixels so both directions match at any DPI.
        internal void Weave(Cell top,double front,double phase,int mirror,double size,
                            double feather,double alpha,double heat) {
            int[] below=Cat.Pixels(),above=top.Pixels();
            int w=Cat.W,h=Cat.H;
            double pitch=1/(Scale*size),radius=1/feather;
            for(int j=0;j<h;j++) {
                int start=j*w,end=start+w;
                double edge=Edge((j+.5-Cat.Y)*pitch,front,phase);
                double value=(edge+mirror*(Cat.X-.5)*pitch)*radius;
                double step=mirror*pitch*radius;
                for(int i=start;i<end;i++,value-=step) {
                    int a=below[i],b=above[i];if((a|b)==0 || value<=-1)continue;
                    if(value>=1 && alpha>=1) {below[i]=b;continue;}
                    double gate=value>=1?1:.5+value*(.75-.25*value*value);
                    uint k=(uint)(256*alpha*gate+.5);
                    int pixel=k>=256?b:Mix(a,b,k);
                    double flare=value>=1?0:1-value*value;
                    below[i]=Gleam(pixel,flare*flare,heat);
                }
            }
        }
        static int ThreadLight(int pixel,double glow) {
            // A warm rim travels with the silhouette, preserving the exact
            // antialiased coverage of the hair, whiskers and transparent areas.
            uint a=(uint)pixel>>24;
            if(a==0 || glow<.01)return pixel;
            uint lamp=(a<<24)|(a<<16)|((a*164/255)<<8)|(a*95/255);
            return Mix(pixel,(int)lamp,(uint)(glow*179));
        }
        // The two inputs are cached in physical coordinates. Only the narrow
        // moving band needs individual weights, rows outside are copied whole.
        internal void Rise(Cell top,double height,double phase,int mirror,double radius,double alpha,double floor,double dissolve=0) {
            int[] below=Cat.Pixels(),above=top.Pixels();
            int w=Cat.W,h=Cat.H;
            // Turn the cat's paws to warm light just before the dress reaches them.
            // Applying this to the cat layer alone keeps hair and skin opaque.
            if(dissolve>0) {
                uint amount=(uint)Math.Round(256*dissolve);
                double warm=Ease.Ramp(dissolve,0,.48)*1.33;
                for(int i=0;i<below.Length;i++)if(below[i]!=0)
                    below[i]=Mix(ThreadLight(below[i],warm),0,amount);
            }
            double feather=radius*Scale,y0=Cat.Y+height*Scale;
            double bottom=y0+41*Scale+feather,upper=y0-41*Scale-feather;
            for(int i=0;i<w;i++)path[i]=Cat.Y+Scale*Hem(mirror*(i-Cat.X)/Scale,height,phase);
            for(int j=0;j<h;j++){
                int start=j*w,end=start+w;
                if(j<upper && alpha>=1){Array.Copy(above,start,below,start,w);continue;}
                if(j>bottom && floor<=0)break;
                for(int i=start;i<end;i++){
                    int a=below[i],b=above[i];if((a|b)==0)continue;
                    double x=(path[i-start]-j)/feather;
                    double gate=x>=1?1:x<=-1?0:.5+x*(.75-.25*x*x);
                    uint k=(uint)(256*alpha*(floor+(1-floor)*gate)+.5);
                    if(k>=256)below[i]=b;
                    else if(k>0)below[i]=Mix(a,b,k);
                    if(x> -1 && x<1) {
                        double glow=1-x*x;
                        below[i]=ThreadLight(below[i],glow*glow*alpha);
                    }
                }
            }
        }
        public void Dispose(){Scene.Dispose();Body.Dispose();Cat.Dispose();}
    }
}
