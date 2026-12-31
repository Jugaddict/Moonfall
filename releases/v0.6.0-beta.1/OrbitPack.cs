using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using IntelOrca.PeggleEdit.Tools.Pack;
class OrbitPack {
 const string Characters=@"characters\characters.cfg", Challenges=@"levels\trophy.cfg";
 static string Read(PakCollection p,string key){return Encoding.ASCII.GetString(p.GetRecord(key).Buffer);}
 static void Check(bool ok,string message){if(!ok)throw new InvalidDataException(message);}
 static void Verify(PakCollection old,PakCollection pack,string page,string akari){
 var c=Read(pack,Characters);
 var t=Read(pack,Challenges);
 Check(c==Read(old,Characters)+akari,"character baseline");
 Check(t==page+Read(old,Challenges),"challenge baseline");
 Check(Regex.Matches(c,@"(?m)^Character\s+").Count==12,"character count");
 Check(!page.Contains("Guide") && Regex.Matches(c,@"Powerup:\s*ShotExtender").Count==1,"orbit binding");var ids=Regex.Matches(t,@"(?m)^\s*Id:\s*(\d+)").Cast<Match>().Select(m=>int.Parse(m.Groups[1].Value)).ToArray();
 Check(ids.Length==65 && ids.Distinct().Count()==65,"duplicate or missing id");
 Check(Regex.Matches(page,"Characters: \"Akari\"").Count==5,"name binding");
 foreach(var f in old)if(f.FileName!=Characters && f.FileName!=Challenges)
 Check(f.Buffer.SequenceEqual(pack.GetRecord(f.FileName).Buffer),f.FileName);
 foreach(var suffix in new[]{".jpg","_.gif","Eye.gif","Eye_.gif","MASK_.gif","MASK2_.gif"})
 Check(pack.GetRecord(@"characters\Akari"+suffix).Buffer.Length>0,"missing art");
 Console.WriteLine("Verified all original records, 12 definitions, 65 unique challenge IDs, five named Akari bindings and six art files.");
 }
 static void Main(string[] args){
 var old=new PakCollection(args[0]);
 var pack=new PakCollection(args[0]);
 var akari="\r\n"+File.ReadAllText("Orbit.cfg").Trim()+"\r\n";
 Check(!Read(old,Characters).Contains("Akari") && Regex.IsMatch(akari,@"^\r\nCharacter Akari\r?\n"),"unexpected roster");
 var page="Page \"Moonfall\"\r\n{\r\n Desc: \"Lunar Orbit\\nGreen splits your ball and lowers gravity for this shot.\"\r\n SmallDesc: \"Moonfall\"\r\n";
 string[] levels={"Bjorn1","pick","Bjorn3","Bjorn4","Bjorn5"};
 string[] names={"Akari - First Light","Akari - Your Choice","Akari - Rising Moon","Akari - Silver Arc","Akari - Daybreak"};
 for(int i=0;i<5;i++){
 page+=" Trophy \""+names[i]+"\"\r\n {\r\n  Id: "+(61+i)+"\r\n  Levels: "+levels[i]+"\r\n  Characters: \"Akari\"\r\n  Balls: 10\r\n  NoForceWin: false\r\n  Desc: \"Lunar Orbit: Hit green to\\nsplit your ball and lower\\ngravity for this shot.\"\r\n  SmallDesc: \"Lunar Orbit\"\r\n }\r\n";
 }
 page+="}\r\n";
 var ascii=Encoding.ASCII;
 var ch=pack.GetRecord(Characters);
 ch.Buffer=ch.Buffer.Concat(ascii.GetBytes(akari)).ToArray();
 var tr=pack.GetRecord(Challenges);
 tr.Buffer=ascii.GetBytes(page).Concat(tr.Buffer).ToArray();
 Check(Directory.GetFiles(args[1]).Length==6,"expected six Akari art files");
 foreach(var path in Directory.GetFiles(args[1]).OrderBy(x=>x)){
 var asset=PakRecord.FromFile(pack,path);
 asset.FileName=@"characters\"+Path.GetFileName(path);
 Check(!pack.Records.Any(r=>r.FileName.Equals(asset.FileName,StringComparison.OrdinalIgnoreCase)),"duplicate art");
 pack.Records.Add(asset);
 }
 Verify(old,pack,page,akari);
 Check(!File.Exists(args[2]) && pack.Save(args[2]),"output conflict");
 Verify(old,new PakCollection(args[2]),page,akari);
 }
}
