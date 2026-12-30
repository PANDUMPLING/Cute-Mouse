using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Collections.Generic;

namespace MoTuan {
    internal static class IconMaker {
        static Bitmap Render(int n) {
            using(var big=new Bitmap(n*4,n*4,PixelFormat.Format32bppPArgb)) {
                using(var g=Graphics.FromImage(big)) {
                    Ink.Setup(g);g.Clear(Color.Transparent);
                    g.ScaleTransform(n*4f/56,n*4f/56);g.TranslateTransform(28,32);
                    using(GraphicsPath shape=Kitten.Skull(0,0)){
                        Ink.Stroke(g,shape,0x312944,.96,4.48);
                        Ink.Stroke(g,shape,0xfff7e9,1,3.09);
                    }
                    Kitten.Portrait(g);
                }
                var result=new Bitmap(n,n,PixelFormat.Format32bppArgb);
                using(var small=Graphics.FromImage(result)){
                    Ink.Setup(small);small.CompositingQuality=CompositingQuality.HighQuality;
                    small.DrawImage(big,new Rectangle(0,0,n,n),0,0,big.Width,big.Height,GraphicsUnit.Pixel);
                }
                return result;
            }
        }
        // A classic BGRA DIB lets .NET Framework Icon.ToBitmap and Explorer
        // read small sizes alike. Only the 256px Explorer tile needs PNG.
        static byte[] Encode(Bitmap icon) {
            int n=icon.Width,pitch=((n+31)/32)*4;
            using(var s=new MemoryStream())
            using(var w=new BinaryWriter(s)){
                if(n==256)icon.Save(s,ImageFormat.Png);
                else{
                    w.Write(40);w.Write(n);w.Write(2*n);w.Write((ushort)1);w.Write((ushort)32);
                    w.Write(0);w.Write(4*n*n);w.Write(0);w.Write(0);w.Write(0);w.Write(0);
                    var mask=new byte[pitch*n];
                    for(int y=n-1;y>=0;y--)for(int x=0;x<n;x++){
                        Color p=icon.GetPixel(x,y);
                        w.Write(p.B);w.Write(p.G);w.Write(p.R);w.Write(p.A);
                        if(p.A==0)mask[(n-1-y)*pitch+x/8]|=(byte)(128>>(x%8));
                    }
                    w.Write(mask);
                }
                return s.ToArray();
            }
        }
        static readonly RectangleF[] Crops={
            new RectangleF(-61,-28,975,965),new RectangleF(-61,-28,975,965),
            new RectangleF(295,-22,656,652),new RectangleF(232,-16,572,566)
        };
        static Bitmap Portrait(int i) {
            using(var src=new Bitmap(Path.Combine("art",Looks.Sources[i]))){
                var a=Crops[i];var b=new Bitmap(304,304,PixelFormat.Format32bppPArgb);
                using(var h=Graphics.FromImage(b)){
                    Ink.Setup(h);h.DrawImage(src,new RectangleF(0,0,b.Width,b.Height),a,GraphicsUnit.Pixel);
                }
                // Feather just the cut edge, leaving ears and fine strands intact.
                var bits=b.LockBits(new Rectangle(0,0,304,304),ImageLockMode.ReadWrite,PixelFormat.Format32bppPArgb);
                try {
                    int[] row=new int[304];
                    for(int y=0;y<304;y++){
                        var ptr=IntPtr.Add(bits.Scan0,bits.Stride*y);
                        System.Runtime.InteropServices.Marshal.Copy(ptr,row,0,304);
                        for(int x=0;x<304;x++){
                            double alpha=(1-Ease.Glide(x,214,303))*Ease.Ramp(x,0,35);
                            if(alpha>.999)continue;
                            int v=row[x];
                            row[x]=((int)((v>>24&255)*alpha)<<24)|((int)((v>>16&255)*alpha)<<16)|
                                   ((int)((v>>8&255)*alpha)<<8)|(int)((v&255)*alpha);
                        }
                        System.Runtime.InteropServices.Marshal.Copy(row,0,ptr,304);
                    }
                }finally{b.UnlockBits(bits);}
                return b;
            }
        }
        static void Cards(string path) {
            using(var sheet=new Bitmap(4*304,304,PixelFormat.Format32bppPArgb)){
                using(var g=Graphics.FromImage(sheet))for(int i=0;i<4;i++){
                    using(var b=Portrait(i))Ink.Blit(g,b,i*304,0);
                }
                sheet.Save(path,ImageFormat.Png);
            }
        }
        internal static void Main(string[] args) {
            if(args.Length>=3)Cards(args[2]);
            int[] sizes={16,20,24,32,40,48,64,96,128,256};
            var images=new List<byte[]>();
            foreach(int n in sizes)using(var icon=Render(n)){
                images.Add(Encode(icon));
                if(n==128 && args.Length>1)icon.Save(args[1],ImageFormat.Png);
            }
            using(var writer=new BinaryWriter(File.Create(args[0]))){
                writer.Write((ushort)0);writer.Write((ushort)1);writer.Write((ushort)sizes.Length);
                int at=6+16*sizes.Length;
                for(int i=0;i<sizes.Length;i++){
                    int n=sizes[i];writer.Write((byte)n);writer.Write((byte)n);
                    writer.Write((ushort)0);writer.Write((ushort)1);writer.Write((ushort)32);
                    writer.Write(images[i].Length);writer.Write(at);at+=images[i].Length;
                }
                foreach(byte[] data in images)writer.Write(data);
            }
        }
    }
}
