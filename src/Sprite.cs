using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace MoTuan {
    // Cached premultiplied artwork. The stars and clouds remain vector paths.
    // Each moving joint in the figure uses the same transform as GDI+ so a
    // glint painted on top stays attached to its jewel at fractional DPI.
    internal sealed class Sprite {
        readonly int[] pixels;
        readonly int width,height,stride;
        readonly RectangleF area;
        internal Sprite(Bitmap art,RectangleF rect) {
            area=rect;width=art.Width;height=art.Height;stride=width+2;
            pixels=new int[stride*(height+2)];
            var bits=art.LockBits(new Rectangle(0,0,width,height),ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
            try {
                for(int y=0;y<height;y++)
                    Marshal.Copy(IntPtr.Add(bits.Scan0,y*bits.Stride),pixels,(y+1)*stride+1,width);
            } finally {art.UnlockBits(bits);}
        }
        // Four channels, each in its own 16 bit lane. Bilinear interpolation
        // and source-over both operate on premultiplied values.
        const ulong Mask=0x00ff00ff00ff00ffUL, Round=0x0080008000800080UL;
        static ulong Lanes(int pixel) {
            ulong p=(uint)pixel;return (p|(p<<24))&Mask;
        }
        static int Pack(ulong p){return (int)(p|(p>>24));}
        static ulong Scale(ulong p,int k){return ((p*(uint)k+Round)>>8)&Mask;}
        static ulong Mix(ulong a,ulong b,int k){
            return ((a*(uint)(256-k)+b*(uint)k+Round)>>8)&Mask;
        }
        internal static void Dim(int[] src,int[] dst,double alpha) {
            int k=(int)Math.Round(256*Ease.Saturate(alpha));
            for(int j=0;j<src.Length;j++)dst[j]=src[j]==0?0:Pack(Scale(Lanes(src[j]),k));
        }
        internal void Place(Cell buffer,double alpha=1) {
            if(alpha<.001)return;
            PointF[] p={new PointF(area.Left,area.Top),new PointF(area.Right,area.Top),
                new PointF(area.Left,area.Bottom)};
            using(Matrix t=buffer.G.Transform)t.TransformPoints(p);
            V a=new V(p[0].X,p[0].Y),dx=new V(p[1].X,p[1].Y)-a,dy=new V(p[2].X,p[2].Y)-a;
            double det=V.Cross(dx,dy);
            if(Math.Abs(det)<.0001)return;
            int left=Math.Max(0,(int)Math.Floor(a.X+Math.Min(0,dx.X)+Math.Min(0,dy.X))-1);
            int right=Math.Min(buffer.W,(int)Math.Ceiling(a.X+Math.Max(0,dx.X)+Math.Max(0,dy.X))+1);
            int top=Math.Max(0,(int)Math.Floor(a.Y+Math.Min(0,dx.Y)+Math.Min(0,dy.Y))-1);
            int bottom=Math.Min(buffer.H,(int)Math.Ceiling(a.Y+Math.Max(0,dx.Y)+Math.Max(0,dy.Y))+1);
            if(left>=right || top>=bottom)return;
            // Start at the pixel centre, shifted by the one-texel clear border.
            double uFactor=65536.0*width/det,vFactor=65536.0*height/det;
            V start=new V(left+.5,top+.5)-a;
            double u0=32768+V.Cross(start,dy)*uFactor;
            double v0=32768+V.Cross(dx,start)*vFactor;
            int du=(int)Math.Round(dy.Y*uFactor),dv=(int)Math.Round(-dx.Y*vFactor);
            int opacity=(int)Math.Round(256*Ease.Saturate(alpha));
            int[] dst=buffer.Pixels(),tex=pixels;
            int w=stride,len=buffer.W;
            uint uMax=(uint)((width+1)<<16),vMax=(uint)((height+1)<<16);
            for(int y=top;y<bottom;y++) {
                int u=(int)u0,v=(int)v0;
                int end=y*len+right;
                for(int pos=y*len+left;pos<end;pos++,u+=du,v+=dv) {
                    if((uint)u>=uMax || (uint)v>=vMax)continue;
                    int i=(v>>16)*w+(u>>16);
                    int p0=tex[i],p1=tex[i+1],p2=tex[i+w],p3=tex[i+w+1];
                    if((p0|p1|p2|p3)==0)continue;
                    int x=(u>>8)&255;
                    ulong sample=Mix(Mix(Lanes(p0),Lanes(p1),x),Mix(Lanes(p2),Lanes(p3),x),(v>>8)&255);
                    if(opacity!=256)sample=Scale(sample,opacity);
                    int coverage=(int)(sample>>48);
                    if(coverage==0)continue;
                    if(coverage<255 && dst[pos]!=0)
                        sample+=Scale(Lanes(dst[pos]),256-coverage-(coverage>>7));
                    dst[pos]=Pack(sample);
                }
                u0-=dy.X*uFactor;v0+=dx.X*vFactor;
            }
        }
    }
}
