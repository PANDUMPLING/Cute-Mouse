using System;
using System.IO;
using System.ComponentModel;
using System.Runtime.InteropServices;
public static class DotPointer {
    public static readonly int[] Sizes = new int[] {32,40,48,56,64,72,80,88,96};
    public static void Build(string name) {
        using(var w=new BinaryWriter(File.Open(name,FileMode.CreateNew,FileAccess.Write))) {
            w.Write((ushort)0); w.Write((ushort)2); w.Write((ushort)Sizes.Length);
            int pos=6+16*Sizes.Length;
            foreach(int n in Sizes) {
                int len=40+4*n*n+4*((n+31)/32)*n;
                w.Write((byte)n);w.Write((byte)n);w.Write((ushort)0);
                w.Write((ushort)(n/2));w.Write((ushort)(n/2));w.Write(len);w.Write(pos);
                pos+=len;
            }
            foreach(int n in Sizes) {
                int pitch=4*((n+31)/32);
                var mask=new byte[pitch*n]; double scale=n/32.0;
                w.Write(40);w.Write(n);w.Write(2*n);w.Write((ushort)1);w.Write((ushort)32);
                w.Write(0);w.Write(n*(4*n+pitch));w.Write(0);w.Write(0);w.Write(0);w.Write(0);
                double r=3.15*scale, R=4.3*scale;
                for(int y=n-1;y>=0;y--) for(int x=0;x<n;x++) {
                    int ink=0,edge=0;
                    if(Math.Abs(x-n/2)<=R+1 && Math.Abs(y-n/2)<=R+1) {
                        for(int a=0;a<16;a++) for(int b=0;b<16;b++) {
                            double dx=x-n/2+(a-7.5)/16.0,dy=y-n/2+(b-7.5)/16.0;
                            double rr=dx*dx+dy*dy;
                            if(rr<=r*r) ink++; else if(rr<=R*R) edge++;
                        }
                    }
                    int cnt=ink+edge;
                    byte gray=cnt==0?(byte)0:(byte)((ink*12+edge*255+cnt/2)/cnt);
                    byte alpha=(byte)((cnt*255+128)/256);
                    w.Write(gray);w.Write(gray);w.Write(gray);w.Write(alpha);
                    if(alpha==0)mask[(n-1-y)*pitch+x/8]|=(byte)(128>>(x%8));
                }
                w.Write(mask);
            }
            if(w.BaseStream.Position!=pos)throw new InvalidDataException("Cursor length mismatch");
        }
    }
    [StructLayout(LayoutKind.Sequential)] struct Info { public int type,x,y; public IntPtr mask,color; }
    [StructLayout(LayoutKind.Sequential)] struct BitmapInfo { public int type,width,height,pitch; public ushort planes,depth; public IntPtr bits; }
    [DllImport("user32.dll", CharSet=CharSet.Unicode, SetLastError=true)] static extern IntPtr LoadImage(IntPtr h,string f,uint type,int width,int height,uint flags);
    [DllImport("user32.dll", SetLastError=true)] static extern bool GetIconInfo(IntPtr c,out Info i);
    [DllImport("user32.dll", SetLastError=true)] static extern bool DestroyCursor(IntPtr c);
    [DllImport("gdi32.dll", SetLastError=true)] static extern bool DeleteObject(IntPtr c);
    [DllImport("gdi32.dll", EntryPoint="GetObjectW",SetLastError=true)] static extern int GetObjectInfo(IntPtr bitmap,int sz,out BitmapInfo b);
    [DllImport("user32.dll", EntryPoint="LoadCursorW")] static extern IntPtr LoadCursor(IntPtr h, IntPtr name);
    static string Describe(IntPtr c,int n=0) {
        Info i; BitmapInfo b;
        if(c==IntPtr.Zero || !GetIconInfo(c,out i))throw new Win32Exception(Marshal.GetLastWin32Error());
        try {
            if(i.color==IntPtr.Zero) return "Mono cursor hotspot "+i.x+","+i.y;
            if(GetObjectInfo(i.color,Marshal.SizeOf(typeof(BitmapInfo)),out b)==0)throw new Win32Exception(Marshal.GetLastWin32Error());
            if(n!=0 && (i.type!=0 || i.x!=n/2 || i.y!=n/2 || b.width!=n || b.height!=n || b.depth!=32))throw new InvalidDataException("Windows cursor dimensions or hotspot mismatch");
            return b.width+"x"+b.height+" "+b.depth+"bit hotspot "+i.x+","+i.y;
        } finally { if(i.color!=IntPtr.Zero)DeleteObject(i.color); if(i.mask!=IntPtr.Zero)DeleteObject(i.mask); }
    }
    public static string ReadNormalPointer(){return Describe(LoadCursor(IntPtr.Zero,(IntPtr)32512));}
    public static string Verify(string name,int n) {
        var c=LoadImage(IntPtr.Zero,name,2,n,n,0x10);
        try { return Describe(c,n); } finally { if(c!=IntPtr.Zero)DestroyCursor(c); }
    }
}
