using System;
using System.IO;
using System.Drawing;
using IntelOrca.PeggleEdit.Tools.Levels;
using IntelOrca.PeggleEdit.Tools.Levels.Children;
using IntelOrca.PeggleEdit.Tools.Pack;

class Board {
 static void Main(){
  var pack=LevelPack.Current=new LevelPack{Name="Moonfall",Description="Follow the lanterns to the shrine."};
  var level=new Level{Info=new LevelInfo("moonfall_shrine","Moonfall Shrine",275000,-3)};
  pack.Levels.Add(level);
  using(var art=Image.FromFile("Shrine.png"))
  using(var bg=new Bitmap(art,800,600)){
   level.Background=new PakImage("moonfall_shrine.jpg",bg);
   using(var thumb=new Bitmap(bg,200,177))level.Thumbnail=new PakImage("moonfall_shrine.jpg",thumb);
   level.CustomThumbnail=true;
  }
  void Peg(double x,double y){
   if(x<90||x>710||y<100||y>545)throw new Exception("bounds");
   x-=75;y-=40; foreach(Ball other in level.Entries)
    if(Math.Pow(x-other.X,2)+Math.Pow(y-other.Y,2)<25*25)throw new Exception("spacing");
   var b=new Ball(level){X=(float)x,Y=(float)y};
   b.PegInfo=new PegInfo(b,true,false);
   level.Entries.Add(b);
  }
  // Two lantern circles above a sweeping gate and a reflection in the water.
  foreach(int sign in new[]{-1,1}){
   for(int i=0;i<12;i++){
    double a=i*Math.PI/6;
    Peg(400+sign*198+62*Math.Cos(a),177+62*Math.Sin(a));
   }
   Peg(400+sign*198,177);
   for(int i=0;i<5;i++)Peg(400+sign*148,351+32*i);
   for(int i=0;i<5;i++)Peg(400+sign*(209+18*i),363+30*i);
   for(int i=0;i<4;i++)Peg(400+sign*(21+i*24),128+i*23);
  }
  for(int i=-9;i<=9;i++)Peg(400+31*i,303-.44*i*i);
  for(int i=-3;i<=3;i++)Peg(400+30*i,376+16*Math.Abs(i));
  for(int i=-8;i<=8;i++)Peg(400+34*i,519+14*Math.Cos(i*.88));
  if(!pack.Save("Moonfall.pak"))throw new Exception("save failed");
  var check=new LevelPack();
  if(!check.Open("Moonfall.pak")||check.Levels.Count!=1||check.Levels[0].Entries.Count!=97||check.Levels[0].Background.Image.Width!=800)throw new Exception("round trip");
  Console.WriteLine("Moonfall Shrine verified: "+check.Levels[0].Entries.Count);
 }
}

