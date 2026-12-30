using System;
using System.Drawing;
using System.Windows.Forms;
using System.Reflection;
using System.IO;

namespace MoTuan {
    internal sealed class Tray:IDisposable {
        readonly NotifyIcon icon;
        readonly Icon art;
        readonly ContextMenuStrip menu;
        readonly Font text,title;
        readonly ToolStripMenuItem[] sizes=new ToolStripMenuItem[4];
        readonly ToolStripMenuItem[] sensitivity=new ToolStripMenuItem[Prefs.Tolerances.Length];
        readonly ToolStripMenuItem pause,moon,effects,always,mouse,cinema,tricks;
        readonly Action<Command> order;
        readonly Action settings;
        bool paused;
        internal bool Busy {get{return menu.Visible;}}
        internal Tray(Action<Command> command,Action changed) {
            order=command;settings=changed;
            using(Stream s=Assembly.GetExecutingAssembly().GetManifestResourceStream("MoTuan.ico"))
            using(Icon i=new Icon(s,new Size(32,32)))art=(Icon)i.Clone();
            text=new Font("Microsoft YaHei UI",9.5f,FontStyle.Regular);
            title=new Font(text,FontStyle.Bold);
            menu=new ContextMenuStrip{Font=text,ShowImageMargin=false,ShowCheckMargin=true,
                BackColor=Ink.C(0xfffcf6),ForeColor=Ink.C(0x242038),RenderMode=ToolStripRenderMode.Professional};
            menu.Renderer=new ToolStripProfessionalRenderer(new Palette()){RoundedEdges=false};
            var top=Item("选择宠物和化形…",delegate{order(Command.Studio);});
            top.Font=title;
            top.ForeColor=Ink.C(0x967035);
            menu.Items.Add(top);menu.Items.Add(new ToolStripSeparator());
            moon=Item("立即化形",delegate{order(Command.Moon);});
            menu.Items.Add(moon);
            tricks=Item("和它玩",null);
            tricks.DropDownItems.Add(Item("左键 · 金星快拍",delegate{order(Command.PatLeft);}));
            tricks.DropDownItems.Add(Item("右键 · 冰蓝重拍",delegate{order(Command.PatRight);}));
            tricks.DropDownItems.Add(new ToolStripSeparator());
            tricks.DropDownItems.Add(Item("月牙捞星星",delegate{order(Command.Star);}));
            tricks.DropDownItems.Add(Item("摸摸头",delegate{order(Command.Love);}));
            tricks.DropDownItems.Add(Item("打个滚",delegate{order(Command.Roll);}));
            tricks.DropDownItems.Add(Item("转到眼冒金星",delegate{order(Command.Spin);}));
            menu.Items.Add(tricks);
            var scale=Item("大小",null);
            string[] labels={"迷你   74%","标准   100%","大号   128%","特大   156%"};
            for(int i=0;i<sizes.Length;i++){
                int index=i;
                sizes[i]=Item(labels[i],delegate{Prefs.Size=index;Apply();});
                scale.DropDownItems.Add(sizes[i]);
            }
            menu.Items.Add(scale);
            var tolerance=Item("防抖范围",null);
            string[] choices={"精确   移动 1 像素即唤醒","日常   允许 6 像素","宽松   允许 12 像素","放松   允许 24 像素"};
            for(int i=0;i<sensitivity.Length;i++) {
                int index=i;
                sensitivity[i]=Item(choices[i],delegate{Prefs.Tolerance=Prefs.Tolerances[index];Apply();});
                tolerance.DropDownItems.Add(sensitivity[i]);
            }
            menu.Items.Add(tolerance);
            menu.Items.Add(new ToolStripSeparator());
            always=Item("静止 10 秒化形",delegate{Prefs.Magic=!Prefs.Magic;Apply();});menu.Items.Add(always);
            effects=Item("手势互动与特效",delegate{Prefs.Effects=!Prefs.Effects;Apply();});menu.Items.Add(effects);
            mouse=Item("用小圆点代替箭头",delegate{Prefs.Dot=!Prefs.Dot;Apply();});menu.Items.Add(mouse);
            cinema=Item("全屏时隐藏",delegate{Prefs.HideFull=!Prefs.HideFull;Apply();});menu.Items.Add(cinema);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(Item("怎么玩",delegate{Hint();}));
            pause=Item("暂停并还原鼠标",delegate{order(Command.Toggle);});
            menu.Items.Add(pause);
            menu.Items.Add(Item("退出墨团",delegate{order(Command.Exit);}));
            menu.Opening+=delegate{Sync(paused);};
            icon=new NotifyIcon{Icon=art,Text="墨团  ·  右键菜单，双击暂停",ContextMenuStrip=menu,Visible=true};
            icon.MouseDoubleClick+=delegate(object sender,MouseEventArgs e){if(e.Button==MouseButtons.Left)order(Command.Toggle);};
            Sync(false);
        }
        ToolStripMenuItem Item(string label,Action action) {
            var item=new ToolStripMenuItem(label){Font=text,Padding=new Padding(0,3,8,3)};
            if(action!=null)item.Click+=delegate{action();};
            return item;
        }
        internal void Sync(bool stopped) {
            paused=stopped;
            pause.Text=paused?"继续陪伴":"暂停并还原鼠标";
            moon.Enabled=!paused;tricks.Enabled=!paused;
            always.Checked=Prefs.Magic;effects.Checked=Prefs.Effects;mouse.Checked=Prefs.Dot;cinema.Checked=Prefs.HideFull;
            for(int i=0;i<sizes.Length;i++)sizes[i].Checked=Prefs.Size==i;
            for(int i=0;i<sensitivity.Length;i++)sensitivity[i].Checked=Prefs.Tolerance==Prefs.Tolerances[i];
            icon.Text=paused?"墨团  ·  已暂停，双击继续":"墨团  ·  "+Looks.Pets[(int)Prefs.Companion]+"  ·  "+(Prefs.Magic?Looks.Dreams[(int)Prefs.Scene]:"只打盹")+"  ·  右键切换";
        }
        void Apply(){Prefs.Save();Sync(paused);settings();}
        void Hint(){
            string dream=Looks.Dreams[(int)Prefs.Scene];
            icon.ShowBalloonTip(8500,"墨团  ·  "+Looks.Pets[(int)Prefs.Companion],
                (Prefs.Magic?"静止 10 秒，进入「"+dream+"」。":"自动化形已关，右键选「立即化形」可看「"+dream+"」。")+
                (Prefs.Tolerance==0?"移动鼠标":"移出 "+Prefs.Tolerance+" 像素范围")+"、点击或滚动就变回猫。\n左键拍出金星，右键重拍出蓝光。画圈捞星，摸头冒爱心，滚轮打滚。\n双击托盘小猫可暂停或继续。",
                ToolTipIcon.None);
        }
        internal void Warn(string reason){icon.ShowBalloonTip(4000,"墨团",reason,ToolTipIcon.Info);}
        public void Dispose(){icon.Visible=false;icon.Dispose();menu.Dispose();art.Dispose();text.Dispose();title.Dispose();}
        sealed class Palette:ProfessionalColorTable {
            public override Color MenuItemSelected {get{return Ink.C(0xffedc4);}}
            public override Color MenuItemBorder {get{return Ink.C(0xffe2a1);}}
            public override Color CheckBackground {get{return Ink.C(0xffedc4);}}
            public override Color CheckSelectedBackground {get{return Ink.C(0xffdc85);}}
            public override Color ImageMarginGradientBegin {get{return Ink.C(0xfffcf6);}}
            public override Color ImageMarginGradientMiddle {get{return Ink.C(0xfffcf6);}}
            public override Color ImageMarginGradientEnd {get{return Ink.C(0xfffcf6);}}
            public override Color ToolStripDropDownBackground {get{return Ink.C(0xfffcf6);}}
            public override Color MenuBorder {get{return Ink.C(0xbcb1a3);}}
            public override Color SeparatorDark {get{return Ink.C(0xe9e0d5);}}
            public override Color SeparatorLight {get{return Ink.C(0xfffcf6);}}
        }
    }
}
