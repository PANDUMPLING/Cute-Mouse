using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace MoTuan {
    // A private animation clock and pointer. Never sends an input event or
    // advances the desktop pet while trying out a scene.
    internal enum PreviewMode { Awake, Doze, Transform }
    internal sealed class Showcase:IDisposable {
        static readonly Rectangle DesktopArea=new Rectangle(0,0,3000,2400);
        static readonly V Focus=new V(1200,1100);
        readonly Moonlight painter=new Moonlight();
        readonly Motion m=new Motion { AutoGirl=false };
        internal Motion Pose {get{return m;}}
        internal PreviewMode Mode {get;private set;}
        internal double Clock {get;private set;}
        internal int LastPaw {get;private set;}
        double untilDream,age;
        bool automatic;
        internal void Set(Pet pet,Dream dream,bool enabled,PreviewMode action) {
            m.Companion=pet;m.Scene=dream;automatic=enabled;
            painter.Choose(pet,dream);
            Play(action);
        }
        void Start(double time) {
            painter.Clear();m.Reset(0,Focus,DesktopArea,1);
            while(m.T<time)Tick(Math.Min(.05,time-m.T),0);
        }
        void Tick(double seconds,int hit){
            m.Step(m.T+seconds,Focus,DesktopArea,1,0,hit,0,false);
        }
        internal void Play(PreviewMode mode) {
            age=0;Mode=mode;LastPaw=0;
            switch(mode) {
                case PreviewMode.Transform:
                    Start(7.5);untilDream=.42;break;
                case PreviewMode.Doze:
                    Start(3.32);untilDream=double.PositiveInfinity;break;
                default:
                    Start(2.24);untilDream=automatic?4.35:double.PositiveInfinity;break;
            }
        }
        internal void Pat(int paw) {
            LastPaw=paw;age=0;Mode=PreviewMode.Awake;
            untilDream=automatic?7.35:double.PositiveInfinity;
            Tick(.004,paw);
        }
        internal void Advance(double elapsed) {
            while(elapsed>.000001) {
                double dt=Math.Min(.032,elapsed);elapsed-=dt;Clock+=dt;age+=dt;
                if(age>=untilDream && !m.Maiden){
                    m.Trick("moon",m.T);Mode=PreviewMode.Transform;
                }
                double speed=m.Maiden?1:Mode==PreviewMode.Doze?2.38:
                    (m.Idle>3.27 && m.Idle<6.53?1.36:1);
                Tick(dt*speed,0);
            }
        }
        internal void Draw(Graphics g,double dpi,double centerX,double centerY) {
            // Pull back before a transformation so the same physical pixel
            // scale is used for every frame of its composited transition.
            double approaching=double.IsInfinity(untilDream)?0:Ease.Glide(age,untilDream-.42,untilDream);
            double pull=m.Maiden?1:Math.Max(1-Ease.Glide(m.ReturnAge,.51,.87),approaching);
            double target=m.Airborne?1.05:1.408;
            if(!m.Maiden && m.ReturnAge>.55 && !double.IsInfinity(untilDream))painter.Warm(dpi*target);
            double zoom=Ease.Mix(2.23+.42*m.Loaf,target,pull);
            double floor=Ease.Mix(92-25*m.Loaf,m.Airborne?121:92,pull);
            double dx=Ease.Mix(-10*(1-m.Loaf),m.Airborne?0:-3,pull);
            var state=g.Save();
            g.TranslateTransform((float)(centerX+dx),(float)(centerY+floor));
            g.ScaleTransform((float)zoom,(float)zoom);
            painter.Draw(g,m,dpi*zoom);
            g.Restore(state);
        }
        public void Dispose(){painter.Dispose();}
    }
}
