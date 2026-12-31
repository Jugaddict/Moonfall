using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.IO.Compression;

// Compile in the verification executable only. Never target a player's game.
partial class Launcher {
 static void Assert(bool ok,string scenario){
  if(!ok)throw new InvalidOperationException(scenario);
  Console.WriteLine("PASS "+scenario);
 }
 static async Task<int> Integration(string[] args){
  root=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"Moonfall-"+Guid.NewGuid().ToString("N"))).FullName;
  var current=Resource("pack");
  if(args.Length>1){
   var prior=File.ReadAllBytes(args[1]);
   Assert(new Pack(prior).version<new Pack(current).version,"distinct upgrade versions");
   if(args.Length>2&&args[2]=="--online"){
    using(var client=new WebClient()){
     client.Headers["User-Agent"]="Moonfall-Launcher";
     var release=await Latest(client);
     var live=await Download(client,release);
     Assert(Hash(live)==Hash(current),"live update feed and embedded release agree");
     current=live;
    }
   }
   foreach(bool full in new[]{false,true}){
    Apply(prior,full,true);
    Apply(current,full,true);
    Assert(Hash(File.ReadAllBytes(Active))==Hash(current)&&Full==full,"upgrade preserves character mode "+full);
    Apply(File.ReadAllBytes(Previous),full,true);
    Assert(Hash(File.ReadAllBytes(Active))==Hash(prior),"revert to earlier release");
    Apply(null,false,true);
   }
  }
  Apply(current,false,true);
  var map=PathOf(names[0]);
  var saved=File.ReadAllBytes(map);
  SetMapEnabled(false);
  Assert(!File.Exists(map)&&File.Exists(Parked),"vanilla hides map");
  Apply(current,false,true);
  Assert(!File.Exists(map)&&File.Exists(Parked),"maintenance retains vanilla mode");
  SetMapEnabled(true);
  Assert(Hash(saved)==Hash(File.ReadAllBytes(map))&&!File.Exists(Parked),"restore map byte for byte");
  File.AppendAllText(map,"external");
  try{Apply(null,false,true);throw new Exception("uninstall removed edited map");}catch(IOException){}
  Assert(File.ReadAllBytes(map).Length>saved.Length,"preserve external modifications");
  File.WriteAllBytes(map,saved);
  // Block the third write to force rollback after a successful DLL write.
  Directory.CreateDirectory(PathOf(names[2]));
  try{Apply(current,true,true);throw new Exception("expected conflict");}catch(IOException){}catch(UnauthorizedAccessException){}
  Assert(!File.Exists(PathOf(names[1]))&&!Full&&Hash(File.ReadAllBytes(map))==Hash(saved),"partial write rollback");
  SetMapEnabled(false);
  Apply(null,false,true);
  Assert(!File.Exists(Parked)&&!File.Exists(Active),"uninstall from vanilla");
  return 0;
 }
}
