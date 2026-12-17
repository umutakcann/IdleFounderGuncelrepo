"use strict";
(()=>{
const E=StudioEngine, {ideas,gear}=E, $=s=>document.querySelector(s);
const key="mighthawk.if02b.room.v1";
const art=__ART__,covers=__COVERS__;
const paths={
 desk:"M5 5h14q2 0 2 2v9q0 2-2 2H5q-2 0-2-2V7q0-2 2-2M8 12h4m-2-2v4m6-3h.1m1.9 2h.1",
 gear:"M4 9l8-5 8 5v8l-8 5-8-5zm0 0 8 5 8-5m-8 5v8M8 6.5l8 5",
 team:"M14 21v-2a5 5 0 0 0-5-5H7a5 5 0 0 0-5 5v2M12 7a4 4 0 1 1-8 0 4 4 0 0 1 8 0M16 4a4 4 0 0 1 0 7m1 4q5 0 5 6",
 log:"M4 4h4v16H4zM11 4h3v16h-3zM17 5l3-.5L22 19l-3 .5Z",
 help:"M2 6h4m4 0h12M2 12h10m4 0h6M2 18h4m4 0h12M10 6a2 2 0 1 1-4 0 2 2 0 0 1 4 0m6 6a2 2 0 1 1-4 0 2 2 0 0 1 4 0m-6 6a2 2 0 1 1-4 0 2 2 0 0 1 4 0",
 rep:"M12 2l3.1 6.4 7.1 1-5.1 5 1.2 7L12 18l-6.3 3.4 1.2-7-5.1-5 7.1-1z",
 fans:"M12 21C-7 10 6-2 12 7c6-9 19 3 0 14z",
 cash:"M3 6h18v13H3zM6 6l11-3 1 3M21 10h-6v5h6",
 tick:"M4 12l5 5L20 6",
 bug:"M8 8a4 4 0 0 1 8 0M6 9h12v6a6 6 0 0 1-12 0zM12 13v7M6 11L3 8m3 6H2m4 3-3 3m15-9 3-3m-3 6h4m-4 3 3 3M8 3l2 2m6-2-2 2",
 code:"M7 6L1 12l6 6m10-12 6 6-6 6m-3-15-4 18",
};
const icon=k=>'<svg aria-hidden="true" class="icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.9" stroke-linecap="round" stroke-linejoin="round"><path d="'+paths[k]+'"/></svg>';
const fmt=n=>n.toLocaleString("tr-TR"),money=n=>fmt(n)+' $', rating=n=>(n/10).toFixed(1).replace('.',',');
let s=E.blank(),page="desk",sel=0,choose=null,focus=false,muted=true,canSave=true,clock=Date.now(),basePerf=performance.now(),ready=false,ctx,msgTimer;
function time(){
 const d=performance.now(),wall=Date.now();
 clock=Math.max(wall,clock+Math.max(0,d-basePerf));basePerf=d;return Math.floor(clock);
}
function restore(){
 try{
 const raw=localStorage.getItem(key);
 if(raw){const data=JSON.parse(raw);if(!E.valid(data))throw Error();s=data;clock=Math.max(clock,Number.isSafeInteger(s.stamp)?s.stamp:0)}
 }catch{canSave=false}
}
restore();
sel=E.hot(s);
function notify(msg){const n=$("#message");n.hidden=false;n.textContent=msg;clearTimeout(msgTimer);msgTimer=setTimeout(()=>n.hidden=true,3800)}
function sound(notes){
 if(muted)return;
 try{ctx=ctx||new (window.AudioContext||window.webkitAudioContext)();ctx.resume();notes.forEach((n,i)=>{const o=ctx.createOscillator(),g=ctx.createGain(),t=ctx.currentTime+.095*i;o.frequency.value=n;o.type="sine";g.gain.setValueAtTime(.001,t);g.gain.exponentialRampToValueAtTime(.11,t+.014);g.gain.exponentialRampToValueAtTime(.001,t+.32);o.connect(g).connect(ctx.destination);o.start(t);o.stop(t+.34)})}catch{}
}
function persist(next){
 if(!canSave)return;
 try{
  const other=JSON.parse(localStorage.getItem(key)||'null');
  if(other&&!E.valid(other))throw Error();
  if(other&&other.revision!==s.revision){s=other;page='desk';choose=null;focus=false;throw new RangeError()}
  next.stamp=time();localStorage.setItem(key,JSON.stringify(next));
 }catch(e){if(e instanceof RangeError)throw Error("Diğer sekmenin kaydı alındı. Seçimini tekrarla.");canSave=false;notify("Yalnız bu oturumda oynayabilirsin. Kayıt yazılamadı.")}
}
function act(type,fields={}){
 try{
  const next=E.act(s,{type,rev:s.revision,...fields},time());persist(next);s=next;
  sound(type==='release'?[392,494,587,784]:type==='place'?[523,784,1046]:[440,659]);return true
 }catch(e){notify(e.message);paint();return false}
}
const btn=(act,text,css='lite',off=false)=>`<button class="${css}" data-act="${act}" ${off?'disabled':''}>${text}</button>`;
const top=(tag,title)=>`<div><span class="eyebrow cap">${tag}</span><h1>${title}</h1></div>`;
const sub=t=>`<p class="sub">${t}</p>`;
const note=t=>`<div class="note">${t}</div>`;
const pic=(k,a=false)=>`<img alt="" class="cover" src="${a?art[k]:covers[k]}">`;
const pair=(a,b)=>`<div class="split"><span class="sub">${a}</span><b class="amount">${b}</b></div>`;
const back=()=>btn('home',s.project?'Geliştirmeye dön':s.receipt?'Sonucu gör':'Fikirlere dön');
const positions=['Sol','Ön','Sağ'];
const bonus=(p)=>{
 const without=E.estimate(s,{...p,gear:[]}),withGear=E.estimate(s,p);
 const lines=[];
 if(p.gear.includes(0))lines.push('Kabin +'+rating(withGear.rating-without.rating)+' puan');
 if(p.gear.includes(1))lines.push('Kamera +'+(withGear.fans-without.fans)+' hayran');
 if(p.gear.includes(2))lines.push('Sunucu −'+(ideas[p.k].duration-(p.end-p.start)/1000)+' sn');
 return lines.join(' · ');
};
const pitch=()=>{
 const p=E.forecast(s,sel,time()),cash=s.cash-ideas[sel].cost;
 return top("Studio IDE &nbsp; / &nbsp; "+(E.total(s)+1)+". oyun","Hangi fikri geliştirelim?")+
 sub("Şu an "+ideas[E.hot(s)].genre.toLocaleLowerCase('tr-TR')+" oyunlarına ilgi yüksek.")+
 '<div class="stack tight">'+ideas.map((a,k)=>`<button class="card" data-act="pick-${k}" aria-pressed="${k===sel}">${pic(k)}<span class="copy"><b>${E.name({k,n:s.seq[k]+1})}</b><small>${a.genre} · ${E.seconds(s,k)} sn</small></span><span class="price">${money(a.cost)}</span><span class="tick">${sel===k?icon('tick'):''}</span></button>`).join('')+'</div>'+
 (p.repeat?note('Aynı türü üst üste yayınlamak ilgiyi azaltıyor. Başka bir fikir daha iyi satabilir.'):sub('<b class="highlight">'+ideas[sel].angle+'</b> · '+(p.k===p.hot?'İlgi bonusu var.':'İlgi bonusu yok.')))+
 (p.gear.length?note(bonus(p)):E.free(s)?btn('reward','İlk ekipmanını ücretsiz seç'):'')+
 '<div class="stack tight sticky">'+pair(cash>=0?'Başlatınca kasada':'Eksik bütçe',money(Math.abs(cash)))+btn('start','Geliştirmeye başla','primary',cash<0)+'</div>';
};
function run(){
 const p=s.project,done=time()>=p.end;
 let body=top('Studio IDE &nbsp; / &nbsp; '+p.id+'. oyun',E.name(p))+
 '<div class="stack tight">'+pair(done?'Geliştirme tamamlandı':'Geliştiriliyor','<span id="seconds"></span>')+'<div class="rail"><i id="progress"></i></div></div>';
 if(done)return body+note("Oyunun hazır. Yayınladığında satış geliri kasaya geçecek.")+sub((p.test?'Hata düzeltmeleri +'+rating(p.test*3)+' puan. ':'')+(p.diary?'Günlük +45 temel hayran. ':'')+bonus(p))+btn('release','Oyunu yayınla','primary');
 body+=sub('Sen ayrıldığında da proje ilerler. '+(s.team>1?'Ada ile iki işi de yapabilirsin.':'İstersen bu sırada bir katkı seç.'));
 if(focus||p.test){
 if(p.test===3)body+=note('3 hata giderildi · +0,9 puan');
 else{
 const spot=[2,4,7][p.test];
 body+='<div class="stack tight inset"><b>Hatayı yakala · '+p.test+'/3</b>'+sub("Her tur turuncu böceğe dokun. Her düzeltme +0,3 puan.")+'<div class="buggrid">'+Array.from({length:8},(_,i)=>`<button data-act="${i===spot?'bug':'miss'}" aria-label="${i===spot?'Hatayı gider':'Temiz kod'}" class="${i===spot?'bug':''}">${icon(i===spot?'bug':'code')}</button>`).join('')+'</div>'+(!p.test?btn('unfocus','Geri dön','naked'):'')+'</div>';
 }
 }else if(!p.diary||s.team===2)body+=btn('focus',icon('bug')+'Oyun testi · en çok +0,9 puan','secondary');
 if(p.diary)body+=note("Günlük paylaşıldı · +45 temel hayran");
 else if(s.team===2||!p.test&&!focus)body+=btn('diary',icon('fans')+'Geliştirici günlüğü · +45 temel hayran');
 return body;
}
function review(r){
 if(r.repeat)return "Önceki oyununla aynı türde. Kitle yenilik aradığı için bu kez daha az ilgi gördü.";
 if(r.rating>=80)return "Oyuncular son rötuşları sevdi. Sıradaki projede yeni bir kitleye ulaşmayı deneyebilirsin.";
 if(r.test<3)return "İlk izlenim iyi. Bir sonraki oyunda test yaparak puanını yükseltebilirsin.";
 return "Testlerin karşılığını aldın. Sonraki oyunda bir günlükle hayran kitleni büyütebilirsin.";
}
const metric=(k,v)=>'<div class="inset"><span>'+k+'</span><b>'+v+'</b></div>';
function outcome(){
 const r=s.log[0],d=r.gross-ideas[r.k].cost,prev=s.log[1];
 return top("Yayın raporu &nbsp; / &nbsp; #"+r.id,E.name(r))+
 '<div class="metrics">'+metric('İnceleme',rating(r.rating)+' / 10')+metric('Yeni hayran','+'+fmt(r.fans))+metric(fmt(r.units)+' kopya',money(r.gross))+metric('Bütçe sonrası fark',(d>0?'+':'')+money(d))+'</div>'+
 note(review(r))+(r.gear.length?sub('<b>Ofisin katkısı</b> · '+bonus(r)):'')+
 (prev?sub('Önceki oyuna göre '+fmt(Math.abs(r.units-prev.units))+' kopya '+(r.units>=prev.units?'fazla':'az')+' sattın. İtibar +'+r.rep+'.'):sub('İtibar +'+r.rep+' · İlk ekipmanını ücretsiz alabilirsin.'))+
 btn('continue',E.free(s)?'Ekipmanını seç':'Sıradaki oyunu planla','primary')+(E.free(s)?btn('skip','Daha sonra seç'):'');
}
function office(){
 if(choose!==null){
 const k=choose,a=gear[k],placed=s.slots.includes(k),price=E.price(s,k);
 return top("Ofis &nbsp; / &nbsp; Yerleşim",a.name)+'<div class="card">'+pic(k,true)+'<div>'+a.desc+'</div></div>'+
 sub('Ofiste numaraya veya aşağıdaki konumlardan birine dokun. '+(placed?'Dolu bir konum seçersen iki eşya yer değiştirir.':'Yerleşimle birlikte onaylanır.'))+
 pair(placed?'Taşıma':price?'Ekipman bedeli':'İlk yayın ödülü',price?money(price):'Ücretsiz')+
 '<div class="stack tight">'+positions.map((x,i)=>btn('slot-'+i,(i+1)+' · '+x+(s.slots[i]!==null?' · '+gear[s.slots[i]].name:''),'secondary',s.slots[i]===k||!placed&&s.slots[i]!==null)).join('')+'</div>'+btn('cancel','Vazgeç');
 }
 return top("Office Store","Stüdyonu kur")+
 (E.free(s)?note("İlk yayının için bir ekipman seç. İlk yerleştirme ücretsiz."):sub(!E.total(s)?"İlk oyununu yayınlayınca bir ekipman kazanacaksın.":"Ekipmanlar sıradaki oyunda etkinleşir. Taşımak ücretsiz."))+
 '<div class="stack tight">'+gear.map((a,k)=>{
 const owned=s.slots.includes(k),cost=E.price(s,k),blocked=!E.total(s)||cost>0&&s.cash-cost<1000;
 return `<button class="card" data-act="buy-${k}" ${blocked?'disabled':''}>${pic(k,true)}<span class="copy"><b>${a.name}</b><small>${a.desc}</small><small class="highlight">${owned?'Taşı · '+positions[s.slots.indexOf(k)]:!E.total(s)?'İlk yayında açılır':blocked?money(cost)+' · Bütçe yetersiz':cost?money(cost):'Ödülünü kullan'}</small></span></button>`
 }).join('')+'</div>'+sub("Yeni oyun için 1.000 $ kasada kalır.")+back();
}
function team(){
 const ok=s.team===1&&E.total(s)>=2&&!s.project&&s.cash>=3300;
 return top("Talent","Ekip")+'<div class="inset stack tight"><b>Kurucu · Sen</b>'+sub("Oyunun yönünü seçer, geliştirir ve yayınlarsın.")+'</div>'+
 '<div class="inset stack tight"><b>Ada · Topluluk yöneticisi</b>'+sub("Sen hataları giderirken Ada geliştirici günlüğünü paylaşabilir. Aynı projede iki katkı da açılır.")+
 (s.team===2?note('Ekibe katıldı'):pair('Tek seferlik işe alım',money(2300)))+'</div>'+
 (s.team===1?sub("İki yayın, boş proje sırası ve kasada en az 3.300 $ gerekir.")+btn('hire','Ada’yı işe al','primary',!ok):'')+back()
}
function archive(){
 return top('Katalog &nbsp; / &nbsp; '+E.total(s)+' oyun','Yayınların')+
 (s.log.length?sub("Son 30 oyunun · Puan, satış geliri ve yeni hayranlar.")+s.log.map(r=>'<div class="card archive">'+pic(r.k)+'<div class="copy"><b>'+E.name(r)+'</b><small>'+rating(r.rating)+' / 10 · '+money(r.gross)+' · +'+fmt(r.fans)+' hayran</small></div></div>').join(''):sub('İlk oyununu yayınladığında kapağı ve satışları burada görünecek.'))+back()
}
function help(){
 return top('Mighthawk Studios','Stüdyo denemesi')+
 sub("Üç fikirden birini seç. Kısa geliştirme sürecinde isteğe bağlı katkı yap. Yayınla, ilk ekipmanını yerleştir ve sonraki oyunda farkı gör.")+
 note("Bu bağımsız web prototipinde ilgi her yayında değişir. İkinci yayında işe alım açılır. Ekipmanlar proje başlarken belirlenir.")+
 sub(canSave?"Deneme kaydı bu tarayıcıda tutulur. Başka cihazlara aktarılmaz. Aynı anda tek sekme kullan.":"Kayıt kullanılamıyor. Yalnız bu oturumda oynayabilirsin.")+
 btn('sound',muted?'Sesi aç':'Sesi kapat')+back()
}
function paintRoom(){
 const p=s.project||s.log[0];
 $("#gift").hidden=!E.free(s)||choose!==null||page==="gear";
 $("#screen").style.backgroundImage=p?'url("'+covers[p.k]+'")':'none';
 $("#screen").innerHTML=s.project?'<i id="mini"></i>':'';
 $("#props").innerHTML=s.slots.map((x,i)=>{
 const [u,v]=[[244,447],[540,552],[836,447]][i],style='style="left:'+u/10.8+'%;top:'+v/6.8+'%"';
 const pic=x===null?'':`<button class="prop" ${style} aria-label="${gear[x].name} · ${positions[i]}" data-act="buy-${x}" ${choose!==null?'tabindex="-1" aria-disabled="true"':''}><img alt="" src="${art[x]}"></button>`;
 return pic+(choose!==null&&x!==choose&&(x===null||s.slots.includes(choose))?`<button class="spot ${x===null?'':'swap'}" ${style} aria-label="Konum ${i+1} · ${positions[i]}" data-act="slot-${i}">${i+1}</button>`:'')
 }).join('');
}
function paint(keep=false){
 if(choose!==null && page!=='gear')choose=null;let before=keep?$("#paper").scrollTop:0;
 ready=!!s.project&&time()>=s.project.end;
 $("#help").innerHTML=icon('help');
 $("#stats").innerHTML=[['cash','Cash',money(s.cash),'#85e4bb'],['rep','Reputation',s.rep,'#ffc66b'],['fans','Fans',fmt(s.fans),'#f59cad'],['team','Team',s.team+'/2','#b5a7ff']].map(([i,t,v,c])=>'<div class="stat"><span style="color:'+c+'">'+icon(i)+'</span><div>'+t+'<strong>'+v+'</strong></div></div>').join('');
 $("#rank").textContent="Seviye "+E.rank(s);$("#xp").textContent=s.points%100+' / 100 XP';$("#xpbar").style.width=s.points%100+'%';
 $("nav").innerHTML=[['desk',s.project?'Proje':'Oyun'],['gear','Ofis'],['team','Ekip'],['log','Katalog']].map(([k,v])=>`<button data-page="${k}" aria-pressed="${page===k}">${icon(k)}${v}</button>`).join('');
 const content={desk:s.project?run:s.receipt?outcome:pitch,gear:office,team,log:archive,help}[page]();
 $("#paper").innerHTML='<div class="stack">'+content+'</div>';$("#paper").scrollTop=before;paintRoom();tick();
}
function tick(){
 const p=s.project,status=$("#status");
 status.hidden=!p&&!(E.free(s)&&page!=='gear'&&!s.receipt);
 if(!p){status.textContent="İlk ekipmanın hazır";return}
 const ms=Math.max(0,p.end-time()),pct=Math.max(0,100-100*ms/(p.end-p.start));
 if(ms===0&&!ready){ready=true;sound([659,784]);paint();return}
 status.textContent=ms===0?'Yayına hazır':Math.ceil(ms/1000)+' sn · Proje';
 if($("#seconds"))$("#seconds").textContent=ms===0?'Hazır':Math.ceil(ms/1000)+' sn';
 for(const id of ['#progress','#mini'])if($(id))$(id).style.width=pct+'%';
}
document.addEventListener('click',ev=>{
 const b=ev.target.closest('button');if(!b||b.disabled||b.getAttribute('aria-disabled')==='true'||!b.isConnected)return;
 const p=s.project;let keep=false;
 if(b.dataset.page){page=b.id==='status'&&!p?'gear':b.dataset.page;choose=null;focus=false}
 else{
 const [a,k]=b.dataset.act.split('-'),id=Number(k);
 switch(a){
 case 'home':page='desk';choose=null;break;
 case 'pick':sel=id;keep=true;break;
 case 'start':if(!act('start',{k:sel}))return;focus=false;break;
 case 'focus':focus=true;break;case 'unfocus':focus=false;break;
 case 'miss':notify('Temiz kod. Turuncu böceği bul.');return;
 case 'bug':if(!act('test',{id:p.id,step:p.test}))return;keep=true;break;
 case 'diary':if(!act('diary',{id:p.id}))return;break;
 case 'release':if(!act('release',{id:p.id}))return;focus=false;sel=E.hot(s);break;
 case 'continue':case 'skip':if(!act('ack',{id:s.receipt}))return;page=a==='continue'&&E.free(s)?'gear':'desk';break;
 case 'reward':page='gear';break;
 case 'buy':page='gear';choose=id;break;
 case 'cancel':choose=null;break;
 case 'slot':{
 const old=s.slots.includes(choose);
 if(!act('place',{slot:id,k:choose,cost:E.price(s,choose)}))return;
 notify(gear[choose].name+(old?' taşındı.':' kuruldu.'));choose=null;page=old?'gear':'desk';break;
 }
 case 'hire':if(!act('hire'))return;notify('Ada ekibine katıldı.');break;
 case 'sound':muted=!muted;sound([523,659,784]);break;
 }
 }
 paint(keep);
 if(ev.detail===0){const again=Array.from(document.querySelectorAll("button")).find(x=>b.dataset.act&&x.dataset.act===b.dataset.act);(again||$("#paper")).focus({preventScroll:false})}
});
document.addEventListener('keydown',e=>{if(e.key==='Escape'){if(choose!==null)choose=null;else{page='desk';focus=false}paint()}});
window.addEventListener('storage',e=>{if(e.key===key){restore();focus=false;choose=null;page="desk";sel=E.hot(s);paint()}});
function saveClock(){if(s.project&&canSave)try{persist(s)}catch{paint()}}
document.addEventListener('visibilitychange',()=>{if(document.hidden)saveClock();else tick()});
window.addEventListener('pagehide',saveClock);
paint();setInterval(tick,240);
if(!canSave)notify("Kayıt alınamadı. Bu oturum geçici.");
})();
