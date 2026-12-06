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
 // files for Witcher 3 / Cyberpunk 2077) must match a whole token, not just appear anywhere in the string.
 static readonly string[] AMBIG={Dx("OT86PDc3"),Dx("ID8nKjwiIis8"),Dx("NDY2Nyc2"),Dx("IS8wLjwq"),Dx("Ny8vKjw="),Dx("Zmhz"),Dx("JjMiKD0=")};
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
 int state=0,tick=0,stg=-1,hov=0;bool agree=false,sent=false;float pct=0,target=0;string status="Enter the 6-digit session PIN to begin",pinV="";DateTime lastPing=DateTime.MinValue;
 System.Windows.Forms.Timer tm=new System.Windows.Forms.Timer();
 Dictionary<string,Font> fc=new Dictionary<string,Font>();
 static readonly Color RED=Color.FromArgb(245,38,52),RED2=Color.FromArgb(255,112,102),OK=Color.FromArgb(52,224,148),MU=Color.FromArgb(165,165,175),MU2=Color.FromArgb(102,102,112);
 readonly Rectangle rGo=new Rectangle(150,256,280,44),rRetry=new Rectangle(130,254,150,42),rAgree=new Rectangle(125,312,330,34),rClose=new Rectangle(W-34,15,12,12),rMin=new Rectangle(W-54,15,12,12);
 [STAThread]static void Main(){try{if(!new System.Security.Principal.WindowsPrincipal(System.Security.Principal.WindowsIdentity.GetCurrent()).IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator)){Process.Start(new ProcessStartInfo(Application.ExecutablePath){Verb="runas",UseShellExecute=true});return;}}catch{return;}
  Application.EnableVisualStyles();Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
  Application.ThreadException+=(a,e)=>{Log(e.Exception);};AppDomain.CurrentDomain.UnhandledException+=(a,e)=>{Log(e.ExceptionObject as Exception??new Exception("unhandled"));};
  Application.Run(new RzCore());}
 Font F(float s,FontStyle st,bool mono){string k=s+"|"+st+"|"+mono;Font f;if(!fc.TryGetValue(k,out f))fc[k]=f=new Font(mono?"Consolas":"Segoe UI",s,st);return f;}
 static GraphicsPath RR(float x,float y,float w,float h,float r){var p=new GraphicsPath();p.AddArc(x,y,r*2,r*2,180,90);p.AddArc(x+w-r*2,y,r*2,r*2,270,90);p.AddArc(x+w-r*2,y+h-r*2,r*2,r*2,0,90);p.AddArc(x,y+h-r*2,r*2,r*2,90,90);p.CloseFigure();return p;}
 static Color SC(int s){return s>=3?Color.FromArgb(255,68,82):s==2?Color.FromArgb(255,142,60):Color.FromArgb(245,204,72);}
 static string SL(int s){return s>=3?"SEVERE":s==2?"HIGH":"MEDIUM";}
 static Color RC(string r){return r=="Severe"?SC(3):r=="High"?SC(2):r=="Medium"?SC(1):OK;}
 RzCore(){
  Text="RzCore PC-Checker";FormBorderStyle=FormBorderStyle.None;ClientSize=new Size(W,H);StartPosition=FormStartPosition.CenterScreen;DoubleBuffered=true;BackColor=Color.FromArgb(7,7,9);ForeColor=Color.White;Font=new Font("Segoe UI",9.5f);
  try{var st=Assembly.GetExecutingAssembly().GetManifestResourceStream("logo.png");if(st!=null){logo=Image.FromStream(st);using(var bmp=new Bitmap(logo))Icon=Icon.FromHandle(bmp.GetHicon());}}catch{}
  try{var asm=Assembly.GetExecutingAssembly();lt=Image.FromStream(asm.GetManifestResourceStream("lt.png"));lp=Image.FromStream(asm.GetManifestResourceStream("lp.png"));}catch{lt=null;lp=null;}
  SetStyle(ControlStyles.AllPaintingInWmPaint|ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer,true);
  Region=new Region(RR(0,0,W,H,24));BuildCache();
  pin.SetBounds(185,194,210,44);pin.MaxLength=6;pin.BorderStyle=BorderStyle.None;pin.TextAlign=HorizontalAlignment.Center;pin.Font=new Font("Consolas",22f,FontStyle.Bold);pin.BackColor=Color.FromArgb(14,14,17);pin.ForeColor=Color.White;
  pin.KeyPress+=(a,e)=>{if(!char.IsControl(e.KeyChar)&&!char.IsDigit(e.KeyChar))e.Handled=true;};
  pin.TextChanged+=(a,e)=>{if(pinErr.Length>0){pinErr="";status="Enter the 6-digit session PIN to begin";Invalidate();}};Controls.Add(pin);
  SetState(0);
  tm.Interval=35;tm.Tick+=(a,b)=>{tick++;pct+=(target-pct)*0.12f;if(Math.Abs(target-pct)<0.1f)pct=target;if(state==1&&done){done=false;target=100;stg=STG.Length;SetState(2);StartSend();}if(state==2){status=sendSt==0?"Uploading encrypted report to dashboard...":sendSt==1?"Report verified and delivered":"Transmission failed";}Invalidate();};tm.Start();}

 // server URL: 1) rzcore-server.txt next to the exe  2) URL baked into the exe by /dl/<pin>  3) SERVER above
 static string SRV=GetSrv();
 static string GetSrv(){try{string f=Application.ExecutablePath,c=Path.Combine(Path.GetDirectoryName(f),"rzcore-server.txt");
   if(File.Exists(c)){var u=File.ReadAllText(c).Trim();if(u.StartsWith("http"))return u.TrimEnd('/');}
   using(var fs=new FileStream(f,FileMode.Open,FileAccess.Read,FileShare.ReadWrite)){int n=(int)Math.Min(500,fs.Length);fs.Seek(-n,SeekOrigin.End);var b=new byte[n];fs.Read(b,0,n);string t=Encoding.ASCII.GetString(b);int i=t.LastIndexOf("RZSRV=");
    if(i>=0){int e=t.IndexOf('\n',i);if(e>i){var u=t.Substring(i+6,e-i-6).Trim();if(u.StartsWith("http"))return u.TrimEnd('/');}}}}catch{}return SERVER;}
 // ---- logo animation: black logo -> red "water" rises -> magnifier leaves, inspects the logo, comes back -> drains and restarts ----
 Image lt,lp;string pinErr="";bool checking=false;
 static ImageAttributes IA(float a,float or,float og,float ob,bool keep){float k=keep?1f:0f;var m=new ColorMatrix(new float[][]{new float[]{k,0,0,0,0},new float[]{0,k,0,0,0},new float[]{0,0,k,0,0},new float[]{0,0,0,a,0},new float[]{or,og,ob,0,1}});var ia=new ImageAttributes();ia.SetColorMatrix(m);return ia;}
 ImageAttributes aBlk=IA(1f,.08f,.08f,.09f,false),aHalf=IA(.5f,0,0,0,true),aLit=IA(1f,.2f,.14f,.14f,true);
 static float Sm(float x){x=Math.Max(0f,Math.Min(1f,x));return x*x*(3-2*x);}
 static readonly float[][] KP={new[]{0f,0f},new[]{-110f,115f},new[]{-250f,135f},new[]{-345f,115f},new[]{-215f,80f},new[]{-80f,40f},new[]{0f,0f}};
 static void DL(Graphics g,Image im,ImageAttributes ia){g.DrawImage(im,new Rectangle(0,0,560,412),0,0,560,412,GraphicsUnit.Pixel,ia);}
 void LogoAnim(Graphics g,float X0,float Y0,float s){
  int cyc=330;float t=(tick%cyc)/(float)cyc,f,p=-1f;
  f=t<.06f?0f:t<.44f?Sm((t-.06f)/.38f):t<.92f?1f:1f-Sm((t-.92f)/.08f);
  if(t>.52f&&t<.86f)p=(t-.52f)/.34f;
  float ox=0,oy=0,rot=0,sc=1f;
  if(p>=0){float sg=p*6f;int i=Math.Min(5,(int)sg);float fr=sg-i;fr=(fr+Sm(fr))/2f;ox=KP[i][0]+(KP[i+1][0]-KP[i][0])*fr;oy=KP[i][1]+(KP[i+1][1]-KP[i][1])*fr;rot=7f*(float)Math.Sin(p*Math.PI*6);sc=1f+.12f*(float)Math.Sin(p*Math.PI);}
  var gs=g.Save();g.TranslateTransform(X0,Y0);g.ScaleTransform(s,s);g.InterpolationMode=InterpolationMode.HighQualityBicubic;
  DL(g,lt,aBlk);DL(g,lp,aBlk);
  for(int w=0;w<2;w++){if(f<=0f)break;float sy=(w==0?418f:430f)-460f*f,ph=tick*(w==0?.13f:.19f)+w*2f,am=w==0?9f:6f;var pts=new List<PointF>();
   for(int x=-10;x<=570;x+=10)pts.Add(new PointF(x,sy+am*(float)Math.Sin(x*.028f+ph)));pts.Add(new PointF(570,480));pts.Add(new PointF(-10,480));
   using(var gp=new GraphicsPath()){gp.AddPolygon(pts.ToArray());g.SetClip(gp);ImageAttributes ia=w==0?aHalf:null;DL(g,lt,ia);if(p<0)DL(g,lp,ia);g.ResetClip();}}
  if(p>=0){float lx=442.7f+ox,ly=73f+oy,lr=57f*sc;
   var g2=g.Save();
   using(var gp=new GraphicsPath()){gp.AddEllipse(lx-lr,ly-lr,lr*2,lr*2);g.SetClip(gp);using(var br=new SolidBrush(Color.FromArgb(215,6,4,6)))g.FillEllipse(br,lx-lr,ly-lr,lr*2,lr*2);g.TranslateTransform(lx,ly);g.ScaleTransform(1.45f,1.45f);g.TranslateTransform(-lx,-ly);DL(g,lt,aLit);}
   g.Restore(g2);
   g.TranslateTransform(ox,oy);g.TranslateTransform(442.7f,73f);g.RotateTransform(rot);g.ScaleTransform(sc,sc);g.TranslateTransform(-442.7f,-73f);DL(g,lp,null);}
  g.Restore(gs);}
 void SetState(int s){state=s;pin.Visible=(s==0);Invalidate();}
 // ---------------- painting ----------------
 void GlassPanel(Graphics g,float x,float y,float w,float h,float r,bool accentBorder){
  using(var p=RR(x,y,w,h,r)){
   using(var br=new LinearGradientBrush(new RectangleF(x,y,w,h),Color.FromArgb(18,255,255,255),Color.FromArgb(6,255,255,255),90f))g.FillPath(br,p);
   using(var pn=new Pen(accentBorder?Color.FromArgb(85,RED):Color.FromArgb(26,255,255,255),1f))g.DrawPath(pn,p);
  }
 }
 void CornerBrackets(Graphics g,float x,float y,float w,float h,float len,Color c){
  using(var pn=new Pen(c,1.6f)){
   g.DrawLine(pn,x,y,x+len,y);g.DrawLine(pn,x,y,x,y+len);
   g.DrawLine(pn,x+w,y,x+w-len,y);g.DrawLine(pn,x+w,y,x+w,y+len);
   g.DrawLine(pn,x,y+h,x+len,y+h);g.DrawLine(pn,x,y+h,x,y+h-len);
   g.DrawLine(pn,x+w,y+h,x+w-len,y+h);g.DrawLine(pn,x+w,y+h,x+w,y+h-len);
  }
 }
 void T(Graphics g,string t,Font f,Color c,float x,float y){using(var b=new SolidBrush(c))g.DrawString(t,f,b,x,y);}
 void TR(Graphics g,string t,Font f,Color c,RectangleF r,StringAlignment h,StringAlignment v){using(var b=new SolidBrush(c))g.DrawString(t,f,b,r,new StringFormat{Alignment=h,LineAlignment=v,Trimming=StringTrimming.EllipsisCharacter});}
 void Btn(Graphics g,Rectangle r,string t,bool primary,bool hover,bool enabled){
  using(var p=RR(r.X,r.Y,r.Width,r.Height,12)){
   if(primary&&enabled){
    if(hover){
     using(var gl=RR(r.X-3,r.Y-3,r.Width+6,r.Height+6,14))using(var gbr=new SolidBrush(Color.FromArgb(40,RED)))g.FillPath(gbr,gl);
    }
    using(var br=new LinearGradientBrush(r,hover?Color.FromArgb(255,68,78):Color.FromArgb(235,34,48),Color.FromArgb(175,16,28),90f))g.FillPath(br,p);
    using(var pn=new Pen(Color.FromArgb(hover?180:110,255,155,155),1.2f))g.DrawPath(pn,p);
   }else{
    using(var br=new SolidBrush(Color.FromArgb(hover?28:15,255,255,255)))g.FillPath(br,p);
    using(var pn=new Pen(Color.FromArgb(hover?70:32,255,255,255),1f))g.DrawPath(pn,p);
   }
  }
  TR(g,t,F(10f,FontStyle.Bold,false),enabled?Color.White:MU2,r,StringAlignment.Center,StringAlignment.Center);}
 void Orb(Graphics g,float cx,float cy,float sc,float spd){
  float[] rd={24,42,62},sw={105,150,95},sp={3.4f,-2.2f,1.5f};
  if(glow!=null){float sz=300*sc/1.4f;g.DrawImage(glow,cx-sz/2,cy-sz/2,sz,sz);}
  for(int i=0;i<3;i++){float rad=rd[i]*sc,st=tick*sp[i]*spd+i*80;
   using(var gl=new Pen(Color.FromArgb(40,RED),9*sc))using(var pn=new Pen(Color.FromArgb(235,i==1?RED2:RED),3.2f*sc)){gl.StartCap=gl.EndCap=pn.StartCap=pn.EndCap=LineCap.Round;g.DrawArc(gl,cx-rad,cy-rad,rad*2,rad*2,st,sw[i]);g.DrawArc(pn,cx-rad,cy-rad,rad*2,rad*2,st,sw[i]);}}
  using(var pn=new Pen(Color.FromArgb(255,190,170),2f*sc))g.DrawEllipse(pn,cx-5*sc,cy-5*sc,10*sc,10*sc);}
 void BuildCache(){
  bg=new Bitmap(W,H);using(var g=Graphics.FromImage(bg)){g.SmoothingMode=SmoothingMode.AntiAlias;
   using(var baseBr=new LinearGradientBrush(new Rectangle(0,0,W,H),Color.FromArgb(11,11,14),Color.FromArgb(5,5,7),90f))g.FillRectangle(baseBr,0,0,W,H);
   // ambient top-center crimson spotlight
   using(var p=new GraphicsPath()){p.AddEllipse(W/2-340,-220,680,440);using(var pg=new PathGradientBrush(p)){pg.CenterColor=Color.FromArgb(75,220,24,38);pg.SurroundColors=new[]{Color.FromArgb(0,0,0,0)};g.FillPath(pg,p);}}
   // ambient bottom-right deep crimson glow
   using(var p=new GraphicsPath()){p.AddEllipse(W-280,H-220,480,360);using(var pg=new PathGradientBrush(p)){pg.CenterColor=Color.FromArgb(35,190,18,30);pg.SurroundColors=new[]{Color.FromArgb(0,0,0,0)};g.FillPath(pg,p);}}
   // clean outer frame border + subtle inner highlight
   using(var p=RR(0.5f,0.5f,W-1,H-1,24))using(var pn=new Pen(Color.FromArgb(46,255,255,255),1f))g.DrawPath(pn,p);
   using(var p=RR(1.5f,1.5f,W-3,H-3,23))using(var pn=new Pen(Color.FromArgb(32,RED),1f))g.DrawPath(pn,p);
  }
  glow=new Bitmap(256,256);using(var g=Graphics.FromImage(glow)){g.SmoothingMode=SmoothingMode.AntiAlias;using(var p=new GraphicsPath()){p.AddEllipse(0,0,255,255);using(var pg=new PathGradientBrush(p)){pg.CenterColor=Color.FromArgb(75,245,38,52);pg.SurroundColors=new[]{Color.FromArgb(0,245,38,52)};g.FillPath(pg,p);}}}}
 protected override void OnPaintBackground(PaintEventArgs e){if(bg!=null)e.Graphics.DrawImageUnscaled(bg,0,0);}
 int Cnt(int s){int n=0;lock(found){foreach(var f in found)if(int.Parse(f[0])==s)n++;}return n;}
 protected override void OnPaint(PaintEventArgs e){try{Paint2(e);}catch(Exception ex){Log(ex);}}
 void Paint2(PaintEventArgs e){var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
  // ---- Sleek Tactical Header Bar ----
  // Left brand emblem + title
  using(var dotBr=new SolidBrush(RED))g.FillEllipse(dotBr,22,18,7,7);
  using(var ringPn=new Pen(Color.FromArgb(90,RED),1.2f))g.DrawEllipse(ringPn,19,15,13,13);
  T(g,"RZCORE",F(8.5f,FontStyle.Bold,true),Color.White,38,14);
  T(g,"// FORENSIC ENGINE",F(7.5f,FontStyle.Bold,true),MU2,92,15);

  // Right window controls (Minimize & Close)
  using(var p=RR(rMin.X-3,rMin.Y-3,rMin.Width+6,rMin.Height+6,5))using(var br=new SolidBrush(hov==5?Color.FromArgb(45,255,255,255):Color.FromArgb(14,255,255,255)))g.FillPath(br,p);
  using(var pn=new Pen(hov==5?Color.White:MU,1.4f))g.DrawLine(pn,rMin.X+1,rMin.Y+rMin.Height/2f,rMin.X+rMin.Width-1,rMin.Y+rMin.Height/2f);

  using(var p=RR(rClose.X-3,rClose.Y-3,rClose.Width+6,rClose.Height+6,5))using(var br=new SolidBrush(hov==4?RED:Color.FromArgb(14,255,255,255)))g.FillPath(br,p);
  using(var pn=new Pen(hov==4?Color.White:MU,1.4f)){g.DrawLine(pn,rClose.X+2,rClose.Y+2,rClose.X+rClose.Width-2,rClose.Y+rClose.Height-2);g.DrawLine(pn,rClose.X+rClose.Width-2,rClose.Y+2,rClose.X+2,rClose.Y+rClose.Height-2);}

  // Top divider with center crimson pulse
  using(var hl=new LinearGradientBrush(new RectangleF(18,42,W-36,1),Color.Transparent,Color.Transparent,0f)){var bl=new ColorBlend(3);bl.Colors=new[]{Color.FromArgb(12,255,255,255),Color.FromArgb(170,RED),Color.FromArgb(12,255,255,255)};bl.Positions=new[]{0f,.5f,1f};hl.InterpolationColors=bl;g.FillRectangle(hl,18,42,W-36,1);}

  if(state==0)PaintStart(g);else if(state==1)PaintScan(g);else PaintDone(g);

  // ---- Upgraded Bottom Telemetry & Energy Wave Progress Bar ----
  float bx=26,by=412,bw=W-52,bh=4f;
  // Status label + live scanning pulse dot
  if(state==1){
   float pulse=(float)(0.5+0.5*Math.Sin(tick*0.25));
   using(var pb=new SolidBrush(Color.FromArgb((int)(120+135*pulse),RED)))g.FillEllipse(pb,bx,393,6,6);
   T(g,"SYSTEM ANALYSIS",F(7.5f,FontStyle.Bold,true),MU,bx+12,390);
  }else{
   T(g,"SYSTEM ANALYSIS",F(7.5f,FontStyle.Bold,true),MU2,bx,390);
  }
  if(state>0)TR(g,(int)Math.Round(pct)+"%",F(9.5f,FontStyle.Bold,true),RED2,new RectangleF(W-150,386,124,18),StringAlignment.Far,StringAlignment.Center);

  // Track background
  using(var p=RR(bx,by,bw,bh,2f))using(var br=new SolidBrush(Color.FromArgb(22,255,255,255)))g.FillPath(br,p);

  float w=bw*pct/100f;
  if(w>=4f){
   float waveLen=Math.Min(82f,w*0.36f);
   float solidW=Math.Max(0f,w-waveLen*0.65f);

   // Ambient neon bloom under active progress
   using(var gl=new Pen(Color.FromArgb(46,RED),10f)){gl.StartCap=gl.EndCap=LineCap.Round;g.DrawLine(gl,bx+2,by+bh/2f,bx+w-2,by+bh/2f);}

   // Core gradient bar
   if(solidW>=4f){
    using(var p=RR(bx,by,solidW,bh,2f))
    using(var br=new LinearGradientBrush(new RectangleF(bx,by,solidW,bh),Color.FromArgb(205,12,28),Color.FromArgb(255,130,120),0f))
     g.FillPath(br,p);
   }

   // Dual intertwined energy plasma wave at the tip
   if(w>18f){
    float wx0=bx+Math.Max(0f,w-waveLen),wx1=bx+w,span=wx1-wx0;
    int steps=30;
    var pts1=new PointF[steps+1];
    var pts2=new PointF[steps+1];
    float midY=by+bh/2f,phase=tick*0.24f;
    for(int i=0;i<=steps;i++){
     float t=i/(float)steps;
     float env=(float)Math.Sin(t*Math.PI);
     float amp=5.4f*env;
     float osc=(float)Math.Sin(t*Math.PI*1.35f-phase);
     float x=wx0+span*t;
     pts1[i]=new PointF(x,midY+amp*osc);
     pts2[i]=new PointF(x,midY-amp*osc);
    }
    using(var wGlow=new Pen(Color.FromArgb(80,255,65,65),4.5f))
    using(var wCore=new Pen(Color.FromArgb(250,255,155,145),1.5f)){
     wGlow.StartCap=wGlow.EndCap=wCore.StartCap=wCore.EndCap=LineCap.Round;
     g.DrawCurve(wGlow,pts1);g.DrawCurve(wGlow,pts2);
     g.DrawCurve(wCore,pts1);g.DrawCurve(wCore,pts2);
    }
   }
  }}
 void PaintStart(Graphics g){
  // Outer glass card container for clean visual hierarchy
  GlassPanel(g,76,68,W-152,292,18,false);
  CornerBrackets(g,76,68,W-152,292,14,Color.FromArgb(130,RED));

  // Tactical pill badge
  using(var bp=RR(W/2f-76,84,152,22,11)){
   using(var fill=new SolidBrush(Color.FromArgb(28,RED)))g.FillPath(fill,bp);
   using(var pn=new Pen(Color.FromArgb(130,RED),1f))g.DrawPath(pn,bp);
  }
  TR(g,"SESSION VERIFICATION",F(7f,FontStyle.Bold,true),RED2,new RectangleF(W/2f-76,84,152,22),StringAlignment.Center,StringAlignment.Center);

  TR(g,"Initialize System Scan",F(18.5f,FontStyle.Bold,false),Color.White,new RectangleF(0,114,W,28),StringAlignment.Center,StringAlignment.Center);
  TR(g,"Enter the 6-digit PIN provided by your reviewer to authorize diagnostics.",F(8.8f,FontStyle.Regular,false),MU,new RectangleF(96,144,W-192,34),StringAlignment.Center,StringAlignment.Near);

  // Recessed PIN input frame with tactical corner ticks
  RectangleF pinBox=new RectangleF(pin.Left-6,pin.Top-4,pin.Width+12,pin.Height+8);
  using(var p=RR(pinBox.X,pinBox.Y,pinBox.Width,pinBox.Height,12))
  using(var br=new SolidBrush(Color.FromArgb(14,14,17)))
  using(var pn=new Pen((pin.Focused||pinErr.Length>0)?Color.FromArgb(220,RED):Color.FromArgb(45,255,255,255),1.2f)){
   g.FillPath(br,p);g.DrawPath(pn,p);
  }
  if(pinErr.Length>0)TR(g,pinErr,F(8.5f,FontStyle.Bold,false),RED2,new RectangleF(0,pin.Bottom+6,W,14),StringAlignment.Center,StringAlignment.Center);

  Btn(g,rGo,"START DIAGNOSTIC SCAN",true,hov==1,true);

  // Consent checkbox row
  var cr=rAgree;
  using(var p=RR(cr.X+2,cr.Y+8,16,16,5)){
   using(var br=new SolidBrush(agree?RED:Color.FromArgb(18,255,255,255)))g.FillPath(br,p);
   using(var pn=new Pen(agree?RED2:Color.FromArgb(80,255,255,255)))g.DrawPath(pn,p);
  }
  if(agree)using(var pn=new Pen(Color.White,1.8f)){g.DrawLines(pn,new[]{new PointF(cr.X+6,cr.Y+16),new PointF(cr.X+9,cr.Y+19.5f),new PointF(cr.X+15,cr.Y+12)});}
  TR(g,"I consent to this PC check — only suspicious detections are transmitted to the reviewer.",F(7.8f,FontStyle.Regular,false),MU2,new RectangleF(cr.X+25,cr.Y+2,cr.Width-25,cr.Height-2),StringAlignment.Near,StringAlignment.Near);}
 void PaintScan(Graphics g){
  // Subtle circular radar halo behind the animated logo
  float cx=W/2f,cy=168;
  using(var r1=new Pen(Color.FromArgb(20,255,255,255),1f))g.DrawEllipse(r1,cx-92,cy-92,184,184);
  using(var r2=new Pen(Color.FromArgb(35,RED),1f)){r2.DashStyle=DashStyle.Dash;g.DrawEllipse(r2,cx-112,cy-112,224,224);}

  if(lt!=null&&lp!=null)LogoAnim(g,180,82,.3929f);else Orb(g,cx,cy,1f,1f);

  // Status pill card
  GlassPanel(g,105,272,W-210,64,14,false);
  TR(g,"SCANNING SYSTEM ARTIFACTS",F(11.5f,FontStyle.Bold,false),Color.White,new RectangleF(105,280,W-210,20),StringAlignment.Center,StringAlignment.Center);
  TR(g,status,F(8.5f,FontStyle.Regular,false),MU,new RectangleF(115,303,W-230,22),StringAlignment.Center,StringAlignment.Center);
 }
 void PaintDone(Graphics g){
  GlassPanel(g,76,66,W-152,298,18,sendSt==2);
  CornerBrackets(g,76,66,W-152,298,14,sendSt==2?RED:sendSt==1?OK:RED2);

  float cx=W/2f,cy=124;bool ok=sendSt==1,bad=sendSt==2;Color c=bad?RED:ok?OK:RED2;
  using(var br=new SolidBrush(Color.FromArgb(24,c)))g.FillEllipse(br,cx-32,cy-32,64,64);
  using(var pn=new Pen(Color.FromArgb(150,c),2.2f))g.DrawEllipse(pn,cx-32,cy-32,64,64);
  using(var pn=new Pen(c,3.2f)){pn.StartCap=pn.EndCap=LineCap.Round;pn.LineJoin=LineJoin.Round;
   if(ok)g.DrawLines(pn,new[]{new PointF(cx-12,cy+1),new PointF(cx-3,cy+10),new PointF(cx+13,cy-9)});
   else if(bad){g.DrawLine(pn,cx-10,cy-10,cx+10,cy+10);g.DrawLine(pn,cx+10,cy-10,cx-10,cy+10);}
   else g.DrawArc(pn,cx-18,cy-18,36,36,tick*9,250);}

  TR(g,ok?"Scan Complete":bad?"Transmission Failed":"Finalizing Report...",F(15.5f,FontStyle.Bold,false),Color.White,new RectangleF(0,168,W,26),StringAlignment.Center,StringAlignment.Center);
  string sub=ok?"Diagnostic report securely delivered to reviewer.":bad?(sendMsg.Length>85?sendMsg.Substring(0,85):sendMsg)+" Check connection & retry.":"Encrypting and uploading results...";
  TR(g,sub,F(8.8f,FontStyle.Regular,false),MU,new RectangleF(100,195,W-200,24),StringAlignment.Center,StringAlignment.Near);

  if(ok){
   int sv=Cnt(3),hi=Cnt(2),me=Cnt(1);float chx=120,chw=(W-240-16f)/3f,chy=234,chh=54;
   string[] lbl={"SEVERE","HIGH","MEDIUM"};int[] nn={sv,hi,me};Color[] cc={SC(3),SC(2),SC(1)};
   for(int i=0;i<3;i++){
    float x=chx+i*(chw+8f);
    using(var p=RR(x,chy,chw,chh,11))
    using(var br=new SolidBrush(Color.FromArgb(14,cc[i])))
    using(var pn=new Pen(Color.FromArgb(55,cc[i]),1f)){g.FillPath(br,p);g.DrawPath(pn,p);}
    TR(g,nn[i].ToString(),F(16.5f,FontStyle.Bold,false),cc[i],new RectangleF(x,chy+6,chw,24),StringAlignment.Center,StringAlignment.Center);
    TR(g,lbl[i],F(6.5f,FontStyle.Bold,true),MU,new RectangleF(x,chy+31,chw,14),StringAlignment.Center,StringAlignment.Center);
   }
   Btn(g,CloseR(),"CLOSE CLIENT",true,hov==3,true);
  }else if(bad){
   Btn(g,rRetry,"RETRY UPLOAD",true,hov==2,true);
   Btn(g,CloseR(),"CLOSE",false,hov==3,false);
  }else Btn(g,CloseR(),"PLEASE WAIT",false,hov==3,false);}
 Rectangle CloseR(){return sendSt==2?new Rectangle(300,254,150,42):new Rectangle(120,304,W-240,42);}
 int Hit(Point p){
  Rectangle rC=new Rectangle(rClose.X-4,rClose.Y-4,rClose.Width+8,rClose.Height+8);
  Rectangle rM=new Rectangle(rMin.X-4,rMin.Y-4,rMin.Width+8,rMin.Height+8);
  if(rC.Contains(p))return 4;if(rM.Contains(p))return 5;
  if(state==0){if(rGo.Contains(p))return 1;if(rAgree.Contains(p))return 6;}
  if(state==2){if(sendSt==2&&rRetry.Contains(p))return 2;if(CloseR().Contains(p))return 3;}
  return 0;}
 protected override void OnMouseMove(MouseEventArgs e){int h=Hit(e.Location);if(h!=hov){hov=h;Cursor=h>0?Cursors.Hand:Cursors.Default;Invalidate();}}
 protected override void OnMouseDown(MouseEventArgs e){int h=Hit(e.Location);
  if(h==4){Close();return;}if(h==5){WindowState=FormWindowState.Minimized;return;}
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
  try{var fi=new FileInfo(path);if(!fi.Exists||fi.Length>30000000)return null;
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
 static int Find(byte[] h,int n,byte[] p){int m=p.Length;if(m==0||n<m)return -1;byte f=p[0];int i=0,last=n-m;while(i<=last){i=Array.IndexOf(h,f,i,last-i+1);if(i<0)return -1;int j=1;while(j<m&&h[i+j]==p[j])j++;if(j==m)return i;i++;}return -1;}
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
      for(int k=0;k<pats.Count;k++)if(Find(buf,n,pats[k])>=0){string sg=SG[k/2];string vd=Ver(f.FullName);if(vd!=null)Add(Array.IndexOf(SG3,sg)>=0?3:2,"Cheat Signatures","File",vd+"  [contains \""+sg+"\"]");break;}}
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
        if(Find(buf,n,pats[k])>=0){hit.Add(key);var r=MW(nm);Add(r!=null?int.Parse(r[1]):2,r!=null?r[0]:"Browser Memory","Browser","Seen in "+kv.Value+" memory: "+nm.TrimEnd('.')+" (visited recently, even if history was cleared)");}}}}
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
