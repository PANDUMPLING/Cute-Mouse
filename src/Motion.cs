using System;
using System.Drawing;
using System.Collections.Generic;

namespace MoTuan {
    internal struct V {
        internal double X,Y;
        internal V(double x, double y){ X=x;Y=y; }
        public static V operator +(V a,V b){return new V(a.X+b.X,a.Y+b.Y);}
        public static V operator -(V a,V b){return new V(a.X-b.X,a.Y-b.Y);}
        public static V operator -(V a){return new V(-a.X,-a.Y);}
        public static V operator *(V a,double k){return new V(a.X*k,a.Y*k);}
        public static V operator /(V a,double k){return a*(1/k);}
        public static implicit operator PointF(V p){return new PointF((float)p.X,(float)p.Y);}
        internal V Normal {get{return new V(-Y,X);}}
        internal double Length {get{return Math.Sqrt(X*X+Y*Y);}}
        internal V Unit {get{double d=Length;return d<.00001?new V(1,0):this/d;}}
        internal static double Dot(V a,V b){return a.X*b.X+a.Y*b.Y;}
        internal static double Cross(V a,V b){return a.X*b.Y-a.Y*b.X;}
        internal static V Lerp(V a,V b,double f){return a+(b-a)*f;}
        internal V Turn(double a){return new V(X*Math.Cos(a)-Y*Math.Sin(a),X*Math.Sin(a)+Y*Math.Cos(a));}
    }
    internal static class Ease {
        internal const double Pi=Math.PI, Tau=2*Math.PI;
        internal static double Limit(double x,double lo,double hi){return Math.Max(lo,Math.Min(hi,x));}
        internal static double Saturate(double x){return Limit(x,0,1);}
        internal static double Mix(double a,double b,double w){return a+(b-a)*w;}
        internal static double Smooth(double x){x=Saturate(x);return x*x*(3-2*x);}
        internal static double Ramp(double x,double a,double b){return Smooth((x-a)/(b-a));}
        internal static double Pulse(double x,double a,double b,double c,double d){return Ramp(x,a,b)*(1-Ramp(x,c,d));}
        // Minimum jerk interpolation joins a still pose with zero velocity and acceleration.
        internal static double Glide(double x,double a,double b) {
            double u=Saturate((x-a)/(b-a));return u*u*u*(10+u*(6*u-15));
        }
        internal static double Damp(double rate,double dt){return 1-Math.Exp(-rate*dt);}
        internal static double Angle(double x){return Math.Atan2(Math.Sin(x),Math.Cos(x));}
        internal static double Wave(double seconds,double period){return seconds-period*Math.Floor(seconds/period);}
    }

    // Only the recent pointer path is held, in memory, for 1.65 seconds.
    internal sealed class Gestures {
        struct Mark {internal V P;internal double T;internal Mark(V p,double t){P=p;T=t;}}
        readonly List<Mark> path=new List<Mark>(100);
        double next;
        internal void Reset(){path.Clear();next=0;}
        internal void Silence(double t){path.Clear();next=t;}
        internal void Expire(double t){while(path.Count>0 && path[0].T<t-1.65)path.RemoveAt(0);}
        internal int Push(double t,V p,double scale) {
            if(t<next)return 0;
            Expire(t);
            if(path.Count>0 && (p-path[path.Count-1].P).Length<4*scale)return 0;
            path.Add(new Mark(p,t));
            if(path.Count>110)path.RemoveAt(0);
            if(path.Count<7)return 0;
            // A closed stroke that winds once around its own centre summons the moon.
            double left=p.X,right=p.X,top=p.Y,bottom=p.Y,dist=0;
            int turns=0; V lastAxis=new V(),extreme=p;
            for(int i=path.Count-2;i>=0;--i) {
                V b=path[i].P; double age=t-path[i].T;
                left=Math.Min(left,b.X);right=Math.Max(right,b.X);
                top=Math.Min(top,b.Y);bottom=Math.Max(bottom,b.Y);dist+=(b-path[i+1].P).Length;
                V seg=b-extreme;
                if(age<.96 && seg.Length>=25*scale) {
                    if(V.Dot(lastAxis,seg.Unit)<-.73)turns++;
                    lastAxis=seg.Unit;extreme=b;
                }
                double w=right-left,h=bottom-top,dim=Math.Max(w,h);
                if(age<.24 || path.Count-i<10 || Math.Min(w,h)<54*scale ||
                    Math.Min(w,h)<.50*dim || (p-b).Length>.29*dim || dist>4.8*dim)continue;
                V centre=new V((left+right)/2,(top+bottom)/2);
                V prev=b-centre;
                double winding=0,total=0,minR=dim;
                for(int j=i+1;j<path.Count;++j) {
                    V v=path[j].P-centre;
                    minR=Math.Min(minR,v.Length);
                    double a=Math.Atan2(V.Cross(prev,v),V.Dot(prev,v));
                    winding+=a;total+=Math.Abs(a);prev=v;
                }
                if(minR>.15*dim && Math.Abs(winding)>5.48 && Math.Abs(winding)>.79*total) {
                    Silence(t+2.9);return 1;
                }
            }
            if(turns>=3 && dist>205*scale) { Silence(t+2.25);return 2; }
            return 0;
        }
    }

    internal sealed class Motion {
        internal Pet Companion;
        internal Dream Scene;
        internal bool Airborne {get{return Looks.Airborne(Scene);}}
        internal double T,Dt,Idle,Yaw=-.92,Face=-.55,Speed,Stride,Run,Sit=1,Loaf,Sleep,Wake;
        internal readonly Pounce Tap=new Pounce();
        internal double Pat {get{return Tap.Pose.Weight;}}
        internal int Paw {get{return Tap.Paw;}}
        internal double Roll,RollAngle,Dizzy,Cuddle,Play,Shift,MagicAge,ReturnAge=20,PlayAge=20;
        internal V Pos,Pointer,Relative,Hand,Head=new V(-7,-60);
        internal double Scale=1,Light=1;
        internal int Side=1;
        internal bool AutoGirl=true,Quiet,TextZone,ActiveDrag;
        internal bool Sparkles {get{return !Quiet;}}
        internal const double Delay=10;
        internal int Tolerance=6;
        internal bool Maiden {get{return transformed;}}
        internal int StageSide {get{return magicOffset<0?-1:1;}}
        internal double LeavePhase {get;private set;}
        internal V Launch,LeaveSpot;
        // Time measured from the beginning of the dream, shared with the renderer.
        internal const double Bloom=2.14;
        internal static double Growth(double t){return Ease.Glide(t,.18,Bloom);}
        internal double Pillow {get{return Ease.Ramp(Sleep,.34,.96);}}
        internal bool NeedWide {get{return transformed || ReturnAge<.58 || Play>.001 || PlayAge<3 || (Tap.Wide && !Quiet);}}
        readonly Gestures gestures=new Gestures();
        V velocity,travel,restAnchor;
        double lastInput,strokeAt=-50,strokeLen,headSince=-1,rollAt=-50;
        double dizzyAt=-50,wakeAt=-50,playAt=-50,changeAt=-50,revertAt=-50;
        double sideVote,rollTime=.68,magicOffset,followLift,zoom;
        bool transformed,ready;
        int rollSign=1,lastButtons;
        Rectangle bounds;
        // Distances in the same drawing coordinates as the pet, including
        // monitors to the left of the primary screen and per-monitor scaling.
        internal double Room(int side) {
            return (side>0?Pos.X-bounds.Left:bounds.Right-Pos.X)/Scale;
        }
        internal double FloorRoom {get{return (bounds.Bottom-Pos.Y)/Scale;}}
        internal static double Fit(Rectangle screen,double size) {
            return Math.Min(size,Math.Min(screen.Height/328.0,screen.Width/328.0));
        }
        internal void Reset(double t,V point,Rectangle screen,double size) {
            size=Fit(screen,size);
            T=t;Scale=size;Pointer=restAnchor=point;bounds=screen;Light=1;Dt=.016;
            Head=new V(-7,-60);MagicAge=-1;ReturnAge=PlayAge=20;Tap.Reset();Roll=RollAngle=Dizzy=Cuddle=0;
            LeavePhase=0;magicOffset=1;Launch=LeaveSpot=point;
            Side=point.X>screen.Right-156*size?-1:1;
            Pos=Clamp(point+new V(Side*31,-5)*size,false);
            velocity=travel=new V();Idle=0;lastInput=t;ready=true;
            Yaw=-.92*Side;Face=-.55*Side;Run=Speed=Loaf=Sleep=Wake=Shift=Play=0;
            Sit=1;headSince=-1;strokeLen=0;lastButtons=0;transformed=false;zoom=0;sideVote=followLift=0;
            strokeAt=rollAt=dizzyAt=wakeAt=playAt=changeAt=revertAt=-50;
            gestures.Reset();Relative=(point-Pos)/Scale;
        }
        V Clamp(V p,bool big) {
            bool tall=big && transformed && Airborne;
            double x=Scale*(tall?159:big?146:58),up=Scale*(tall?277:big?176:106),down=Scale*(tall?49:big?42:22);
            x=Math.Min(x,bounds.Width*.45);
            if(up+down>bounds.Height)up=bounds.Height-down;
            return new V(Ease.Limit(p.X,bounds.Left+x,bounds.Right-x),
                         Ease.Limit(p.Y,bounds.Top+up,bounds.Bottom-down));
        }
        void BeginMagic(double t) {
            if(transformed)return;
            // The original stop point stays fixed across a manual or automatic change.
            // Sampling a new centre here would turn a normal ±4px wobble into 8px.
            transformed=true;changeAt=t;magicOffset=Side;strokeAt=rollAt=dizzyAt=playAt=-50;Tap.Reset();
            Launch=Pos;
            // Keep the sleeping cat's orientation. Room near an edge is made
            // by the expanding bed, never by flipping the face mid-animation.
            gestures.Silence(t+.5);
        }
        void EndMagic(double t) {
            if(!transformed)return;
            LeavePhase=Math.Max(0,t-changeAt);LeaveSpot=Pos;
            transformed=false;revertAt=t;
            gestures.Silence(t+.45);lastInput=t;wakeAt=-50;
        }
        internal void Trick(string id,double t) {
            if(id=="moon"){BeginMagic(t);return;}
            EndMagic(t);lastInput=t;restAnchor=Pointer;Tap.Reset();
            if(id=="love"){strokeAt=t;playAt=dizzyAt=rollAt=-50;}
            if(id=="star"){playAt=t;strokeAt=dizzyAt=rollAt=-50;}
            if(id=="spin"){dizzyAt=t;strokeAt=playAt=rollAt=-50;}
            if(id=="roll"){rollAt=t;rollTime=.69;rollSign=1;dizzyAt=playAt=-50;}
        }
        internal bool OutsideRest(V point) {
            V delta=point-restAnchor;
            return V.Dot(delta,delta)>Tolerance*Tolerance;
        }
        internal void Step(double t,V point,Rectangle screen,double size,int down,int click,int wheel,bool precise) {
            size=Fit(screen,size);
            if(!ready || t<T || t-T>1.5 || bounds!=screen ||
                Math.Abs(size-Scale)>.015)Reset(t,point,screen,size);
            double dt=Ease.Limit(t-T,.001,.065);Dt=dt;T=t;
            V dp=(point-Pointer)/Scale;double ds=dp.Length;
            bool moved=ds>.05, pressed=click!=0 || wheel!=0 || down!=0;
            // Use displacement from a fixed physical point, never path length or
            // per-frame distance. Jitter cancels out and slow deliberate travel wins.
            bool action=pressed || OutsideRest(point) || down!=lastButtons;
            if(action) {
                restAnchor=point;
                if(transformed)EndMagic(t);
                else if(Idle>5.5 && !pressed && ds<48)wakeAt=t;
                lastInput=t;
            }
            if(pressed || ds>55)wakeAt=-50;
            Pointer=point;Idle=t-lastInput;TextZone=precise;ActiveDrag=down!=0;
            if(!transformed && AutoGirl && Idle>=Delay)BeginMagic(t);
            MagicAge=transformed?t-changeAt:-1;
            ReturnAge=t-revertAt;
            Shift=transformed?Ease.Glide(MagicAge,.62,1.89):0;
            V here=(point-Pos)/Scale;
            double gap=(here-Head).Length;
            gestures.Expire(t);
            if(!transformed && !Quiet && down==0 && click==0 && wheel==0 && moved && action && headSince<0) {
                int gesture=gestures.Push(t,point,Scale);
                if(gesture==1 && Sparkles)Trick("star",t);
                else if(gesture==2)Trick("spin",t);
            } else if(pressed)gestures.Reset();
            // A click waking a dream waits for the cat to emerge from
            // the light. The input itself always goes straight to Windows.
            double emerge=revertAt+.302*Ease.Ramp(LeavePhase,.16,1.03);
            int hit=click|(down&~lastButtons);
            if(hit!=0)playAt=dizzyAt=rollAt=strokeAt=-50;
            Tap.Step(t,down,hit,emerge);
            if(wheel!=0 && !Quiet && click==0 && down==0) {
                Tap.Reset();
                if(t-rollAt>rollTime-.15 || rollSign!=Math.Sign(wheel)) {
                    rollAt=t;rollTime=.66;rollSign=Math.Sign(wheel);
                }
                playAt=dizzyAt=strokeAt=-50;
            }
            lastButtons=down;
            bool approaching=Idle<1.8 && !pressed && !transformed && !Quiet && t-playAt>3 && t-rollAt>rollTime && t-dizzyAt>2.2 && ReturnAge>.48;
            if(approaching && gap<28 && (Speed<300 || headSince>=0) && (here.Y< -7 || headSince>=0)) {
                if(headSince<0){headSince=t;strokeLen=0;}
                else strokeLen+=Math.Min(15,ds);
                if(((t-headSince>.08 && strokeLen>13) || (t-headSince>.38 && strokeLen>1)) && t-strokeAt>1.18) {
                    strokeAt=t;strokeLen=0;
                }
            } else if(Idle>=1.8 || gap>33 || pressed || transformed || Quiet) {headSince=-1;strokeLen=0;}
            if(here.Length>185){strokeAt=-50;dizzyAt=-50;if(here.Length>340)playAt=-50;}
            if(Quiet){playAt=dizzyAt=rollAt=strokeAt=-50;}
            double rolling=(t-rollAt)/rollTime;
            Roll=Ease.Pulse(rolling,0,.17,.79,1);
            RollAngle=Ease.Smooth(rolling)*Ease.Tau*-rollSign;
            Dizzy=Ease.Pulse(t-dizzyAt,0,.31,1.68,2.19);
            Cuddle=Ease.Pulse(t-strokeAt,0,.20,1.20,1.55);
            PlayAge=t-playAt;Play=Ease.Pulse(PlayAge,0,.46,2.26,2.90);
            Wake=Ease.Pulse(t-wakeAt,0,.25,.74,1.2);
            double relax=Ease.Ramp(Idle,.95,1.65);
            if(!moved && Sit>.91 && !pressed)relax=1;
            double rest=Ease.Glide(Idle,3.35,4.74);
            double asleep=Ease.Glide(Idle,5.12,6.45);
            if(Play>0 || pressed || Dizzy>.05 || Roll>.05 || Cuddle>.05) rest=asleep=0;
            if(transformed) {
                relax=1;
                // The tray action may begin with a wide-awake kitten.
                rest=Math.Max(rest,Ease.Glide(MagicAge,0,.54));
                asleep=Math.Max(asleep,Ease.Glide(MagicAge,.15,.63));
            }
            Sit+=((relax*(1-Wake)*(1-Pat)*(1-Cuddle)*(1-Play))-Sit)*Ease.Damp(10,dt);
            Loaf+=(rest-Loaf)*Ease.Damp(transformed?19:12,dt);
            Sleep+=(asleep-Sleep)*Ease.Damp(transformed?18:12,dt);
            travel=V.Lerp(travel,dp*((1-Ease.Ramp(Idle,1,2))/dt),Ease.Damp(16,dt));
            sideVote=Ease.Limit(sideVote*Math.Exp(-dt*3.6)+dp.X,-75,75);
            if(!transformed && (action || Idle<.8)) {
                if(sideVote>20)Side=-1;else if(sideVote<-20)Side=1;
                if(point.X<screen.Left+156*size)Side=1;
                else if(point.X>screen.Right-156*size)Side=-1;
            }
            // An I-beam flickering under a stationary pointer cannot make a
            // sleeping pet change position or restart its dozing animation.
            double editing=precise?1-Ease.Glide(Idle,1.36,3.28):0;
            double lead=31+27*editing+25*Dizzy+13*Roll+6*Play;
            if(!transformed && Idle>2)travel=new V();
            double wantedLift=Ease.Limit(travel.Y*.06,-42,24);
            followLift+=(wantedLift-followLift)*Ease.Damp(12,dt);
            double dist=Ease.Limit(lead+Math.Abs(travel.X)*.013,lead,66);
            V focus=V.Lerp(point,restAnchor,Ease.Ramp(Idle,1,2));
            V goal=focus+new V(Side*(dist+11*Loaf),-5-followLift)*Scale;
            if(focus.Y<screen.Top+(97+19*editing)*Scale && !transformed)
                goal.Y=focus.Y+107*Scale;
            if(transformed && Airborne) {
                double horizontal=Ease.Limit((screen.Width/size-302)*.5,64,126);
                V desired=restAnchor+new V(horizontal*magicOffset,-8)*size;
                V clear=V.Lerp(Launch,Clamp(Launch,true),Ease.Glide(MagicAge,.025,.55));
                goal=V.Lerp(clear,Clamp(desired,true),Ease.Glide(MagicAge,.245,1.13));
            } else if(transformed) {
                // Preserve the ground line. The small correction in x follows
                // the increasing distance from the pillow to the body centre.
                double room=Ease.Glide(MagicAge,0,.86);
                V staged=V.Lerp(Launch,Clamp(Launch,true),room);
                V desired=Launch+new V(62*magicOffset,-7)*size;
                goal=V.Lerp(staged,Clamp(desired,true),Growth(MagicAge));
            } else {
                goal=Clamp(goal,Play>.05);
                if(approaching && (headSince>=0 || Cuddle>.4) && here.Length<114) {
                    goal=Pos;velocity=new V();
                }
                if(Dizzy>.8 && here.Length>52 && here.Length<105)goal=Pos;
            }
            if(Wake>.02 && here.Length>82)wakeAt=-50;
            // Keep the dream pinned to its last displayed position while the
            // light gathers. The spring takes over once the cat is distinct.
            double hold=.19*Ease.Ramp(LeavePhase,.18,1.12);
            if(ReturnAge<=hold){
                Pos=goal=LeaveSpot;velocity=new V();
            }
            if((goal-Pos).Length>Math.Max(2200,screen.Width*1.2)) {Pos=goal;velocity=new V();}
            V before=Pos;
            // Analytic, critically damped spring. Its travel is independent of paint rate.
            double k=pressed?32:Quiet?21:16;
            if(ReturnAge<hold+.14 && LeavePhase>.14)
                k=Ease.Mix(.2,pressed?34:25,Ease.Glide(ReturnAge,hold,hold+.14));
            if(Play>.05)k=19;
            V error=Pos-goal,c=velocity+error*k;double f=Math.Exp(-k*dt);
            Pos=goal+(error+c*dt)*f;velocity=(velocity-c*(k*dt))*f;
            if(transformed || ((Pos-goal).Length<.09 && velocity.Length<2)){Pos=goal;velocity=new V();}
            V step=(Pos-before)/size;
            Speed=step.Length/dt;
            Stride=(Stride+Math.Min(13.2,step.Length)*.153)%Ease.Tau;
            double running=Ease.Ramp(Speed,9,150)*(1-Play)*(1-Roll)*(1-Dizzy)*(1-Cuddle);
            if(transformed || ReturnAge<.18)running=0;
            Run+=(running-Run)*Ease.Damp(15,dt);
            Relative=(point-Pos)/size;
            V chase=step.Length>.08?step:Relative;
            double walkAngle=Math.Atan2(chase.X,chase.Y*1.12);
            double look=-Side*.93;
            double motionTurn=Ease.Ramp(Speed,20,165)*(1-Dizzy)*(1-Cuddle)*(1-Play)*(1-Wake);
            if(transformed)motionTurn=0;
            double turn=look+Ease.Angle(walkAngle-look)*motionTurn;
            double toward=Ease.Limit(Math.Atan2(Relative.X,Math.Max(14,Relative.Y+25)),-1.31,1.31);
            double headTurn=toward*.76;
            if(Play>0)headTurn=Ease.Mix(headTurn,.68,Play);
            headTurn+=Ease.Angle(walkAngle-headTurn)*motionTurn;
            Yaw=Ease.Angle(Yaw+Ease.Angle(turn-Yaw)*Ease.Damp(13,dt));
            Face=Ease.Angle(Face+Ease.Angle(headTurn-Face)*Ease.Damp(20,dt));
            zoom+=(Ease.Limit(Speed/1100,0,1)-zoom)*Ease.Damp(11,dt);
            // Keep the content readable throughout rest, sleep and transformation.
            double alpha=TextZone ? (ActiveDrag ? .12 : .49) : 1;
            Light+=(alpha-Light)*Ease.Damp(15,dt);
        }
        internal double Dash {get{return Quiet || !Sparkles || Maiden || ReturnAge<.4?0:zoom;}}
        internal double LoveAge {get{return T-strokeAt;}}
        internal double FaintAge {get{return T-dizzyAt;}}
        internal double Leap {get{return PlayAge<.64?Math.Sin(Ease.Pi*Ease.Saturate(PlayAge/.64))*34:0;}}
    }
}
