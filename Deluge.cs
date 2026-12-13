// SPDX-License-Identifier: GPL-2.0-or-later
using System;
using System.IO;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
using System.Reflection;
using System.Linq;
using System.Threading.Tasks;
[assembly:AssemblyCompany("byte")]
[assembly:AssemblyTitle("deluge")]
[assembly:AssemblyProduct("deluge")]
[assembly:AssemblyVersion("0.1.0.0")]
class Deluge : Form {
 static string root=AppDomain.CurrentDomain.BaseDirectory;
 static string data=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"byte","deluge");
 static string card,skin,log,settings;
 string firmware="";
 Label filename,status;
 CheckBox full;
 ComboBox audio;
 Button boot;
 static string Q(string path){return "\""+path+"\"";}
 static string Opt(string path){return Q(path.Replace(",",",,"));}
 static string Engine(string name){return Path.Combine(root,"engine",name+".exe");}
 static ProcessStartInfo Start(string name,string args){
  return new ProcessStartInfo(Engine(name),args){UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=data,RedirectStandardError=true};
 }
 static void Run(string name,string args){
  using(var p=Process.Start(Start(name,args))){
   string err=p.StandardError.ReadToEnd();p.WaitForExit();
   File.AppendAllText(log,name+" exit "+p.ExitCode+Environment.NewLine+err+Environment.NewLine);
   if(p.ExitCode!=0)throw new Exception(name+" failed. "+err.Substring(0,Math.Min(450,err.Length))+"\nSee "+log);
  }
 }
 static void NewCard(string source){
  string temp=Path.Combine(data,Guid.NewGuid()+".img");
  try{
   long size=512L<<20;
   if(source!=null){
    long bytes=Directory.EnumerateFiles(source,"*",SearchOption.AllDirectories).Sum(f=>new FileInfo(f).Length+4096L);
    while(size<bytes*1.25)size*=2;
    if(size>32L<<30)throw new Exception("Choose a smaller card folder (up to 25 GB).");
   }
   using(var f=File.Create(temp))f.SetLength(size);
   Run("mkfs.fat","-F 32 -n DELUGE "+Q(temp));
   if(source==null){
    source=Path.Combine(data,"Empty card");
    foreach(string dir in "SONGS SYNTHS KITS SAMPLES MIDI".Split(' '))Directory.CreateDirectory(Path.Combine(source,dir));
   }
   foreach(string item in Directory.GetFileSystemEntries(source)){
    if((File.GetAttributes(item)&(FileAttributes.Hidden|FileAttributes.System|FileAttributes.ReparsePoint))!=0)continue;
    Run("mcopy","-i "+Q(temp)+" -s -Q -o "+Q(item)+" ::/");
   }
   if(File.Exists(card))File.Replace(temp,card,Path.Combine(data,"Backup-"+Guid.NewGuid()+".img"));
   else File.Move(temp,card);
  }finally{if(File.Exists(temp))File.Delete(temp);}
 }
 static string Args(string fw,bool fullscreen,string driver){
  return "-M deluge -kernel "+Q(fw)+" -name \"deluge by byte\" -serial null -monitor none -drive if=sd,format=raw,file="+Opt(card)
  +" -global deluge-skin.image="+Opt(skin)+" -display gtk,zoom-to-fit=on"+(fullscreen?" -full-screen":"")
  +" -audiodev "+driver+",id=deluge0"+(driver=="none"?"":",in.voices=0,out.buffer-length=80000")+" -global rza1l-ssif.audiodev=deluge0 -global rza1l-ssif.prime-ms=25 -global rza1l-ssif.tx-render-head-auto=on";
 }
 static void Validate(string file){
  if(!File.Exists(file))throw new Exception("Select a Deluge firmware file.");
  string ext=Path.GetExtension(file).ToLowerInvariant();
  using(var f=File.OpenRead(file)){
   byte[] h=new byte[4];f.Read(h,0,4);
   if(ext==".bin" && f.Length>=65536 && f.Length<=3145728 && h[2]==159 && h[3]==229)return;
   if(ext==".elf" && h.SequenceEqual(new byte[]{127,69,76,70}))return;
  }
  throw new Exception("Expected a raw Deluge ARM firmware .bin or an ELF build. Extract any ZIP first.");
 }
 Label Caption(string text,int x,int y,int w,int h,float size){
  var l=new Label{Text=text,Bounds=new Rectangle(x,y,w,h),Font=new Font("Segoe UI",size,FontStyle.Bold),TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true};
  Controls.Add(l);return l;
 }
 Button Btn(string text,int x,int y,int w,Action act){
  var b=new Button{Text=text,Bounds=new Rectangle(x,y,w,42),FlatStyle=FlatStyle.Flat,ForeColor=Color.White,BackColor=Color.FromArgb(44,44,48)};
  b.FlatAppearance.BorderSize=0;Controls.Add(b);
  b.Click+=delegate{try{act();}catch(Exception e){Error(e);}};return b;
 }
 void Error(Exception e){MessageBox.Show(this,e.Message,"deluge",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
 void Choose(string fw){
  Validate(fw);firmware=Path.GetFullPath(fw);filename.Text=Path.GetFileName(fw);boot.Enabled=true;
  status.Text=File.Exists(card)?"Card ready. Close the emulator to return here.":"First boot creates a blank 512 MB card. Import a folder for presets.";
 }
 async void Work(string message,Action act,bool hide){
  Enabled=false;status.Text=message;if(hide)Hide();
  try{await Task.Run(act);status.Text="Ready. Your virtual card is stored in the data folder.";}
  catch(Exception ex){Show();status.Text="Operation failed.";Error(ex);}
  finally{Enabled=true;Show();Activate();}
 }
 void Import(){
  using(var d=new FolderBrowserDialog{Description="Choose the card root containing SONGS, SYNTHS, KITS and SAMPLES."}){
   if(d.ShowDialog()!=DialogResult.OK)return;
   string path=d.SelectedPath;
   if((data+"\\").StartsWith(path.TrimEnd('\\')+"\\",StringComparison.OrdinalIgnoreCase))throw new Exception("Choose a separate card folder outside the app data.");
   if(File.Exists(card)&&MessageBox.Show("Back up the active image and switch to a new card from this folder?","Import",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
   Work("Copying the SD folder into a new image...",()=>NewCard(path),false);
  }
 }
 void Export(){
  using(var d=new FolderBrowserDialog{Description="Choose a destination. A new subfolder will be created."}){
   if(!File.Exists(card))throw new Exception("Boot or import a card first.");
   if(d.ShowDialog()!=DialogResult.OK)return;
   string dir=Directory.CreateDirectory(Path.Combine(d.SelectedPath,"Deluge-"+Guid.NewGuid().ToString("N").Substring(0,8))).FullName;
   Work("Exporting the card...",()=>Run("mcopy","-i "+Q(card)+" -s ::/* "+Q(dir)),false);
  }
 }
 void Boot(){
  Validate(firmware);
  File.WriteAllLines(settings,new[]{firmware,full.Checked.ToString(),audio.SelectedIndex.ToString()});
  string args=Args(firmware,full.Checked,audio.SelectedItem.ToString());
  Work("Starting...",delegate{
   if(!File.Exists(card))NewCard(null);
   Panel.Make(skin);Run("qemu-system-arm",args);
  },true);
 }
 Deluge(string[] argv){
  Text="deluge   /   byte";ClientSize=new Size(702,375);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
  StartPosition=FormStartPosition.CenterScreen;Font=new Font("Segoe UI",10,FontStyle.Bold);
  BackColor=Color.FromArgb(218,213,201);ForeColor=Color.FromArgb(39,39,42);
  Caption("deluge",26,8,205,68,34);Caption("[ byte ]",588,23,100,40,16).ForeColor=Color.Sienna;
  Caption("FIRMWARE   /   BIN OR ELF",32,89,430,22,9);
  filename=Caption("Select or drop your OLED firmware",32,117,471,42,11);
  filename.BackColor=Color.FromArgb(24,24,26);filename.ForeColor=Color.FromArgb(255,189,100);filename.Padding=new Padding(10,0,0,0);
  Btn("Browse...",515,117,155,delegate{using(var d=new OpenFileDialog{Filter="Deluge firmware|*.bin;*.elf"})if(d.ShowDialog()==DialogResult.OK)Choose(d.FileName);});
  Btn("Import SD folder",32,177,162,Import);Btn("Export SD",204,177,136,Export);
  Btn("Data folder",350,177,153,()=>Process.Start("explorer.exe",Q(data)));
  full=new CheckBox{Text="Full screen",Checked=true,Bounds=new Rectangle(515,177,155,42)};Controls.Add(full);
  Caption("AUDIO",32,244,80,36,10);
  audio=new ComboBox{Bounds=new Rectangle(113,248,138,35),DropDownStyle=ComboBoxStyle.DropDownList};
  audio.Items.AddRange(new object[]{"sdl","dsound","none"});audio.SelectedIndex=0;Controls.Add(audio);
  boot=Btn("Start deluge",350,241,320,Boot);boot.BackColor=Color.FromArgb(176,73,20);boot.Enabled=false;
  status=Caption("Choose your firmware to begin.",32,305,638,46,10);
  AllowDrop=true;DragEnter+=(s,e)=>{if(e.Data.GetDataPresent(DataFormats.FileDrop))e.Effect=DragDropEffects.Copy;};
  DragDrop+=(s,e)=>{try{Choose(((string[])e.Data.GetData(DataFormats.FileDrop))[0]);}catch(Exception ex){Error(ex);}};
  FormClosing+=(s,e)=>{if(!Enabled && e.CloseReason==CloseReason.UserClosing)e.Cancel=true;};
  if(File.Exists(settings)){
   var a=File.ReadAllLines(settings);
   if(a.Length==3){full.Checked=a[1]!="False";audio.SelectedIndex=a[2]=="1"?1:a[2]=="2"?2:0;if(File.Exists(a[0]))try{Choose(a[0]);}catch{status.Text="Reselect firmware.";}}
  }
  if(argv.Length>0)Choose(argv[0]);
 }
 [STAThread] static int Main(string[] argv){
  bool test=argv.Length>0 && argv[0]=="--test";
  try{
   if(test)data=Path.Combine(root,"test-"+Guid.NewGuid());
   Directory.CreateDirectory(data);card=Path.Combine(data,"card.img");skin=Path.Combine(data,"panel.png");log=Path.Combine(data,"engine.log");settings=Path.Combine(data,"settings.txt");
   if(test){
    Panel.Make(skin);NewCard(null);Run("qemu-system-arm","-M help");
    if(argv.Length>1)Validate(argv[1]);
    File.WriteAllText(Path.Combine(root,"test-result.txt"),data);return 0;
   }
   bool first;
   using(var m=new System.Threading.Mutex(true,@"Local\byte.deluge",out first)){
    if(!first)throw new Exception("deluge is already open.");
    Application.EnableVisualStyles();Application.Run(new Deluge(argv));
   }
   return 0;
  }catch(Exception ex){if(test)File.WriteAllText(Path.Combine(root,"test-error.txt"),ex.ToString());else MessageBox.Show(ex.Message,"deluge");return 1;}
 }
}
