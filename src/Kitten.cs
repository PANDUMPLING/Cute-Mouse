using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace MoTuan {
    // Body landmarks are projected into screen space first. Pairing opposite
    // feet keeps a diagonal trot even when the pointer reverses direction.
    internal sealed partial class Kitten {
        const int Gold=0xffce72;
        internal V TailTip,LastHead;
        V head,chest,hip,dir,across,wrist,fore;
        readonly V[] feet=new V[4],tops=new V[4];
        readonly bool[] near=new bool[4];
        int side,tailSide;
        double yaw,turn,tilt,scaleY,clock,roll,diz,rest,loaf,walk,pat,love,stretch,match;
        double reach,bound,crouch,whirl;
        double faceScale=1,ear,breath,asleep,pillow,dream;
        V Project(double f,double lateral,double high) {
            return dir*f+across*lateral+new V(0,-high);
        }
        static V P(double x,double y){return new V(x,y);}
        static double Sin(double x){return Math.Sin(x);}
        static double Cos(double x){return Math.Cos(x);}
        void Solve(Motion m) {
            black=m.Companion==Pet.Black;
            clock=m.T;walk=m.Run;rest=m.Sit;loaf=m.Loaf;pat=m.Pat;
            beat=m.Tap.Pose;
            double lean=Ease.Saturate(pat-beat.Follow);
            walk*=1-.87*lean;loaf*=1-lean;
            stretch=m.Wake;match=m.Play;love=m.Cuddle;roll=m.Roll;diz=m.Dizzy;side=m.Side;
            yaw=m.Yaw;asleep=m.Sleep*(1-lean);pillow=m.Pillow*(1-lean);
            yaw+=Ease.Angle(-side*.93-yaw)*lean;
            turn=Ease.Angle(m.Face+.37*Sin(-m.Face)*(1-walk));
            turn-=.299*Sin(turn)*Ease.Ramp(Math.Abs(turn),.31,1.22)*walk;
            turn=Ease.Mix(turn,-side*.085,loaf);
            turn+=Ease.Angle(-side*(.39+.11*beat.Reach)-turn)*lean;
            reach=bound=crouch=whirl=0;
            if(m.Airborne && m.Maiden) {
                double u=m.MagicAge;
                crouch=Ease.Pulse(u,.02,.18,.215,.39);
                bound=Ease.Glide(u,.25,.94);
                reach=Ease.Pulse(u,.21,.54,.91,1.28);
                whirl=Ease.Glide(u,.375,.917);
                int k=m.StageSide;
                // Lift the eyes first, then drive the turn through shoulders and hips.
                double torsion=Ease.Glide(u,.405,.935);
                yaw=Ease.Angle(Ease.Mix(yaw,-.48*k,Ease.Ramp(u,.11,.39))+k*Ease.Tau*torsion);
                turn=Ease.Angle(Ease.Mix(turn,-.24*k,Ease.Ramp(u,.015,.25))+k*Ease.Tau*whirl);
                asleep*=1-Ease.Ramp(u,.015,.16);pillow*=1-Ease.Ramp(u,.065,.28);
                loaf*=1-Ease.Ramp(u,.088,.35);
                rest*=1-Ease.Ramp(u,.21,.44);
            }
            double fwd=Sin(yaw),depth=Cos(yaw),cycle=m.Stride;
            dir=P(fwd,.42*depth);across=P(depth,-.4*fwd);
            breath=Sin(clock*2.22)*(.88-.6*walk);
            double hop=walk*(1.4-2.15*Cos(2*cycle));
            double swing=Sin(clock*11)*love;
            double rump=Ease.Mix(26.8,16.1,rest)+hop+stretch*4+breath*.36;
            double neck=Ease.Mix(28,35,rest)+hop+breath-beat.Reach*4-stretch*12+love*1.3;
            hip=Project(Ease.Mix(-15,-9,rest),0,rump);
            chest=Project(Ease.Mix(12,5,rest),swing,neck);
            head=Project(Ease.Mix(23,9,rest),swing*1.6,
                Ease.Mix(42,54,rest)+hop+breath-4*beat.Reach-17*stretch+2*love);
            // Hips settle first. The chin then comes to rest on the paws.
            double sink=Ease.Smooth(loaf);
            hip=V.Lerp(hip,P(side*14.2,-17.9+breath*.46),Ease.Ramp(loaf,0,.86));
            chest=V.Lerp(chest,P(-side*3,-16.9+breath*.62),sink);
            head=V.Lerp(head,P(-side*(15-.9*pillow),-24.2+breath*.35+3.1*asleep-2.77*pillow),Ease.Ramp(loaf,.095,1));
            hip=V.Lerp(hip,P(8,-16),match);
            chest=V.Lerp(chest,P(0,-35),match);
            head=V.Lerp(head,P(3,-54+breath),match);
            head=V.Lerp(head,P(10,-36),roll);
            chest=V.Lerp(chest,P(-1,-22),roll);hip=V.Lerp(hip,P(-8,-21),roll);
            hip=V.Lerp(hip,P(13,-18),diz);
            chest=V.Lerp(chest,P(-6,-20),diz);
            head=V.Lerp(head,P(-24,-18),diz);
            turn=Ease.Mix(turn,0,diz*.8);turn=Ease.Mix(turn,.27,roll);
            if(m.Airborne && m.Maiden) {
                hip=V.Lerp(hip,P(0,-18),reach);
                chest=V.Lerp(chest,P(1,-40),reach);
                head=V.Lerp(head,P(3*m.StageSide,-60+3*Cos(clock*4)),reach);
                V recoil=P(0,crouch*7);
                head+=recoil;chest+=recoil*.65;
            }
            tilt=-.055*Sin(turn)+.048*Sin(clock*1.74)*rest*(1-loaf)+.075*Sin(cycle)*walk+
                 .19*love*Sin(clock*6)-side*(.09*loaf+.225*asleep)-.074*side*beat.Reach+
                 .11*Sin(clock*3.8)*match-diz*1.12+roll*.34;
            // Nestle the cheek into the pillow. This brings both ear tips
            // into register with the human pose before the light crosses them.
            tilt+=reach*(.10-.31*Sin(Ease.Pi*whirl))*m.StageSide;
            dream=m.Maiden && !m.Airborne?Ease.Glide(m.MagicAge,.34,1.15)*asleep:0;
            tilt-=side*.246*dream;
            head+=P(-.16*side,.86)*dream;
            turn+=.039*side*dream;
            faceScale=1-.072*roll-.06*loaf;
            double away=Ease.Ramp(-Cos(yaw),.23,.94)*walk*(1-loaf);
            head+=P(0,-1.27*away);
            scaleY=1-.06*walk+.021*love*Sin(clock*11)-.084*loaf-.065*roll-.15*away;
            ear=2.72*Ease.Pulse(Ease.Wave(clock+.35,4.31),0,.10,.129,.34)+love*1.1;
            PushOff();
            double catchPhase=Ease.Pulse(m.PlayAge,.72,1.1,1.4,1.73)+Ease.Pulse(m.PlayAge,1.76,2.04,2.12,2.34);
            wrist=P(10,-29);fore=P(28+catchPhase*10,-29-catchPhase*23);
            m.Hand=fore;
            for(int i=0;i<4;i++) {
                bool front=i<2;
                int j=(i%2==0)?1:-1;
                near[i]=(-fwd*j>=0);if(Math.Abs(fwd)<.04)near[i]=j==1;
                double phase=cycle+((i==1 || i==2)?Ease.Pi:0)+(front?0:.48);
                double footLead=Sin(phase)*10.1*walk,up=Math.Max(0,Cos(phase))*8.2*walk;
                double anchor=front?Ease.Mix(15,12,rest):Ease.Mix(-15,-5,rest);
                double off=j*(front?8.1:10.4);
                V foot=Project(anchor+footLead+(front?stretch*16:0),off,5.4+up);
                V root=(front?chest:hip)+across*(j*(front?7:7.1))+P(0,3.2);
                if(!front){
                    foot=V.Lerp(foot,P(side*(12+3*j),-6.4+j*1.3),Ease.Ramp(rest,.1,.96));
                }
                foot=V.Lerp(foot,P(front?(-side*(14-7.3*j)-2.24*side*pillow):side*12,front?-4.4-j*.46-2*pillow:-10),loaf);
                root=V.Lerp(root,P(front?(-side*(7-5*j)):side*12,-17+1.5*j),loaf);
                foot=V.Lerp(foot,(front && j==1)?fore:P(front?-4:10,-7),match);
                root=V.Lerp(root,(front && j==1)?wrist:P(0,-21),match);
                foot=V.Lerp(foot,P(front?10:3,front?-18:-12)+P(j*4,0),roll);
                foot=V.Lerp(foot,P((front?-10:14)+4*j,-42-3*j+3.5*Sin(clock*6+j)),diz);
                root=V.Lerp(root,P((front?-8:15)+3*j,-24),diz);
                if(reach>.001) {
                    V target=front?P(j*19,-53+23*j*m.StageSide):P(10*j,-5+4*j*m.StageSide);
                    foot=V.Lerp(foot,target+P(Sin(yaw)*6,j*Cos(yaw)*4),reach);
                }
                if(pat>0){
                    if(front)Strike(m,i,ref foot,ref root);
                    else foot+=P(side*4.1,-1.3)*beat.Crush+P(side*1.3,-2.3)*beat.Spring;
                }
                feet[i]=foot;tops[i]=root;
                if(diz>.4 || match>.4)near[i]=j==1;
            }
            tailSide=match>.45?-1:diz>.45?1:side;
        }
        // A single closed contour from the nape, over the haunches and back
        // under the belly. Shared tangents keep the joins smooth at any yaw.
        GraphicsPath Silhouette() {
            V a=V.Lerp(chest,head,.30*(1-loaf));
            V d=hip,axis=d-a;
            V u=axis.Length<.25?P(0,1):axis.Unit,v=u.Normal;
            double bias=Ease.Limit(axis.X/14,-1,1),span=axis.Length;
            double r0=16.1+.91*rest+.65*loaf,r1=17.2+2.41*rest+1.1*roll-1.08*loaf;
            double squish=1-.11*loaf;
            var path=new GraphicsPath();
            // Interpolate the two flanks through a symmetric head-on pose.
            // No limb or contour flips when reversing across the vertical.
            V nose=a-u*(r0-.45),seat=d+u*(r1+.35);
            double tuck=Ease.Glide(loaf,.78,.997);
            // Let the back share the tail's outer tangent when fully tucked.
            seat=V.Lerp(seat,tailD+P(side*3.26,0),tuck);
            for(int j=-1;j<=1;j+=2) {
                V n=v*j;
                double back=-j*bias;
                double hump=Math.Max(0,back),waist=Math.Max(0,-back);
                // A broad continuous arch from the neck to the tail socket.
                // The lower flank tightens behind the front legs on a stride.
                double swell=(Ease.Mix(2.1,2.18,loaf)-3.7*dream)*hump;
                double indent=Ease.Mix(3.47,.78,loaf)*waist;
                V shoulder=a+n*r0,rump=d+n*(r1*(1-waist*(1-squish)));
                V flank=V.Lerp(shoulder,rump,.51+.065*back)+n*(swell-indent);
                double width=(seat-nose).Length;
                V f=u*(.268*width)+n*((r1-r0)*.31+1.28*waist);
                V neck=nose+n*(r0*(.66+.13*waist)),haunch=seat+n*(r1*(.648+.18*waist));
                haunch=V.Lerp(haunch,seat+P(0,n.Y<0?-14.9:11.6),tuck);
                if(j<0) {
                    path.AddBezier(nose,neck,flank-f,flank);
                    path.AddBezier(flank,flank+f,haunch,seat);
                } else {
                    path.AddBezier(seat,haunch,flank+f,flank);
                    path.AddBezier(flank,flank-f,neck,nose);
                }
            }
            path.CloseFigure();return path;
        }
        // Round nib swept along two cubics. Each offset curve has true cubic
        // joins and semicircular end caps, including the tip of a raised tail.
        V[] edgeA,edgeB;
        GraphicsPath Sweep(V a,V b,V c,V mid,V e,V f,V d,double start,double end,double plump,int steps) {
            int n=steps*2;
            V[] left=new V[n+1],right=new V[n+1];
            V first=(b-a).Unit,last=(d-f).Unit;
            for(int i=0;i<=n;i++){
                double phase=(double)i/n;
                double t=i<=steps?phase*2:phase*2-1;
                V k=i<=steps?a:mid,l=i<=steps?b:e,m=i<=steps?c:f,q=i<=steps?mid:d;
                V centre=Ink.Bezier(k,l,m,q,t);
                V tangent=(l-k)*((1-t)*(1-t))+(m-l)*(2*t*(1-t))+(q-m)*(t*t);
                V normal=tangent.Unit.Normal;
                double radius=Ease.Mix(start,end,Ease.Smooth(phase))+plump*Sin(phase*Ease.Pi);
                left[i]=centre-normal*radius;right[n-i]=centre+normal*radius;
            }
            // The plume flattens against the hip when tucked. Model each
            // side separately, so tight turns cannot invert the inner edge.
            double tuck=Ease.Glide(loaf,.61,.96)*(1-diz)*(1-match)*(1-roll);
            if(tuck>.0001) {
                V outer0=a-first.Normal*(tailSide*start),inner0=a+first.Normal*(tailSide*start);
                V outer1=P(39.16*tailSide,-14.51),inner1=P(21.54*tailSide,-13.05);
                V outer2=d-last.Normal*(tailSide*end),inner2=d+last.Normal*(tailSide*end);
                for(int i=0;i<=n;i++){
                    double t=(double)(i<=steps?i:i-steps)/steps;
                    V outer=i<=steps ? Ink.Bezier(outer0,outer0+first*6.72,outer1+P(.17*tailSide,-6.79),outer1,t)
                        : Ink.Bezier(outer1,outer1+P(-.21*tailSide,8.91),outer2-last*12.93,outer2,t);
                    V inner=i<=steps ? Ink.Bezier(inner0,inner0+first*5.09,inner1+P(4.64*tailSide,-1.38),inner1,t)
                        : Ink.Bezier(inner1,inner1+P(-3.22*tailSide,.96),inner2-last*3.17,inner2,t);
                    left[i]=V.Lerp(left[i],tailSide>0?outer:inner,tuck);
                    right[n-i]=V.Lerp(right[n-i],tailSide>0?inner:outer,tuck);
                }
            }
            edgeA=left;edgeB=right;
            var path=new GraphicsPath(FillMode.Winding);
            Trace(path,left);
            Cap(path,left[n],right[0],d,last,end);
            Trace(path,right);
            Cap(path,right[n],left[0],a,-first,start);
            path.CloseFigure();return path;
        }
        static void Trace(GraphicsPath path,V[] edge) {
            V tangent=(edge[1]-edge[0])/3;
            for(int i=1;i<edge.Length;i++){
                V next=i==edge.Length-1?(edge[i]-edge[i-1])/3:(edge[i+1]-edge[i-1])/6;
                path.AddBezier(edge[i-1],edge[i-1]+tangent,edge[i]-next,edge[i]);tangent=next;
            }
        }
        static void Cap(GraphicsPath path,V a,V d,V pivot,V tangent,double radius) {
            V top=pivot+tangent*radius,u=tangent*(.552285*radius),v=(d-a)*.276142;
            path.AddBezier(a,a+u,top-v,top);
            path.AddBezier(top,top+v,d+u,d);
        }
        V tailD,tailF;
        GraphicsPath Tail() {
            int sign=tailSide;
            double swish=Sin(clock*2.34),flick=Ease.Pulse(Ease.Wave(clock,5.6),0,.23,.38,.98);
            V root=hip+P(0,1.4);
            V mid=root-dir*24+P(10*sign+6*swish,-29);
            V b=root-dir*14+P(6*sign,1);
            double away=Ease.Ramp(-Cos(yaw),.24,.89)*walk;
            b+=P(sign*12,2)*away;mid+=P(sign*23,-3)*away;
            double seated=Ease.Ramp(rest,0,1);
            b=V.Lerp(b,P(sign*18,2),seated);
            mid=V.Lerp(mid,P(sign*31,-6.83+1.17*swish),seated);
            // Drive the curl by its tangent angles rather than by linearly
            // interpolating the tip across the hock. Its radius stays finite
            // when changing from clockwise to anticlockwise.
            double wrap=Ease.Smooth(loaf);
            b=V.Lerp(b,P(19*sign,-22),wrap);
            mid=V.Lerp(mid,P(28.38*sign,-16.25),wrap)+P(2.7*sign,-7.49)*Sin(Ease.Pi*wrap);
            double angle=Ease.Mix(-1.45+.24*swish,-.119-.16*swish-.15*flick,seated);
            double curl=Ease.Mix(-1.75+.23*Cos(clock*2.6),-1.64-.22*flick,seated);
            angle=Ease.Mix(angle,1.65+.027*swish,wrap);
            curl=Ease.Mix(curl,2.22+.1*swish+.18*flick,wrap);
            // The plume lags the shoulders, then lashes up after the strike.
            mid+=P(sign*(4.2*beat.Wind-2.8*beat.Flick),7.3*beat.Wind-7.2*beat.Flick+3.1*beat.Spring);
            angle+=.31*beat.Wind-.29*beat.Flick+.18*beat.Spring;
            curl+=.32*beat.Wind+.52*beat.Flick-.29*beat.Spring;
            V tangent=P(sign*Cos(angle),Sin(angle))*10.52;
            double reach=Ease.Mix(22,19.47,seated)+6.76*wrap-4.3*Sin(wrap*Ease.Pi);
            V end=mid+P(sign*Cos(angle+curl*.5),Sin(angle+curl*.5))*reach;
            V f=end-P(sign*Cos(angle+curl),Sin(angle+curl))*(8.54+1.85*wrap);
            double fold=Ease.Glide(loaf,.57,.99);
            root=V.Lerp(root,P(26.62*sign,-23.92+breath*.3),fold);
            b=V.Lerp(b,P(32.84*sign,-22.64+breath*.3),fold);
            mid=V.Lerp(mid,P(29.74*sign,-15.6+breath*.23),fold);
            tangent=V.Lerp(tangent,P(.16*sign,7.84),fold);
            f=V.Lerp(f,P(19.46*sign,-.04+swish*.36),fold);
            end=V.Lerp(end,P((8.44-.66*swish)*sign,-6.05+swish*.75-1.72*flick),fold);
            mid=V.Lerp(mid,P(-29,-1),match);
            tangent=V.Lerp(tangent,P(-12,-2),match);
            f=V.Lerp(f,P(-55,-5),match);end=V.Lerp(end,P(-52,-19+4*swish),match);
            b=V.Lerp(b,P(-31,1),roll);mid=V.Lerp(mid,P(2,-5),roll);
            tangent=V.Lerp(tangent,P(11,0),roll);f=V.Lerp(f,P(24,-9),roll);end=V.Lerp(end,P(19,-23),roll);
            b=V.Lerp(b,P(28,-4),diz);mid=V.Lerp(mid,P(41,-9),diz);tangent=V.Lerp(tangent,P(9,-1),diz);
            f=V.Lerp(f,P(57,-16),diz);end=V.Lerp(end,P(57,-25+2*swish),diz);
            TailTip=end;tailD=mid;tailF=f;
            return Sweep(root,b,mid-tangent,mid,mid+tangent,f,end,5.5-2.63*fold,6.81+loaf*.67,3.67+loaf*.59,16);
        }
        void Leg(Brushwork b,int i) {
            V a=tops[i],d=feet[i];
            bool front=i<2;
            if(!front && (loaf>.6 || rest>.89) && diz<.28 && match<.4)return;
            V bend=(front?-dir:dir)*((front?1.84:3.27)+walk*1.71)*(1-loaf)*(1-diz)*(1-match);
            if(front && match>.2 && i==0)bend=P(.5,3.3);
            double r=front?5.61:6.09,root=front?7.38:8.87;
            if(front && pat>0) {
                double high=beat.High(near[i]);
                bend+=P(4.7*side,11.4)*high+P(1.2*side,-2.8)*beat.Out(near[i]);
                r+=high*.85-1.19*beat.Crush*beat.Out(near[i]);
            }
            V axis=(d-a).Unit,n=axis.Normal;
            V mid=V.Lerp(a,d,.54)+bend;
            V ankle=V.Lerp(mid,d,.78);
            V tip=d+dir*((1-loaf)*(1-diz)*1.17);
            V q=(tip-ankle).Unit;
            if((tip-ankle).Length<.4)q=axis;
            double distance=(d-a).Length;
            if(distance<4) {b.Add(Ink.Oval(d,r,r),black?0x322c46:Milk,black?0x18152a:Frost);return;}
            V normal=q.Normal;
            var p=new GraphicsPath(FillMode.Winding);
            p.AddBezier(a-n*root,mid-n*root,ankle-normal*(r-.94),tip-normal*r);
            Cap(p,tip-normal*r,tip+normal*r,tip,q,r);
            p.AddBezier(tip+normal*r,ankle+normal*(r-.72),mid+n*root,a+n*root);
            Cap(p,a+n*root,a-n*root,a,-axis,root);p.CloseFigure();
            if(black){
                b.Add(p,near[i]?0x302a46:0x201c34,near[i]?0x1a182c:0x100f1e);
                return;
            }
            // A soft shoulder-to-mitten gradient keeps the foreleg connected
            // to the chest. The colour break curves around the wrist.
            b.Add(p,near[i]?0xc7c6dd:0xb0afcc,near[i]?Milk:0xece8f2,true,
                delegate(Graphics g,GraphicsPath shape) {
                    var save=g.Save();g.SetClip(shape,CombineMode.Intersect);
                    V bottom=tip+q*r;
                    V start=tip-q*4.1-normal*(r+1),stop=tip-q*4.1+normal*(r+1);
                    using(var mitten=new GraphicsPath()){
                        mitten.AddBezier(start,tip-q*7.73-normal*2.28,tip-q*7.66+normal*3.81,stop);
                        mitten.AddLine(stop,bottom+q+normal*(r+1));
                        mitten.AddLine(bottom+q+normal*(r+1),bottom+q-normal*(r+1));
                        mitten.CloseFigure();
                        Wash(g,mitten,tip-q*6.9,bottom,Milk,near[i]?Milk:0xfaf3f7,near[i]?.94:.65);
                    }
                    Ink.Curve(g,tip-normal*(r-.22),tip-normal*r+q*3.12,bottom-normal*2.61-q*.36,bottom-q*.33,Blue,.29,.76);
                    g.Restore(save);
                });
        }
        // Rounded star cushion shared visually with the larger sleeping pose.
        void Pillow(Graphics g) {
            if(pillow<.01)return;
            var s=g.Save();
            g.TranslateTransform((float)(-side*25.1),-7f);g.ScaleTransform((float)(side*pillow),(float)(.85*pillow));
            g.RotateTransform(-18);
            V[] vertices=new V[10];
            for(int i=0;i<10;i++) {
                double angle=Ease.Pi*(i*.2-.5);
                vertices[i]=P(Cos(angle),Sin(angle))*(i%2==0?18.7:11);
            }
            using(var path=new GraphicsPath()) {
                for(int j=0;j<10;j++){
                    V a=vertices[(j+9)%10],b=vertices[j],c=vertices[(j+1)%10];
                    double k=j%2==0?.09:.17;
                    path.AddBezier(V.Lerp(a,b,.5),V.Lerp(b,a,k),V.Lerp(b,c,k),V.Lerp(b,c,.5));
                }
                path.CloseFigure();
                Ink.Glow(g,P(0,-2),28,24,0xffc775,.36*pillow);
                Ink.Stroke(g,path,0xfff9de,pillow,2.84);
                using(var grad=new LinearGradientBrush(new PointF(-1,-16),new PointF(0,18),Ink.C(0xffcc71),Ink.C(0xffe393)))g.FillPath(grad,path);
                Ink.Stroke(g,path,0xad603c,pillow,.73);
                Ink.Glow(g,P(-7.8,1.4),8.4,7.33,0xfffbd2,pillow);
                Ink.Star(g,P(-9.4,1.53),1.94,pillow,.18,0xfff9da);
            }
            g.Restore(s);
        }
        void HeadTransform(Graphics g){
            g.TranslateTransform((float)head.X,(float)head.Y);
            g.RotateTransform((float)(tilt*180/Math.PI));
            g.ScaleTransform((float)(faceScale*(1-.071*Math.Abs(Sin(turn)))),(float)(scaleY*faceScale));
        }
        void Head(Brushwork b) {
            GraphicsPath h=black?OnyxSkull(turn,ear):Skull(turn,ear);
            using(Matrix matrix=new Matrix()) {
                matrix.Translate((float)head.X,(float)head.Y);
                matrix.Rotate((float)(tilt*180/Math.PI));
                matrix.Scale((float)(faceScale*(1-.071*Math.Abs(Sin(turn)))),(float)(scaleY*faceScale));
                h.Transform(matrix);
            }
            b.Add(h,black?0x3d3555:0x545d85,black?0x151226:0xabaacb);
        }
        void Details(Graphics g,Motion m,GraphicsPath tail) {
            int light=black?Lilac:Blue;
            // Lost edges where the foreleg meets the chest, clear at the paw.
            if(rest>.02 && roll<.01 && diz<.05 && loaf<.93 && match<.12) {
                V foot=feet[(Sin(yaw)<0)?0:1];
                double opacity=rest*(1-Ease.Ramp(loaf,0,.36))*(1-pat);
                V edge=foot+P(-4.4*side,-.5);
                Ink.Curve(g,edge,edge+P(1.2*side,-6),edge+P(1.4*side,-10),edge+P(.38*side,-15),light,.39*opacity,.86);
                V h=hip+P(13.8*side,5.9);
                V low=h+P(-9.55*side,7.91);
                Lock(g,low,h+P(-18.35*side,-2.14),h+P(-6.82*side,-16.44),h,1.91,light,.59*opacity);
                Lock(g,low+P(-.8*side,-.9),h+P(-15.3*side,-1.85),h+P(-9.52*side,-8.9),h+P(-2.2*side,-3.41),3.21,black?0x615578:Milk,.34*opacity);
            }
            FoldedTail(g,tail);
            if(black)NightBell(g);else Ruff(g);
            Pillow(g);
            // Lay the forearm over the pillow, under the chin. Otherwise
            // the dark paw can look like a hole in the golden cushion.
            if(black && pillow>.01 && loaf>.45) {
                V a=feet[1],d=tops[1],mid=V.Lerp(a,d,.55)+P(1.72*side,1.1);
                double k=Ease.Glide(pillow,.02,.74)*Ease.Glide(loaf,.45,.98);
                Ink.Curve(g,a,mid,mid,d,0x1c192e,k,10.15);
                Ink.Curve(g,a+P(-4*side,-1),a+P(-2.7*side,-4.2),mid+P(-2.6*side,-2),d,0x504765,.77*k,1.03);
            }
            for(int i=0;i<2;i++) {
                V foot=feet[i];
                if(loaf>.11){
                    Ink.Ellipse(g,foot,5.72,5.56,black?0x1c192e:Milk,Ease.Ramp(loaf,.11,.86));
                    Ink.Arc(g,foot,5.54,5.3,4,171,black?0x9487b3:Line,black?.42*loaf:.81*loaf,.88);
                }
                double toes=Ease.Limit(rest+loaf+pat+diz,0,1)*(1-roll);
                for(int j=-1;j<=1;j+=2) {
                    V toe=foot+P(j*1.53+(1-loaf)*dir.X,3.12);
                    Ink.Line(g,toe-P(0,.55),toe+P(-.18*side,.53),light,.46*toes,.75);
                }
                if(diz>.1) {
                    double pad=diz;
                    Ink.Ellipse(g,foot+P(0,1),2.34,1.78,0xe193a5,pad);
                    for(int j=-1;j<=1;j++)Ink.Ellipse(g,foot+P(j*2.25,-2.27+.79*Math.Abs(j)),.81,.91,0xffacc4,pad);
                }
            }
            var save=g.Save();HeadTransform(g);
            if(black){
                if(pillow>.01)using(var outline=OnyxSkull(turn,ear))
                    Wash(g,outline,P(0,-27),P(0,19),0x3d3555,0x151226,Ease.Ramp(pillow,0,.65));
                OnyxFace(g,m);
            } else Face(g,m);
            g.Restore(save);
            if(pat>0)for(int i=0;i<2;i++)Mitten(g,i);
        }
        internal void Draw(Graphics g,Motion m) {
            Solve(m);
            LightBefore(g,m);
            GraphicsState s=g.Save();
            double lift=-(m.Leap+match*48+Sin(Math.PI*roll)*3.2+Math.Abs(Sin(m.RollAngle))*.82*roll);
            if(match>0)lift-=Sin(clock*3.4)*2.3*match;
            double wobble=diz*Sin(clock*6)*.065;
            double jump=m.RollAngle+wobble;
            double squish=1-.10*Math.Abs(Sin(m.RollAngle))*roll;
            if(m.Airborne && m.Maiden) {
                double u=m.MagicAge;
                double takeOff=Ease.Ramp(u,.27,.825);
                double recover=Ease.Ramp(u,.89,1.29);
                lift-=takeOff*130+11*Sin(Ease.Pi*bound)-10*recover;
                jump+=(-.37*Sin(Ease.Pi*whirl)+.25*Sin(Ease.Tau*bound))*m.StageSide;
            } else if(m.Airborne && m.ReturnAge<.45 && m.LeavePhase>.16) {
                double u=Ease.Ramp(m.ReturnAge,.042,.382);
                double a=Ease.Ramp(m.LeavePhase,.135,.85);
                lift-=a*(1-u)*83;
                jump+=a*(1-u)*.72*m.StageSide;
                squish*=1-.12*a*Ease.Pulse(m.ReturnAge,.28,.36,.38,.455);
            }
            g.TranslateTransform(0,(float)(lift-24));
            g.RotateTransform((float)(jump*180/Math.PI));
            g.ScaleTransform((float)(1/Math.Sqrt(squish)),(float)squish);
            g.TranslateTransform(0,24);
            using(Brushwork b=new Brushwork()) {
                GraphicsPath tail=Tail(),body=Silhouette();
                b.Add(tail,black?0x3d3858:0x999dc6,black?0x1c172c:0x595c82,true,TailFur);
                bool rear=Cos(yaw)<-.55 && walk>.42 && loaf<.1 && roll<.02 && diz<.02 && match<.02;
                for(int i=3;i>=0;i--)if(!near[i] || (rear && i<2))Leg(b,i);
                if(black)b.Add(body,0x362c49,0x181529,true,DarkSaddle);
                else b.Add(body,0xfff9f5,0xebe5f0,true,Saddle);
                for(int i=3;i>=0;i--)if(near[i] && !(rear && i<2))Leg(b,i);
                Head(b);
                b.Draw(g,1.38-.91*dream);
                Details(g,m,tail);
            }
            LastHead=head+P(0,lift);m.Head=LastHead;
            TailTip+=P(0,lift);
            g.Restore(s);
            LightAfter(g,m);
        }
    }
}
