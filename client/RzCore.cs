// RzCore PC-Checker client (consent-based). Build with build.bat (Windows' built-in csc.exe).
using System;using System.Collections.Generic;using System.Diagnostics;using System.Drawing;using System.Drawing.Drawing2D;using System.Drawing.Imaging;using System.IO;using System.Net;using System.Reflection;using System.Runtime.InteropServices;using System.Text;using System.Threading;using System.Windows.Forms;using Microsoft.Win32;
class RzCore:Form{
 const string SERVER="http://localhost:3000"; // put your public https:// server URL here before building
 const int W=580,H=440,MAXF=1000;
 // the keyword lists below are XOR+Base64 at rest so a quick "strings RzCore.exe" dump does not
 // hand a cheat dev the exact list of names we check for — decoded once into memory at startup.
 // IMPORTANT: this block must stay BEFORE the lists that call Dx(), C# runs field initializers
 // top-to-bottom and DK must already hold its value the first time Dx() is called below.
 static readonly byte[] DK=Encoding.ASCII.GetBytes("RZCOREKEY");
 static string Dx(string b64){var raw=Convert.FromBase64String(b64);var c=new char[raw.Length];for(int i=0;i<raw.Length;i++)c[i]=(char)(raw[i]^DK[i%DK.Length]);return new string(c);}
 // ---- detection lists: category, base severity (3 severe, 2 high, 1 medium), keywords ----
 static readonly string[][] REnc={
  new[]{"Cheat Menus & Sellers","3",Dx("OT86PDc3"),Dx("IS8wLjwq"),Dx("ID8nKjwiIis8"),Dx("ID8nbzcrLCw3Nw=="),Dx("ID8nYjcrLCw3Nw=="),Dx("Ny8vKjw="),Dx("PzUnIjcrPg=="),Dx("PzUnbz8gJTA="),Dx("MzMuLT0x"),Dx("JigqKDUgOSc2Jg=="),Dx("JTsvIzokKC4="),Dx("Pi8iKiogKDAtPSg="),Dx("Pi8ibzc9LiYsJjUx"),Dx("ITMvKjwxKiw0"),Dx("ITMvKjwxayQwPw=="),Dx("MTImLiYpJCQ9Nyg="),Dx("MTImLiZlJyo4Nj8x"),Dx("NTUnIj0hLg=="),Dx("NykzJzMmIA=="),Dx("NykzbzokKC4="),Dx("PDsuKiYkLDZ5OjsgJA=="),Dx("MTIiIiEtKiYy"),Dx("IDsnLiAtKiYy"),Dx("IDsnLiBlIyQ6OQ=="),Dx("ISomKjYtKiYy"),Dx("ISomKjZlIyQ6OQ=="),Dx("PDUgIzs1ay04MTE="),Dx("Jj8vKiIqOTExMzko"),Dx("JD8rJjEpLjYpMy0tKiBlIyQ6OQ==")},
  new[]{"FiveM Cheat Loaders & Menus","3",Dx("JjMiKD0="),Dx("Zmhz"),Dx("PDU1LnIoLiss"),Dx("PDU1Lj8gJTA="),Dx("KD8tJiYtayg8PC8="),Dx("KD8tJiYtJiA3Jw=="),Dx("IjIiISYqJmU0NzQ2"),Dx("IjIiISYqJig8PC8="),Dx("PT46PCEgMmU0NzQ2"),Dx("PT46PCEgMig8PC8="),Dx("OzQlJjwsPzx5Pz8tOg=="),Dx("OzQlJjwsPzw0NzQ2"),Dx("ITMvKjwxPCQrNw=="),Dx("ITMvKjwxZjI4ID8="),Dx("PDMkJyYtKjIycjcmISc="),Dx("PDMkJyYtKjIyPz8tOg=="),Dx("IDs1KjwmIyA4Jg=="),Dx("IDs1KjxlKC08My4="),Dx("ITEqKz8gJTA="),Dx("ITEqK3IoLiss"),Dx("NDM1Kj9lJio9cjcmISc="),Dx("NDM1Kj8oLiss"),Dx("NDM1Kj9oJiA3Jw=="),Dx("IDskKnIoLiss"),Dx("IDskKj8gJTA="),Dx("OjUxJigqJWU0NzQ2"),Dx("OjUxJigqJSg8PC8="),Dx("NzYmLCY3JCt5Pz8tOg=="),Dx("NzYmLCY3JCs0NzQ2"),Dx("JDUxOzc9ayg8PC8="),Dx("JDUxOzc9JiA3Jw=="),Dx("PD87bz8gJTA="),Dx("PD87IjcrPg=="),Dx("MyomN3IoLiss"),Dx("MyomNz8gJTA="),Dx("IjIsKjwsM2U0NzQ2"),Dx("IjIsKjwsMyg8PC8="),Dx("ITIiKz0yayg8PC8="),Dx("ITIiKz0yJiA3Jw=="),Dx("IigqIjdlJiA3Jw=="),Dx("IigqIjcoLiss"),Dx("NzY6PDswJmU0NzQ2"),Dx("NzY6PDswJig8PC8="),Dx("NDM1Kj9lLj0tNygtLj4="),Dx("NDM1Kj8gMzE8IDQiIw=="),Dx("NDM1Kj9lIistNygtLj5lKC08My4=")},
  new[]{"CS:GO / CS2 Cheats","3",Dx("MzMuODM3Lg=="),Dx("PD81KiApJDY8"),Dx("NTsuKiEgJTY8fCo2LQ=="),Dx("ITEmKiZrKCY="),Dx("PTQmOzM1ZTYs"),Dx("PTQmOzM1ZSAhNw=="),Dx("PDM7ODM3Lg=="),Dx("NDs3Lj4sPzx3JTMt"),Dx("Pj8kKjwhPCQrNw=="),Dx("ISoqPSYtKiYy"),Dx("OzQ3KiAsPig="),Dx("IjYiKCcgKC08My4="),Dx("MSkkIHImIyA4Jg=="),Dx("MSlxbzEtLiQt"),Dx("MSkkIDEtLiQt"),Dx("MSlxLDogKjE="),Dx("MSkkIDokKC4="),Dx("MSlxJzMmIA=="),Dx("MSkkIHItKiYy"),Dx("MSlxbzokKC4="),Dx("PzMnITsiIzF3Ozc=")},
  new[]{"Roblox Executors","3",Dx("ISMtLiI2Lj0="),Dx("ISMtLiI2LmUh"),Dx("ISMtLiI2Lhoh"),Dx("OSgtI3wgMyA="),Dx("OSgtIw0="),Dx("OSgtIyE2"),Dx("OSgtI3IgMyA6Jy4sPQ=="),Dx("NDY2Nyc2"),Dx("ODAwPz4qIjE="),Dx("ITkxJiIxPCQrNw=="),Dx("ITkxJiIxZjI4ID8="),Dx("ITMxJyc3Pw=="),Dx("ITUvLiAkKSo2Jik3PTM1OyAr"),Dx("ITUvLiAkayAhNzk2Oz03"),Dx("JTs1KnIgMyA6Jy4sPQ=="),Dx("JTs1Kjc9LiYsJjUx"),Dx("JTs1KjAqJDEqJigiPyIgOQ=="),Dx("Nj8vOzMgMyA6Jy4sPQ=="),Dx("Nj8vOzNlLj08MS83ICA="),Dx("OiMnPT0iLit5NyImLCcxJDc="),Dx("OiMnPT0iLis0"),Dx("MyggKic2az0="),Dx("MyggKic2Mw=="),Dx("PSI6KDcrPg=="),Dx("NywsIXIgMyA6Jy4sPQ=="),Dx("MT8vKiA8ayAhNzk2Oz03"),Dx("IDUhIz09ayAhNzk2Oz03"),Dx("IDUhIz09Lj08MS83ICA="),Dx("IDUhIz09ayAhIjYsJiY="),Dx("IDUhIz09Lj0pPjUqOw=="),Dx("IDg7Kio1JyowJg=="),Dx("IDg7bzc9LiYsJjUx"),Dx("PzsgPCIpJCwt"),Dx("JDsvNiEg"),Dx("Kj8tIHIgMyA6Jy4sPQ=="),Dx("IS0qKSZlLj08MS83ICA="),Dx("JD8vIDEsPzx5NyImLCcxJDc=")},
  new[]{"Injectors & Mappers","3",Dx("OzQpKjExJDc="),Dx("OT4uLiI1Ljc="),Dx("Kj8tICFrLj08"),Dx("Kj8tICFzfw=="),Dx("NyI3PTcoLiw3OD8gOz03"),Dx("NjYvJjwvLiYt"),Dx("PzstOjMpJiQp"),Dx("PzstOjMpayg4Ig=="),Dx("IigsLDc2OCw3OD8gOw==")},
  new[]{"Spoofers","3",Dx("ISosIDQgOQ=="),Dx("Oi0qK3ImIyQ3NT8x"),Dx("Oi0qKzEtKis+Nyg="),Dx("IT8xJjMpayYxMzQkKiA="),Dx("PzsgLDokJSI8IA==")},
  new[]{"Security Blockers","3",Dx("Nj8lKjwhLjc6PTQ3PT0p"),Dx("Nj8lKjwhLjd5MTUtOyAqJw=="),Dx("NjksISY3JCk="),Dx("Nj8lKjwhLjcrNzcsOTc3"),Dx("Nj8lKjwhLjd5ID8uICQgOQ=="),Dx("NjMwLjApLiE8ND8tKzc3"),Dx("NjMwLjApLmg9NzwmITYgOQ=="),Dx("PDUnKjQgJSE8IA=="),Dx("PDVuKzcjLis9Nyg="),Dx("JTMtKz0yOCE8ND8tKzc3OSA0PSwmPQ=="),Dx("JT4xKj8qPSAr"),Dx("JzsgLSs1KjYq"),Dx("NjMwLjApLjIwPD4sOCEhLiM8PD4mPQ==")},
  new[]{"Vulnerable Drivers","1",Dx("Oys1OGRxLg=="),Dx("MTszLD0oZTYgIQ=="),Dx("NT4xOXw2MjY="),Dx("Njg2OzspFHcGYQ=="),Dx("Nig1IjM1"),Dx("PSkxIz0kLyAr"),Dx("PzI6PyAqPw=="),Dx("My4qIz4ufXE="),Dx("PC4qID4sKQ=="),Dx("JTQhJj02"),Dx("MCkuKj8="),Dx("OSoxIDEgODYxMzkoKiA=")},
  new[]{"Memory & Debug Tools","2",Dx("MTImLiYgJSIwPD8="),Dx("MTImLiZlLis+OzQm"),Dx("IigsLDc2OC04MTEmPQ=="),Dx("IigsLDc2OGUxMzkoKiA="),Dx("Kmx3KzAi"),Dx("KmlxKzAi"),Dx("PTYvNjYnLA=="),Dx("ID8gIzM2OGs3Ny4="),Dx("ID8gIzM2OGs8Kj8="),Dx("ITk6Iz4kZSAhNw=="),Dx("NjQwPys="),Dx("Oz4ieWZrLj08"),Dx("NTIqKyAk")},
  new[]{"Bypass Tools","2",Dx("MCMzLiE2Ljc="),Dx("MCMzLiE2ZSAhNw=="),Dx("MCMzLiE2ZSE1Pg=="),Dx("MCMzLiE2ZTYgIQ=="),Dx("JzQhLjwrLjc=")},
  new[]{"Trace Cleaners","1",Dx("MTkvKjMrLjc="),Dx("MDYmLjEtKSwt"),Dx("IigqOTM/Ljc="),Dx("NywmISYpJCI6Pj8iIQ=="),Dx("JyktLD4gKis8IA=="),Dx("MTYmLiApJCIq")},
  new[]{"Macros & Clickers","1",Dx("My83IDEpIiYyNyg="),Dx("My83IHImJyw6OT8x"),Dx("My83IDoqPy48Kw=="),Dx("KjcsOiEg"),Dx("KncuICc2Lg=="),Dx("PDUxKjEqIik="),Dx("PDVjPTcmJCw1"),Dx("IDszJjYjIjc8"),Dx("IDszJjZlLSwrNw==")},
  new[]{"Remote Access Tools","1",Dx("MzQ6Kzc2IA=="),Dx("Jj8iIiQsLjI8IA=="),Dx("IC8wOzYgOC4="),Dx("JzY3PTMzIiAuNyg="),Dx("ID8uICYgOyY=")}};
 // web / DNS list (stricter, so shops and normal sites do not create false alarms)
 static readonly string[][] WBEnc={
  new[]{"Cheat Menus & Sellers","3",Dx("OT86PDc3"),Dx("IS8wLjwq"),Dx("ID8nKjwiIis8"),Dx("ID8nYjcrLCw3Nw=="),Dx("ID8nbzcrLCw3Nw=="),Dx("Ny8vKjw="),Dx("NDM1Kj9lKC08My4="),Dx("NDM1Kj9lIyQ6OQ=="),Dx("NDM1Kj8tKiYy"),Dx("Pi8ibzc9LiYsJjUx"),Dx("Pi8iKiogKDAtPSg="),Dx("MzMuLT0x"),Dx("JigqKDUgOSc2Jg=="),Dx("JTsvIzokKC4=")},
  new[]{"FiveM Cheat Loaders & Menus","3",Dx("JjMiKD0="),Dx("Zmhzbz8gJTA="),Dx("PDU1LnIoLiss"),Dx("KD8tJiYtayg8PC8="),Dx("IjIiISYqJmU0NzQ2"),Dx("PT46PCEgMmU0NzQ2"),Dx("OzQlJjwsPzx5Pz8tOg=="),Dx("ITMvKjwxPCQrNw=="),Dx("PDMkJyYtKjIycjcmISc="),Dx("IDs1KjwmIyA4Jg=="),Dx("ITEqKz8gJTA="),Dx("NDM1Kj9lJio9cjcmISc="),Dx("IDskKnIoLiss"),Dx("OjUxJigqJWU0NzQ2"),Dx("NzYmLCY3JCt5Pz8tOg=="),Dx("JDUxOzc9ayg8PC8="),Dx("PD87bz8gJTA="),Dx("MyomN3IoLiss"),Dx("IjIsKjwsM2U0NzQ2"),Dx("ITIiKz0yayg8PC8="),Dx("IigqIjdlJiA3Jw=="),Dx("NzY6PDswJmU0NzQ2"),Dx("NDM1Kj9lLj0tNygtLj5lKC08My4=")},
  new[]{"Spoofers & Unban","3",Dx("Oi0qK3I2Oyo2ND8x"),Dx("Oi0qK382Oyo2ND8x"),Dx("ISosIDQgOQ=="),Dx("NDM1Kj9lPis7MzQ="),Dx("JzQhLjxlLSwvNzc="),Dx("NDM1Kj9lKTwpMykw"),Dx("MDstbzA8OyQqIQ==")},
  new[]{"Injectors & Mappers","3",Dx("NjYvbzsrISA6JjUx"),Dx("OT4uLiI1Ljc="),Dx("Kj8tICFlIiszNzk3ICA="),Dx("NyI3PTcoLmUwPDAmLCYqOQ==")},
  new[]{"Security Blockers","3",Dx("Nj8lKjwhLjd5ID8uICQgOQ=="),Dx("Nj8lKjwhLjc6PTQ3PT0p"),Dx("NjMwLjApLmU9NzwmITYgOQ=="),Dx("JTMtKz0yOGU9NzwmITYgOWUrNzcsOTc3")},
  new[]{"CS:GO / CS2 Cheats","3",Dx("MzMuODM3Lg=="),Dx("PD81KiApJDY8"),Dx("NTsuKiEgJTY8fCo2LQ=="),Dx("PDM7ODM3Lg=="),Dx("PTQmOzM1ZTYs"),Dx("ITEmKiZrKCY="),Dx("NDs3Lj4sPzx3JTMt")},
  new[]{"Roblox Executors","3",Dx("ISMtLiI2Lj0="),Dx("ODAwPz4qIjE="),Dx("ITkxJiIxPCQrNw=="),Dx("ITMxJyc3Pw=="),Dx("NDY2NyYgKig="),Dx("IDUhIz09ayAhNzk2Oz03"),Dx("IDUhIz09ayAhIjYsJiY="),Dx("IDUhIz09Lj08MS83ICA="),Dx("PzsgPCIpJCwt"),Dx("JTs1KnIgMyA6Jy4sPQ=="),Dx("OSgtI3w=")},
  new[]{"Cheat Forums","2",Dx("JzQoIT0yJSYxNzs3PA=="),Dx("NzYqOzc1PTU8ICk="),Dx("PyokJ3wrLjE="),Dx("MTImLiYgJSIwPD9tICAi"),Dx("NS8qKzchIyQ6OTMtKA==")}};
 static readonly string[][] R=REnc;
 static readonly string[][] WB=WBEnc;
 static readonly string[] STG={"Processes","Recent & Prefetch","Drives & files","Recycle Bin","Deletion history","Windows event logs","Security settings","Browser & DNS","Execution traces"};
 static readonly string[] STS={"Running programs","Opened & executed items","File names + cheat signatures","Recently deleted","Windows deletion journal","Cleared logs, drivers, Defender","Defender, test-signing, drivers","History, DNS and browser memory","Registry run history"};
 static readonly string[] AR={".zip",".rar",".7z",".iso"};
 static readonly string[] EX={".exe",".dll",".sys",".bat",".cmd",".ps1",".asi",".lua",".scr",".msi",".zip",".rar",".7z",".iso"};
 static readonly string[] SK={"\\extensions\\","\\node_modules\\","\\site-packages\\","\\user data\\","\\winsxs\\","\\windowsapps\\","\\.vscode\\","\\servicing\\"};
 static bool Ar(string n){return Array.IndexOf(AR,Path.GetExtension(n??"").ToLower())>=0;}
 // keywords short/common enough to collide with legit software (e.g. "keyser" inside "keyserver.exe",
 // a FlexLM license-server process many legit apps ship; "redengine" inside CD Projekt Red's game engine
 // files for Witcher 3 / Cyberpunk 2077; "nixware"/"fluxus" inside unrelated dev libraries) must match a
 // whole token, not just appear anywhere in the string. They are also too generic to trust as raw bytes
 // inside a binary, so the on-disk signature scan skips them and relies on name/process/registry instead.
 static readonly string[] AMBIG={Dx("OT86PDc3"),Dx("ID8nKjwiIis8"),Dx("NDY2Nyc2"),Dx("IS8wLjwq"),Dx("Ny8vKjw="),Dx("Zmhz"),Dx("JjMiKD0="),Dx("PDM7ODM3Lg==")};
 static bool TokenMatch(string n,string kw){
  foreach(var t in System.Text.RegularExpressions.Regex.Split(n,"[^a-z0-9]+")){
   if(t.Length==0)continue;
   if(t==kw)return true;
   // allow a numeric/version suffix on the real keyword (redengine2, keyser_v3) but not a longer
   // unrelated word that merely starts with it (keyserver, redenginelauncher)
   if(t.StartsWith(kw,StringComparison.Ordinal)&&t.Length>kw.Length&&(char.IsDigit(t[kw.Length])||t[kw.Length]=='_'))return true;
  }
  return false;}
 static string[] M(string n){n=(n??"").ToLower();foreach(var r in R)for(int i=2;i<r.Length;i++){bool amb=Array.IndexOf(AMBIG,r[i])>=0;if(amb?TokenMatch(n,r[i]):n.Contains(r[i]))return r;}return null;}
 static string[] MW(string n){n=(n??"").ToLower();foreach(var r in WB)for(int i=2;i<r.Length;i++)if(n.Contains(r[i]))return r;return null;}
 static bool Ex(string n){return Array.IndexOf(EX,Path.GetExtension(n??"").ToLower())>=0;}
 static bool Sk(string p){p=(p??"").ToLower();foreach(var s in SK)if(p.Contains(s))return true;return false;}
 [DllImport("user32.dll")]static extern bool ReleaseCapture();
 [DllImport("user32.dll")]static extern IntPtr SendMessage(IntPtr h,int m,int w,int l);
 // ---- state ----
 Bitmap bg,glow;static void Log(Exception ex){lastErr=ex.GetType().Name+": "+ex.Message;try{File.AppendAllText(Path.Combine(Path.GetTempPath(),"rzcore-error.log"),DateTime.Now+" "+ex+"\r\n");}catch{}}
 Image logo;List<string[]> found=new List<string[]>();HashSet<string> seen=new HashSet<string>();
 TextBox pin=new TextBox();volatile bool done=false;volatile int sendSt=0;string sendMsg="",skipped="";static string lastErr="";
 // when the report comes back clean (nothing found at all) there is nothing to review — skip the
 // severity breakdown screen, show just the logo for a moment, and close the app on its own.
 bool clean=false;int closeCd=-1;
 int state=0,tick=0,stg=-1,hov=0;bool agree=false,sent=false;float pct=0,target=0;string status="Enter the session PIN to begin",pinV="";DateTime lastPing=DateTime.MinValue;
 System.Windows.Forms.Timer tm=new System.Windows.Forms.Timer();
 Dictionary<string,Font> fc=new Dictionary<string,Font>();
 static readonly Color RED=Color.FromArgb(245,43,53),RED2=Color.FromArgb(255,115,107),OK=Color.FromArgb(61,220,151),MU=Color.FromArgb(150,150,156),MU2=Color.FromArgb(96,96,102);
 readonly Rectangle rGo=new Rectangle(160,276,260,42),rRetry=new Rectangle(130,250,150,40),rAgree=new Rectangle(130,324,320,34);
 [STAThread]static void Main(){try{if(!new System.Security.Principal.WindowsPrincipal(System.Security.Principal.WindowsIdentity.GetCurrent()).IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator)){Process.Start(new ProcessStartInfo(Application.ExecutablePath){Verb="runas",UseShellExecute=true});return;}}catch{return;}
  Application.EnableVisualStyles();Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
  Application.ThreadException+=(a,e)=>{Log(e.Exception);};AppDomain.CurrentDomain.UnhandledException+=(a,e)=>{Log(e.ExceptionObject as Exception??new Exception("unhandled"));};
  Application.Run(new RzCore());}
 Font F(float s,FontStyle st,bool mono){string k=s+"|"+st+"|"+mono;Font f;if(!fc.TryGetValue(k,out f))fc[k]=f=new Font(mono?"Consolas":"Segoe UI",s,st);return f;}
 static GraphicsPath RR(float x,float y,float w,float h,float r){var p=new GraphicsPath();p.AddArc(x,y,r*2,r*2,180,90);p.AddArc(x+w-r*2,y,r*2,r*2,270,90);p.AddArc(x+w-r*2,y+h-r*2,r*2,r*2,0,90);p.AddArc(x,y+h-r*2,r*2,r*2,90,90);p.CloseFigure();return p;}
 static Color SC(int s){return s>=3?Color.FromArgb(255,75,87):s==2?Color.FromArgb(255,138,61):Color.FromArgb(242,201,76);}
 static string SL(int s){return s>=3?"SEVERE":s==2?"HIGH":"MEDIUM";}
 static Color RC(string r){return r=="Severe"?SC(3):r=="High"?SC(2):r=="Medium"?SC(1):OK;}
 RzCore(){
  Text="RzCore PC-Checker";FormBorderStyle=FormBorderStyle.None;ClientSize=new Size(W,H);StartPosition=FormStartPosition.CenterScreen;DoubleBuffered=true;BackColor=Color.Black;ForeColor=Color.White;Font=new Font("Segoe UI",9.5f);
  try{var st=Assembly.GetExecutingAssembly().GetManifestResourceStream("logo.png");if(st!=null){logo=Image.FromStream(st);using(var bmp=new Bitmap(64,64)){using(var ig=Graphics.FromImage(bmp)){ig.InterpolationMode=InterpolationMode.HighQualityBicubic;ig.DrawImage(logo,0,8,64,47);}Icon=Icon.FromHandle(bmp.GetHicon());}}}catch{}
  try{var asm=Assembly.GetExecutingAssembly();lt=Image.FromStream(asm.GetManifestResourceStream("lt.png"));lp=Image.FromStream(asm.GetManifestResourceStream("lp.png"));}catch{lt=null;lp=null;}
  SetStyle(ControlStyles.AllPaintingInWmPaint|ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer,true);
  Region=new Region(RR(0,0,W,H,22));BuildCache();
  pin.SetBounds(195,212,190,44);pin.MaxLength=6;pin.BorderStyle=BorderStyle.None;pin.TextAlign=HorizontalAlignment.Center;pin.Font=new Font("Consolas",20f,FontStyle.Bold);pin.BackColor=Color.FromArgb(16,16,18);pin.ForeColor=Color.White;
  pin.KeyPress+=(a,e)=>{if(!char.IsControl(e.KeyChar)&&!char.IsDigit(e.KeyChar))e.Handled=true;};
  pin.TextChanged+=(a,e)=>{if(pinErr.Length>0){pinErr="";status="Enter the session PIN to begin";Invalidate();}};Controls.Add(pin);
  SetState(0);
  tm.Interval=40;tm.Tick+=(a,b)=>{tick++;bool mv=Math.Abs(target-pct)>=0.05f||state==2;pct+=(target-pct)*0.12f;if(Math.Abs(target-pct)<0.1f)pct=target;if(state==1&&done){done=false;target=100;stg=STG.Length;SetState(2);StartSend();}if(state==2){status=sendSt==0?"Sending the report to the dashboard...":sendSt==1?"Report sent to the dashboard":"Could not send the report";}if(clean&&closeCd>=0){closeCd--;if(closeCd<=0){Close();return;}}Invalidate();};tm.Start();}


 // server URL: 1) rzcore-server.txt next to the exe  2) URL baked into the exe by /dl/<pin>  3) SERVER above
 static string SRV=GetSrv();
 static string GetSrv(){try{string f=Application.ExecutablePath,c=Path.Combine(Path.GetDirectoryName(f),"rzcore-server.txt");
   if(File.Exists(c)){var u=File.ReadAllText(c).Trim();if(u.StartsWith("http"))return u.TrimEnd('/');}
   using(var fs=new FileStream(f,FileMode.Open,FileAccess.Read,FileShare.ReadWrite)){int n=(int)Math.Min(500,fs.Length);fs.Seek(-n,SeekOrigin.End);var b=new byte[n];fs.Read(b,0,n);string t=Encoding.ASCII.GetString(b);int i=t.LastIndexOf("RZSRV=");
    if(i>=0){int e=t.IndexOf('\n',i);if(e>i){var u=t.Substring(i+6,e-i-6).Trim();if(u.StartsWith("http"))return u.TrimEnd('/');}}}}catch{}return SERVER;}
 // ---- animation Noel : logo eclaire -> le rouge monte -> la loupe inspecte -> reflet et etincelles (meme animation que le site) ----
 Image lt,lp;string pinErr="";bool checking=false;
 static ImageAttributes IA(float a,float add){var m=new ColorMatrix(new float[][]{new float[]{1,0,0,0,0},new float[]{0,1,0,0,0},new float[]{0,0,1,0,0},new float[]{0,0,0,a,0},new float[]{add,add,add,0,1}});var ia=new ImageAttributes();ia.SetColorMatrix(m);return ia;}
 ImageAttributes aDim=IA(.3f,0f),aHalf=IA(.5f,0f),aShine=IA(.55f,.8f);
 static float Sm(float x){x=Math.Max(0f,Math.Min(1f,x));return x*x*(3-2*x);}
 static readonly float[][] KP={new[]{190f,-60f},new[]{-60f,190f},new[]{-230f,215f},new[]{-345f,195f},new[]{-200f,160f},new[]{-60f,140f},new[]{190f,-60f}};
 static readonly float[][] ST={new[]{40f,120f,0f},new[]{150f,62f,.9f},new[]{300f,40f,2.1f},new[]{528f,330f,3.2f},new[]{250f,372f,4.4f},new[]{455f,28f,5.3f}};
 static void DL(Graphics g,Image im,ImageAttributes ia){g.DrawImage(im,new Rectangle(0,0,560,412),0,0,560,412,GraphicsUnit.Pixel,ia);}
 void LogoAnim(Graphics g,float X0,float Y0,float s){
  float t=(tick%330)/330f,f,p=-1f;
  f=t<.05f?0f:t<.3f?Sm((t-.05f)/.25f):t<.94f?1f:1f-Sm((t-.94f)/.06f);
  if(t>.38f&&t<.72f)p=(t-.38f)/.34f;
  var all=g.Save();g.TranslateTransform(X0,Y0);g.ScaleTransform(s,s);g.InterpolationMode=InterpolationMode.HighQualityBicubic;
  var body=g.Save();
  g.TranslateTransform(280,206);g.RotateTransform(1.4f*(float)Math.Sin(tick*.05));g.TranslateTransform(-280,-206+5f*(float)Math.Sin(tick*.08));
  DL(g,lt,aDim);
  for(int w=0;w<2;w++){if(f<=0f)break;float sy=(w==0?418f:430f)-460f*f,ph=tick*(w==0?.13f:.19f)+w*2f,am=w==0?9f:6f;var pts=new List<PointF>();
   for(int x=-10;x<=570;x+=10)pts.Add(new PointF(x,sy+am*(float)Math.Sin(x*.028f+ph)));pts.Add(new PointF(570,480));pts.Add(new PointF(-10,480));
   using(var gp=new GraphicsPath()){gp.AddPolygon(pts.ToArray());var cs=g.Save();g.SetClip(gp,CombineMode.Intersect);DL(g,lt,w==0?aHalf:null);g.Restore(cs);}}
  if(t>.76f&&t<.9f){float bx=-160f+(t-.76f)/.14f*880f;var cs=g.Save();
   using(var gp=new GraphicsPath()){gp.AddPolygon(new[]{new PointF(bx-25,0),new PointF(bx+45,0),new PointF(bx-25,412),new PointF(bx-95,412)});g.SetClip(gp,CombineMode.Intersect);DL(g,lt,aShine);}g.Restore(cs);}
  if(p>=0){float sg=p*6f;int i=Math.Min(5,(int)sg);float fr=sg-i;fr=(fr+Sm(fr))/2f;
   float ox=KP[i][0]+(KP[i+1][0]-KP[i][0])*fr,oy=KP[i][1]+(KP[i+1][1]-KP[i][1])*fr,sc=1f+.12f*(float)Math.Sin(p*Math.PI),rot=7f*(float)Math.Sin(p*Math.PI*6),lx=442.7f+ox,ly=73f+oy,lr=57f*sc;
   var g2=g.Save();
   using(var gp=new GraphicsPath()){gp.AddEllipse(lx-lr,ly-lr,lr*2,lr*2);g.SetClip(gp,CombineMode.Intersect);using(var br=new SolidBrush(Color.FromArgb(215,6,4,6)))g.FillEllipse(br,lx-lr,ly-lr,lr*2,lr*2);g.TranslateTransform(lx,ly);g.ScaleTransform(1.45f,1.45f);g.TranslateTransform(-lx,-ly);DL(g,lt,null);}
   g.Restore(g2);
   g.TranslateTransform(ox,oy);g.TranslateTransform(442.7f,73f);g.RotateTransform(rot);g.ScaleTransform(sc,sc);g.TranslateTransform(-442.7f,-73f);DL(g,lp,null);}
  g.Restore(body);
  for(int k=0;k<ST.Length;k++){float a=(float)Math.Sin(tick*.11+ST[k][2]);if(a<=0f)continue;float cx=ST[k][0],cy=ST[k][1],r=14f*a,q=r*.18f;
   using(var br=new SolidBrush(k%2==1?Color.FromArgb((int)(255*a),255,255,255):Color.FromArgb((int)(255*a),255,214,110)))
    g.FillPolygon(br,new[]{new PointF(cx,cy-r),new PointF(cx+q,cy-q),new PointF(cx+r,cy),new PointF(cx+q,cy+q),new PointF(cx,cy+r),new PointF(cx-q,cy+q),new PointF(cx-r,cy),new PointF(cx-q,cy-q)});}
  g.Restore(all);}
 void SetState(int s){state=s;pin.Visible=(s==0);Invalidate();}
 // ---------------- painting ----------------
 void Card(Graphics g,float x,float y,float w,float h,float r,int a){using(var p=RR(x,y,w,h,r)){using(var br=new LinearGradientBrush(new RectangleF(x,y,w,h),Color.FromArgb(a+10,255,255,255),Color.FromArgb(Math.Max(4,a-8),255,255,255),70f))g.FillPath(br,p);using(var pn=new Pen(Color.FromArgb(38,255,255,255)))g.DrawPath(pn,p);}}
 void T(Graphics g,string t,Font f,Color c,float x,float y){using(var b=new SolidBrush(c))g.DrawString(t,f,b,x,y);}
 // mono text drawn with tracking (extra gap between glyphs, in em) to match the site's letter-spacing
 void TS(Graphics g,string t,Font f,Color c,float x,float y,float em){
  var sf=StringFormat.GenericTypographic;using(var b=new SolidBrush(c)){float sp=f.Size*em;foreach(char ch in t){string s=ch.ToString();g.DrawString(s,f,b,x,y,sf);x+=g.MeasureString(s,f,PointF.Empty,sf).Width+sp;}}}
 // same as TS but anchored on its right edge (used for the trailing SCANNING / COMPLETE label)
 void TSR(Graphics g,string t,Font f,Color c,float rx,float y,float em){
  var sf=StringFormat.GenericTypographic;float sp=f.Size*em,w=0f;foreach(char ch in t)w+=g.MeasureString(ch.ToString(),f,PointF.Empty,sf).Width+sp;TS(g,t,f,c,rx-w,y,em);}
 void TR(Graphics g,string t,Font f,Color c,RectangleF r,StringAlignment h,StringAlignment v){using(var b=new SolidBrush(c))g.DrawString(t,f,b,r,new StringFormat{Alignment=h,LineAlignment=v,Trimming=StringTrimming.EllipsisCharacter});}
 void Btn(Graphics g,Rectangle r,string t,bool primary,bool hover,bool enabled){
  using(var p=RR(r.X,r.Y,r.Width,r.Height,12)){
   if(primary&&enabled){using(var br=new LinearGradientBrush(r,hover?Color.FromArgb(255,92,98):Color.FromArgb(255,70,80),Color.FromArgb(215,25,40),90f))g.FillPath(br,p);}
   else using(var br=new SolidBrush(Color.FromArgb(hover?34:20,255,255,255)))g.FillPath(br,p);
   using(var pn=new Pen(primary&&enabled?Color.FromArgb(120,255,150,150):Color.FromArgb(44,255,255,255)))g.DrawPath(pn,p);}
  TR(g,t,F(10f,FontStyle.Bold,false),enabled?Color.White:MU2,r,StringAlignment.Center,StringAlignment.Center);}
 void Chip(Graphics g,string t,Color c,float x,float y,float w){using(var p=RR(x,y,w,26,13))using(var br=new SolidBrush(Color.FromArgb(34,c)))using(var pn=new Pen(Color.FromArgb(150,c))){g.FillPath(br,p);g.DrawPath(pn,p);}TR(g,t,F(8f,FontStyle.Bold,false),c,new RectangleF(x,y,w,26),StringAlignment.Center,StringAlignment.Center);}
 void Orb(Graphics g,float cx,float cy,float sc,float spd){
  float[] rd={24,42,62},sw={105,150,95},sp={3.4f,-2.2f,1.5f};
  if(glow!=null){float sz=300*sc/1.4f;g.DrawImage(glow,cx-sz/2,cy-sz/2,sz,sz);}
  for(int i=0;i<3;i++){float rad=rd[i]*sc,st=tick*sp[i]*spd+i*80;
   using(var gl=new Pen(Color.FromArgb(40,RED),9*sc))using(var pn=new Pen(Color.FromArgb(235,i==1?RED2:RED),3.2f*sc)){gl.StartCap=gl.EndCap=pn.StartCap=pn.EndCap=LineCap.Round;g.DrawArc(gl,cx-rad,cy-rad,rad*2,rad*2,st,sw[i]);g.DrawArc(pn,cx-rad,cy-rad,rad*2,rad*2,st,sw[i]);}}
  using(var pn=new Pen(Color.FromArgb(255,190,170),2f*sc))g.DrawEllipse(pn,cx-5*sc,cy-5*sc,10*sc,10*sc);}
 void BuildCache(){
  bg=new Bitmap(W,H);using(var g=Graphics.FromImage(bg)){g.SmoothingMode=SmoothingMode.AntiAlias;
   g.FillRectangle(Brushes.Black,0,0,W,H);
   using(var pn=new Pen(Color.FromArgb(9,255,255,255))){for(int x=0;x<W;x+=60)g.DrawLine(pn,x,0,x,H);for(int y=0;y<H;y+=60)g.DrawLine(pn,0,y,W,y);}
   using(var p=new GraphicsPath()){p.AddEllipse(W-520,-260,760,560);using(var pg=new PathGradientBrush(p)){pg.CenterColor=Color.FromArgb(90,200,20,32);pg.SurroundColors=new[]{Color.FromArgb(0,0,0,0)};g.FillPath(pg,p);}}
   using(var p=new GraphicsPath()){p.AddEllipse(-260,H-300,620,420);using(var pg=new PathGradientBrush(p)){pg.CenterColor=Color.FromArgb(40,200,20,32);pg.SurroundColors=new[]{Color.FromArgb(0,0,0,0)};g.FillPath(pg,p);}}
   using(var pine=new SolidBrush(Color.FromArgb(120,14,58,34))){for(int i=0;i*46<W+46;i++){float px=i*46f+8,ph=i%3==0?62f:i%3==1?44f:52f;
     for(int k=0;k<3;k++){float top=H-ph+k*ph*.22f,half=9f+k*5f;g.FillPolygon(pine,new[]{new PointF(px,top),new PointF(px-half,top+ph*.42f),new PointF(px+half,top+ph*.42f)});}}}
   using(var p=RR(0.5f,0.5f,W-1,H-1,22))using(var pn=new Pen(Color.FromArgb(50,255,255,255)))g.DrawPath(pn,p);}
  glow=new Bitmap(256,256);using(var g=Graphics.FromImage(glow)){g.SmoothingMode=SmoothingMode.AntiAlias;using(var p=new GraphicsPath()){p.AddEllipse(0,0,255,255);using(var pg=new PathGradientBrush(p)){pg.CenterColor=Color.FromArgb(70,245,43,53);pg.SurroundColors=new[]{Color.FromArgb(0,245,43,53)};g.FillPath(pg,p);}}}}
 // guirlande de Noel en haut de la fenetre (ampoules qui clignotent)
 static readonly Color[] XC={Color.FromArgb(255,45,58),Color.FromArgb(255,210,63),Color.FromArgb(53,208,115),Color.FromArgb(58,160,255),Color.FromArgb(255,123,208),Color.White};
 void Lights(Graphics g){
  const int n=16;var wire=new PointF[n+2];wire[0]=new PointF(0,4);wire[n+1]=new PointF(W,4);
  for(int i=0;i<n;i++){float u=(i+.5f)/n;wire[i+1]=new PointF(u*W,6f+9f*(float)Math.Sin(Math.PI*u)+(i%2)*3f);}
  using(var pn=new Pen(Color.FromArgb(150,70,120,80),1.6f))g.DrawCurve(pn,wire,.4f);
  for(int i=0;i<n;i++){float x=wire[i+1].X,y=wire[i+1].Y;Color c=XC[i%XC.Length];int a=(int)(165+90*Math.Sin(tick*.13+i*1.7));
   using(var halo=new SolidBrush(Color.FromArgb(a/5,c)))g.FillEllipse(halo,x-9,y-4,18,20);
   using(var cap=new SolidBrush(Color.FromArgb(32,38,31)))g.FillRectangle(cap,x-3,y,6,4);
   using(var br=new SolidBrush(Color.FromArgb(a,c)))g.FillEllipse(br,x-4,y+3,8,11);}
 }
 protected override void OnPaintBackground(PaintEventArgs e){if(bg!=null)e.Graphics.DrawImageUnscaled(bg,0,0);}
 int Cnt(int s){int n=0;lock(found){foreach(var f in found)if(int.Parse(f[0])==s)n++;}return n;}
 protected override void OnPaint(PaintEventArgs e){try{Paint2(e);}catch(Exception ex){Log(ex);}}
 void Paint2(PaintEventArgs e){var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
  // guirlande dessinee en premier : la marque et le badge restent au-dessus
  Lights(g);
  // header like the site's LIVE ANALYSIS panel: brand on the left, badge pinned to the top-right edge
  Brand(g);
  Badge(g);
  if(state==0)PaintStart(g);else if(state==1)PaintScan(g);else PaintDone(g);
  // footer like the site's panel: eyebrow, status + %, progress bar, then a forensic line
  float fY=370;
  TS(g,"SYSTEM ANALYSIS",F(8f,FontStyle.Bold,true),MU2,24,fY,.18f);
  T(g,status,F(11f,FontStyle.Regular,true),Color.FromArgb(204,255,255,255),24,fY+13);
  if(state>0)TR(g,(int)Math.Round(pct)+"%",F(14f,FontStyle.Bold,true),Color.White,new RectangleF(24,fY+11,W-48,18),StringAlignment.Far,StringAlignment.Center);
  float trackY=fY+38,trackH=7;
  using(var p=RR(24,trackY,W-48,trackH,3.5f))using(var br=new SolidBrush(Color.FromArgb(20,255,255,255)))g.FillPath(br,p);
  float w=(W-48)*pct/100f;
  if(w>=6){
   using(var glow=RR(24,trackY-2,w+4,trackH+4,5))using(var gbr=new SolidBrush(Color.FromArgb(28,RED.R,RED.G,RED.B)))g.FillPath(gbr,glow);
   using(var p=RR(24,trackY,w,trackH,3.5f))using(var br=new LinearGradientBrush(new RectangleF(24,trackY,w,trackH),Color.FromArgb(230,245,43,53),Color.FromArgb(255,255,115,107),0f))g.FillPath(br,p);
   using(var hl=RR(25,trackY+1,Math.Max(w-2,0),1.4f,1))using(var hbr=new SolidBrush(Color.FromArgb(90,255,255,255)))g.FillPath(hbr,hl);}
  TS(g,"FORENSIC ENGINE ONLINE",F(8f,FontStyle.Bold,true),MU2,24,fY+50,.18f);
  TSR(g,state==0?"IDLE":state==1?"SCANNING":"COMPLETE",F(8f,FontStyle.Bold,true),MU2,W-24,fY+50,.18f);
}
 // small brand block top-left: logo tile + wordmark, exactly like the site's .top
 void Brand(Graphics g){
  if(logo!=null){var st=g.Save();g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.TranslateTransform(44,54);g.RotateTransform(4f*(float)Math.Sin(tick*.06));g.DrawImage(logo,-24,-18,48,35);g.Restore(st);}
  T(g,"RzCore",F(10.5f,FontStyle.Bold,false),Color.White,72,40);
  T(g,"PC-CHECKER",F(7f,FontStyle.Bold,true),MU2,73,56);
 }
 // "LIVE ANALYSIS" badge pinned to the top-right edge, like the site's .badge: a black pill with
 // rounded bottom corners and a pulsing red dot
 void Badge(Graphics g){
  float bw=118,bh=26,bx=W-22-bw;
  using(var p=new GraphicsPath()){
   p.AddLine(bx,0,bx+bw,0);p.AddLine(bx+bw,0,bx+bw,bh-13);
   p.AddArc(bx+bw-13,bh-13,13,13,0,90);p.AddLine(bx+bw-13,bh,bx+13,bh);
   p.AddArc(bx,bh-13,13,13,90,90);p.AddLine(bx,bh-13,bx,0);p.CloseFigure();
   using(var br=new SolidBrush(Color.FromArgb(10,10,10)))g.FillPath(br,p);
   using(var pn=new Pen(Color.FromArgb(40,255,255,255)))g.DrawPath(pn,p);}
  float pl=.3f+.7f*(float)(.5+.5*Math.Sin(tick*.12));
  using(var db=new SolidBrush(Color.FromArgb((int)(255*pl),RED)))g.FillEllipse(db,bx+14,10,6,6);
  TR(g,"LIVE ANALYSIS",F(7.5f,FontStyle.Bold,true),Color.FromArgb(205,255,255,255),new RectangleF(bx+26,0,bw-30,bh),StringAlignment.Near,StringAlignment.Center);
 }
 void PaintStart(Graphics g){
  // animated logo (same animation as the scan screen)
  if(lt!=null&&lp!=null)LogoAnim(g,206,66,.3f);else Orb(g,W/2f,140,1f,1f);
  TR(g,"ENTER THE SESSION PIN FROM YOUR REVIEWER",F(7.5f,FontStyle.Bold,true),MU2,new RectangleF(0,194,W,14),StringAlignment.Center,StringAlignment.Center);
  using(var p=RR(pin.Left-3,pin.Top-3,pin.Width+6,pin.Height+6,13))using(var br=new SolidBrush(Color.FromArgb(16,16,18)))using(var pn=new Pen((pin.Focused||pinErr.Length>0)?Color.FromArgb(200,RED):Color.FromArgb(50,255,255,255))){g.FillPath(br,p);g.DrawPath(pn,p);}
  if(pinErr.Length>0)TR(g,pinErr,F(9f,FontStyle.Bold,false),RED2,new RectangleF(0,pin.Bottom+6,W,14),StringAlignment.Center,StringAlignment.Center);
  Btn(g,rGo,"Start scan",true,hov==1,true);
  // consent (compact single row, still required before Start works)
  var cr=rAgree;
  using(var p=RR(cr.X+1,cr.Y+9,16,16,5)){using(var br=new SolidBrush(agree?RED:Color.FromArgb(20,255,255,255)))g.FillPath(br,p);using(var pn=new Pen(agree?RED2:Color.FromArgb(90,255,255,255)))g.DrawPath(pn,p);}
  if(agree)using(var pn=new Pen(Color.White,1.8f)){g.DrawLines(pn,new[]{new PointF(cr.X+5,cr.Y+17),new PointF(cr.X+8,cr.Y+20.5f),new PointF(cr.X+14,cr.Y+13)});}
  TR(g,"I agree to this PC scan \u2014 only suspicious matches are sent to your reviewer. Nothing else leaves your PC.",F(8f,FontStyle.Regular,false),MU2,new RectangleF(cr.X+24,cr.Y+2,cr.Width-24,cr.Height-2),StringAlignment.Near,StringAlignment.Near);}
 void PaintScan(Graphics g){
  if(lt!=null&&lp!=null)LogoAnim(g,161,123,.46f);else Orb(g,W/2f,196,1f,1f);}
void PaintDone(Graphics g){
  if(clean){
   // nothing was found at all — no severity breakdown to show, just the logo, then the app closes itself
   if(lt!=null&&lp!=null)LogoAnim(g,180,55,.3929f);else Orb(g,W/2f,170,1f,1f);
   TR(g,"Nothing found",F(14f,FontStyle.Bold,false),Color.White,new RectangleF(0,255,W,24),StringAlignment.Center,StringAlignment.Center);
   TR(g,"This PC looks clean. Closing in "+(int)Math.Ceiling(Math.Max(closeCd,0)/25f)+"...",F(9f,FontStyle.Regular,false),MU,new RectangleF(0,281,W,18),StringAlignment.Center,StringAlignment.Center);
   return;}
  float cx=W/2f,cy=130;bool ok=sendSt==1,bad=sendSt==2;Color c=bad?RED:ok?OK:RED2;
  using(var br=new SolidBrush(Color.FromArgb(24,c)))g.FillEllipse(br,cx-35,cy-35,70,70);
  using(var pn=new Pen(Color.FromArgb(140,c),2.4f))g.DrawEllipse(pn,cx-35,cy-35,70,70);
  using(var pn=new Pen(c,3.4f)){pn.StartCap=pn.EndCap=LineCap.Round;pn.LineJoin=LineJoin.Round;
   if(ok)g.DrawLines(pn,new[]{new PointF(cx-13,cy+1),new PointF(cx-4,cy+11),new PointF(cx+14,cy-10)});
   else if(bad){g.DrawLine(pn,cx-11,cy-11,cx+11,cy+11);g.DrawLine(pn,cx+11,cy-11,cx-11,cy+11);}
   else g.DrawArc(pn,cx-19,cy-19,38,38,tick*9,250);}
  TR(g,ok?"Scan complete":bad?"Could not send the report":"Sending the report...",F(15.5f,FontStyle.Bold,false),Color.White,new RectangleF(0,180,W,26),StringAlignment.Center,StringAlignment.Center);
  string sub=ok?"Report sent to your reviewer's dashboard.":bad?(sendMsg.Length>90?sendMsg.Substring(0,90):sendMsg)+" Check your connection, then try again.":"Please keep this window open for a moment.";
  TR(g,sub,F(9f,FontStyle.Regular,false),MU,new RectangleF(100,206,W-200,28),StringAlignment.Center,StringAlignment.Near);
  if(ok){
   Btn(g,CloseR(),"Close",true,hov==3,true);
  }else if(bad){
   Btn(g,rRetry,"Retry",true,hov==2,true);
   Btn(g,CloseR(),"Close",false,hov==3,false);
  }else Btn(g,CloseR(),"Close",false,hov==3,false);}
 Rectangle CloseR(){return sendSt==2?new Rectangle(300,250,150,40):new Rectangle(130,262,320,40);}
 int Hit(Point p){
  if(state==0){if(rGo.Contains(p))return 1;if(rAgree.Contains(p))return 6;}
  if(state==2){if(sendSt==2&&rRetry.Contains(p))return 2;if(CloseR().Contains(p))return 3;}
  return 0;}
 protected override void OnMouseMove(MouseEventArgs e){int h=Hit(e.Location);if(h!=hov){hov=h;Cursor=h>0?Cursors.Hand:Cursors.Default;Invalidate();}}
 protected override void OnMouseDown(MouseEventArgs e){int h=Hit(e.Location);
  if(h==1){Start();return;}if(h==6){agree=!agree;Invalidate();return;}if(h==2){StartSend();return;}if(h==3){Close();return;}
  ReleaseCapture();SendMessage(Handle,0xA1,2,0);}
 // ---------------- scanning ----------------
 static string J(string s){return "\""+s.Replace("\\","\\\\").Replace("\"","\\\"").Replace("\r"," ").Replace("\n"," ")+"\"";}
 static void Post(string path,string json){ServicePointManager.SecurityProtocol=(SecurityProtocolType)3072;
  var r=(HttpWebRequest)WebRequest.Create(SRV+path);r.Method="POST";r.ContentType="application/json";r.Timeout=15000;var d=Encoding.UTF8.GetBytes(json);
  using(var s=r.GetRequestStream())s.Write(d,0,d.Length);r.GetResponse().Close();}
 void UI(string s,int p,int st){try{BeginInvoke((Action)(()=>{status=s;target=p;if(st>=0)stg=st;}));}catch{}
  if((DateTime.Now-lastPing).TotalSeconds>=2){lastPing=DateTime.Now;string pv=pinV;ThreadPool.QueueUserWorkItem(x=>{try{Post("/api/progress","{\"pin\":"+J(pv)+",\"pct\":"+p+",\"status\":"+J(s)+"}");}catch{}});}}
 void Add(int sev,string cat,string src,string t){lock(found){if(found.Count<MAXF&&seen.Add(src+t))found.Add(new[]{sev.ToString(),cat,src,t});}}
 static readonly string[] TOK={"cheat","cheats","hack","hacks","hacked","hacker","hwid","exploit","exploits","executor","crack","cracked","loader","unban","bypass","spoof","inject","injected","aimbot"};
 static bool TokHit(string n){string b=Path.GetFileNameWithoutExtension(n??"").ToLower();foreach(var t in System.Text.RegularExpressions.Regex.Split(b,"[^a-z0-9]+")){if(t.Length<3)continue;if(Array.IndexOf(TOK,t)>=0)return true;if(t.Length>5&&(t.EndsWith("cheat")||t.EndsWith("cheats")))return true;}return false;}
 static bool UserPath(string f){f=(f??"").ToLower();return f.Contains("\\users\\")||f.Contains("\\temp\\")||f.Contains("\\downloads\\")||f.Contains("\\programdata\\");}
 // reads the file's own bytes and checks them against the same keyword lists, so a cheat renamed
 // to something innocent ("chrome.exe") is still caught by what is actually inside it — not just
 // by what it is called. Capped in size and, by caller, to running processes so a full disk scan
 // stays fast; "name" matching alone is the old behaviour, this is the "source complète" pass.
 static string[] MContent(string path){
  try{var fi=new FileInfo(path);if(!fi.Exists||fi.Length>30000000L)return null;
   string s=Encoding.ASCII.GetString(File.ReadAllBytes(path)).ToLowerInvariant();
   foreach(var r in R)for(int i=2;i<r.Length;i++){bool amb=Array.IndexOf(AMBIG,r[i])>=0;if(amb?TokenMatch(s,r[i]):s.Contains(r[i]))return r;}
  }catch{}
  return null;}
 void Chk(string name,string full,string src,bool needExec,int adj,bool deep=false){var r=M(name);
  if(r==null){
   if(deep&&Ex(name)&&!Sk(full)){var cr=MContent(full);if(cr!=null){var vc=Ver(full);if(vc!=null)Add(Math.Max(1,int.Parse(cr[1])),cr[0],src,vc+"  [filename looked clean — match found inside the file itself]");return;}}
   if(needExec&&Ex(name)&&!Sk(full)){if(TokHit(name)){var v1=Ver(full);if(v1!=null)Add(1,"Suspicious Files (check manually)",src,v1);}else if(Path.GetExtension(name).ToLower()==".sys"&&UserPath(full))Add(2,"Suspicious Files (check manually)",src,full+"  [driver file in a user folder]");}return;}
  if(needExec&&!Ex(name))return;if(Sk(full))return;string vd=Ver(full);if(vd==null)return;Add(Math.Max(1,int.Parse(r[1])+adj),r[0],src,vd);}
 // behavioural check: catches cheats whatever they are named, by looking at WHAT is loaded
 // inside the game process rather than matching a name list. Any module running inside FiveM/GTA5
 // that is not digitally signed and does not ship with the game or a known overlay (NVIDIA, Discord,
 // Steam, OBS...) is flagged for manual review, even if we have never seen that file name before.
 static readonly string[] GAME_PROC={"fivem","gta5","gta5_enhanced","citizenfx","rdr2","csgo","cs2","robloxplayerbeta","roblox"};
 static readonly string[] SAFE_DIR={"\\windows\\system32\\","\\windows\\syswow64\\","\\windows\\winsxs\\","\\nvidia corporation\\","\\steam\\","\\discord\\","\\msi afterburner\\","\\rtss\\","\\razer\\","\\obs studio\\","\\epic games\\","\\riot vanguard\\","\\logitech\\"};
 static bool Signed(string f){try{return System.Security.Cryptography.X509Certificates.X509Certificate.CreateFromSignedFile(f)!=null;}catch{return false;}}
 void InjMod(){
  foreach(var gp in Process.GetProcesses()){
   try{
    if(Array.IndexOf(GAME_PROC,gp.ProcessName.ToLowerInvariant())<0)continue;
    string gameDir="";try{gameDir=Path.GetDirectoryName(gp.MainModule.FileName)??"";}catch{}
    string gdl=gameDir.ToLowerInvariant();
    foreach(ProcessModule mo in gp.Modules){
     string mf;try{mf=mo.FileName;}catch{continue;}
     if(string.IsNullOrEmpty(mf))continue;
     string lf=mf.ToLowerInvariant();
     if(gdl.Length>0&&lf.StartsWith(gdl))continue;
     bool safe=false;foreach(var s in SAFE_DIR)if(lf.Contains(s)){safe=true;break;}
     if(safe)continue;
     if(Signed(mf))continue;
     Add(3,"Unknown Injected Code",gp.ProcessName,mf+"  [unsigned code running inside "+gp.ProcessName+" — not in our known list, flagged for manual review]");
    }
   }catch{}
  }}
 void Scan(string name,string dir,string pat,string src,int adj,int p,int st){UI("Analyzing "+name+" artifacts",p,st);try{foreach(var f in Directory.GetFiles(dir,pat)){string n=Path.GetFileName(f),fu=M(n)==null?"":src=="Recent"?Lnk(f):src=="Prefetch"?Pf(f):"";Chk(n,fu.Length>0?fu:n,src,false,adj);}}catch{}Thread.Sleep(400);}
 void Walk(){
  var drives=new List<DriveInfo>();long used=1,seenB=0,n=0;
  foreach(var d in DriveInfo.GetDrives())try{if((d.DriveType==DriveType.Fixed||d.DriveType==DriveType.Removable)&&d.IsReady){drives.Add(d);used+=d.TotalSize-d.TotalFreeSpace;}}catch{}
  foreach(var d in drives){var st=new Stack<string>();st.Push(d.RootDirectory.FullName);
   while(st.Count>0){var dir=st.Pop();
    try{var di=new DirectoryInfo(dir);
     foreach(var f in di.EnumerateFiles()){seenB+=f.Length;if(++n%3000==0)UI("Scanning "+d.Name+" ("+n.ToString("N0")+" files)",8+(int)(72*Math.Min(1.0,(double)seenB/used)),2);if(Ex(f.Name))Chk(f.Name,f.FullName,"File",true,Ar(f.Name)?-1:0);}
     foreach(var s in di.EnumerateDirectories()){if((s.Attributes&FileAttributes.ReparsePoint)!=0)continue;if(s.Name=="$Recycle.Bin"||s.Name=="System Volume Information"||s.Name=="WinSxS")continue;Chk(s.Name,s.FullName,"Folder",false,-1);st.Push(s.FullName);}
    }catch{}}}}
 void Bin(){UI("Analyzing deleted files (Recycle Bin)",84,3);
  foreach(var d in DriveInfo.GetDrives())try{if(d.DriveType!=DriveType.Fixed)continue;
   foreach(var u in Directory.GetDirectories(Path.Combine(d.RootDirectory.FullName,"$Recycle.Bin")))try{foreach(var f in Directory.GetFiles(u,"$I*")){
    var b=File.ReadAllBytes(f);if(b.Length<30)continue;string path;
    if(BitConverter.ToInt64(b,0)==2){int l=BitConverter.ToInt32(b,24);if(l<=0||28+l*2>b.Length)continue;path=Encoding.Unicode.GetString(b,28,l*2);}else path=Encoding.Unicode.GetString(b,24,Math.Min(520,b.Length-24));
    path=path.TrimEnd('\0');string when="";try{when=" ("+DateTime.FromFileTimeUtc(BitConverter.ToInt64(b,16)).ToString("yyyy-MM-dd HH:mm")+" UTC)";}catch{}
    var r=M(Path.GetFileName(path));if(r!=null&&!Sk(path))Add(int.Parse(r[1]),r[0],"Deleted",path+when);}}catch{}}catch{}}
 void Usn(){
  foreach(var d in DriveInfo.GetDrives()){try{if(d.DriveType!=DriveType.Fixed||!d.IsReady)continue;string dl=d.Name.Substring(0,2);UI("Analyzing deletion history "+dl,90,4);
   try{var qp=Process.Start(new ProcessStartInfo("fsutil","usn queryjournal "+dl){UseShellExecute=false,RedirectStandardOutput=true,CreateNoWindow=true});qp.StandardOutput.ReadToEnd();qp.WaitForExit(8000);if(qp.HasExited&&qp.ExitCode!=0)Add(2,"Anti-Forensics","Security","USN journal is not active on "+dl+" (deletion history unavailable or deleted)");}catch{}
   var ps=new ProcessStartInfo("fsutil","usn readjournal "+dl+" csv"){UseShellExecute=false,RedirectStandardOutput=true,CreateNoWindow=true};
   using(var p=Process.Start(ps)){var sw=Stopwatch.StartNew();string line;
    while(sw.Elapsed.TotalSeconds<60&&(line=p.StandardOutput.ReadLine())!=null){
     if(line.IndexOf("delete",StringComparison.OrdinalIgnoreCase)<0||M(line)==null)continue;
     string nm=null,when="";
     foreach(var c in line.Split(',')){var fld=c.Trim('"',' ');
      if(nm==null&&M(fld)!=null&&fld.Length>2)nm=fld;
      DateTime dtv;if(when.Length==0&&DateTime.TryParse(fld,System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out dtv))when=" (deleted "+dtv.ToString("yyyy-MM-dd HH:mm")+")";}
     if(nm!=null){var r=M(nm);if(r!=null&&!Sk(nm))Add(int.Parse(r[1]),r[0],"Deleted",nm+when);}}
    try{if(!p.HasExited)p.Kill();}catch{}}
  }catch{}}}
 // ---- browser history (Chrome/Edge/Brave/Opera/Firefox): matches only, never the full history ----
 static readonly Encoding L1=Encoding.GetEncoding(28591);
 static byte[] ReadShared(string f){using(var fs=new FileStream(f,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete)){var ms=new MemoryStream();fs.CopyTo(ms);return ms.ToArray();}}
 static bool Pr(char c){return c>0x20&&c<0x7f;}
 void BinScan(string f,string br){
  if(!File.Exists(f))return;byte[] b;try{if(new FileInfo(f).Length>300000000)return;b=ReadShared(f);}catch{return;}
  string s=L1.GetString(b),lo=s.ToLowerInvariant();int hits=0;
  foreach(var r in WB)for(int k=2;k<r.Length&&hits<60;k++){int idx=0;bool amb=Array.IndexOf(AMBIG,r[k])>=0;
   while(hits<60&&(idx=lo.IndexOf(r[k],idx,StringComparison.Ordinal))>=0){
    if(amb){bool lb=idx==0||!char.IsLetterOrDigit(lo[idx-1]);int ae=idx+r[k].Length;bool rb=ae>=lo.Length||!(char.IsLetterOrDigit(lo[ae])||lo[ae]=='_');if(!(lb&&(rb||char.IsDigit(lo[Math.Min(ae,lo.Length-1)])))){idx+=r[k].Length;continue;}}
    int st=-1;for(int i=idx;i>=Math.Max(0,idx-300)&&i+4<=lo.Length;i--)if(lo[i]=='h'&&string.CompareOrdinal(lo,i,"http",0,4)==0){bool okp=true;for(int j=i;j<idx;j++)if(!Pr(lo[j])||lo[j]=='"'){okp=false;break;}if(okp)st=i;break;}
    string t;
    if(st>=0){int e=idx;while(e<lo.Length&&e-st<220&&Pr(s[e])&&s[e]!='"')e++;t=s.Substring(st,e-st);}
    else{int a=idx;while(a>0&&idx-a<50&&s[a-1]>=0x20&&s[a-1]<0x7f)a--;int e=idx;while(e<s.Length&&e-a<110&&s[e]>=0x20&&s[e]<0x7f)e++;t=s.Substring(a,e-a).Trim();}
    if(t.Length>3){Add(int.Parse(r[1]),r[0],"Browser",br+": "+t);hits++;}
    idx+=r[k].Length;}}}
 void Web(){
  UI("Analyzing browser history",95,7);
  string la=Environment.GetEnvironmentVariable("LOCALAPPDATA")??"",ap=Environment.GetEnvironmentVariable("APPDATA")??"";
  string[][] roots={new[]{"Chrome",Path.Combine(la,@"Google\Chrome\User Data")},new[]{"Edge",Path.Combine(la,@"Microsoft\Edge\User Data")},new[]{"Brave",Path.Combine(la,@"BraveSoftware\Brave-Browser\User Data")},new[]{"Opera",Path.Combine(ap,@"Opera Software\Opera Stable")},new[]{"Opera GX",Path.Combine(ap,@"Opera Software\Opera GX Stable")}};
  foreach(var r in roots){try{if(!Directory.Exists(r[1]))continue;var files=new List<string>();files.Add(Path.Combine(r[1],"History"));
   foreach(var d in Directory.GetDirectories(r[1])){var n=Path.GetFileName(d);if(n=="Default"||n.StartsWith("Profile "))files.Add(Path.Combine(d,"History"));}
   foreach(var f in files){BinScan(f,r[0]);BinScan(f+"-wal",r[0]);}}catch{}}
  try{string fp=Path.Combine(ap,@"Mozilla\Firefox\Profiles");if(Directory.Exists(fp))foreach(var d in Directory.GetDirectories(fp)){BinScan(Path.Combine(d,"places.sqlite"),"Firefox");BinScan(Path.Combine(d,"places.sqlite-wal"),"Firefox");}}catch{}
  UI("Analyzing DNS cache",96,7);
  try{var ps=new ProcessStartInfo("ipconfig","/displaydns"){UseShellExecute=false,RedirectStandardOutput=true,CreateNoWindow=true};
   using(var p=Process.Start(ps)){var sw=Stopwatch.StartNew();string line;while(sw.Elapsed.TotalSeconds<20&&(line=p.StandardOutput.ReadLine())!=null){int c=line.IndexOf(':');var v=(c>=0?line.Substring(c+1):line).Trim();if(v.Length<4||v.IndexOf('.')<0||v.IndexOf(' ')>=0)continue;var r=MW(v);if(r!=null)Add(int.Parse(r[1]),r[0],"DNS",v);}try{if(!p.HasExited)p.Kill();}catch{}}}catch{}}
 // ---- execution traces: programs that ran, even if the file was deleted afterwards ----
 void RegChk(string name,string src){
  if(string.IsNullOrEmpty(name))return;string path=name;int i=name.ToLower().IndexOf(".exe");if(i>0)path=name.Substring(0,i+4);
  if(path.StartsWith("\\Device\\",StringComparison.OrdinalIgnoreCase)){int k=path.IndexOf('\\',8);if(k>0)path=path.Substring(k);}
  var r=M(path);if(r==null||Sk(path))return;
  var v=Ver(path);if(v==null)return;
  Add(int.Parse(r[1]),r[0],"Execution",v);}
 void Reg(){
  UI("Analyzing execution traces",98,8);
  try{using(var k=Registry.CurrentUser.OpenSubKey(@"Software\Classes\Local Settings\Software\Microsoft\Windows\Shell\MuiCache"))if(k!=null)foreach(var n in k.GetValueNames())RegChk(n,"MuiCache");}catch{}
  try{using(var k=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows NT\CurrentVersion\AppCompatFlags\Compatibility Assistant\Store"))if(k!=null)foreach(var n in k.GetValueNames())RegChk(n,"Store");}catch{}
  foreach(var root in new[]{@"SYSTEM\CurrentControlSet\Services\bam\State\UserSettings",@"SYSTEM\CurrentControlSet\Services\bam\UserSettings"})
   try{using(var k=Registry.LocalMachine.OpenSubKey(root))if(k!=null)foreach(var sid in k.GetSubKeyNames())using(var s=k.OpenSubKey(sid))if(s!=null)foreach(var n in s.GetValueNames())RegChk(n,"BAM");}catch{}}

 // ---- verification: real file info + signature. Trusted publishers are skipped (no false alarms) ----
 static readonly string[] TRU={"microsoft","nvidia","valve","intel","advanced micro","realtek","logitech","razer","steelseries","corsair","asus","micro-star","google","mozilla","epic games","riot","discord","adobe","oracle","rockstar","cfx.re"};
 static string Sg(string f){try{var c=new System.Security.Cryptography.X509Certificates.X509Certificate2(System.Security.Cryptography.X509Certificates.X509Certificate.CreateFromSignedFile(f));string n=c.GetNameInfo(System.Security.Cryptography.X509Certificates.X509NameType.SimpleName,false)??"";var ch=new System.Security.Cryptography.X509Certificates.X509Chain();ch.ChainPolicy.RevocationMode=System.Security.Cryptography.X509Certificates.X509RevocationMode.NoCheck;return ch.Build(c)?n:"INVALID:"+n;}catch{return "";}}
 static bool Trusted(string s){s=s.ToLower();if(s.StartsWith("invalid:"))return false;foreach(var t in TRU)if(s.Contains(t))return true;return false;}
 static string Ver(string p){
  try{if(string.IsNullOrEmpty(p)||p.Length<4||p[1]!=':')return p;
   if(!File.Exists(p))return p+"  [NOT on disk: deleted or moved, trace only]";
   var fi=new FileInfo(p);string sg=Sg(p);if(sg.Length>0&&Trusted(sg))return null;
   string h="";try{if(fi.Length<=120L*1048576)using(var s=new FileStream(p,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete))h=BitConverter.ToString(System.Security.Cryptography.SHA256.Create().ComputeHash(s)).Replace("-","").ToLower();}catch{}
   return p+"  [on disk | "+(fi.Length/1024)+" KB | created "+fi.CreationTime.ToString("yyyy-MM-dd HH:mm")+" | modified "+fi.LastWriteTime.ToString("yyyy-MM-dd HH:mm")+" | "+(sg.Length>0?"signed: "+sg:"unsigned")+(h.Length>0?" | sha256 "+h:"")+"]";
  }catch{return p;}}
 // shortcut target (Recent)
 static string Lnk(string f){try{if(!f.EndsWith(".lnk",StringComparison.OrdinalIgnoreCase))return f;var t=Type.GetTypeFromProgID("WScript.Shell");object sh=Activator.CreateInstance(t);object sc=t.InvokeMember("CreateShortcut",BindingFlags.InvokeMethod,null,sh,new object[]{f});string tp=(string)sc.GetType().InvokeMember("TargetPath",BindingFlags.GetProperty,null,sc,null);return string.IsNullOrEmpty(tp)?f:tp;}catch{return f;}}
 // prefetch (.pf, Win10/11 compressed): recover the exe's real path
 [DllImport("ntdll.dll")]static extern uint RtlGetCompressionWorkSpaceSize(ushort fmt,out uint a,out uint b);
 [DllImport("ntdll.dll")]static extern uint RtlDecompressBufferEx(ushort fmt,byte[] o,int os,byte[] i,int isz,out int fs,byte[] ws);
 static string Pf(string f){try{var b=File.ReadAllBytes(f);
   if(b.Length>8&&b[0]=='M'&&b[1]=='A'&&b[2]=='M'){int us=BitConverter.ToInt32(b,4);var src=new byte[b.Length-8];Array.Copy(b,8,src,0,src.Length);uint a,c;RtlGetCompressionWorkSpaceSize(4,out a,out c);var o=new byte[us];int fs;if(RtlDecompressBufferEx(4,o,us,src,src.Length,out fs,new byte[c])!=0)return "";b=o;}
   string nm=Path.GetFileName(f),exe=nm.Substring(0,nm.LastIndexOf('-')).ToUpper();
   foreach(var x in Encoding.Unicode.GetString(b).Split('\0')){if(x.StartsWith("\\VOLUME{")&&x.ToUpper().EndsWith("\\"+exe)){string rest=x.Substring(x.IndexOf('}')+1).TrimStart('\\');
     foreach(var d in DriveInfo.GetDrives()){try{if(File.Exists(d.Name+rest))return d.Name+rest;}catch{}}return x+" (volume not mounted)";}}
  }catch{}return "";}
 // ShimCache (AppCompatCache): every exe Windows saw, even if deleted afterwards
 void Shim(){UI("Analyzing old executables (ShimCache)",98,8);try{var b=RV(Registry.LocalMachine,@"SYSTEM\CurrentControlSet\Control\Session Manager\AppCompatCache","AppCompatCache") as byte[];if(b==null||b.Length<64)return;int i=BitConverter.ToInt32(b,0);if(i!=0x30&&i!=0x34)return;
   while(i+14<b.Length){if(b[i]!='1'||b[i+1]!='0'||b[i+2]!='t'||b[i+3]!='s')break;int sz=BitConverter.ToInt32(b,i+8),pl=BitConverter.ToUInt16(b,i+12);if(pl<=0||i+14+pl>b.Length)break;RegChk(Encoding.Unicode.GetString(b,i+14,pl),"ShimCache");i+=12+sz;}}catch{}}
 // UserAssist (ROT13 names): programs launched by the user
 static string Rot(string s){var a=s.ToCharArray();for(int i=0;i<a.Length;i++){char c=a[i];if(c>='a'&&c<='z')a[i]=(char)((c-'a'+13)%26+'a');else if(c>='A'&&c<='Z')a[i]=(char)((c-'A'+13)%26+'A');}return new string(a);}
 void UA(){try{using(var ua=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\UserAssist"))if(ua!=null)foreach(var g in ua.GetSubKeyNames())using(var c=ua.OpenSubKey(g+"\\Count"))if(c!=null)foreach(var n in c.GetValueNames())RegChk(Rot(n),"UserAssist");}catch{}}
 static int Mx(List<string[]> l){int m=0;foreach(var f in l)m=Math.Max(m,int.Parse(f[0]));return m;}
 string Risk(){int w=0,m=0;lock(found){foreach(var f in found){int s=int.Parse(f[0]);w+=s;m=Math.Max(m,s);}}return w>=6?"Severe":(m>=3||w>=4)?"High":w>=2?"Medium":"Low";}
 void Start(){
  if(checking)return;
  if(pin.Text.Length!=6){pinErr="PIN incorrect";status=pinErr;Invalidate();return;}
  if(!agree){MessageBox.Show("Accept the checks to continue.");return;}
  checking=true;pinErr="";status="Checking PIN...";Invalidate();string pv=pin.Text;
  ThreadPool.QueueUserWorkItem(x=>{string res="ok";
   try{Post("/api/pin-check","{\"pin\":"+J(pv)+"}");}catch(WebException e){var hr=e.Response as HttpWebResponse;res=(hr!=null&&((int)hr.StatusCode==403||(int)hr.StatusCode==404||(int)hr.StatusCode==429))?"bad":"net";}catch{res="net";}
   try{BeginInvoke((Action)(()=>{checking=false;if(res=="ok")Begin();else{pinErr=res=="bad"?"PIN incorrect":"Cannot reach the server";status=res=="bad"?pinErr:"Cannot reach "+SRV;Invalidate();}}));}catch{}});}
 void Begin(){
  if(pin.Text.Length!=6){MessageBox.Show("Enter the 6-digit PIN.");return;}
  if(!agree){MessageBox.Show("Accept the checks to continue.");return;}
  lock(found){found.Clear();seen.Clear();}mInstall="";mDays=-1;mBoots.Clear();mUn.Clear();done=false;sendSt=0;sendMsg="";skipped="";pct=0;target=0;sent=false;stg=0;pinV=pin.Text;status="Analyzing running processes";SetState(1);
  new Thread(()=>{
   string err="";
   Action<Action,string> run=(f,n)=>{try{f();}catch(Exception ex){Log(ex);err+=n+" ";}};
   run(()=>{UI("Analyzing running processes",5,0);foreach(var p in Process.GetProcesses()){try{string pf="";try{pf=p.MainModule.FileName;}catch{}Chk(p.ProcessName,pf.Length>0?pf:p.ProcessName+".exe","Process",false,0,true);}catch{}}},"processes");
   run(InjMod,"injected modules");
   run(()=>Scan("Recent",Environment.GetFolderPath(Environment.SpecialFolder.Recent),"*","Recent",-1,6,1),"recent");
   run(()=>Scan("Prefetch",Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"Prefetch"),"*.pf","Prefetch",0,7,1),"prefetch");
   run(Walk,"drives");run(Sig,"signatures");run(Bin,"recyclebin");run(Usn,"usn");run(Logs,"eventlogs");run(Meta,"dates");run(Security,"security");run(Web,"browser");run(Mem,"memory");run(Reg,"registry");run(Shim,"shimcache");run(UA,"userassist");
   skipped=err;done=true;
  }){IsBackground=true}.Start();}
 string Build(){
  var sb=new StringBuilder("{\"pin\":"+J(pinV)+",\"os\":"+J(Environment.OSVersion.ToString())+",\"findings\":[");
  lock(found){for(int i=0;i<found.Count;i++){var f=found[i];if(i>0)sb.Append(",");sb.Append("{\"sev\":"+f[0]+",\"cat\":"+J(f[1])+",\"src\":"+J(f[2])+",\"text\":"+J(f[3])+"}");}}
  sb.Append("],\"meta\":{\"install\":"+J(mInstall)+",\"days\":"+mDays+",\"boots\":[");
  for(int i=0;i<mBoots.Count;i++){if(i>0)sb.Append(",");sb.Append(J(mBoots[i]));}
  sb.Append("],\"uninstalls\":[");
  for(int i=0;i<mUn.Count;i++){if(i>0)sb.Append(",");sb.Append("{\"n\":"+J(mUn[i][0])+",\"t\":"+J(mUn[i][1])+"}");}
  sb.Append("]}}");return sb.ToString();}
 void StartSend(){sendSt=0;sendMsg="";string json=Build();
  ThreadPool.QueueUserWorkItem(x=>{try{Post("/api/scan",json);sendSt=1;}
   catch(WebException e){string m=e.Message;try{if(e.Response!=null)using(var sr=new StreamReader(e.Response.GetResponseStream()))m=sr.ReadToEnd();}catch{}sendMsg=m;sendSt=2;}
   catch(Exception e){sendMsg=e.Message;sendSt=2;}});}

 // ---- byte search + native memory helpers ----
 static bool Al(byte c){return (c>='a'&&c<='z')||(c>='0'&&c<='9');}
// whole-token byte search (the buffer is lowercased before searching): the keyword must not be glued
// to another letter/digit on either side. So "keyser" inside "keyserver", "redengine" inside
// "redenginelauncher", or a random "nixware" inside a bigger blob no longer counts as a real hit,
// on the hard drive as well as in process memory.
static int FindWord(byte[] h,int n,byte[] p){int m=p.Length;if(m==0||n<m)return -1;byte f=p[0];int i=0,last=n-m;while(i<=last){i=Array.IndexOf(h,f,i,last-i+1);if(i<0)return -1;int j=1;while(j<m&&h[i+j]==p[j])j++;if(j==m&&(i==0||!Al(h[i-1]))&&(i+m>=n||!Al(h[i+m])))return i;i++;}return -1;}
 [DllImport("kernel32.dll")]static extern IntPtr OpenProcess(int a,bool b,int pid);
 [DllImport("kernel32.dll")]static extern bool ReadProcessMemory(IntPtr h,IntPtr addr,byte[] buf,int size,out IntPtr read);
 [DllImport("kernel32.dll")]static extern int VirtualQueryEx(IntPtr h,IntPtr addr,out MBI mbi,int len);
 [DllImport("kernel32.dll")]static extern bool CloseHandle(IntPtr h);
 [DllImport("ntdll.dll")]static extern int RtlAdjustPrivilege(int p,bool e,bool t,out bool o);
 [StructLayout(LayoutKind.Sequential)]struct MBI{public IntPtr Base,AllocBase;public uint AllocProt;public IntPtr Size;public uint State,Prot,Type;}
 // ---- cheat signatures inside executables (renamed cheats) ----
 static readonly string[] SG={"keyser","susano","redengine","eulencheats","aimware","neverlose","gamesense.pub","nixware","legendware","synapse x","jjsploit","scriptware","sirhurt","macsploit","fluxus","kdmapper","xenos injector","extreme injector"};
 static readonly string[] SG3={"kdmapper","xenos injector","extreme injector","synapse x","jjsploit","scriptware","sirhurt","macsploit"};
 void Sig(){
  UI("Checking files for cheat signatures",81,2);
  string up=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);var roots=new List<string>();
  // user folders where cheats are usually downloaded or extracted to
  foreach(var d in new[]{"Downloads","Desktop","Documents","AppData\\Local\\Temp","AppData\\Roaming","AppData\\Local","AppData\\LocalLow"})roots.Add(Path.Combine(up,d));
  roots.Add(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData));
  roots.Add(Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory));
  // OneDrive moves Desktop/Downloads/Documents here on many PCs; the folders above can then be empty
  try{string od=Environment.GetEnvironmentVariable("OneDrive")??Environment.GetEnvironmentVariable("OneDriveConsumer");if(!string.IsNullOrEmpty(od))foreach(var d in new[]{"Desktop","Downloads","Documents"})roots.Add(Path.Combine(od,d));}catch{}
  // whole PC, not just the user folders above: every fixed drive, including Program Files and the drive root itself,
  // so a cheat installed or moved outside the user profile (another drive, a game folder, a portable copy) is still found
  foreach(var d in DriveInfo.GetDrives())try{if(d.DriveType==DriveType.Fixed&&d.IsReady){string r=d.Name;roots.Add(r);foreach(var pf in new[]{"Program Files","Program Files (x86)"}){string p=Path.Combine(r,pf);if(Directory.Exists(p))roots.Add(p);}}}catch{}
  var pats=new List<byte[]>();foreach(var g in SG){pats.Add(Encoding.ASCII.GetBytes(g));pats.Add(Encoding.Unicode.GetBytes(g));}
  string self=(Application.ExecutablePath??"").ToLower();var end=DateTime.Now.AddSeconds(240);int files=0;var buf=new byte[6<<20];
  foreach(var root in roots){if(!Directory.Exists(root))continue;var st=new Stack<KeyValuePair<string,int>>();st.Push(new KeyValuePair<string,int>(root,0));
   while(st.Count>0&&files<6000&&DateTime.Now<end){var cur=st.Pop();
    try{var di=new DirectoryInfo(cur.Key);
     foreach(var f in di.EnumerateFiles()){string ext=f.Extension.ToLower();if(ext!=".exe"&&ext!=".dll"&&ext!=".sys"&&ext!=".asi"&&ext!=".bin")continue;
      string fl=f.FullName.ToLower();if(fl==self||f.Name.ToLower().StartsWith("rzcore")||Sk(fl)||f.Length<20000||f.Length>60L*1048576)continue;
      files++;int n;try{using(var fs=new FileStream(f.FullName,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete))n=fs.Read(buf,0,buf.Length);}catch{continue;}
      for(int i=0;i<n;i++){byte c=buf[i];if(c>='A'&&c<='Z')buf[i]=(byte)(c+32);}
      for(int k=0;k<pats.Count;k++){string sg=SG[k/2];if(Array.IndexOf(AMBIG,sg)>=0)continue;if(FindWord(buf,n,pats[k])>=0){string vd=Ver(f.FullName);if(vd!=null)Add(Array.IndexOf(SG3,sg)>=0?3:2,"Cheat Signatures","File",vd+"  [contains \""+sg+"\"]");break;}}}
     if(cur.Value<5)foreach(var d in di.EnumerateDirectories()){if((d.Attributes&FileAttributes.ReparsePoint)!=0)continue;string nl=d.Name.ToLower();if(nl=="microsoft"||nl=="google"||nl=="mozilla"||nl=="packages"||nl=="discord"||nl=="code"||nl=="npm"||nl=="windows"||nl=="$recycle.bin"||nl=="system volume information"||nl=="programdata"||nl=="windowsapps")continue;st.Push(new KeyValuePair<string,int>(d.FullName,cur.Value+1));}
    }catch{}}}}
 // ---- browser + DNS service memory (strings left behind even after history was cleared) ----
 static readonly string[] MS={"unknowncheats.me","elitepvpers.com","mpgh.net","guidedhacking.com","cheatengine.org","aimware.net","neverlose.cc","gamesense.pub","nixware.cc","onetap.su","fluxteam","synapsex","jjsploit.","scriptware.","sirhurt.","keyser.","susano.","redengine.","eulencheats.","skript.gg"};
 void Mem(){
  UI("Checking browser and DNS memory",97,7);
  try{bool o;RtlAdjustPrivilege(20,true,false,out o);}catch{}
  var pids=new List<KeyValuePair<int,string>>();
  foreach(var ln in RunOut("tasklist","/svc /fi \"services eq Dnscache\" /fo csv /nh",8000).Split('\n')){var c=ln.Split(',');int pid;if(c.Length>1&&int.TryParse(c[1].Trim('"',' ','\r'),out pid))pids.Add(new KeyValuePair<int,string>(pid,"DNS Client service"));}
  int cnt=0;foreach(var b in new[]{"chrome","msedge","brave","opera","firefox","vivaldi"})foreach(var p in Process.GetProcessesByName(b)){if(cnt++>=14)break;pids.Add(new KeyValuePair<int,string>(p.Id,b));}
  var pats=new List<byte[]>();foreach(var m in MS){pats.Add(Encoding.ASCII.GetBytes(m));pats.Add(Encoding.Unicode.GetBytes(m));}
  var end=DateTime.Now.AddSeconds(35);var hit=new HashSet<string>();var buf=new byte[1<<20];int sz=Marshal.SizeOf(typeof(MBI));
  foreach(var kv in pids){if(DateTime.Now>end)break;IntPtr h=IntPtr.Zero;
   try{h=OpenProcess(0x0410,false,kv.Key);if(h==IntPtr.Zero)continue;long addr=0,read=0;
    while(read<300L*1048576&&DateTime.Now<end){MBI mi;if(VirtualQueryEx(h,(IntPtr)addr,out mi,sz)==0)break;long size=(long)mi.Size;if(size<=0)break;
     if(mi.State==0x1000&&mi.Prot!=0&&(mi.Prot&0x101)==0&&mi.Type==0x20000){
      for(long o=0;o<size&&read<300L*1048576;o+=buf.Length){int want=(int)Math.Min((long)buf.Length,size-o);IntPtr got;if(!ReadProcessMemory(h,(IntPtr)(addr+o),buf,want,out got)||(long)got<=0)break;int n=(int)(long)got;read+=n;
       for(int i=0;i<n;i++){byte c=buf[i];if(c>='A'&&c<='Z')buf[i]=(byte)(c+32);}
       for(int k=0;k<pats.Count;k++){string nm=MS[k/2],key=kv.Value+"|"+nm;if(hit.Contains(key))continue;
        if(FindWord(buf,n,pats[k])>=0){hit.Add(key);var r=MW(nm);Add(r!=null?int.Parse(r[1]):2,r!=null?r[0]:"Browser Memory","Browser","Seen in "+kv.Value+" memory: "+nm.TrimEnd('.')+" (visited recently, even if history was cleared)");}}}}
     addr+=size;if(addr<=0)break;}
   }catch{}finally{if(h!=IntPtr.Zero)CloseHandle(h);}}}
 // ---- PC timeline: Windows install date, boots, uninstalled programs ----
 string mInstall="";int mDays=-1;List<string> mBoots=new List<string>();List<string[]> mUn=new List<string[]>();
 void Meta(){
  try{object v=RV(Registry.LocalMachine,@"SOFTWARE\Microsoft\Windows NT\CurrentVersion","InstallDate");
   if(v is int){var d=new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc).AddSeconds((int)v).ToLocalTime();mInstall=d.ToString("yyyy-MM-dd HH:mm");mDays=(int)(DateTime.Now-d).TotalDays;
    if(mDays<=14)Add(2,"PC History","Security","Windows was installed "+mDays+" day(s) ago (recent format or reinstall)");
    else if(mDays<=45)Add(1,"PC History","Security","Windows was installed "+mDays+" days ago (check if a format was done before the scan)");}}catch{}
  foreach(var x in Ev("System","(EventID=6005)",5))mBoots.Add(Tm(x));
  var cut=DateTime.UtcNow.AddHours(-48);int recent=0;
  foreach(var x in Ev("Application","(EventID=11724 or EventID=1034)",60)){
   string d0=WebUtility.HtmlDecode(Tg(x,"<Data>(.*?)</Data>"));var mm=System.Text.RegularExpressions.Regex.Match(d0,"Product: (.*?) --");string nm=(mm.Success?mm.Groups[1].Value:d0).Trim();if(nm.Length==0)continue;
   DateTime dt;if(DateTime.TryParse(Tg(x,"SystemTime='([^']+)'"),System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.AdjustToUniversal|System.Globalization.DateTimeStyles.AssumeUniversal,out dt)&&dt>cut)recent++;
   if(mUn.Count<25)mUn.Add(new[]{nm.Length>80?nm.Substring(0,80):nm,Tm(x)});
   var r=M(nm);if(r!=null)Add(int.Parse(r[1]),r[0],"EventLog","Uninstalled: "+nm+" ("+Tm(x)+")");}
  if(recent>=5)Add(2,"Anti-Forensics","EventLog",recent+" programs were uninstalled in the last 48 hours");}
 // ---- Windows event logs + security settings (matches only) ----
 static string RunOut(string exe,string args,int ms){try{var ps=new ProcessStartInfo(exe,args){UseShellExecute=false,RedirectStandardOutput=true,CreateNoWindow=true};using(var p=Process.Start(ps)){var sb=new StringBuilder();var t=new Thread(()=>{try{sb.Append(p.StandardOutput.ReadToEnd());}catch{}});t.Start();if(!t.Join(ms)){try{p.Kill();}catch{}}return sb.ToString();}}catch{return "";}}
 static List<string> Ev(string log,string cond,int max){var l=new List<string>();string o=RunOut("wevtutil","qe \""+log+"\" /q:\"*[System["+cond+"]]\" /c:"+max+" /rd:true /f:xml",25000);
  foreach(var c in o.Split(new[]{"</Event>"},StringSplitOptions.RemoveEmptyEntries))if(c.Contains("<Event"))l.Add(c);return l;}
 static string Tg(string x,string pat){var m=System.Text.RegularExpressions.Regex.Match(x,pat,System.Text.RegularExpressions.RegexOptions.Singleline);return m.Success?m.Groups[1].Value:"";}
 static string Tm(string x){var t=Tg(x,"SystemTime='([^']+)'");return t.Length>=16?t.Substring(0,16).Replace('T',' ')+" UTC":t;}
 static string Dt(string x,string n){return WebUtility.HtmlDecode(Tg(x,"<Data Name='"+n+"'>(.*?)</Data>"));}
 void Logs(){
  UI("Reading Windows event logs",91,5);
  foreach(var x in Ev("Security","(EventID=1102)",5))Add(3,"Windows Logs","EventLog","Security log was cleared at "+Tm(x));
  foreach(var lg in new[]{"System","Application"})foreach(var x in Ev(lg,"(EventID=104)",5))Add(3,"Windows Logs","EventLog",lg+" log was cleared at "+Tm(x));
  foreach(var x in Ev("System","(EventID=7045)",80)){string n=Dt(x,"ServiceName"),ip=Dt(x,"ImagePath"),ty=Dt(x,"ServiceType").ToLower(),low=ip.ToLower();var r=M(n+" "+ip);
   bool odd=ty.Contains("kernel")&&(low.Contains("\\users\\")||low.Contains("\\temp\\")||low.Contains("\\downloads\\")||low.Contains("\\appdata\\")||low.Contains("\\programdata\\"));
   if(r!=null)Add(int.Parse(r[1]),r[0],"EventLog","Service installed: "+n+" "+ip+" ("+Tm(x)+")");else if(odd)Add(2,"Suspicious Drivers","EventLog","Driver installed from a user folder: "+n+" "+ip+" ("+Tm(x)+")");}
  const string DEF="Microsoft-Windows-Windows Defender/Operational";
  foreach(var x in Ev(DEF,"(EventID=1116 or EventID=1117)",40)){string th=Dt(x,"Threat Name"),pa=Dt(x,"Path");Add(2,"Defender Detections","EventLog",(th.Length>0?th:"Threat")+" "+pa+" ("+Tm(x)+")");}
  foreach(var x in Ev(DEF,"(EventID=5001 or EventID=5010 or EventID=5012)",10))Add(2,"Security Tampering","EventLog","Windows Defender protection was turned off ("+Tm(x)+")");
  foreach(var x in Ev(DEF,"(EventID=5007)",120)){string nv=Dt(x,"New Value");if(nv.IndexOf("Exclusions",StringComparison.OrdinalIgnoreCase)>=0||nv.IndexOf("DisableRealtimeMonitoring = 0x1",StringComparison.OrdinalIgnoreCase)>=0||nv.IndexOf("DisableAntiSpyware = 0x1",StringComparison.OrdinalIgnoreCase)>=0)Add(2,"Security Tampering","EventLog","Defender setting changed: "+(nv.Length>180?nv.Substring(0,180):nv)+" ("+Tm(x)+")");}}
 static object RV(RegistryKey root,string path,string name){try{using(var k=root.OpenSubKey(path))return k==null?null:k.GetValue(name);}catch{return null;}}
 static bool Is(object v,int n){return v!=null&&(v is int)&&(int)v==n;}
 void Security(){
  UI("Checking security settings",93,6);
  var L=Registry.LocalMachine;
  if(Is(RV(L,@"SOFTWARE\Policies\Microsoft\Windows Defender","DisableAntiSpyware"),1))Add(2,"Security Tampering","Security","Windows Defender is disabled by policy");
  if(Is(RV(L,@"SOFTWARE\Policies\Microsoft\Windows Defender\Real-Time Protection","DisableRealtimeMonitoring"),1)||Is(RV(L,@"SOFTWARE\Microsoft\Windows Defender\Real-Time Protection","DisableRealtimeMonitoring"),1))Add(2,"Security Tampering","Security","Defender real-time protection is turned off");
  if(Is(RV(L,@"SYSTEM\CurrentControlSet\Services\WinDefend","Start"),4))Add(2,"Security Tampering","Security","Windows Defender service is disabled");
  if(Is(RV(L,@"SYSTEM\CurrentControlSet\Services\EventLog","Start"),4))Add(3,"Windows Logs","Security","Windows Event Log service is disabled");
  if(Is(RV(L,@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System","EnableLUA"),0))Add(1,"Security Tampering","Security","User Account Control (UAC) is turned off");
  if(Is(RV(L,@"SYSTEM\CurrentControlSet\Control\CI\Config","VulnerableDriverBlocklistEnable"),0))Add(2,"Security Tampering","Security","Vulnerable driver blocklist is turned off");
  if(Is(RV(L,@"SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management\PrefetchParameters","EnablePrefetcher"),0))Add(1,"Anti-Forensics","Security","Prefetch is disabled (hides which programs ran)");
  foreach(var path in new[]{@"SOFTWARE\Microsoft\Windows Defender\Exclusions\Paths",@"SOFTWARE\Microsoft\Windows Defender\Exclusions\Processes",@"SOFTWARE\Microsoft\Windows Defender\Exclusions\Extensions",@"SOFTWARE\Policies\Microsoft\Windows Defender\Exclusions\Paths"})
   try{using(var k=L.OpenSubKey(path))if(k!=null)foreach(var n in k.GetValueNames()){var r=M(n);Add(r!=null?Math.Max(2,int.Parse(r[1])):2,"Defender Exclusions","Security","Excluded from Defender: "+n);}}catch{}
  string bc=RunOut("bcdedit","/enum {current}",8000);
  foreach(var raw in bc.Split('\n')){var ln=raw.Trim().ToLower();if((ln.StartsWith("testsigning")||ln.StartsWith("nointegritychecks"))&&(ln.EndsWith("yes")||ln.EndsWith("oui")))Add(3,"Driver Signing","Security",ln.StartsWith("testsigning")?"Test-signing mode is ON (unsigned drivers can load)":"Driver integrity checks are disabled");}
  string dq=RunOut("driverquery","/fo csv /nh",25000);
  foreach(var raw in dq.Split('\n')){var ln=raw.Trim();if(ln.Length<3)continue;var r=M(ln);if(r==null)continue;var nm=ln.Split(',')[0].Trim('"',' ');Add(int.Parse(r[1]),r[0],"Driver","Loaded driver: "+nm);}}
}
