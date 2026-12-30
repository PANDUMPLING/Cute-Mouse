using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace MoTuan {
    // Render the real selection panel with an independent clock and synthetic
    // button events. This never calls Desktop.Choose or writes preferences.
    internal static class StudioFilm {
        const int W=StudioView.Width,H=StudioView.Height,Fps=30,Frames=615;
        static readonly int[] At={21,45,72,126,240,270,381,492};
        static readonly Pick[] Steps={Pick.Pat,Pick.Stage,Pick.Nap,Pick.Moon,Pick.Black,Pick.Raven,Pick.Yue,Pick.Rouge};
        static void Gesture(StudioView panel,Graphics g,int frame,bool paint) {
            for(int i=0;i<Steps.Length;i++){
                int t=frame-At[i];
                if(t < -9 || t>13)continue;
                Pick hit=Steps[i];
                bool right=i==1;
                if(!paint){
                    panel.Hot=t<8?hit:Pick.None;
                    panel.Pressed=t>=-2 && t<1?hit:Pick.None;
                    if(t==0)panel.Select(hit,delegate{return true;},right);
                    return;
                }
                RectangleF r=StudioView.Areas[(int)hit];
                V p=hit==Pick.Stage?new V(351,359):new V(r.Right-15,r.Bottom-13);
                int tint=right?0x95e8ff:0xffda99;
                double alpha=Math.Min(1,Math.Min((t+9)/5.0,(13-t)/7.0));
                if(t>=0)Ink.Arc(g,p,7+1.65*t,7+1.65*t,0,360,tint,alpha*.9,2);
                Ink.Ellipse(g,p,6,6,0x231932,.94*alpha);
                Ink.Ellipse(g,p,4.5,4.5,0xfffcf4,alpha);
                Ink.Ellipse(g,p,3.1,3.1,tint,alpha);
                return;
            }
        }
        internal static void Write(string directory,string ffmpeg) {
            bool video=!string.IsNullOrEmpty(ffmpeg);
            using(var panel=new StudioView())
            using(var frame=new Bitmap(W,H,PixelFormat.Format32bppPArgb))
            using(var g=Graphics.FromImage(frame)){
                panel.Sync(Pet.Ragdoll,Dream.Cloud,true,false);
                byte[] pixels=new byte[4*W*H];
                var rect=new Rectangle(0,0,W,H);
                Ink.Setup(g);
                string path=Path.Combine(directory,"墨团 · 切换演示.mp4");
                string args="-hide_banner -loglevel error -y -f rawvideo -pixel_format bgra -video_size "+W+"x"+H+" -framerate "+Fps+
                    " -i pipe:0 -an -c:v libx264 -preset veryfast -crf 15 -pix_fmt yuv420p -movflags +faststart \""+path+"\"";
                using(var movie=video?Process.Start(new ProcessStartInfo(ffmpeg,args){
                    UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true}):null){
                    try{
                        for(int frameNo=0;frameNo<Frames;frameNo++){
                            if(frameNo>0)panel.Live.Advance(1.0/Fps);
                            Gesture(panel,g,frameNo,false);
                            if(frameNo==222 || frameNo==370 || frameNo==480 || frameNo==600){
                                Dream expected=frameNo==222?Dream.Cloud:frameNo==370?Dream.Raven:frameNo==480?Dream.Yue:Dream.Rouge;
                                if(panel.Dream!=expected || panel.Live.Pose.Shift<.999 || panel.Pet!=(frameNo==222?Pet.Ragdoll:Pet.Black))
                                    throw new InvalidDataException("Unexpected look at frame "+frameNo);
                            }
                            if(!video && frameNo!=9 && frameNo!=222)continue;
                            panel.Draw(g,1);
                            if(frameNo==9 || frameNo==222)
                                frame.Save(Path.Combine(directory,frameNo==9?"墨团 · 选择面板.png":"墨团 · 化形面板.png"),ImageFormat.Png);
                            if(!video)continue;
                            Gesture(panel,g,frameNo,true);
                            var bits=frame.LockBits(rect,ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
                            try{Marshal.Copy(bits.Scan0,pixels,0,pixels.Length);}finally{frame.UnlockBits(bits);}
                            movie.StandardInput.BaseStream.Write(pixels,0,pixels.Length);
                        }
                    }finally{
                        if(video){movie.StandardInput.Close();movie.WaitForExit();}
                    }
                    if(video && movie.ExitCode!=0)throw new InvalidDataException("Studio film encoder returned "+movie.ExitCode);
                }
            }
            Console.WriteLine("PASS Studio stills and all four scenes"+(video?", "+Frames+" frames at "+Fps+" fps":""));
        }
    }
}
