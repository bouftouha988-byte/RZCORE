// Zero-dependency server (Node 18+). Run: node server.js
const http=require('http'),fs=require('fs'),path=require('path'),crypto=require('crypto');
// Optional local .env (never committed, see .gitignore). Real environment variables always win, so Render stays the source of truth.
for(const f of[path.join(__dirname,'.env'),path.join(__dirname,'..','.env')])try{for(const l of fs.readFileSync(f,'utf8').split(/\r?\n/)){const m=l.match(/^\s*([A-Za-z0-9_]+)\s*=\s*(.*?)\s*$/);if(m&&!process.env[m[1]])process.env[m[1]]=m[2].replace(/^["']|["']$/g,'')}}catch{}
const E=process.env,PORT=E.PORT||3000,BASE=E.BASE_URL||E.RENDER_EXTERNAL_URL||`http://localhost:${PORT}`,
OWNER=E.OWNER_ID||'1385410100381876317',WEAKSEC=!(E.SESSION_SECRET&&E.SESSION_SECRET.length>=24&&E.SESSION_SECRET!=='change-me-now'),SECRET=WEAKSEC?crypto.randomBytes(32).toString('hex'):E.SESSION_SECRET,
CID=E.DISCORD_CLIENT_ID,CSEC=E.DISCORD_CLIENT_SECRET,DBF=path.join(E.DATA_DIR||__dirname,'db.json'),
REQUIRE_PLAN=E.REQUIRE_PLAN!=='0',FOUNDER_CAN_REMOVE_OWNER=E.FOUNDER_CAN_REMOVE_OWNER==='1';
// Render (free) has Discord blocking its outgoing IP, which breaks the OAuth token exchange. Setting
// DISCORD_API_BASE to a small relay (e.g. a Cloudflare Worker) routes every server->Discord call through
// it, so Discord sees the relay's clean IP instead of Render's. Default: talk to Discord directly.
const DJBASE=(E.DISCORD_API_BASE||'https://discord.com').replace(/\/+$/,'');
// Background bot lookups (player avatars/names from the bot token) are the ONLY thing that makes this
// server hammer Discord, so they are OFF by default. Turn them back on with AVATARS_BOT=1.
const AVATARS_BOT=E.AVATARS_BOT==='1';
const DUR={'1m':30,'2m':60,'1y':365,lifetime:0};
let db={users:{},pins:{},scans:[],players:{},trials:{ids:{},ips:{}},blacklist:{},ipLog:{},logs:[],avatars:{},maint:{on:false,at:0}};
try{db={...db,...JSON.parse(fs.readFileSync(DBF,'utf8'))}}catch{}
const fix=()=>{db.users=db.users||{};db.pins=db.pins||{};db.scans=Array.isArray(db.scans)?db.scans:[];db.players=db.players||{};db.trials=db.trials||{};db.trials.ids=db.trials.ids||{};db.trials.ips=db.trials.ips||{};db.blacklist=db.blacklist||{};db.ipLog=db.ipLog||{};db.logs=Array.isArray(db.logs)?db.logs:[];db.avatars=db.avatars||{};db.maint=db.maint||{on:false,at:0}};fix();
// ---- Storage ----
// Hosts like Render (free) wipe the disk at every restart, so db.json alone LOSES your members/roles.
// Fix: free Upstash Redis (UPSTASH_REDIS_REST_URL + UPSTASH_REDIS_REST_TOKEN). Every important change is written there BEFORE the answer is sent.
const SUPPORT='https://discord.gg/uGrWkMn9QU';
const UP=E.UPSTASH_REDIS_REST_URL,UT=E.UPSTASH_REDIS_REST_TOKEN,STORE=(UP&&UT)?'upstash':'file';
const upc=async a=>{const r=await fetch(UP,{method:'POST',headers:{Authorization:'Bearer '+UT,'Content-Type':'application/json'},body:JSON.stringify(a)}),j=await r.json().catch(()=>({error:'Upstash answered '+r.status}));if(j.error)throw new Error(j.error);return j};
let upReady=false,dScans=true,upT=null;
async function loadUp(){
 const c=await upc(['GET','rzcore_core']);let found=false;
 if(c.result){const j=JSON.parse(c.result);db.users=j.users||{};db.pins=j.pins||{};db.players=j.players||{};db.trials=j.trials||{};db.blacklist=j.blacklist||{};db.ipLog=j.ipLog||{};db.logs=Array.isArray(j.logs)?j.logs:[];db.avatars=j.avatars||{};db.maint=j.maint||db.maint||{on:false,at:0};found=true;const s=await upc(['GET','rzcore_scans']);if(s.result)db.scans=JSON.parse(s.result);dScans=false}
 else{const o=await upc(['GET','rzcore_db']);if(o.result){db={...db,...JSON.parse(o.result)};found=true}}
 fix();upReady=true;if(!found){dScans=true;await flush()}
}
const prune=()=>{const n=Date.now();if(db.scans.length>300)db.scans=db.scans.slice(-300);const ref=new Set(db.scans.map(x=>String(x.pin)));for(const k in db.pins){const q=db.pins[k];if(q.used?!ref.has(k):q.exp<n-864e5)delete db.pins[k]}for(const k in db.ipLog)if(((db.ipLog[k]||{}).at||0)<n-2592e6)delete db.ipLog[k];for(const k in db.avatars)if(((db.avatars[k]||{}).at||0)<n-2592e6)delete db.avatars[k]};
const toFile=()=>{try{const t=DBF+'.tmp';fs.writeFileSync(t,JSON.stringify(db));fs.renameSync(t,DBF)}catch(e){console.error('db.json write failed:',e.message)}};
async function flush(){if(STORE!=='upstash')return;if(!upReady)await loadUp();const sc=dScans;dScans=false;
 try{await upc(['SET','rzcore_core',JSON.stringify({users:db.users,pins:db.pins,players:db.players,trials:db.trials,blacklist:db.blacklist,ipLog:db.ipLog,logs:db.logs,avatars:db.avatars,maint:db.maint})]);if(sc)await upc(['SET','rzcore_scans',JSON.stringify(db.scans)])}catch(e){dScans=dScans||sc;throw e}}
const save=sc=>{if(sc)dScans=true;prune();toFile();if(STORE==='upstash'&&!upT)upT=setTimeout(()=>{upT=null;flush().catch(e=>console.error('Upstash save failed:',e.message))},400)};
const saveNow=async sc=>{if(sc)dScans=true;prune();toFile();if(upT){clearTimeout(upT);upT=null}await flush()};
// writes to storage, and tells the dashboard honestly if it failed (no more fake "saved")
const commit=async(res,sc)=>{try{await saveNow(sc);return true}catch(e){console.error('SAVE FAILED:',e.message);send(res,503,{error:'Could not save to storage: '+e.message+'. Check UPSTASH_REDIS_REST_URL and UPSTASH_REDIS_REST_TOKEN.'});return false}};
// ---- Web logs ----
// Each event goes to its own Discord channel webhook. The webhook URLs are SECRETS kept only in the
// host env (never in the page, never in the repo). A copy of every entry is also kept in the DB, but
// AES-256-GCM ENCRYPTED, so anyone who steals db.json / the database reads nothing.
const HOOKS={site_on:E.WEBHOOK_LOGIN||E.WEBHOOK_SITE_ON,site_off:E.WEBHOOK_SITE_OFF,multi_acc:E.WEBHOOK_MULTI_ACC,admin_add:E.WEBHOOK_ADMIN_ADD,customer:E.WEBHOOK_CUSTOMER,partner:E.WEBHOOK_PARTNER,blacklist:E.WEBHOOK_BLACKLIST,all:E.WEBHOOK_ALL};
const LOGT={site_on:'login',site_off:'site-off',multi_acc:'multi-acc',admin_add:'admin-add',customer:'customer',partner:'partner',blacklist:'blacklist',all:'all-logs'};
// per-event look for the Discord card: emoji, human label and accent colour. One place to keep every embed consistent.
const LOGM={site_on:{e:'🟢',t:'Signed in',c:3066993},site_off:{e:'🔴',t:'Signed out',c:15158332},multi_acc:{e:'🟠',t:'Multi-account alert',c:15844367},admin_add:{e:'🔵',t:'Staff action',c:3447003},customer:{e:'💳',t:'New customer',c:5763719},partner:{e:'🤝',t:'New partner',c:10181046},blacklist:{e:'⛔',t:'Blacklist',c:10038562},all:{e:'📋',t:'Journal',c:9807270}};
const LOGO=(BASE||'').replace(/\/+$/,'')+'/logo.png';
const MAXLOG=200;
// key = LOG_KEY if set, otherwise derived from SESSION_SECRET: keep SESSION_SECRET stable, else old logs can no longer be decrypted
const LOGKEY=crypto.createHash('sha256').update('rzcore-logs|'+(E.LOG_KEY||SECRET)).digest();
const enc=s=>{const iv=crypto.randomBytes(12),c=crypto.createCipheriv('aes-256-gcm',LOGKEY,iv),e=Buffer.concat([c.update(Buffer.from(s,'utf8')),c.final()]);return Buffer.concat([iv,c.getAuthTag(),e]).toString('base64')};
const dec=b=>{try{const x=Buffer.from(String(b),'base64'),d=crypto.createDecipheriv('aes-256-gcm',LOGKEY,x.subarray(0,12));d.setAuthTag(x.subarray(12,28));return Buffer.concat([d.update(x.subarray(28)),d.final()]).toString('utf8')}catch{return null}};
// a Discord ID is never written in full: 1234••••••5678 (email logins become e:jo•••)
const maskId=id=>{id=String(id==null?'':id);if(/^e:/.test(id))return 'e:'+id.slice(2,4)+'•••';return id.length>8?id.slice(0,4)+'••••••'+id.slice(-4):'••••'};
// avatar of any Discord ID, best known source first: real login > player record > bot cache.
// The cache (db.avatars) is filled once per ID through the bot token, so an avatar shows up even
// when that player/member never logged in on the site. Empty string = this ID has no Discord avatar.
const ava=id=>{id=String(id||'');const u=db.users[id],pl=db.players[id],c=db.avatars[id];return (u&&u.avatar)||(pl&&pl.avatar)||(c&&c.url)||''};
const avBusy={},AVMISS_TTL=36e5; // a failed lookup is remembered 1h so a Discord block never becomes a retry storm
// Discord global-ban guard: a "global rate limit" (code 0) blocks the whole application, sign-in included.
// When it happens we stop ALL bot lookups for a while instead of retrying, so the ban can expire
// (retrying is exactly what keeps it alive and breaks the Discord login).
let djBan=0;const DJ_BAN_MS=9e5;const botBlocked=()=>Date.now()<djBan;
async function avFetch(id){id=String(id||'');if(!/^\d{15,22}$/.test(id))return'';const cur=ava(id);if(cur)return cur;const c=db.avatars[id];if(c&&(c.url||Date.now()-(c.at||0)<AVMISS_TTL))return c.url||'';if(!AVATARS_BOT||!E.DISCORD_BOT_TOKEN||avBusy[id]||botBlocked())return'';avBusy[id]=1;try{const d=await dj('https://discord.com/api/v10/users/'+id,{headers:{Authorization:'Bot '+E.DISCORD_BOT_TOKEN}});const url=(d&&d.id&&d.avatar)?`https://cdn.discordapp.com/avatars/${d.id}/${d.avatar}.png`:'';db.avatars[id]={url,at:Date.now()};return url}catch{return''}finally{delete avBusy[id]}}
// resolve a batch of unknown avatars before sending a list; they are cached, so it only costs once.
// Capped + low concurrency: firing hundreds of bot calls at once gets the whole token globally
// rate-limited by Discord, which then also breaks logins.
async function avMany(ids){if(!AVATARS_BOT||!E.DISCORD_BOT_TOKEN||botBlocked())return;const miss=[...new Set(ids.map(String))].filter(id=>/^\d{15,22}$/.test(id)&&!ava(id)&&!db.avatars[id]).slice(0,40);if(!miss.length)return;let i=0;await Promise.all(Array.from({length:Math.min(3,miss.length)},async()=>{while(i<miss.length)await avFetch(miss[i++])}));save()}
const post=async(url,c)=>{try{await fetch(url,{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify(c)})}catch(e){console.error('Log webhook failed:',e.message)}};
// one entry = a branded Discord card (IDs masked) + an encrypted row in db.logs. `who` = the player's
// avatar URL, shown on the card so staff sees the face; falls back to the logo. Never throws, never blocks.
const log=(kind,text,fields,who)=>{try{const at=Date.now(),m=LOGM[kind]||{e:'📋',t:kind,c:2829099},slot=LOGT[kind]||kind,
 f=(fields||[]).filter(Boolean).map(x=>({name:String(x[0]).slice(0,256),value:String(x[1]==null||x[1]===''?'—':x[1]).slice(0,1024),inline:true}));
 db.logs.push(enc(JSON.stringify({kind,text,fields:f,at,avatar:who||''})));if(db.logs.length>MAXLOG)db.logs=db.logs.slice(-MAXLOG);save();
 const c={username:'RzCore Security',avatar_url:LOGO,embeds:[{author:{name:'RzCore Security',icon_url:LOGO},title:m.e+'  '+text,color:m.c,fields:f,thumbnail:{url:who||LOGO},footer:{text:'RzCore · #'+slot+' · IDs masked',icon_url:LOGO},timestamp:new Date(at).toISOString()}]};
 if(HOOKS[kind])post(HOOKS[kind],c);if(HOOKS.all&&HOOKS.all!==HOOKS[kind])post(HOOKS.all,c)}catch(e){console.error('Log failed:',e.message)}};
const isBlack=id=>!!(id&&db.blacklist[id]);
// multi-acc: remember which accounts were seen on the same (hashed) network and return the others
const trackIp=(ip,id)=>{const h=ipHash(ip),e=db.ipLog[h]||(db.ipLog[h]={ids:[],at:0});e.at=Date.now();const others=e.ids.filter(x=>x!==id);if(!e.ids.includes(id))e.ids.push(id);if(e.ids.length>20)e.ids=e.ids.slice(-20);return others};
// used by the blacklist endpoints and the checks below
const blackAdd=(id,by,reason)=>{db.blacklist[id]={at:Date.now(),by:by||'system',reason:String(reason||'').slice(0,200)}};
const blackDel=id=>{delete db.blacklist[id]};
process.on('SIGTERM',async()=>{try{await flush()}catch{}process.exit(0)});
const sign=v=>crypto.createHmac('sha256',SECRET).update(v).digest('base64url');
const mk=o=>{const b=Buffer.from(JSON.stringify(o)).toString('base64url');return b+'.'+sign(b)};
const rd=s=>{try{const[b,g]=(s||'').split('.');if(crypto.timingSafeEqual(Buffer.from(g),Buffer.from(sign(b))))return JSON.parse(Buffer.from(b,'base64url'))}catch{}};
const hash=(p,s=crypto.randomBytes(16).toString('hex'))=>s+':'+crypto.scryptSync(p,s,32).toString('hex');
const check=(p,h)=>{const[s]=h.split(':');return crypto.timingSafeEqual(Buffer.from(hash(p,s)),Buffer.from(h))};
const cookies=r=>Object.fromEntries((r.headers.cookie||'').split(';').map(c=>c.trim().split(/=(.*)/s).slice(0,2)));
const secure=BASE.startsWith('https')?'; Secure':'';
const setc=(res,n,v,age=604800)=>res.setHeader('Set-Cookie',[...(res.getHeader('Set-Cookie')||[]),`${n}=${v}; HttpOnly; SameSite=Lax; Path=/; Max-Age=${age}${secure}`]);
const send=(res,c,o)=>{const h={'Content-Type':'application/json'};if(res.getHeader('Set-Cookie'))h['Set-Cookie']=res.getHeader('Set-Cookie');res.writeHead(c,h);res.end(JSON.stringify(o))};
const body=r=>new Promise(ok=>{let d='';r.on('data',c=>{d+=c;if(d.length>1e6){r.destroy();ok({})}});r.on('end',()=>{try{ok(JSON.parse(d))}catch{ok({})}})});
const risk=f=>{const w=f.reduce((a,x)=>a+x.sev,0),m=Math.max(0,...f.map(x=>x.sev));return w>=6?'Severe':(m>=3||w>=4)?'High':w>=2?'Medium':'Low'};
const hits={};const limited=ip=>{const n=Date.now(),a=(hits[ip]=(hits[ip]||[]).filter(t=>n-t<6e4));a.push(n);return a.length>120};
const isStaff=u=>!!u&&(u.role==='owner'||u.role==='founder');
// a customer's own plan, independent of any crew membership — the thing that actually expires
const hasOwnPlan=u=>!!u&&!!(u.plan&&(u.plan.exp===0||u.plan.exp>Date.now()));
// up to 3 crew members can use a paying customer's plan to run checks; this is computed live off
// the boss's own plan every time, so when the boss's plan expires the whole crew loses access at
// the same instant — nothing to separately "remove", it just stops being true.
// a free 1-day trial plan is flagged plan.trial: it works for the trial owner only (no crew), so one trial can never become several accounts
const hasPaidPlan=u=>hasOwnPlan(u)&&!u.plan.trial;
const crewMax=u=>(u&&u.plan&&u.plan.pack)?10:3; // "Server pack" plans get 10 staff seats instead of 3
const hasAccess=u=>!!u&&(!REQUIRE_PLAN||isStaff(u)||hasOwnPlan(u)||(!!u.crewOf&&hasPaidPlan(db.users[u.crewOf])));
// free trial: 1 day, once per Discord account AND once per network (IP). The IP is only stored as a hash.
const TRIAL_MS=864e5,ipHash=ip=>crypto.createHash('sha256').update('rzcore-trial|'+String(ip||'')).digest('hex').slice(0,32);
const trialEligible=u=>!!u&&u.via==='discord'&&!u.pending&&!isStaff(u)&&!u.plan&&!u.crewOf&&!db.trials.ids[u.id];
const canGrant=(a,t)=>isStaff(a)&&t.role!=='owner'&&t.id!==a.id;
const canRemove=(a,t)=>isStaff(a)&&a.id!==t.id&&(t.role==='owner'?(a.role==='founder'&&FOUNDER_CAN_REMOVE_OWNER):true);
const pub=(u,a)=>({id:u.id,name:u.name,avatar:ava(u.id),role:u.role,exp:u.plan?u.plan.exp:null,pack:!!(u.plan&&u.plan.pack),trial:!!(u.plan&&u.plan.trial),active:hasAccess(u),pending:!!u.pending,removable:a?canRemove(a,u):false});
const score=id=>(id&&db.players[id])?db.players[id].score:100;
const redir=(res,l)=>{const h={Location:l};if(res.getHeader('Set-Cookie'))h['Set-Cookie']=res.getHeader('Set-Cookie');res.writeHead(302,h);res.end()};
// small readable page instead of raw text when the Discord sign-in cannot complete, so the browser never looks "stuck"
const htmlErr=(res,c,t)=>{t=String(t).replace(/[&<>]/g,x=>({'&':'&amp;','<':'&lt;','>':'&gt;'}[x]));res.writeHead(c,{'Content-Type':'text/html; charset=utf-8'});return res.end('<!doctype html><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>RzCore · Sign-in</title><body style="margin:0;background:#0a0607;color:#f4eced;font:15px/1.6 system-ui;display:grid;place-items:center;height:100vh;padding:20px;box-sizing:border-box"><div style="max-width:480px;padding:28px;border:1px solid #3a1418;border-radius:16px;background:#130a0c;text-align:center"><h2 style="margin:0 0 10px">Sign-in failed</h2><p style="color:#9a898c;margin:0 0 20px;word-break:break-word">'+t+'</p><a href="/dashboard.html" style="display:inline-block;padding:10px 18px;border-radius:10px;background:#e5222f;color:#fff;text-decoration:none;font-weight:600">Try again</a></div></body>')};

const pinFails={};
// Global pacer: Discord applies a GLOBAL rate limit per token. Firing many calls at once (avatar
// lookups) gets the whole token temporarily blocked, which then breaks logins too. So every call is
// spaced out, and a 429 (with retry_after) is waited out and retried instead of hammering the API.
const DJ_GAP=250;let djReady=0;
const djPause=async()=>{const w=djReady-Date.now();djReady=Math.max(Date.now(),djReady)+DJ_GAP;if(w>0)await new Promise(r=>setTimeout(r,w))};
// Discord call that never crashes: custom User-Agent (Discord blocks generic ones from cloud hosts) + readable error if the answer is not JSON
const dj=async(url,o={})=>{url=url.replace(/^https:\/\/discord\.com/,DJBASE);try{let r,tx;for(let i=0;i<3;i++){await djPause();const ac=new AbortController(),tm=setTimeout(()=>ac.abort(),12e3);try{r=await fetch(url,{...o,signal:ac.signal,headers:{'User-Agent':'DiscordBot (https://rzcore.app, 1.0)',...(o.headers||{})}})}finally{clearTimeout(tm)}
  tx=await r.text();if(r.status!==429)break;let j={};try{j=JSON.parse(tx)}catch{}const ra=Math.min(20,Math.max(1,Number(j.retry_after)||Number(r.headers.get('retry-after'))||2));djReady=Date.now()+ra*1000;
  // a GLOBAL 429 (code 0) blocks the whole application, sign-in included: retrying only keeps the ban alive,
  // so every Discord call is paused for DJ_BAN_MS and we stop trying right now instead of hammering.
  if(j.global||j.code===0){djBan=Date.now()+DJ_BAN_MS;console.warn('Discord GLOBAL rate limit: pausing all API calls '+Math.round(DJ_BAN_MS/6e4)+'min (sign-in included)');break}
  console.warn('Discord 429 (route), waiting '+ra+'s');if(i<2)await new Promise(x=>setTimeout(x,ra*1000))}
 try{return JSON.parse(tx)}catch{return{error:'Discord answered HTTP '+r.status+(tx&&tx.trim()?': '+tx.replace(/<[^>]*>/g,' ').replace(/\s+/g,' ').trim().slice(0,160):' with an empty body')}}}catch(e){return{error:'Cannot reach Discord: '+(e.name==='AbortError'?'timed out after 12s':e.message)}}};
// readable text for ANY Discord error body: {error}, {message}, or field validation like {"client_id":["... is not snowflake."]}
const djErr=o=>!o?'unknown':(o.error_description||o.error||o.message||(Object.keys(o).length?Object.entries(o).map(([k,v])=>k+': '+(Array.isArray(v)?v.join('; '):typeof v==='object'?JSON.stringify(v):v)).join(' | '):'unknown'));
// Discord "code 0 / global" = the whole application (or the host IP) is blocked, not a config mistake
const globalBlock=o=>!!o&&(o.code===0||o.global===true);
// name + avatar for a Discord ID: from a known account, or from Discord if DISCORD_BOT_TOKEN is set (optional)
async function lookup(id){const u=db.users[id];if(u&&!u.pending)return{name:u.name,avatar:u.avatar||''};if(!E.DISCORD_BOT_TOKEN)return{};const d=await dj('https://discord.com/api/v10/users/'+id,{headers:{Authorization:'Bot '+E.DISCORD_BOT_TOKEN}});if(!d||!d.id)return{};return{name:d.global_name||d.username,avatar:d.avatar?`https://cdn.discordapp.com/avatars/${d.id}/${d.avatar}.png`:''}}
const pinfo=id=>{const pl=db.players[id]||{},u=db.users[id]||{};return{id,name:pl.name||u.name||'',avatar:ava(id),score:pl.score==null?100:pl.score,marks:pl.marks||0,scans:db.scans.filter(x=>x.discord===id).length,last:pl.last||0,signed:!!(u.id&&!u.pending&&u.via==='discord')}};

// public URL of the free Cloudflare tunnel started by start.bat (your localhost stays your server)
function pubUrl(){try{const m=(fs.readFileSync(path.join(__dirname,'tunnel.log'),'utf8').match(/https:\/\/[a-z0-9-]+\.trycloudflare\.com/g)||[]).filter(u=>!u.startsWith('https://api.'));if(m.length)return m[m.length-1]}catch{}return E.PUBLIC_URL||''}

// ---- security helpers ----
const clientIp=r=>{const x=String(r.headers['x-forwarded-for']||'').split(',').map(v=>v.trim()).filter(Boolean);return x.length?x[x.length-1]:r.socket.remoteAddress};
const PIN=k=>{k=String(k==null?'':k);return /^\d{6}$/.test(k)?db.pins[k]:undefined};
const UID=k=>{k=String(k==null?'':k);return /^(\d{15,22}|e:\S{3,200})$/.test(k)?db.users[k]:undefined};
const pinBad={},loginFails={},regHits={};
const pinBlocked=ip=>{const n=Date.now(),f=(pinBad[ip]=(pinBad[ip]||[]).filter(x=>n-x<6e4)),g=(pinBad['*']=(pinBad['*']||[]).filter(x=>n-x<6e4));return f.length>=8||g.length>=200};
const pinFail=ip=>{const n=Date.now();(pinBad[ip]=pinBad[ip]||[]).push(n);(pinBad['*']=pinBad['*']||[]).push(n)};
setInterval(()=>{for(const o of [hits,pinBad,loginFails,regHits])for(const k in o){if(k!=='*'&&(!o[k].length||Date.now()-o[k][o[k].length-1]>36e5))delete o[k]}},6e5).unref();
const CSP="default-src 'self'; script-src 'self' 'unsafe-inline'; style-src 'self' 'unsafe-inline' https://fonts.googleapis.com; font-src https://fonts.gstatic.com data:; img-src 'self' data: https://cdn.discordapp.com; connect-src 'self'; base-uri 'none'; frame-ancestors 'none'; form-action 'self' https://discord.com; object-src 'none'";
const secHeaders=(res,api)=>{res.setHeader('Content-Security-Policy',CSP);res.setHeader('X-Content-Type-Options','nosniff');res.setHeader('X-Frame-Options','DENY');res.setHeader('Referrer-Policy','same-origin');res.setHeader('Permissions-Policy','camera=(), microphone=(), geolocation=()');if(BASE.startsWith('https'))res.setHeader('Strict-Transport-Security','max-age=31536000; includeSubDomains');if(api)res.setHeader('Cache-Control','no-store')};
const srv=http.createServer(async(req,res)=>{
 const u=new URL(req.url,BASE),p=u.pathname,ip=clientIp(req);
 secHeaders(res,p.startsWith('/api/'));
 const me=(()=>{const s=rd(cookies(req).s);return s&&s.exp>Date.now()&&UID(s.id)})();
 try{
 // Website pages: blacklisted accounts get a black screen, visitors get the maintenance screen when it is on. Staff always get the real site.
 if(p==='/'||p==='/app'||p==='/index.html'||p==='/dashboard.html'){
  const W=f=>path.join(__dirname,'..','WEBSITE',f);
  if(me&&isBlack(me.id)){res.writeHead(403,{'Content-Type':'text/html; charset=utf-8'});return res.end(fs.readFileSync(W('blocked.html')))}
  if(db.maint&&db.maint.on&&!isStaff(me)){res.writeHead(503,{'Content-Type':'text/html; charset=utf-8','Retry-After':'3600'});return res.end(fs.readFileSync(W('maintenance.html')))}
  const fl=W(p==='/dashboard.html'?'dashboard.html':'index.html');
  res.writeHead(200,{'Content-Type':'text/html; charset=utf-8'});return res.end(fs.readFileSync(fl))}
 if(p==='/blocked.html'||p==='/maintenance.html'){const f=path.join(__dirname,'..','WEBSITE',p.slice(1));if(!fs.existsSync(f)){res.writeHead(404);return res.end('Not found')}res.writeHead(200,{'Content-Type':'text/html; charset=utf-8'});return res.end(fs.readFileSync(f))}
 if(p==='/auth/discord'){if(!CID||!CSEC)return htmlErr(res,500,'Discord sign-in is not configured on the server. Missing: '+(!CID?'DISCORD_CLIENT_ID ':'')+(!CSEC?'DISCORD_CLIENT_SECRET':'')+'. Add it in your host settings (Render > Environment) and redeploy.');
  const st=crypto.randomBytes(12).toString('hex');setc(res,'st',mk({st}),600);
  return redir(res,`https://discord.com/oauth2/authorize?client_id=${CID}&response_type=code&scope=identify&redirect_uri=${encodeURIComponent(BASE+'/auth/discord/callback')}&state=${st}`)}
 if(p==='/auth/discord/callback'){const c=rd(cookies(req).st);
  if(!c||c.st!==u.searchParams.get('state')||!u.searchParams.get('code'))return htmlErr(res,400,'Invalid state. Please start the sign-in again from this same browser.')
  if(!CSEC)return htmlErr(res,500,'DISCORD_CLIENT_SECRET is not set on the server.')
  const t=await dj('https://discord.com/api/oauth2/token',{method:'POST',headers:{'Content-Type':'application/x-www-form-urlencoded'},body:new URLSearchParams({client_id:CID,client_secret:CSEC,grant_type:'authorization_code',code:u.searchParams.get('code'),redirect_uri:BASE+'/auth/discord/callback'})});
  if(!t.access_token){console.error('Discord token error:',t);return htmlErr(res,400,globalBlock(t)?'Discord is temporarily blocking this server (too many API requests reached Discord from this host). Your config is fine — the block lifts on Discord\'s side after a while, so try again in a few minutes. If it keeps blocking, this host/provider IP is flagged: run the server locally or move to another host.':('Discord login failed: '+djErr(t)+' (check DISCORD_CLIENT_ID, DISCORD_CLIENT_SECRET and that redirect URI '+BASE+'/auth/discord/callback is added in the Discord portal)'))}
  const d=await dj('https://discord.com/api/users/@me',{headers:{Authorization:'Bearer '+t.access_token}});
  if(!d.id)return htmlErr(res,400,'Discord login failed: '+djErr(d));
  const nm=d.global_name||d.username;
  if(isBlack(d.id)){log('blacklist','Blacklisted Discord ID tried to sign in',[['Discord ID',maskId(d.id)],['Name',nm]],d.avatar?`https://cdn.discordapp.com/avatars/${d.id}/${d.avatar}.png`:'');return htmlErr(res,403,'This Discord ID is blacklisted on RzCore.')}
  const others=trackIp(ip,d.id);if(others.length)log('multi_acc','Several accounts signed in from the same network',[['Discord ID',maskId(d.id)],['Name',nm],['Other accounts',others.slice(0,5).map(maskId).join(', ')]],d.avatar?`https://cdn.discordapp.com/avatars/${d.id}/${d.avatar}.png`:'');
  const old=db.users[d.id]||{};db.users[d.id]={...old,id:d.id,name:nm,avatar:d.avatar?`https://cdn.discordapp.com/avatars/${d.id}/${d.avatar}.png`:'',role:(d.id===OWNER&&!old.demoted)?'owner':(old.role||'user'),via:'discord'};
  delete db.users[d.id].pending;try{await saveNow()}catch(e){console.error('SAVE FAILED:',e.message)}
  log('site_on','Signed in with Discord',[['Discord ID',maskId(d.id)],['Name',nm]],ava(d.id));
  setc(res,'s',mk({id:d.id,exp:Date.now()+6048e5}));return redir(res,'/#dashboard')}
 if(p==='/logout'){if(me)log('site_off','Signed out',[['Account',maskId(me.id)],['Name',me.name||'']],ava(me.id));setc(res,'s','',0);return redir(res,'/')}
 if(p.startsWith('/dl/')){if(pinBlocked(ip)){res.writeHead(429);return res.end('Too many tries')}const pn=PIN(p.slice(4)),f=path.join(__dirname,'public','RzCore.exe');if(!pn||pn.used||pn.exp<Date.now()||!fs.existsSync(f)){if(!pn||pn.used||pn.exp<Date.now())pinFail(ip);res.writeHead(404);return res.end('Link expired or scanner not available');}const srv=pubUrl()||(BASE.includes('localhost')?((req.headers['x-forwarded-proto']||'http')+'://'+req.headers.host):BASE),b=Buffer.concat([fs.readFileSync(f),Buffer.from('\nRZSRV='+srv+'\n')]);res.writeHead(200,{'Content-Type':'application/octet-stream','Content-Disposition':'attachment; filename="RzCore.exe"','Content-Length':b.length});return res.end(b)}
 if(p.startsWith('/go/')){const fl=path.join(__dirname,'..','WEBSITE','download.html');if(!fs.existsSync(fl)){res.writeHead(404);return res.end('Not found')}res.writeHead(200,{'Content-Type':'text/html; charset=utf-8'});return res.end(fs.readFileSync(fl))}
 if(/^\/games\/[a-z0-9_-]+\.(jpe?g|png|webp)$/.test(p)){const f=path.join(__dirname,'..','WEBSITE','games',path.basename(p));if(fs.existsSync(f)){res.writeHead(200,{'Content-Type':p.endsWith('.png')?'image/png':p.endsWith('.webp')?'image/webp':'image/jpeg','Cache-Control':'public, max-age=3600'});return fs.createReadStream(f).pipe(res)}res.writeHead(404);return res.end('Not found')}
 if(['/logo.png','/lt.png','/lp.png','/rzlogo.js'].includes(p)){const f=path.join(__dirname,'public',p);if(fs.existsSync(f)){res.writeHead(200,{'Content-Type':p.endsWith('.png')?'image/png':p.endsWith('.js')?'application/javascript':'application/octet-stream'});return fs.createReadStream(f).pipe(res)}res.writeHead(404);return res.end('Not found')}
 if(!p.startsWith('/api/')){res.writeHead(404);return res.end('Not found')}
 if(limited(ip))return send(res,429,{error:'Too many requests'});
 if(p==='/api/me')return send(res,200,{user:me?{id:me.id,name:me.name,avatar:me.avatar,role:me.role,exp:me.plan?me.plan.exp:null,access:hasAccess(me),score:score(me.id),crewOf:me.crewOf||null,crewCount:(me.crew||[]).length,pack:!!(me.plan&&me.plan.pack),onTrial:!!(me.plan&&me.plan.trial),trialEligible:trialEligible(me)}:null,pub:pubUrl(),storage:STORE,support:SUPPORT,maint:{on:!!(db.maint&&db.maint.on),at:(db.maint&&db.maint.at)||0}});
 // public: the maintenance screen reads the return time here (no login needed)
 if(p==='/api/maintenance')return send(res,200,{on:!!(db.maint&&db.maint.on),at:(db.maint&&db.maint.at)||0});
 if(p==='/api/pin-info'){const pn=PIN(u.searchParams.get('pin'));if(!pn||pn.used||pn.exp<Date.now())return send(res,404,{error:'expired'});const usr=db.users[pn.by]||{};await avMany([pn.by]);return send(res,200,{pin:u.searchParams.get('pin'),name:pn.name||usr.name||'',game:pn.game||'FiveM',avatar:ava(pn.by),banner:usr.banner||''})}
 if(p==='/api/scans'){if(!me)return send(res,401,{});
  return send(res,200,{scans:db.scans.filter(s=>isStaff(me)||s.by===me.id).slice(-100).reverse().map(s=>({...s,name:(PIN(s.pin)||{}).name||'',score:score(s.discord)})),pins:Object.entries(db.pins).filter(([,v])=>!v.used&&v.exp>Date.now()&&(isStaff(me)||v.by===me.id)).map(([k,v])=>({pin:k,game:v.game,name:v.name||'',exp:v.exp}))})}
 if(p==='/api/admin/members'){if(!isStaff(me))return send(res,403,{error:'Not allowed'});
  const o={owner:0,founder:1,partner:2,user:3},Ms=Object.values(db.users).filter(u=>u.role!=='user'||u.plan);
  await avMany(Ms.map(u=>u.id));
  return send(res,200,{members:Ms.map(u=>pub(u,me)).sort((a,b)=>(o[a.role]-o[b.role])||String(a.name).localeCompare(b.name))})}
 if(p==='/api/admin/blacklist'){if(!isStaff(me))return send(res,403,{error:'Not allowed'});
  await avMany(Object.keys(db.blacklist));
  return send(res,200,{blacklist:Object.entries(db.blacklist).map(([id,v])=>({id,name:(db.users[id]||db.players[id]||{}).name||'',avatar:ava(id),at:v.at||0,by:maskId(v.by||''),reason:v.reason||''})).sort((a,b)=>b.at-a.at),
   logs:db.logs.slice(-80).reverse().map(x=>{const j=dec(x);try{return JSON.parse(j)}catch{return null}}).filter(Boolean)})}
 if(p==='/api/session'){if(!me)return send(res,401,{});const pn=PIN(u.searchParams.get('pin'));if(!pn||(!isStaff(me)&&pn.by!==me.id))return send(res,404,{});return send(res,200,{state:pn.used?'done':(pn.prog&&Date.now()-pn.prog.at<30000?'scanning':'waiting'),prog:pn.prog||null})}
 if(p==='/api/players'){if(!me)return send(res,401,{error:'Sign in first'});if(!hasAccess(me))return send(res,403,{error:'No active plan'});
  const q=String(u.searchParams.get('q')||'').trim().toLowerCase(),ids=new Set([...Object.keys(db.players),...db.scans.map(x=>x.discord).filter(Boolean)]);
  let L=[...ids].map(pinfo);if(q)L=L.filter(x=>x.id.includes(q)||x.name.toLowerCase().includes(q));
  L.sort((a,b)=>(a.score-b.score)||(b.last-a.last));L=L.slice(0,200);
  await avMany(L.map(x=>x.id));L.forEach(x=>x.avatar=ava(x.id));
  let ex=(/^\d{15,22}$/.test(q)&&!ids.has(q))?pinfo(q):null;if(ex){await avMany([ex.id]);ex.avatar=ava(ex.id)}
  return send(res,200,{players:L,total:ids.size,exact:ex})}
 if(p==='/api/player'){if(!me)return send(res,401,{error:'Sign in first'});if(!hasAccess(me))return send(res,403,{error:'No active plan'});
  const id=String(u.searchParams.get('id')||'');if(!/^\d{15,22}$/.test(id))return send(res,400,{error:'Invalid Discord ID'});
  await avMany([id]);
  return send(res,200,{player:pinfo(id),scans:db.scans.filter(x=>x.discord===id&&(isStaff(me)||x.by===me.id)).slice(-20).reverse().map(x=>({pin:x.pin,game:x.game,risk:x.risk,at:x.at,marked:!!x.marked}))})}
 if(p==='/api/admin/backup'){if(!me||me.role!=='owner')return send(res,403,{error:'Owner only'});
  res.writeHead(200,{'Content-Type':'application/json','Content-Disposition':'attachment; filename="rzcore-backup-'+new Date().toISOString().slice(0,10)+'.json"'});return res.end(JSON.stringify({users:db.users,players:db.players,trials:db.trials}))}
 if(req.method!=='POST')return send(res,405,{});
 {const o=req.headers.origin;if(o){let oh='';try{oh=new URL(o).host}catch{}if(oh!==req.headers.host)return send(res,403,{error:'Bad origin'})}}
 if(p==='/api/trial'){if(!me)return send(res,401,{error:'Sign in with Discord first'});
  if(me.via!=='discord')return send(res,403,{error:'The free trial needs a Discord login (one trial per Discord account).'});
  if(me.plan||isStaff(me)||me.crewOf)return send(res,409,{error:'You already have, or already had, access. The trial is for new accounts only.'});
  const ih=ipHash(ip);
  if(db.trials.ids[me.id]||db.trials.ips[ih]){console.warn('trial refused',me.id,db.trials.ids[me.id]?'(id used)':'(ip used)');return send(res,403,{error:'A free trial was already used from this Discord account or this network. Plans are sold on our Discord.'})}
  const now=Date.now();db.trials.ids[me.id]={at:now,ip:ih};db.trials.ips[ih]={at:now,id:me.id};
  me.plan={exp:now+TRIAL_MS,by:'trial',at:now,trial:true};
  if(!await commit(res)){delete db.trials.ids[me.id];delete db.trials.ips[ih];me.plan=null;return}
  return send(res,200,{ok:true,exp:me.plan.exp})}
 if(p==='/api/pin-check'){if(pinBlocked(ip))return send(res,429,{error:'Too many tries'});const b=await body(req),pn=PIN(b.pin);if(!pn||pn.used||pn.exp<Date.now()){pinFail(ip);return send(res,403,{error:'PIN incorrect'})}return send(res,200,{ok:true})}
 if(p==='/api/progress'){if(pinBlocked(ip))return send(res,429,{error:'Too many tries'});const b=await body(req),pn=PIN(b.pin);if(!pn||pn.used||pn.exp<Date.now()){pinFail(ip);return send(res,403,{})}pn.prog={pct:Math.min(100,Math.max(0,+b.pct||0)),status:String(b.status||'').slice(0,80),at:Date.now()};return send(res,200,{ok:true})}
 if(p==='/api/register'||p==='/api/login'){const{email='',password=''}=await body(req),id='e:'+String(email).toLowerCase().trim();
  if(!/^\S+@\S+\.\S+$/.test(email)||String(email).length>120||String(password).length<8||String(password).length>200)return send(res,400,{error:'Valid email and 8+ character password required'});
  const lf=(loginFails[id]=(loginFails[id]||[]).filter(t=>Date.now()-t<9e5)),rg=(regHits[ip]=(regHits[ip]||[]).filter(t=>Date.now()-t<36e5));
  if(p==='/api/login'&&lf.length>=6)return send(res,429,{error:'Too many attempts. Try again in 15 minutes.'});
  if(p==='/api/register'&&(rg.length>=5||Object.keys(db.users).length>=20000))return send(res,429,{error:'Too many sign-ups. Try again later.'});
  if(p==='/api/register'){if(db.users[id])return send(res,409,{error:'Email already registered'});rg.push(Date.now());db.users[id]={id,name:email.split('@')[0],avatar:'',role:'user',via:'email',pw:hash(password)};if(!await commit(res))return}
  else if(!db.users[id]||!db.users[id].pw||!check(password,db.users[id].pw)){lf.push(Date.now());return send(res,401,{error:'Wrong email or password'})}
  if(isBlack(id)){log('blacklist','Blacklisted account tried to sign in',[['Account',maskId(id)]],ava(id));return send(res,403,{error:'This account is blacklisted on RzCore.'})}
  const eo=trackIp(ip,id);if(eo.length)log('multi_acc','Several accounts signed in from the same network',[['Account',maskId(id)],['Other accounts',eo.slice(0,5).map(maskId).join(', ')]],ava(id));
  log('site_on',p==='/api/register'?'Created an email account':'Signed in with email',[['Account',maskId(id)],['Name',(db.users[id]||{}).name||'']],ava(id));
  setc(res,'s',mk({id,exp:Date.now()+6048e5}));return send(res,200,{ok:true})}
 if(p==='/api/pin'){if(!me)return send(res,401,{});if(isBlack(me.id))return send(res,403,{error:'This account is blacklisted. Scanning is disabled.'});if(!hasAccess(me))return send(res,403,{error:'No active plan'});const{game='FiveM',name=''}=await body(req);if(String(game)!=='FiveM')return send(res,400,{error:'Only FiveM is available for now. The other games are coming soon.'});
  const pin=String(crypto.randomInt(0,1e6)).padStart(6,'0');db.pins[pin]={by:me.id,game:String(game).slice(0,20),name:String(name).slice(0,60),exp:Date.now()+864e5,used:false};if(!await commit(res))return;return send(res,200,{pin})}
 if(p==='/api/note'){if(!me)return send(res,401,{});const{pin,name=''}=await body(req),pn=PIN(pin);if(!pn||(!isStaff(me)&&pn.by!==me.id))return send(res,403,{});pn.name=String(name).slice(0,60);if(!await commit(res))return;return send(res,200,{ok:true})}
 if(p==='/api/players/add'){if(!me)return send(res,401,{error:'Sign in first'});if(!hasAccess(me))return send(res,403,{error:'No active plan'});
  const id=String((await body(req)).id||'').trim();if(!/^\d{15,22}$/.test(id))return send(res,400,{error:'Enter a valid Discord ID (17 to 19 digits)'});
  const pl=db.players[id]||(db.players[id]={score:100,marks:0,added:Date.now(),addedBy:me.id});
  if(!pl.name||!pl.avatar){const l=await lookup(id);pl.name=pl.name||l.name||'';pl.avatar=l.avatar||pl.avatar||''}
  if(!await commit(res))return;return send(res,200,{ok:true,player:pinfo(id)})}
 if(p==='/api/admin/restore'){if(!me||me.role!=='owner')return send(res,403,{error:'Owner only'});
  const b=await body(req),ok=k=>/^(\d{15,22}|e:\S{3,200})$/.test(k);let nu=0,np=0;
  for(const[k,v]of Object.entries(b.users||{})){if(!ok(k)||!v||typeof v!=='object')continue;const r=v.role==='owner'&&k!==OWNER?'user':v.role;db.users[k]={...(db.users[k]||{}),...v,id:k,role:['owner','founder','partner','user'].includes(r)?r:'user'};nu++}
  for(const[k,v]of Object.entries(b.players||{})){if(!/^\d{15,22}$/.test(k)||!v||typeof v!=='object')continue;db.players[k]={...(db.players[k]||{}),score:Math.min(100,Math.max(0,+v.score||0)),marks:Math.max(0,+v.marks||0),name:String(v.name||'').slice(0,80),avatar:String(v.avatar||'').slice(0,300),last:+v.last||0};np++}
  if(!await commit(res))return;return send(res,200,{ok:true,users:nu,players:np})}
 if(p==='/api/admin/grant'){if(!isStaff(me))return send(res,403,{error:'Not allowed'});
  const b=await body(req),id=String(b.id||'').trim(),role=String(b.role||'user'),dur=String(b.duration||'1m');
  if(!/^\d{15,22}$/.test(id))return send(res,400,{error:'Enter a valid Discord ID (17 to 19 digits)'});
  if(!['user','partner','founder'].includes(role))return send(res,400,{error:'Unknown role'});
  const UN={h:36e5,d:864e5,w:6048e5,m:2592e6,y:31536e6};let ms=0;if(role!=='founder'&&dur!=='lifetime'){const mm=/^(\d{1,4})([hdwmy])$/.exec(dur);if(!mm||+mm[1]<1)return send(res,400,{error:'Duration must be like 1h, 3d, 2w, 6m or 1y, or lifetime'});ms=+mm[1]*UN[mm[2]];if(ms>10*31536e6)return send(res,400,{error:'Duration too long (10 years max, or use lifetime)'})}
  const t=db.users[id]||(db.users[id]={id,name:'Discord '+id.slice(-4),avatar:'',role:'user',via:'discord',pending:true});
  if(t.pending){const l=await lookup(id);if(l.name){t.name=l.name;t.avatar=l.avatar||''}}
  if(!canGrant(me,t))return send(res,403,{error:'You cannot change this account'});
  if(role!=='founder'&&t.plan&&t.plan.exp===0&&dur!=='lifetime')return send(res,409,{error:'Already lifetime. Remove the access first to change it.'});
  const now=Date.now();t.role=role;delete t.demoted;
  if(role==='founder')t.plan=null;
  else{const base=(t.plan&&t.plan.exp>now)?t.plan.exp:now,pack=b.pack===true||(b.pack==null&&!!(t.plan&&t.plan.pack));t.plan={exp:dur==='lifetime'?0:base+ms,by:me.id,at:now};if(pack)t.plan.pack=true}
  if(!await commit(res))return;const lk=role==='partner'?'partner':(role==='founder'?'admin_add':'customer');log(lk,role==='partner'?'Partner added by staff':(role==='founder'?'Staff access granted':'Customer added by staff'),[['By',maskId(me.id)],['Member',maskId(id)],['Name',t.name||''],['Role',role],['Duration',role==='founder'?'permanent':dur]],ava(id));return send(res,200,{ok:true,member:pub(t,me)})}
 if(p==='/api/admin/remove'){if(!isStaff(me))return send(res,403,{error:'Not allowed'});
  const b=await body(req),t=UID(b.id);
  if(!t)return send(res,404,{error:'Member not found'});
  if(!canRemove(me,t))return send(res,403,{error:t.role==='owner'?'Only the owner role is protected from founders':'You cannot remove this account'});
  if(t.role==='owner')t.demoted=true;
  t.role='user';t.plan=null;if(!await commit(res))return;log('admin_add','Access removed by staff',[['By',maskId(me.id)],['Member',maskId(t.id)],['Name',t.name||'']],ava(t.id));return send(res,200,{ok:true})}
 if(p==='/api/admin/blacklist'){if(!isStaff(me))return send(res,403,{error:'Not allowed'});
  const b=await body(req),id=String(b.id||'').trim(),act=String(b.action||'add');
  if(!/^\d{15,22}$/.test(id))return send(res,400,{error:'Enter a valid Discord ID (17 to 19 digits)'});
  const nm=(db.users[id]||db.players[id]||{}).name||'';
  if(act==='remove'){if(!db.blacklist[id])return send(res,404,{error:'This ID is not blacklisted'});blackDel(id);if(!await commit(res))return;log('blacklist','ID removed from the blacklist by staff',[['By',maskId(me.id)],['Discord ID',maskId(id)]],ava(id));return send(res,200,{ok:true})}
  if(db.blacklist[id])return send(res,409,{error:'This ID is already blacklisted'});
  blackAdd(id,me.id,b.reason);await avFetch(id);if(!await commit(res))return;
  log('blacklist','ID blacklisted from the site by staff',[['By',maskId(me.id)],['Discord ID',maskId(id)],['Name',nm],['Reason',String(b.reason||'').slice(0,200)||'-']],ava(id));
  return send(res,200,{ok:true})}
 if(p==='/api/admin/maintenance'){if(!isStaff(me))return send(res,403,{error:'Not allowed'});
  const b=await body(req),on=b.on===true||b.on==='true';let at=Number(b.at)||0;
  if(typeof b.at==='string'&&!/^\d+$/.test(b.at)){const d=Date.parse(b.at);if(d)at=d}
  if(at&&at<Date.now())at=0;
  db.maint={on,at};if(!await commit(res))return;
  log('admin_add',on?'Maintenance mode enabled':'Maintenance mode disabled',[['By',maskId(me.id)],['State',on?'ON':'OFF'],['Return',at?new Date(at).toISOString():'-']],ava(me.id));
  return send(res,200,{ok:true,on,at})}
 if(p==='/api/crew'){if(!me)return send(res,401,{error:'Sign in first'});
  if(me.crewOf){const boss=db.users[me.crewOf]||null;if(boss)await avMany([boss.id]);return send(res,200,{isCrew:true,boss:boss?{id:boss.id,name:boss.name,avatar:ava(boss.id),active:hasPaidPlan(boss)}:null})}
  await avMany(me.crew||[]);
  const list=(me.crew||[]).map(id=>{const t=db.users[id];return t?{id:t.id,name:t.name,avatar:ava(id)}:{id,name:'Discord '+id.slice(-4),avatar:ava(id)}});
  return send(res,200,{isCrew:false,max:crewMax(me),ownPlan:hasPaidPlan(me),members:list})}
 if(p==='/api/crew/add'){if(!me)return send(res,401,{error:'Sign in first'});if(!hasOwnPlan(me))return send(res,403,{error:'You need your own active plan to add crew'});if(me.plan.trial)return send(res,403,{error:'Crew is not available during the free trial.'});
  const b=await body(req),id=String(b.id||'').trim();
  if(!/^\d{15,22}$/.test(id))return send(res,400,{error:'Enter a valid Discord ID (17 to 19 digits)'});
  if(id===me.id)return send(res,400,{error:"That's your own account"});
  me.crew=me.crew||[];
  if(me.crew.includes(id))return send(res,409,{error:'Already in your crew'});
  if(me.crew.length>=crewMax(me))return send(res,409,{error:'Crew is full ('+crewMax(me)+' max). Remove someone first.'});
  const t=db.users[id]||(db.users[id]={id,name:'Discord '+id.slice(-4),avatar:'',role:'user',via:'discord',pending:true});
  if(t.pending){const l=await lookup(id);if(l.name){t.name=l.name;t.avatar=l.avatar||''}}
  if(t.crewOf&&t.crewOf!==me.id)return send(res,409,{error:'That account is already in someone else\'s crew'});
  t.crewOf=me.id;me.crew.push(id);
  if(!await commit(res))return;return send(res,200,{ok:true,member:{id:t.id,name:t.name,avatar:ava(t.id)}})}
 if(p==='/api/crew/remove'){if(!me)return send(res,401,{error:'Sign in first'});
  const b=await body(req),id=String(b.id||'').trim();
  me.crew=(me.crew||[]).filter(x=>x!==id);
  const t=db.users[id];if(t&&t.crewOf===me.id)delete t.crewOf;
  if(!await commit(res))return;return send(res,200,{ok:true})}
 if(p==='/api/scan/mark'){if(!me)return send(res,401,{});
  const b=await body(req),sc=db.scans.find(x=>x.pin===String(b.pin));
  if(!sc||(!isStaff(me)&&sc.by!==me.id))return send(res,404,{error:'Report not found'});
  const id=String(b.discord||'').trim();
  if(!/^\d{15,22}$/.test(id))return send(res,400,{error:'Enter a valid Discord ID (17 to 19 digits)'});
  if(sc.discord&&sc.discord!==id&&sc.marked)return send(res,409,{error:'This report is already marked for another Discord ID'});
  sc.discord=id;const pl=db.players[id]||(db.players[id]={score:100,marks:0,added:Date.now(),addedBy:me.id});if(!pl.name||!pl.avatar){const l=await lookup(id);pl.name=pl.name||l.name||'';pl.avatar=l.avatar||pl.avatar||''}
  if(b.cheater===true){if(sc.marked)return send(res,409,{error:'This report is already marked as cheater'});sc.marked=true;pl.marks++;pl.score=Math.max(0,pl.score-5);pl.last=Date.now();}
  if(!await commit(res,true))return;return send(res,200,{ok:true,score:pl.score,marks:pl.marks,marked:!!sc.marked})}
 if(p==='/api/scan'){if(pinBlocked(ip))return send(res,429,{error:'Too many tries'});const b=await body(req),pn=PIN(b.pin);
  if(!pn||pn.used||pn.exp<Date.now()){pinFail(ip);return send(res,403,{error:'Invalid or expired PIN'})}
  if(isBlack(pn.by)){log('blacklist','Blacklisted account tried to send a scan',[['Account',maskId(pn.by)]],ava(pn.by));return send(res,403,{error:'This account is blacklisted. Scanning is disabled.'})}
  const f=(Array.isArray(b.findings)?b.findings:[]).slice(0,1000).map(x=>({sev:Math.min(3,Math.max(1,+x.sev||1)),text:String(x.text).slice(0,700),cat:String(x.cat||'Other').slice(0,40),src:String(x.src||'File').slice(0,20)}));
  const m=b.meta||{},st=(v,n)=>String(v==null?'':v).slice(0,n);
  const meta={install:st(m.install,40),days:Number.isFinite(+m.days)?Math.round(+m.days):-1,boots:(Array.isArray(m.boots)?m.boots:[]).slice(0,5).map(x=>st(x,40)),uninstalls:(Array.isArray(m.uninstalls)?m.uninstalls:[]).slice(0,25).map(x=>({n:st(x&&x.n,80),t:st(x&&x.t,40)}))};
  pn.used=true;db.scans.push({pin:String(b.pin),by:pn.by,game:pn.game,os:String(b.os||'').slice(0,100),findings:f,meta,risk:risk(f),at:Date.now()});if(!await commit(res,true))return;return send(res,200,{ok:true})}
 send(res,404,{});
 }catch(e){console.error(e);send(res,500,{error:'Server error'})}
});
(async()=>{
 if(WEAKSEC)console.warn('\n!! SESSION_SECRET is missing or shorter than 24 characters. A random one is used, so everybody is logged out at each restart. Set a long random SESSION_SECRET in Render.\n');
 if(STORE==='upstash'){for(let i=0;i<4&&!upReady;i++){try{await loadUp()}catch(e){console.error('Upstash load failed ('+(i+1)+'/4): '+e.message);await new Promise(r=>setTimeout(r,1500))}}}
 else console.warn('\n!! STORAGE = db.json only. On Render free this file is erased at every restart (members/roles are lost). Set UPSTASH_REDIS_REST_URL and UPSTASH_REDIS_REST_TOKEN.\n');
 srv.listen(PORT,()=>console.log('RzCore server on '+BASE+' | owner '+OWNER+' | storage '+STORE+(STORE==='upstash'?(upReady?' (loaded)':' (NOT loaded, will retry on save)'):'')))})();
