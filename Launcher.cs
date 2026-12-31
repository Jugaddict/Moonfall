using System;
using System.IO;
using System.IO.Compression;
using System.Drawing;
using System.Linq;
using System.Diagnostics;
using System.Reflection;
using System.Net;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Threading.Tasks;

class Launcher:Form {
 const string Feed="https://raw.githubusercontent.com/Jugaddict/Moonfall/main/";
 static readonly string[] names={@"levelpacks\Moonfall.pak",@"mods\Moonfall.dll","Haggle.exe","Moonfall-Notices.txt"};
 static string root;
 static string PathOf(string file)=>Path.Combine(root,file);
 static string State=>PathOf("Moonfall-Install");
 static byte[] Resource(string name){
  using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
  using(var data=new MemoryStream()){stream.CopyTo(data);return data.ToArray();}
 }
 static string Hash(byte[] data){using(var s=SHA256.Create())return BitConverter.ToString(s.ComputeHash(data)).Replace("-","");}
 static string Detect(){
  string ReadKey(string path,string name,object unused){try{return (string)Registry.GetValue(path,name,null);}catch{return null;}} var steam=ReadKey(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath",null)??
   ReadKey(@"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam","InstallPath",null)??@"C:\Program Files (x86)\Steam";
  var vdf=Path.Combine(steam,@"steamapps\libraryfolders.vdf");
  foreach(var dir in new[]{steam}.Concat(Regex.Matches(File.Exists(vdf)?File.ReadAllText(vdf):"","\"path\"\\s+\"([^\"]+)\"").Cast<Match>().Select(m=>m.Groups[1].Value.Replace(@"\\",@"\")))){
   string p=Path.Combine(dir,@"steamapps\common\Peggle Nights");
   if(File.Exists(Path.Combine(p,"PeggleNights.exe")))return p;
  }
  return null;
 }
 class Pack{
  public byte[][] data=new byte[4][];
  public Version version;
  public string notes;
  public Pack(byte[] zip){
   using(var z=new ZipArchive(new MemoryStream(zip))){
    byte[] Read(string name){
     var item=z.GetEntry(name);
     if(item==null||item.Length>16000000)throw new InvalidDataException(name);
     using(var ms=new MemoryStream())using(var s=item.Open()){s.CopyTo(ms);return ms.ToArray();}
    }
    for(int i=0;i<4;i++)data[i]=Read(Path.GetFileName(names[i]));
    version=Version.Parse(System.Text.Encoding.ASCII.GetString(Read("version.txt")).Trim());
    notes=System.Text.Encoding.UTF8.GetString(Read("Changes.txt"));
   }
  }
 }
 static Pack Validate(byte[] bytes,string expected,Version version){if(Hash(bytes)!=expected)throw new InvalidDataException("Update hash mismatch.");var p=new Pack(bytes);if(p.version!=version)throw new InvalidDataException("Version mismatch.");return p;}
 static bool Managed(int i,bool full)=>full||i==0||i==3;
 static string Active=>Path.Combine(State,"active.zip");
 static string Previous=>Path.Combine(State,"previous.zip");
 static bool Full=>File.Exists(Path.Combine(State,"character"));
 static void Apply(byte[] bytes,bool full,bool test=false){
  if(!test){
   if(root==null||!File.Exists(PathOf("PeggleNights.exe")))throw new Exception("Select the Peggle Nights folder.");
   foreach(string p in new[]{"PeggleNights","Haggle","popcapgame1"})
    if(Process.GetProcessesByName(p).Length>0)throw new Exception("Close Peggle and Haggle before changing files.");
   if(full&&Hash(File.ReadAllBytes(PathOf("PeggleNights.exe")))!="98BB17B774EAF6EEB07DF5979E1F008846722C73DD31C0A6E2EEDE6933C38352")throw new Exception("Unverified game build. Use map only.");
  }
  var next=bytes==null?null:new Pack(bytes);
  var old=File.Exists(Active)?new Pack(File.ReadAllBytes(Active)):null;
  var paths=names.Select(PathOf).Concat(new[]{Active,Previous,Path.Combine(State,"character")}).ToArray();
  foreach(string folder in new[]{State,PathOf("mods"),PathOf("levelpacks")})
   if(Directory.Exists(folder)&&(File.GetAttributes(folder)&FileAttributes.ReparsePoint)!=0)throw new IOException("Linked folders are unsupported.");
  bool had=Full;
  for(int i=0;i<4;i++){
   if(!File.Exists(paths[i]))continue;
   bool owned=old!=null&&Managed(i,had);
   if(!owned&&next!=null&&Managed(i,full))throw new IOException("Already present, left untouched: "+names[i]);
   if(owned&&Hash(File.ReadAllBytes(paths[i]))!=Hash(old.data[i]))throw new IOException("Externally modified, left untouched: "+names[i]);
  }
  var before=paths.Select(p=>File.Exists(p)?File.ReadAllBytes(p):null).ToArray();
  var changed=new System.Collections.Generic.List<int>();
  void Write(int i,byte[] b){
   var p=paths[i];
   if(b==null){if(File.Exists(p))File.Delete(p);return;}
   Directory.CreateDirectory(Path.GetDirectoryName(p));
   var tmp=p+"."+Guid.NewGuid().ToString("N");
   try{File.WriteAllBytes(tmp,b);if(File.Exists(p))File.Replace(tmp,p,null);else File.Move(tmp,p);}
   finally{if(File.Exists(tmp))File.Delete(tmp);}
  }
  void Set(int i,byte[] b){Write(i,b);changed.Add(i);}
  try{
   for(int i=0;i<4;i++){
    if(next!=null&&Managed(i,full))Set(i,next.data[i]);
    else if(old!=null&&Managed(i,had))Set(i,null);
   }
   if(next==null)Set(5,null);
   else if(old!=null&&Hash(before[4])!=Hash(bytes))Set(5,before[4]);
   Set(6,next!=null&&full?new byte[]{1}:null);
   Set(4,bytes);
  }catch{changed.Reverse();foreach(int i in changed)Write(i,before[i]);throw;}
 }
 Label status=new Label();
 Button update;
 byte[] bundle;
 static bool Ask(string msg)=>MessageBox.Show(msg,"Moonfall",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes;
 void ShowState(){
  status.Text=root==null?"Choose the folder containing PeggleNights.exe":(File.Exists(Active)?"Installed "+new Pack(File.ReadAllBytes(Active)).version+(Full?"   /   Akari enabled":"   /   Map only"):"Ready to install")+"    •    "+root;
 }
 void Launch(bool guest){
  if(!guest){Process.Start("steam://run/3540");return;}
  if(!Full||!File.Exists(Active))throw new Exception("Install the experimental character first.");
  var pack=new Pack(File.ReadAllBytes(Active));
  foreach(int i in new[]{1,2})if(Hash(File.ReadAllBytes(PathOf(names[i])))!=Hash(pack.data[i]))throw new Exception("Loader or plugin mismatch.");
  if(!File.Exists(PathOf(@"mods\cache.bin"))&&!Ask("First Haggle setup closes the running Peggle Nights and PopCap helper and moves its runtime to mods/cache.bin. Save your game and close other PopCap games. Start Nights through Steam, wait for the menu and then click Yes. Continue?"))return;
  var start=new ProcessStartInfo(PathOf("Haggle.exe")){WorkingDirectory=root,UseShellExecute=false};
  start.EnvironmentVariables["MOONFALL_AKARI"]="1";Process.Start(start);
 }
 async Task Check(bool manual){
  update.Enabled=false;
  try{
   using(var client=new WebClient()){
    client.Headers["User-Agent"]="Moonfall-Launcher";
    var lines=(await client.DownloadStringTaskAsync(Feed+"latest.txt")).Trim().Split('\n');
    var v=Version.Parse(lines[0].Trim());
    if(v<=new Pack(bundle).version){update.Text="Check updates";if(manual)MessageBox.Show("Latest available pack: "+v);return;}
    update.Text="Get "+v;
    if(!manual)return;
    var download=await client.DownloadDataTaskAsync(Feed+"Moonfall.zip");
    Validate(download,lines[1].Trim(),v);
    if(Ask(new Pack(download).notes+"\nInstall "+v+" from Jugaddict/Moonfall?")){
     Apply(download,Full);bundle=download;ShowState();update.Text="Check updates";
    }
   }
  }catch(Exception e){if(manual)MessageBox.Show(e.Message);else update.Text="Retry updates";}
  finally{update.Enabled=true;}
 }
 Launcher(){
  bundle=Resource("pack");
  if(root!=null&&File.Exists(Active))bundle=File.ReadAllBytes(Active);
  Text="Moonfall   /   Peggle Nights";ClientSize=new Size(770,438);StartPosition=FormStartPosition.CenterScreen;
  BackColor=Color.FromArgb(16,22,46);ForeColor=Color.White;Font=new Font("Segoe UI",10);
  Controls.Add(new PictureBox{Bounds=new Rectangle(20,20,284,284),Image=new Bitmap(new MemoryStream(Resource("art"))),SizeMode=PictureBoxSizeMode.Zoom});
  void TextAt(string text,int y,int h,float size,Color c){Controls.Add(new Label{Text=text,Bounds=new Rectangle(326,y,434,h),Font=new Font("Segoe UI",size,FontStyle.Bold),ForeColor=c});}
  TextAt("MOONFALL   /   SHRINE",20,25,10,Color.Aquamarine);
  TextAt("Akari",43,53,27,Color.White);
  TextAt("Lunar Echo   •   Green pegs split your shot and grant a guide next turn. Press F8 for the guest roster.",100,76,11,Color.LightSteelBlue);
  Button Add(string caption,int x,int y,int w,Action action){
   var b=new Button{Text=caption,Bounds=new Rectangle(x,y,w,40),FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(36,49,83)};
   b.FlatAppearance.BorderSize=0;b.Click+=(s,e)=>{try{action();}catch(Exception ex){MessageBox.Show(ex.Message,"Moonfall");}};Controls.Add(b);return b;
  }
  Add("Install map only",326,183,202,()=>{Apply(bundle,false);ShowState();});
  Add("Install Akari (beta)",540,183,210,()=>{if(Ask("Install the map, experimental plug-in and third-party Haggle loader? This build has not been play-tested. Use a separate game profile.")){Apply(bundle,true);ShowState();}});
  Add("Play via Steam",326,234,202,()=>Launch(false));
  Add("Play as Akari",540,234,210,()=>Launch(true)).BackColor=Color.Teal;
  TextAt("97 PEGS    /    QUICK PLAY",283,28,10,Color.Aquamarine);
  update=Add("Check updates",20,323,145,async()=>await Check(true));
  Add("Repair",173,323,95,()=>{Apply(bundle,Full);ShowState();});
  Add("Roll back",276,323,108,()=>{var b=File.ReadAllBytes(Previous);Apply(b,Full);bundle=b;ShowState();});
  Add("Notes",392,323,95,()=>MessageBox.Show(new Pack(bundle).notes));
  Add("Folder",495,323,95,()=>{using(var d=new FolderBrowserDialog())if(d.ShowDialog()==DialogResult.OK&&File.Exists(Path.Combine(d.SelectedPath,"PeggleNights.exe"))){root=d.SelectedPath;bundle=File.Exists(Active)?File.ReadAllBytes(Active):Resource("pack");ShowState();}});
  Add("Uninstall",598,323,152,()=>{if(Ask("Remove managed files? Saves, other mods and Haggle's runtime cache stay in place.")){Apply(null,false);ShowState();}});
  status.Bounds=new Rectangle(20,380,730,54);status.ForeColor=Color.LightSteelBlue;Controls.Add(status);ShowState();
  Shown+=async(s,e)=>await Check(false);
 }
 [STAThread] static int Main(string[] args){
  Application.EnableVisualStyles();root=Detect();
  if(args.Length>0&&args[0]=="--test"){
   Console.WriteLine(root);
   root=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());
   var data=Resource("pack");
   Validate(data,Hash(data),new Pack(data).version);try{Validate(data,"bad",new Pack(data).version);return 7;}catch(InvalidDataException){} Apply(data,false,true);
   if(File.Exists(PathOf(names[1])))return 1;
   Apply(data,true,true);
   File.Delete(PathOf(names[1]));Apply(data,true,true);
   if(!File.Exists(PathOf(names[1])))return 2;
   var altered=data.Concat(new byte[]{0}).ToArray();
   Apply(altered,true,true);Apply(File.ReadAllBytes(Previous),true,true);
   if(Hash(File.ReadAllBytes(Active))!=Hash(data))return 3;
   Apply(null,false,true);
   if(names.Any(n=>File.Exists(PathOf(n))))return 4;
   File.WriteAllText(PathOf(names[2]),"other");
   try{Apply(data,true,true);return 5;}catch(IOException){}
   if(File.ReadAllText(PathOf(names[2]))!="other")return 6;
   using(var f=new Launcher()){}
   Console.WriteLine("PASS install, switch, repair, rollback, uninstall, conflict protection, UI");return 0;
  }
  try{Application.Run(new Launcher());return 0;}catch(Exception ex){MessageBox.Show(ex.Message);return 1;}
 }
}


