// Panel artwork by byte. Geometry from delugemu contributors, GPL-2.0-or-later.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
static class Panel {
 static Graphics g;
 static Color ink=Color.FromArgb(38,38,41), orange=Color.FromArgb(205,86,26);
 static void Label(string text,int x,int y,int size,Color color){
  using(var f=new Font("Segoe UI",size,FontStyle.Bold,GraphicsUnit.Pixel))
  using(var b=new SolidBrush(color))
  using(var sf=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center})
   g.DrawString(text,f,b,x,y,sf);
 }
 static void Box(int x,int y,int w,int h,int r,Color top,Color bottom){
  using(var p=new GraphicsPath())
  using(var b=new LinearGradientBrush(new Rectangle(x,y,w,h),top,bottom,90f)){
   int d=r*2;
   p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);
   p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();
   g.FillPath(b,p);g.DrawPath(Pens.DimGray,p);
  }
 }
 static void Dial(int x,int y,string title){
  for(int i=-12;i<=12;i++){
   double a=i*Math.PI/15;
   g.FillEllipse(i==0?Brushes.OrangeRed:Brushes.DimGray,x+(int)(Math.Sin(a)*78)-2,y-(int)(Math.Cos(a)*78)-2,5,5);
  }
  g.FillEllipse(Brushes.Gray,x-68,y-65,136,138);
  using(var b=new LinearGradientBrush(new Rectangle(x-68,y-68,136,136),Color.FromArgb(70,70,76),Color.Black,90))
   g.FillEllipse(b,x-67,y-67,134,134);
  using(var body=new SolidBrush(ink))g.FillEllipse(body,x-56,y-56,112,112);
  using(var p=new Pen(title=="SELECT"?Color.SlateBlue:orange,5))g.DrawArc(p,x-71,y-71,142,142,140,125);
  Label(title,x,y-98,19,ink);
 }
 static void Key(int x,int y,string title,int offset){
  Box(x-29,y-27,58,57,15,Color.FromArgb(77,76,80),Color.FromArgb(21,21,24));
  g.FillRectangle(Brushes.Chocolate,x-14,y+22,28,3);
  Label(title,x+offset,y+(offset==0?-39:0),offset==0?15:18,ink);
 }
 public static void Make(string path){
  using(var bmp=new Bitmap(2256,1584))
  using(g=Graphics.FromImage(bmp)){
   g.SmoothingMode=SmoothingMode.AntiAlias;
   g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
   g.Clear(Color.FromArgb(216,211,198));
   var rand=new Random(11);
   for(int i=0;i<14000;i++){
    int x=rand.Next(2256),y=rand.Next(1584);
    using(var p=new Pen(Color.FromArgb(rand.Next(3,15),i%2==0?Color.Black:Color.White)))g.DrawLine(p,x,y,x+rand.Next(20,390),y);
   }
   Label("deluge",1299,103,90,ink);Label("[ byte ]",1299,178,32,orange);
   Box(1141,253,316,120,12,ink,Color.Black);
   Dial(94,469,"VERTICAL");Dial(321,196,"HORIZONTAL");Dial(549,469,"MOD  1");Dial(775,196,"MOD  2");Dial(1067,331,"SELECT");Dial(1811,196,"TEMPO");Dial(2073,195,"OUTPUT");
   string[] mods={"LEVEL","CUTOFF","ATTACK","DELAY","REVERB","MOD FX","STUTTER","CUSTOM"};
   int[] xs={321,412,503,593,684,775,865,956};
   for(int i=0;i<8;i++)Key(xs[i],332,mods[i],0);
   Key(684,468,"ENTIRE",77);Key(865,424,"SONG",73);Key(865,515,"CLIP",70);Key(1045,516,"KEYS",66);
   Key(1187,424,"SYNTH",-72);Key(1268,424,"KIT",0);Key(1350,424,"MIDI",0);Key(1432,424,"CV",0);
   Key(1205,515,"SCALE",0);Key(1350,515,"WRAP",0);
   Key(1529,241,"BACK",80);Key(1529,332,"LOAD",80);Key(1529,424,"SAVE",80);Key(1529,515,"LEARN",80);
   Key(1812,332,"TAP",71);Key(1812,424,"SYNC",71);Key(1812,515,"TRIPLETS",87);
   Key(2072,332,"PLAY",75);Key(2072,424,"REC",75);Key(2072,515,"SHIFT",75);
   Label("SYNCED",1960,242,15,ink);
   Label("ALT   /   LATCH",124,79,18,ink);Label("WHEEL TO TURN",124,111,18,ink);
   Label("SPACE   /   PLAY",124,143,18,ink);
   string[] groups={"01","02","03","04","05","06","07","08","09","10","11","12","13","14","15","16","MUTE","AUDITION"};
   for(int c=0;c<18;c++){
    int x=c<16?98+119*c:2073+119*(c-16);
    var accent=c==16?Color.FromArgb(161,113,116):c==17?Color.DarkKhaki:Color.FromArgb(109,144,156);
    for(int r=0;r<8;r++){
     int y=632+r*119;
     Box(x-46,y-45,92,94,12,Color.WhiteSmoke,Color.Gray);
     Box(x-43,y-43,86,86,9,accent,ink);
     if(r==0 && c<16 && c%4==0)g.FillRectangle(Brushes.Chocolate,x-41,y-57,82,5);
    }
    Label(groups[c],x,1540,17,ink);
   }
   bmp.Save(path,ImageFormat.Png);
  }
 }
}
