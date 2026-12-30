using System;
using System.Drawing;
using System.Drawing.Text;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace MoTuan {
    internal enum Pick { None=-1,Ragdoll,Black,Cloud,Raven,Yue,Rouge,Magic,Pat,Nap,Moon,Stage,Minimize,Close }
    internal sealed partial class StudioView:IDisposable {
        internal const int Width=916,Height=596;
        internal static readonly RectangleF Stage=new RectangleF(24,72,416,500);
        internal static readonly RectangleF[] Areas={
            new RectangleF(468,121,205,86),new RectangleF(687,121,205,86),
            new RectangleF(468,270,205,102),new RectangleF(687,270,205,102),
            new RectangleF(468,386,205,102),new RectangleF(687,386,205,102),
            new RectangleF(468,508,424,64),new RectangleF(46,486,116,40),
            new RectangleF(174,486,116,40),new RectangleF(302,486,116,40),
            Stage,new RectangleF(810,14,40,40),new RectangleF(858,14,40,40)
        };
        internal readonly Showcase Live=new Showcase();
        internal Pet Pet {get;private set;}
        internal Dream Dream {get;private set;}
        internal bool Magic {get;private set;}
        internal bool Paused {get;private set;}
        internal Pick Hot=Pick.None,Focus=Pick.None,Pressed=Pick.None;
        internal bool SaveFailed;
        internal double Changed=-10;
        bool initialized;
        Bitmap backdrop;
        Bitmap portraits;
        readonly Font small=FontPx(13),label=FontPx(14),name=FontPx(16,true),section=FontPx(19,true),brand=FontPx(22,true);
        readonly StringFormat left=new StringFormat{LineAlignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap};
        readonly StringFormat middle=new StringFormat{LineAlignment=StringAlignment.Center,Alignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap};
        const int Gold=0xffda99,Ivory=0xf8f5ff,Lilac=0xb7b3cf;
        static Font FontPx(float size,bool bold=false) {
            return new Font("Microsoft YaHei UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);
        }
        static V P(double x,double y){return new V(x,y);}
        static GraphicsPath Round(RectangleF r,float radius) {
            var p=new GraphicsPath();float d=radius*2;
            p.AddArc(r.X,r.Y,d,d,180,90);p.AddArc(r.Right-d,r.Y,d,d,270,90);
            p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.X,r.Bottom-d,d,d,90,90);
            p.CloseFigure();return p;
        }
        static void Box(Graphics g,RectangleF r,float radius,int fill,double alpha,int edge=0,double border=0,float width=1) {
            using(var p=Round(r,radius)){
                Ink.Fill(g,p,fill,alpha);
                if(border>0)Ink.Stroke(g,p,edge,border,width);
            }
        }
        void TextAt(Graphics g,string text,Font f,float x,float y,int color,double opacity=1,bool center=false) {
            using(var b=new SolidBrush(Ink.C(color,opacity)))
                g.DrawString(text,f,b,new PointF(x,y),center?middle:left);
        }
        internal static Pick Hit(float x,float y) {
            for(int i=0;i<Areas.Length;i++)if(Areas[i].Contains(x,y))return (Pick)i;
            return Pick.None;
        }
        internal void Sync(Pet p,Dream d,bool magic,bool paused){
            Paused=paused;
            if(initialized && Pet==p && Dream==d && Magic==magic)return;
            bool opening=!initialized,changedCat=Pet!=p;
            Pet=p;Dream=d;Magic=magic;
            PreviewMode act=opening || changedCat?PreviewMode.Awake:magic?PreviewMode.Transform:PreviewMode.Doze;
            Live.Set(Pet,Dream,Magic,act);
            initialized=true;
        }
        internal void Select(Pick item,Func<Pet,Dream,bool,bool> apply,bool right=false){
            int n=(int)item;
            if(n>=0 && n<=6) {
                Pet pet=Pet;Dream scene=Dream;bool magic=Magic;
                if(n<2)pet=(Pet)n;
                else if(n<6){scene=(Dream)(n-2);magic=true;}
                else magic=!magic;
                if(pet!=Pet || scene!=Dream || magic!=Magic || SaveFailed) {
                    SaveFailed=!apply(pet,scene,magic);
                    Sync(pet,scene,magic,Paused);Changed=Live.Clock;
                }
                if(n<2)Live.Pat(1);
                else if(n<6)Live.Play(PreviewMode.Transform);
            } else if(item==Pick.Stage || item==Pick.Pat)Live.Pat(right?2:1);
            else if(item==Pick.Nap)Live.Play(PreviewMode.Doze);
            else if(item==Pick.Moon)Live.Play(PreviewMode.Transform);
        }
        static void Check(Graphics g,double x,double y,int color,double stroke=1.9) {
            Ink.Line(g,P(x-4.3,y),P(x-1,y+3),color,1,stroke);
            Ink.Line(g,P(x-1,y+3),P(x+4.6,y-3),color,1,stroke);
        }
        static void Paw(Graphics g,double x,double y,double size,int color) {
            var save=g.Save();g.TranslateTransform((float)x,(float)y);g.ScaleTransform((float)size,(float)size);
            using(var shape=new GraphicsPath()){
                shape.AddBezier(-6f,3f,-2f,-3.8f,2f,-3.8f,6f,3f);
                shape.AddBezier(6f,3f,9f,8f,3f,7f,0f,6f);
                shape.AddBezier(0f,6f,-3f,7f,-9f,8f,-6f,3f);
                Ink.Fill(g,shape,color);
            }
            for(int i=0;i<4;i++){
                double a=(i-1.5)*.71;var s=g.Save();
                g.RotateTransform((float)(a*57.296));Ink.Ellipse(g,P(0,-7),1.85,2.48,color);g.Restore(s);
            }
            g.Restore(save);
        }
        void Header(Graphics g){
            Moonlight.Crescent(g,P(44,35),.183,1,-8);
            Ink.Star(g,P(50,28),5.2,1,.11,Gold);
            Ink.Star(g,P(59,19),2.5,1,.08,Gold);
            TextAt(g,"墨团",brand,74,35,Ivory);
            Ink.Line(g,P(138,25),P(138,45),0xded2fc,.23,1);
            TextAt(g,"宠物与化形",name,156,35,0xd2cde4);
            bool fresh=Live.Clock-Changed<2;
            int c=SaveFailed?0xffadad:Paused?Gold:fresh?0xa5efce:0xb3c2cc;
            string message=SaveFailed?"本次已切换，未能保存":Paused?"桌面已暂停，可继续预览":fresh?"已切换并保存":"选择后自动保存";
            if(!SaveFailed && !Paused){
                Ink.Arc(g,P(656,35),8,8,0,360,c,.88,1.25);Check(g,656,35,c,1.35);
            }
            TextAt(g,message,small,SaveFailed || Paused?609:673,35,c);
            for(int i=11;i<=12;i++){
                var r=Areas[i];Pick id=(Pick)i;
                if(Hot==id || Pressed==id)Box(g,r,10,i==11?0xffffff:0xff738c,Pressed==id?.28:.14);
                int col=Hot==id?Ivory:Lilac;
                if(i==11)Ink.Line(g,P(824,35),P(836,35),col,1,1.6);
                else {
                    Ink.Line(g,P(872,28),P(884,40),col,1,1.6);
                    Ink.Line(g,P(884,28),P(872,40),col,1,1.6);
                }
            }
        }
        public void Dispose(){
            small.Dispose();label.Dispose();name.Dispose();section.Dispose();brand.Dispose();left.Dispose();middle.Dispose();
            if(backdrop!=null)backdrop.Dispose();
            if(portraits!=null)portraits.Dispose();
            Live.Dispose();
        }
    }
}
