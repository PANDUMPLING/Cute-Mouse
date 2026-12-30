using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace MoTuan {
    internal static class Ink {
        internal static Color C(int rgb,double alpha=1) {
            return Color.FromArgb((int)Math.Round(255*Ease.Saturate(alpha)),(rgb>>16)&255,(rgb>>8)&255,rgb&255);
        }
        internal static RectangleF Box(V v,double w,double h) {
            return new RectangleF((float)(v.X-w),(float)(v.Y-h),(float)(2*w),(float)(2*h));
        }
        // DrawImageUnscaled can still resample PNGs to their physical size
        // when source and display DPI differ. These surfaces use pixel units.
        internal static void Blit(Graphics g,Image image,int x,int y) {
            g.DrawImage(image,new Rectangle(x,y,image.Width,image.Height),
                0,0,image.Width,image.Height,GraphicsUnit.Pixel);
        }
        internal static void Setup(Graphics g) {
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.PixelOffsetMode=PixelOffsetMode.HighQuality;
            g.InterpolationMode=InterpolationMode.HighQualityBicubic;
            g.CompositingQuality=CompositingQuality.HighSpeed;
        }
        internal static GraphicsPath Oval(V v,double rx,double ry) {
            GraphicsPath p=new GraphicsPath();p.AddEllipse(Box(v,rx,ry));return p;
        }
        internal static void Ellipse(Graphics g,V c,double rx,double ry,int col,double opacity=1) {
            if(rx<.02 || ry<.02 || opacity<=.001)return;
            using(Brush b=new SolidBrush(C(col,opacity)))g.FillEllipse(b,Box(c,rx,ry));
        }
        internal static void Fill(Graphics g,GraphicsPath p,int col,double a=1){
            if(a<=.001)return;
            using(Brush b=new SolidBrush(C(col,a)))g.FillPath(b,p);
        }
        internal static Pen Rounded(Color c,double width) {
            Pen p=new Pen(c,(float)width);
            p.StartCap=p.EndCap=LineCap.Round;p.LineJoin=LineJoin.Round;
            return p;
        }
        internal static void Line(Graphics g,V a,V b,int col,double opacity,double width) {
            if(opacity<.005 || width<.02)return;
            using(Pen p=Rounded(C(col,opacity),width))g.DrawLine(p,a,b);
        }
        internal static void Stroke(Graphics g,GraphicsPath p,int col,double opacity,double width) {
            if(opacity<.005 || width<.02)return;
            using(Pen pen=Rounded(C(col,opacity),width))g.DrawPath(pen,p);
        }
        internal static void Arc(Graphics g,V centre,double rx,double ry,double start,double sweep,int col,double alpha,double width) {
            if(rx<=.03 || ry<=.03 || alpha<=.006 || width<=.02)return;
            using(Pen pen=Rounded(C(col,alpha),width))g.DrawArc(pen,Box(centre,rx,ry),(float)start,(float)sweep);
        }
        internal static void Curve(Graphics g,V p0,V p1,V p2,V p3,int col,double alpha,double width) {
            if(alpha<=.005 || width<.03)return;
            using(Pen p=Rounded(C(col,alpha),width))g.DrawBezier(p,p0,p1,p2,p3);
        }
        internal static void Glow(Graphics g,V c,double w,double h,int col,double alpha) {
            if(w<.3 || h<.3 || alpha<.007)return;
            using(GraphicsPath path=Oval(c,w,h))
            using(PathGradientBrush brush=new PathGradientBrush(path)) {
                brush.CenterPoint=c;brush.CenterColor=C(col,alpha);brush.SurroundColors=new Color[]{C(col,0)};
                brush.Blend=new Blend {Positions=new float[]{0f,.29f,.61f,.86f,1f},Factors=new float[]{0,.055f,.34f,.76f,1}};
                g.FillPath(brush,path);
            }
        }
        internal static void Star(Graphics g,V c,double r,double a,double tilt=0,int col=0xffcb64,bool big=false) {
            if(r<.08 || a<.01)return;
            if(big)Glow(g,c,3.0*r,3.0*r,col,.36*a);
            V u=new V(Math.Cos(tilt),Math.Sin(tilt))*r,v=u.Normal*1.23;
            using(GraphicsPath s=new GraphicsPath()) {
                s.AddBezier(c-v,c-v*.19+u*.07,c+u*.14-v*.12,c+u);
                s.AddBezier(c+u,c+u*.16+v*.06,c+v*.14+u*.08,c+v);
                s.AddBezier(c+v,c+v*.14-u*.08,c-u*.14+v*.08,c-u);
                s.AddBezier(c-u,c-u*.15-v*.06,c-v*.19-u*.07,c-v);
                s.CloseFigure();
                if(big)Stroke(g,s,0x993b11,.38*a,1.1);
                Fill(g,s,col,a);
                if(r>2.25)Ellipse(g,c,r*.21,r*.24,0xffffee,.97*a);
            }
        }
        internal static void Heart(Graphics g,V centre,double r,double a,double angle) {
            if(a<=.01 || r<.1)return;
            GraphicsState s=g.Save();
            g.TranslateTransform((float)centre.X,(float)centre.Y);
            g.RotateTransform((float)angle);g.ScaleTransform((float)r,(float)r);
            using(GraphicsPath p=new GraphicsPath()) {
                p.AddBezier(0f,-.34f,-.38f,-1.22f,-1.27f,-.65f,-.85f,.09f);
                p.AddBezier(-.85f,.09f,-.70f,.40f,-.26f,.75f,0f,.95f);
                p.AddBezier(0f,.95f,.26f,.75f,.70f,.40f,.85f,.09f);
                p.AddBezier(.85f,.09f,1.27f,-.65f,.38f,-1.22f,0f,-.34f);
                p.CloseFigure();Stroke(g,p,0xfff6ce,.95*a,.32);
                using(Brush b=new LinearGradientBrush(new PointF(0,-1),new PointF(0,1),C(0xffd26d,a),C(0xff775b,a)))g.FillPath(b,p);
                Ellipse(g,new V(-.45,-.35),.15,.19,0xfff9d3,a);
            }
            g.Restore(s);
        }
        internal static V Bezier(V a,V b,V c,V d,double u) {
            double t=1-u;return a*(t*t*t)+b*(3*t*t*u)+c*(3*t*u*u)+d*(u*u*u);
        }
        // Sweep a varying-radius brush along a cubic, with rounded ends.
        internal static GraphicsPath Ribbon(V a,V b,V c,V d,double start,double end,int samples) {
            GraphicsPath p=new GraphicsPath(FillMode.Winding);
            if((a-d).Length<.4 && (c-b).Length<.4){p.AddEllipse(Box(a,start,start));return p;}
            PointF[] poly=new PointF[2*(samples+1)+12];int last=poly.Length-1;
            V first=b-a,final=d-c;
            if(first.Length<.01)first=d-a;
            if(final.Length<.01)final=d-a;
            for(int i=0;i<=samples;i++) {
                double u=(double)i/samples,t=1-u;
                V v=Bezier(a,b,c,d,u);
                V tangent=(b-a)*(t*t)+(c-b)*(2*u*t)+(d-c)*(u*u);
                if(tangent.Length<.01)tangent=i==0?first:final;
                V n=tangent.Unit.Normal;
                double width=Ease.Mix(start,end,u*(.45+.55*u));
                poly[i]=v+n*width;poly[last-6-i]=v-n*width;
            }
            for(int i=1;i<=6;++i) {
                double ang=-Ease.Pi*i/7.0;
                poly[samples+i]=d+final.Unit.Normal.Turn(ang)*end;
                poly[last-6+i]=a-first.Unit.Normal.Turn(ang)*start;
            }
            p.AddPolygon(poly);return p;
        }
        internal static void Image(Graphics g,Bitmap bmp,RectangleF rect,double opacity) {
            if(opacity<=.004)return;
            if(opacity>=.997){g.DrawImage(bmp,rect);return;}
            using(ImageAttributes at=new ImageAttributes()) {
                ColorMatrix mat=new ColorMatrix();mat.Matrix33=(float)Ease.Saturate(opacity);at.SetColorMatrix(mat);
                PointF[] pts={new PointF(rect.Left,rect.Top),new PointF(rect.Right,rect.Top),new PointF(rect.Left,rect.Bottom)};
                g.DrawImage(bmp,pts,new RectangleF(0,0,bmp.Width,bmp.Height),GraphicsUnit.Pixel,at);
            }
        }
    }
    internal sealed class Brushwork:IDisposable {
        struct Piece {
            internal GraphicsPath P;
            internal int Top,Bottom;
            internal bool Edge;
            internal Action<Graphics,GraphicsPath> Paint;
        }
        readonly List<Piece> list=new List<Piece>(22);
        internal void Add(GraphicsPath p,int top,int bottom=0,bool edge=true,Action<Graphics,GraphicsPath> paint=null){
            list.Add(new Piece{P=p,Top=top,Bottom=bottom,Edge=edge,Paint=paint});
        }
        internal void Draw(Graphics g,double line) {
            // Two continuous keylines keep the white coat legible both on
            // a document and against dark wallpaper. All joints are filled last.
            using(Pen light=Ink.Rounded(Ink.C(0xfff8f0,.94),line*2.48))
            using(Pen edge=Ink.Rounded(Ink.C(0x443e60,.97),line*1.40)) {
                foreach(Piece part in list)if(part.Edge)g.DrawPath(light,part.P);
                foreach(Piece part in list)if(part.Edge)g.DrawPath(edge,part.P);
            }
            foreach(Piece part in list) {
                GraphicsPath p=part.P;
                if(part.Bottom==0 || part.Top==part.Bottom)Ink.Fill(g,p,part.Top);
                else {
                    RectangleF b=p.GetBounds();
                    using(Brush gradient=new LinearGradientBrush(new PointF(b.Left,b.Top-1),new PointF(b.Left,b.Bottom+1),
                          Ink.C(part.Top),Ink.C(part.Bottom)))g.FillPath(gradient,p);
                }
                if(part.Paint!=null)part.Paint(g,p);
            }
        }
        public void Dispose(){foreach(Piece part in list)part.P.Dispose();list.Clear();}
    }
}
