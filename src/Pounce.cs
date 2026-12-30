using System;

namespace MoTuan {
    // Wind and Reach are weights of two different poses. Keeping the two
    // forelegs independent lets one recover as the opposite paw swings up.
    internal struct Beat {
        internal double HighNear,HighFar,OutNear,OutFar;
        internal double Wind,Reach,Crush,Spring,Flick,Shut,Follow,Power;
        internal double Weight {get{return Wind+Reach;}}
        internal double High(bool near){return near?HighNear:HighFar;}
        internal double Out(bool near){return near?OutNear:OutFar;}
        internal void From(Beat last,double f) {
            HighNear=Ease.Mix(last.HighNear,HighNear,f);HighFar=Ease.Mix(last.HighFar,HighFar,f);
            OutNear=Ease.Mix(last.OutNear,OutNear,f);OutFar=Ease.Mix(last.OutFar,OutFar,f);
            Wind=Ease.Mix(last.Wind,Wind,f);Reach=Ease.Mix(last.Reach,Reach,f);
            Crush=Ease.Mix(last.Crush,Crush,f);Spring=Ease.Mix(last.Spring,Spring,f);
            Flick=Ease.Mix(last.Flick,Flick,f);Shut=Ease.Mix(last.Shut,Shut,f);
            Follow=Ease.Mix(last.Follow,Follow,f);Power=Ease.Mix(last.Power,Power,f);
        }
    }
    internal sealed class Pounce {
        internal Beat Pose;
        internal int Paw=1;
        internal double Age=20,Phase=2;
        internal int Number;
        internal bool Live {get{return key!=0;}}
        // The wide surface leaves room for the longest rays on a heavy hit.
        internal bool Wide {get{return Live && Age<.49;}}
        int key,next;
        double began,windup,released,lastTap=-20;
        bool rapid;
        Beat prior;
        internal void Reset() {
            key=next=0;Age=20;Phase=2;Paw=1;lastTap=-20;
            prior=Pose=new Beat();
        }
        void Begin(double t,int button,double earliest) {
            key=button;next=0;prior=Pose;
            Paw=(key&4)!=0 || (key&3)==3?0:(key&1)!=0?1:-1;
            rapid=t-lastTap<.315;
            lastTap=t;
            began=Math.Max(t,earliest);
            windup=(Paw<0?.141:Paw>0?.107:.124)*(rapid?.66:1);
            released=double.PositiveInfinity;
            Number++;
        }
        internal void Step(double t,int down,int hit,double earliest) {
            // A polled down edge and its raw event can straddle one timer
            // tick. A genuine quick second tap is buffered through contact,
            // never allowed to cancel an already descending paw.
            if(hit!=0 && !(hit==key && t-lastTap<.029)){
                if(!Live || t<began || (Age>=0 && t>=began+windup+.026))Begin(t,hit,earliest);
                else next=hit;
            }
            if(!Live)return;
            if(next!=0 && t>=began+windup+.026 && Age>=0)Begin(t,next,earliest);
            if((down&key)==0 && double.IsInfinity(released))released=t;
            double time=t-began;
            Phase=time/windup;Age=time-windup;
            double hold=rapid?.055:.075;
            double back=t-Math.Max(began+windup+hold,released);
            double recovery=Paw<0?.291:.245;
            if(back>=recovery && Age>.49) {
                Pose=new Beat();key=0;return;
            }
            // Fast rise, a readable apex, then an accelerating downstroke.
            // Hold the landing briefly, with separate clocks for the spring
            // of the shoulders, tip of the tail and release of the button.
            double up=Ease.Ramp(Phase,0,.51),s=Ease.Saturate((Phase-.57)/.43);
            double fall=s*s*(1.38-.38*s);
            double wind=up*(1-fall),reach=fall*(1-Ease.Glide(back,0,recovery));
            double weight=wind+reach;
            double power=Paw<0?1.22:Paw==0?1.12:1;
            double spring=Ease.Pulse(Age,.044,.134,.14,.247);
            double follow=Ease.Ramp(Age,.18,.30);
            Pose=new Beat {
                HighNear=Paw>=0?wind:0,HighFar=Paw<=0?wind:0,
                OutNear=Paw>=0?reach:0,OutFar=Paw<=0?reach:0,
                Wind=wind,Reach=reach,Power=power,
                Crush=power*Ease.Pulse(Age,-.024,.013,.048,.123),
                Spring=power*spring,
                Flick=power*Ease.Pulse(Age,-.009,.058,.065,.207),
                Shut=Ease.Pulse(Age,-.016,.007,.045,.098),
                Follow=follow*weight
            };
            if(prior.Weight>0 || prior.Flick>0)Pose.From(prior,Ease.Ramp(Phase,0,.47));
        }
    }
}
