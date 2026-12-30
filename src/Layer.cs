using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace MoTuan {
    // GDI+ paints the premultiplied DIB directly. The backing store remains
    // selected while in use, then is deselected before DeleteObject.
    internal sealed class Layer:IDisposable {
        IntPtr dc,dib,original;
        Bitmap buffer;
        Graphics graphics;
        int anchorX,anchorY,width,height;
        double zoom;
        internal Layer(double scale,bool wide) {
            zoom=scale;
            anchorX=(int)Math.Ceiling((wide?186:88)*scale)+2;
            anchorY=(int)Math.Ceiling((wide?290:148)*scale)+2;
            width=2*anchorX;
            height=anchorY+(int)Math.Ceiling((wide?66:43)*scale)+2;
            try {
                dc=Win.CreateCompatibleDC(IntPtr.Zero);
                if(dc==IntPtr.Zero)throw new Win32Exception(Marshal.GetLastWin32Error());
                Win.Dib info=new Win.Dib{Header=(uint)Marshal.SizeOf(typeof(Win.Dib)),
                    Width=width,Height=-height,Planes=1,Depth=32};
                IntPtr bits;
                dib=Win.CreateDIBSection(dc,ref info,0,out bits,IntPtr.Zero,0);
                if(dib==IntPtr.Zero || bits==IntPtr.Zero)throw new Win32Exception(Marshal.GetLastWin32Error());
                original=Win.SelectObject(dc,dib);
                if(original==IntPtr.Zero || original==(IntPtr)(-1))throw new Win32Exception(Marshal.GetLastWin32Error());
                buffer=new Bitmap(width,height,width*4,PixelFormat.Format32bppPArgb,bits);
                graphics=Graphics.FromImage(buffer);
                graphics.TranslateTransform(anchorX,anchorY);
                graphics.ScaleTransform((float)scale,(float)scale);
            } catch {Dispose();throw;}
        }
        internal void Paint(Moonlight scene,Motion m) {
            graphics.Clear(Color.Transparent);
            scene.Draw(graphics,m,zoom);
            graphics.Flush(FlushIntention.Sync);
        }
        internal bool Present(IntPtr hwnd,Motion m) {
            var dst=new Win.PointI((int)Math.Round(m.Pos.X)-anchorX,(int)Math.Round(m.Pos.Y)-anchorY);
            var size=new Win.PointI(width,height);
            var start=new Win.PointI();
            var blend=new Win.Blend{Alpha=(byte)Math.Round(255*Ease.Saturate(m.Light)),Format=1};
            return Win.UpdateLayeredWindow(hwnd,IntPtr.Zero,ref dst,ref size,dc,ref start,0,ref blend,2);
        }
        internal Bitmap Snapshot(){return (Bitmap)buffer.Clone();}
        public void Dispose(){
            if(graphics!=null){graphics.Dispose();graphics=null;}
            if(buffer!=null){buffer.Dispose();buffer=null;}
            if(dc!=IntPtr.Zero && original!=IntPtr.Zero && original!=(IntPtr)(-1))Win.SelectObject(dc,original);
            if(dib!=IntPtr.Zero)Win.DeleteObject(dib);
            if(dc!=IntPtr.Zero)Win.DeleteDC(dc);
            dc=dib=original=IntPtr.Zero;
        }
    }
    internal sealed class Renderer:IDisposable {
        readonly Moonlight scene=new Moonlight();
        readonly bool background;
        internal Renderer(bool preload=false){background=preload;}
        Layer normal,bright;
        double current;
        internal void Resize(double scale) {
            if(normal!=null && Math.Abs(scale-current)<.001)return;
            Release();
            current=scale;
            normal=new Layer(scale,false);
            if(!background)scene.Prepare(scale);
        }
        internal Layer Frame(Motion m) {
            scene.Choose(m.Companion,m.Scene);
            Resize(m.Scale);
            if(background && !m.Maiden && m.ReturnAge>.55 && m.AutoGirl && m.Idle>3.3)scene.Warm(m.Scale);
            bool wide=m.NeedWide || m.Dash>.22 || scene.HasDust;
            if(wide && bright==null)bright=new Layer(m.Scale,true);
            Layer surface=wide?bright:normal;
            surface.Paint(scene,m);
            return surface;
        }
        internal void Clear(){scene.Clear();}
        void Release(){
            Clear();
            if(normal!=null)normal.Dispose();
            if(bright!=null)bright.Dispose();
            normal=bright=null;
        }
        public void Dispose(){Release();scene.Dispose();}
    }
}
