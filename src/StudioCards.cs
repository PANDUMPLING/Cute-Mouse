using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace MoTuan {
    internal sealed partial class StudioView {
        static readonly int[] Colors={0x9e9cee,0xcd9fb3,0x929cea,0xd57993};
        static readonly string[] Details={"银发 · 星枕","黑发 · 星枕","弯月 · 捞星","花月 · 蝶舞"};
        static void Face(Graphics g,float x,float y,float size,bool black) {
            var save=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(size,size);
            if(black)Kitten.BlackPortrait(g);
            else {
                using(var p=Kitten.Skull(0,0)){
                    Ink.Fill(g,p,0x8085a7);
                    Ink.Stroke(g,p,0x312944,.96,4.48);
                    Ink.Stroke(g,p,0xfff7e9,1,3.09);
                }
                Kitten.Portrait(g);
            }
            g.Restore(save);
        }
        void Card(Graphics g,int i) {
            bool pet=i<2,selected=pet?(int)Pet==i:Magic && (int)Dream==i-2;
            bool over=Hot==(Pick)i,down=Pressed==(Pick)i;
            var r=Areas[i];int j=i-2;
            int accent=pet?(i==0?0xa1bafa:0xd695cd):Colors[j];
            using(var p=Round(r,15)){
                var state=g.Save();g.SetClip(p,CombineMode.Intersect);
                using(var bg=new LinearGradientBrush(r,Ink.C(selected?0x49415a:0x35324c),Ink.C(selected?0x30293b:0x242239),35f))
                    g.FillPath(bg,p);
                if(over || down)Ink.Fill(g,p,Ivory,down?.115:.06);
                Ink.Glow(g,P(r.X+46,r.Y+r.Height*.53),94,94,accent,selected?.6:.38);
                if(pet){
                    Ink.Star(g,P(r.X+16,r.Y+40),2.6,.79,.2,Gold);
                    Ink.Star(g,P(r.X+75,r.Y+22),3,.78,.1,Ivory);
                    Face(g,r.X+48,r.Y+47,over?1.36f:1.29f,i==1);
                    TextAt(g,Looks.Pets[i],name,r.X+92,r.Y+43,selected?Gold:Ivory);
                } else {
                    float z=over?111:106;
                    if(portraits==null)portraits=Puppet.Load("Cards.png");
                    g.DrawImage(portraits,new RectangleF(r.X+(102-z)/2,r.Bottom-z,z,z),
                        new RectangleF(304*j,0,304,304),GraphicsUnit.Pixel);
                    Ink.Star(g,P(r.X+85,r.Y+22),3,.85,.18,Gold);
                    TextAt(g,Looks.Dreams[j],name,r.X+101,r.Y+42,selected?Gold:Ivory);
                    TextAt(g,Details[j],small,r.X+101,r.Y+68,selected?0xe8d8cf:Lilac);
                }
                g.Restore(state);
                Ink.Stroke(g,p,selected?Gold:over?0xb8addc:0xd3ceed,selected?1:over?.83:.17,selected?1.8:1.0);
            }
            if(selected){
                var v=P(r.Right-19,r.Y+18);Ink.Ellipse(g,v,9,9,Gold);Check(g,v.X,v.Y,0x372d42,1.75);
            }
        }
        void Choices(Graphics g) {
            TextAt(g,"选择小猫",section,466,91,Ivory);
            TextAt(g,"选择化形",section,466,242,Ivory);
            TextAt(g,Magic?"可与任意小猫搭配":"选择造型即可开启",small,781,243,Lilac);
            for(int i=0;i<6;i++)Card(g,i);
            var r=Areas[6];
            Box(g,r,14,Hot==Pick.Magic?0x38334d:0x28263b,1,0xc2b8dc,.14);
            TextAt(g,"静止 10 秒化形",name,483,540,Ivory);
            TextAt(g,Magic?"移动即可变回小猫":"已关闭，只打盹",small,628,540,Lilac);
            Box(g,new RectangleF(828,527,48,26),13,Magic?Gold:0x605d76,1);
            Ink.Ellipse(g,P(Magic?863:841,540),10,10,Magic?0x332940:Ivory);
        }
    }
}
