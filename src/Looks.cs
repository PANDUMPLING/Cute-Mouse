using System;
using System.Drawing;

namespace MoTuan {
    // These IDs also occur in preferences.ini. Keep them stable across releases.
    internal enum Pet { Ragdoll, Black }
    internal enum Dream { Cloud, Raven, Yue, Rouge }

    internal static class Looks {
        internal static readonly string[] Pets={"布偶猫","小黑猫"};
        internal static readonly string[] Dreams={"云绒入梦","枕星入梦","月下化形","绯月蝶影"};
        internal static readonly string[] Sources={"Ragdoll.png","Raven.png","Yue.png","Rouge.png"};
        internal static bool Airborne(Dream dream){return dream==Dream.Yue || dream==Dream.Rouge;}
        internal static IDream Create(Dream dream) {
            switch(dream){
                case Dream.Yue:return new MoonSeat();
                case Dream.Rouge:return new RoseGarden();
                default:return new NightGarden(dream==Dream.Raven);
            }
        }
    }
    internal interface IDream:IDisposable {
        void Prepare(double scale);
        void Clear();
        void Draw(Graphics dest,Motion m,Kitten kitten,double scale);
        bool Rewind(Graphics dest,Motion m,Kitten kitten,double scale);
    }
}
