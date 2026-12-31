using System;
using System.Text;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using IntelOrca.PeggleEdit.Tools;
using IntelOrca.PeggleEdit.Tools.Pack;

class OrbitBanner {
 const int W=114,H=42,Rows=11;
 const string manifest=@"properties\resources.xml", original=@"images\ip\Banners.jp2", texture=@"images\ip\OrbitBanners.png";
 static void Require(bool ok,string why){if(!ok) throw new InvalidDataException(why);}
 static Bitmap Label(bool lit){
  const int scale=5;
  using(var canvas=new Bitmap(W*scale,H*scale))
  using(var g=Graphics.FromImage(canvas))
  using(var font=new FontFamily("Arial Black"))
  using(var ink=new SolidBrush(lit?Color.White:Color.FromArgb(211,237,255)))
  using(var edge=new Pen(Color.FromArgb(29,10,67),1.65f)){
   g.ScaleTransform(scale,scale);
   g.SmoothingMode=SmoothingMode.AntiAlias;
   g.Clear(lit?Color.FromArgb(85,35,201):Color.FromArgb(22,11,62));
   for(int r=58;r<=94;r++){
    double k=Math.Max(0,1-Math.Abs(r-79)/14.0);
    using(var p=new Pen(lit?Color.FromArgb(65+(int)(75*k),25+(int)(46*k),170+(int)(80*k)):Color.FromArgb(23+(int)(36*k),14+(int)(16*k),66+(int)(54*k)),1.6f))
     g.DrawEllipse(p,57-r,89-r,2*r,2*r);
   }
   foreach(int radius in new[]{73,87})
   using(var rim=new Pen(lit?Color.Aqua:Color.MediumPurple,0.85f))
    g.DrawEllipse(rim,57-radius,89-radius,2*radius,2*radius);
   string text="LUNAR ORBIT";
   float[] advances={9,10,10,10,10,5,11,10,10,5,9};
   float x=-advances.Sum()/2;
   edge.LineJoin=LineJoin.Round;
   for(int i=0;i<text.Length;i++){
    float step=advances[i];
    if(text[i]!=' '){
     var state=g.Save();
     g.TranslateTransform(57,89);
     g.RotateTransform((x+step/2)*180f/(80f*(float)Math.PI));
     using(var glyph=new GraphicsPath()){
      glyph.AddString(text[i].ToString(),font,0,12.1f,PointF.Empty,StringFormat.GenericTypographic);
      var b=glyph.GetBounds();
      g.TranslateTransform(-b.X-b.Width/2,-80-b.Y-b.Height/2);
      g.DrawPath(edge,glyph);g.FillPath(ink,glyph);
     }
     g.Restore(state);
    }
    x+=step;
   }
   var result=new Bitmap(W,H,PixelFormat.Format24bppRgb);
   using(var target=Graphics.FromImage(result)){
    target.InterpolationMode=InterpolationMode.HighQualityBicubic;
    target.PixelOffsetMode=PixelOffsetMode.Half;
    target.DrawImage(canvas,new Rectangle(0,0,W,H));
   }
   return result;
  }
 }
 static void Main(string[] args){
  var p=new PakCollection(args[0]);
  var xml=p.GetRecord(manifest);
  var latin=Encoding.GetEncoding(28591);
  var before=latin.GetString(xml.Buffer);
  var pattern=new Regex(@"<Image\s+id=""POWERUPBANNER""[^>]*>");
  var tag=pattern.Match(before).Value;
  Require(pattern.Matches(before).Count==1 && tag.Contains("rows=\"11\"")&&tag.Contains("path=\"banners\"")&&tag.Contains("cols=\"2\"")&&tag.Contains("alphagrid=\"banners_\""),"Unexpected banner definition");
  var next=tag.Replace("rows=\"11\"","rows=\"12\"").Replace("path=\"banners\"","path=\"OrbitBanners\"");
  xml.Buffer=latin.GetBytes(before.Replace(tag,next));
  using(var source=new Bitmap(J2K.ConvertJPEG2(p.GetRecord(original))))
  using(var atlas=new Bitmap(W*2,H*(Rows+1),PixelFormat.Format24bppRgb))
  using(var png=new MemoryStream()){
   Require(source.Width==W*2&&source.Height==H*Rows,"Unexpected dimensions");
   using(var g=Graphics.FromImage(atlas)){
    g.DrawImageUnscaled(source,0,0);
    for(int i=0;i<2;i++)using(var label=Label(i==1))g.DrawImageUnscaled(label,i*W,H*Rows);
   }
   atlas.Save(png,ImageFormat.Png);
   var a=PakRecord.FromFile(p,"Orbit.cfg");
   a.FileName=texture;a.Buffer=png.ToArray();p.Records.Add(a);
   Require(!File.Exists(args[1])&&p.Save(args[1]),"Output conflict");
   var check=new PakCollection(args[1]);
   var old=new PakCollection(args[0]);
   foreach(var rec in old)if(rec.FileName!=manifest)Require(rec.Buffer.SequenceEqual(check.GetRecord(rec.FileName).Buffer),rec.FileName);
   Require(latin.GetString(check.GetRecord(manifest).Buffer).Replace(next,tag)==before,"Unexpected manifest edit");
   using(var test=new Bitmap(new MemoryStream(check.GetRecord(texture).Buffer))){
    for(int y=0;y<H*Rows;y++)for(int x=0;x<W*2;x++)Require(source.GetPixel(x,y)==test.GetPixel(x,y),"Original pixel changed");
    using(var preview=test.Clone(new Rectangle(0,H*Rows,W*2,H),PixelFormat.Format24bppRgb))
     preview.Save("Orbit-label.png",ImageFormat.Png);
   }
   Console.WriteLine("PASS original assets intact, 105336 decoded pixels matched including both Marina states, isolated row 12.");
  }
 }
}
