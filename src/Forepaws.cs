using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace MoTuan {
    internal sealed partial class Kitten {
        Beat beat;
        internal V StrikePoint,HighPoint;
        V landing;
        internal V NearFoot {get{return feet[near[0]?0:1];}}
        internal V FarFoot {get{return feet[near[0]?1:0];}}
        void PushOff() {
            double cock=beat.Wind*beat.Power,down=beat.Crush,up=beat.Spring;
            hip+=P(side*(2.74*cock-2.53*down),2.8*cock-3.6*down+1.87*up);
            chest+=P(side*(6.16*cock-5.8*down+2.15*up),-7.28*cock+7.43*down-6.21*up);
            head+=P(side*(7.2*cock-4.75*down+4.12*up),-11.38*cock+10.11*down-8.45*up);
            tilt+=side*(.18*cock-.15*down+.121*up);
            ear+=-1.37*cock+4.32*beat.Flick-1.44*up;
            scaleY*=1+.048*cock-.157*down+.071*up;
            faceScale*=1+.063*down-.023*up;
        }
        void Strike(Motion m,int i,ref V foot,ref V root) {
            bool close=near[i];
            double lift=beat.High(close),outward=beat.Out(close),amount=lift+outward;
            // Keep the supporting foot planted under the chest. Both paws
            // have distinct lanes when landing together on a middle click.
            double brace=(pat-amount)*(1-beat.Follow);
            foot=V.Lerp(foot,P(-side*(close?3.8:8.3),close?.23:-4.55),brace);
            if(amount<.00001)return;
            double dual=Math.Min(beat.HighNear+beat.OutNear,beat.HighFar+beat.OutFar);
            double lane=(close?1:-1)*dual;
            double room=m.Room(side);
            double heightX=Math.Min((close?30.5:37.5)-lane*11.4,room-16);
            V crown=P(-side*heightX,(close?-41.5:-55)+lane*5);
            // A tucked elbow opens into a shallow outward arc. Never stretch
            // a leg all the way across a monitor when the mouse outruns us.
            double forward=Ease.Limit(-side*m.Relative.X,28,Math.Min(49,room-17-7.4*dual));
            double floor=Ease.Limit(m.Relative.Y,-3,9);
            V stop=P(side*(4.5-forward+lane*7.4),floor-7.9+lane*1.7);
            V to=m.Relative-root;
            V follow=root+to.Unit*Ease.Limit(to.Length-10,8,38)+P(side*lane*6,0);
            V target=V.Lerp(stop,follow,beat.Follow);
            double sweep=4*lift*outward;
            foot=foot*(1-amount)+crown*lift+target*outward;
            foot+=P(-side*(close?6.7:9.15),1.1)*sweep;
            foot+=P(side*(close?1.55:2.6),-8.3)*(beat.Spring*outward);
            foot=Within(foot,side,room-12.75);
            root+=P(-side*3.1,1.46)*lift;
            if((m.Paw==1)==close || m.Paw==0 && !close) {
                HighPoint=crown;StrikePoint=foot;landing=stop;
            }
        }
        // Show the pads at the top of the arc. The toes turn under and
        // the white mitten spreads on contact, then rounds out again.
        void Mitten(Graphics g,int i) {
            bool close=near[i];
            double high=beat.High(close),reach=beat.Out(close);
            double a=Ease.Ramp(high+reach,.024,.78);
            if(a<.005)return;
            double open=Ease.Ramp(high,.06,.68);
            V centre=feet[i];
            double squash=beat.Crush*reach;
            double rx=5.63+3.64*high+1.3*reach+2.54*squash;
            double ry=5.64+3.68*high+.77*reach-1.23*squash;
            var save=g.Save();
            g.TranslateTransform((float)centre.X,(float)centre.Y);
            g.RotateTransform((float)(side*(-25+14*(close?1:-1))*high));
            using(var p=Ink.Oval(P(0,0),rx,ry)){
                Ink.Stroke(g,p,Milk,.89*a,2.76);
                Ink.Stroke(g,p,Line,.92*a,1.75);
                Wash(g,p,P(0,-ry-.1),P(0,ry+.12),black?0x3d3555:Milk,black?0x1f1a33:close?0xfff3eb:0xf3effb,a);
            }
            if(open>.001){
                double k=rx/9.27;
                var s=g.Save();g.ScaleTransform((float)k,(float)k);
                using(var pad=new GraphicsPath()){
                    pad.AddBezier(-4.6f,2.96f,-4.6f,1.78f,-2.49f,-1.68f,0f,-1.68f);
                    pad.AddBezier(0f,-1.68f,2.28f,-1.68f,4.6f,1.52f,4.6f,2.96f);
                    pad.AddBezier(4.6f,2.96f,4.6f,6.32f,1.42f,4.73f,0f,4.73f);
                    pad.AddBezier(0f,4.73f,-1.33f,4.73f,-4.6f,6.29f,-4.6f,2.96f);
                    Ink.Stroke(g,pad,0xbd6283,.84*open,.97);
                    Wash(g,pad,P(0,-2),P(0,5.24),0xffadb1,0xf488a0,open);
                }
                for(int j=-1;j<=1;j++){
                    V toe=P(j*4.86,-5.27+1.76*Math.Abs(j));
                    Ink.Ellipse(g,toe,1.92,2.25,0xcf7193,open);
                    Ink.Ellipse(g,toe-P(0,.12),1.62,1.89,0xffa9b6,open);
                    Ink.Ellipse(g,toe-P(.4,.8),.61,.46,Milk,.87*open);
                }
                Ink.Ellipse(g,P(-1.25,.2),.92,.49,Milk,.61*open);
                g.Restore(s);
            }
            for(int j=-1;j<=1;j+=2) {
                V p=P(j*rx*.32,ry*.98);
                Ink.Curve(g,p,p+P(j*.09,-.53),p+P(j*.11,-1.9),p+P(j*.44,-2.29),
                    black?Lilac:Blue,.71*(1-open)*a,1.01);
            }
            g.Restore(save);
        }
    }
}
