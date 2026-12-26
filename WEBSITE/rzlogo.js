/* RzCore Noel : logo eclaire -> le rouge monte -> la loupe inspecte -> reflet et etincelles (meme animation que RzCore.exe). lt.png + lp.png */
(function(){
var KP=[[190,-60],[-60,190],[-230,215],[-345,195],[-200,160],[-60,140],[190,-60]],sm=function(x){x=Math.max(0,Math.min(1,x));return x*x*(3-2*x)},
 ST=[[40,120,0],[150,62,.9],[300,40,2.1],[528,330,3.2],[250,372,4.4],[455,28,5.3]];
window.rzAnim=function(cv){var ctx=cv.getContext('2d'),lt=new Image(),lp=new Image(),n=0,still=window.matchMedia&&matchMedia('(prefers-reduced-motion:reduce)').matches;
 var sh=document.createElement('canvas');sh.width=560;sh.height=412;var sx=sh.getContext('2d');
 function go(){if(++n<2)return;var t0=performance.now();
  function frame(now){var tick=still?165:Math.floor((now-t0)/40),t=(tick%330)/330,f,p=-1;
   f=t<.05?0:t<.3?sm((t-.05)/.25):t<.94?1:1-sm((t-.94)/.06);if(t>.38&&t<.72)p=(t-.38)/.34;
   ctx.clearRect(0,0,560,412);ctx.save();
   ctx.translate(280,206);ctx.rotate(still?0:.025*Math.sin(tick*.05));ctx.translate(-280,-206+(still?0:5*Math.sin(tick*.08)));
   ctx.globalAlpha=.3;ctx.drawImage(lt,0,0);ctx.globalAlpha=1;
   for(var w=0;w<2&&f>0;w++){var sy=(w?430:418)-460*f,ph=tick*(w?.19:.13)+w*2,am=w?6:9;ctx.save();ctx.beginPath();
    for(var x=-10;x<=570;x+=10){var y=sy+am*Math.sin(x*.028+ph);x==-10?ctx.moveTo(x,y):ctx.lineTo(x,y)}ctx.lineTo(570,480);ctx.lineTo(-10,480);ctx.closePath();ctx.clip();
    ctx.globalAlpha=w?1:.5;ctx.drawImage(lt,0,0);ctx.restore()}
   if(t>.76&&t<.9){var bx=-160+(t-.76)/.14*880;sx.globalCompositeOperation='source-over';sx.clearRect(0,0,560,412);sx.drawImage(lt,0,0);
    sx.globalCompositeOperation='source-in';var gr=sx.createLinearGradient(bx-70,0,bx+70,60);gr.addColorStop(0,'rgba(255,255,255,0)');gr.addColorStop(.5,'rgba(255,255,255,.8)');gr.addColorStop(1,'rgba(255,255,255,0)');sx.fillStyle=gr;sx.fillRect(0,0,560,412);ctx.drawImage(sh,0,0)}
   if(p>=0){var sg=p*6,i=Math.min(5,Math.floor(sg)),fr=sg-i;fr=(fr+sm(fr))/2;
    var ox=KP[i][0]+(KP[i+1][0]-KP[i][0])*fr,oy=KP[i][1]+(KP[i+1][1]-KP[i][1])*fr,sc=1+.12*Math.sin(p*Math.PI),lx=442.7+ox,ly=73+oy,lr=57*sc;
    ctx.save();ctx.beginPath();ctx.arc(lx,ly,lr,0,7);ctx.clip();ctx.fillStyle='rgba(6,4,6,.85)';ctx.fillRect(lx-lr,ly-lr,lr*2,lr*2);
    ctx.translate(lx,ly);ctx.scale(1.45,1.45);ctx.translate(-lx,-ly);ctx.drawImage(lt,0,0);ctx.restore();
    ctx.save();ctx.translate(ox,oy);ctx.translate(442.7,73);ctx.rotate(7*Math.sin(p*Math.PI*6)*Math.PI/180);ctx.scale(sc,sc);ctx.translate(-442.7,-73);ctx.drawImage(lp,0,0);ctx.restore()}
   ctx.restore();
   for(var k=0;k<ST.length;k++){var a=Math.sin(tick*.11+ST[k][2]);if(a<=0)continue;var cx=ST[k][0],cy=ST[k][1],r=14*a;
    ctx.fillStyle='rgba(255,'+(k%2?'255,255':'214,110')+','+a+')';ctx.beginPath();ctx.moveTo(cx,cy-r);ctx.quadraticCurveTo(cx,cy,cx+r,cy);ctx.quadraticCurveTo(cx,cy,cx,cy+r);ctx.quadraticCurveTo(cx,cy,cx-r,cy);ctx.quadraticCurveTo(cx,cy,cx,cy-r);ctx.fill()}
   if(!still)requestAnimationFrame(frame)}
  requestAnimationFrame(frame)}
 lt.onload=lp.onload=go;lt.src='lt.png';lp.src='lp.png'};
window.rzTilt=function(el){var st=document.createElement('style');st.textContent='.t3idle{animation:idle3 8s ease-in-out infinite}@keyframes idle3{0%,100%{transform:perspective(1000px) rotateY(-10deg) rotateX(4deg)}50%{transform:perspective(1000px) rotateY(10deg) rotateX(-3deg)}}@media(prefers-reduced-motion:reduce){.t3idle{animation:none}}';document.head.appendChild(st);
 el.style.transformStyle='preserve-3d';el.classList.add('t3idle');
 el.addEventListener('pointermove',function(e){var r=el.getBoundingClientRect(),x=(e.clientX-r.left)/r.width-.5,y=(e.clientY-r.top)/r.height-.5;el.classList.remove('t3idle');el.style.transform='perspective(1000px) rotateY('+x*22+'deg) rotateX('+(-y*18)+'deg)'});
 el.addEventListener('pointerleave',function(){el.style.transform='';el.classList.add('t3idle')})};
})();
