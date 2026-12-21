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
 if(raw){const data=JSON.parse(raw);if(!E.valid(data))throw Error();s=E.upgrade(data);clock=Math.max(clock,Number.isSafeInteger(s.stamp)?s.stamp:0)}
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
  if(other&&other.revision!==s.revision){s=E.upgrade(other);resetDraft();page='desk';choose=null;focus=false;throw new RangeError()}
  if(other&&!other.career&&!localStorage.getItem(key+".legacy"))localStorage.setItem(key+".legacy",JSON.stringify(other));next.stamp=time();localStorage.setItem(key,JSON.stringify(next));
 }catch(e){if(e instanceof RangeError)throw Error("Diğer sekmenin kaydı alındı. Seçimini tekrarla.");canSave=false;notify("Yalnız bu oturumda oynayabilirsin. Kayıt yazılamadı.")}
}
function act(type,fields={}){
 try{
  const next=E.act(s,{type,rev:s.revision,...fields},time());persist(next);s=next;
  sound(type==='release'?[392,494,587,784]:type==='place'?[523,784,1046]:[440,659]);return true
 }catch(e){notify(e.message);paint();return false}
}
const btn=(act,text,css='lite',off=false)=>`<button class="${css}" data-act="${act}" ${off?'disabled':''}>${text}</button>`;
const top=(tag,title)=>`<div><span class="eyebrow cap">${tag}</span><h1>${esc(title)}</h1></div>`;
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
 if(p.gear.includes(2))lines.push('Sunucu −'+(Math.ceil((ideas[p.k].duration+[0,8,17][p.plan?.scope||0])*(p.tech?.includes(2)?.85:1)*(p.crew>=3?.85:1))-(p.end-p.start)/1000)+' sn');
 return lines.join(' · ');
};
const esc=v=>String(v).replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const collectibles=__DECOR__;
let plan=E.basic(),title='',officeTab=0,quality=true,room=null,roomProps=null;
const prefs=key+'.prefs';
try{const opts=JSON.parse(localStorage.getItem(prefs)||'{}');muted=opts.muted!==false;quality=opts.quality!==false}catch{}
Object.assign(paths,{
 lab:"M9 3h6M10 3v7L4 20q0 1 1 1h14q1 0 1-1l-6-10V3M8 14h8M11 17h.2",
 bank:"M2 8l10-5 10 5-1 1H3zM4 18h16M2 21h20M6 12v3m6-3v3m6-3v3",
 company:"M4 21V4l11-2v19m0-12h5v12M2 21h20M8 7h3m-3 4h3m-3 4h3",
 mail:"M4 5h16q2 0 2 2v10q0 2-2 2H4q-2 0-2-2V7q0-2 2-2M3 7l9 7 9-7",
 trend:"M3 18l7-7 4 4 7-9m-7 0h7v7",
 lock:"M7 10V7a5 5 0 0 1 10 0v3M5 10h14v11H5zM12 14v3",
 win:"M7 4h10v6a5 5 0 1 1-10 0zM7 6H3q0 7 5 7m9-7h4q0 7-5 7M12 16v4m-4 1h8",
 music:"M8 17V6l12-3v12M8 17a3 3 0 1 1-6 0 3 3 0 1 1 6 0M20 15a3 3 0 1 1-6 0 3 3 0 1 1 6 0",
});
const nav=(k,text,css='lite')=>`<button class="${css}" data-page="${k}">${text}</button>`;
const chip=(a,v)=>`<span class="chip">${icon(a)}${v}</span>`;
const forecast=()=>E.forecast(s,sel,time(),plan,title);
const planText=p=>[E.platform[p.platform],E.scope[p.scope],E.campaign[p.campaign]].join(' · ');
const options=(kind,values,active,locked=false)=>`<div class="seg">${values.map((v,i)=>`<button data-act="${kind}-${i}" aria-pressed="${i===active}" ${locked&&i===2?'disabled':''}>${locked&&i===2?icon('lock'):''}${v}</button>`).join('')}</div>`;

function pitch(){
 const p=forecast(),cash=s.cash-p.cost,n=E.total(s);
 return top("Studio IDE &nbsp; / &nbsp; Proje "+String(n+1).padStart(2,'0'),n?"Sıradaki oyunun":"İlk oyununu seç")+
 '<div class="trend">'+icon('trend')+'<span><b>'+ideas[E.hot(s)].genre+'</b> oyunlarına ilgi yüksek</span></div>'+
 '<div class="stack tight ideas">'+ideas.map((a,k)=>!E.unlocked(s,k)?'':`<button class="card" data-act="pick-${k}" aria-pressed="${k===sel}">${pic(k)}<span class="copy"><b>${E.name({k,n:s.seq[k]+1})}</b><small>${a.genre} · ${(E.forecast(s,k,0,plan).end/1000)} sn</small></span><span class="price">${money(E.forecast(s,k,0,plan).cost)}</span><span class="tick">${sel===k?icon('tick'):''}</span></button>`).join('')+'</div>'+
 (p.repeat?note('Türü tekrarlarsan puan ve ilgi düşer.'):'')+(p.gear.length?sub(bonus(p)):E.free(s)?btn('reward','İlk ekipmanını ücretsiz seç'):'')+
 (s.career.contract?note(E.offer(s).goal+' · +'+money(E.offer(s).pay)):'')+
 nav('plan',icon('help')+'<span class="copy"><b>'+esc(title||'Proje ayarları')+'</b><small>'+planText(plan)+'</small></span><span class="edit">Düzenle</span>','config')+
 '<div class="stack tight sticky">'+pair(cash>=0?'Başlatınca kasada':'Eksik bütçe',money(Math.abs(cash)))+btn('start',icon('code')+'Geliştirmeye başla','primary',cash<0)+'</div>';
}
function planning(){
 const p=forecast(),r=E.estimate(s,p),lock=!s.career.tech.includes(6);
 return top('Studio IDE &nbsp; / &nbsp; '+ideas[sel].genre,'Proje ayarları')+
 '<label>Oyunun adı<input id="title" type="text" maxlength="28" placeholder="'+E.name({...p,title:''})+'" value="'+esc(title)+'"></label>'+
 '<div class="stack tight"><b>Platform</b>'+options('platform',E.platform,plan.platform,lock)+sub(['PC sürümünde ek ücret yok.','+300 $ · Daha çok hayran. Simülasyon, bulmaca ve ritim daha iyi satar.','+1.400 $ · Macera, yarış ve strateji için yüksek talep.'][plan.platform])+'</div>'+
 '<div class="stack tight"><b>Kapsam</b>'+options('scope',E.scope,plan.scope,lock)+sub(['Temel bütçe ve geliştirme süresi.','+1.400 $ · 8 sn ek süre, +0,2 puan ve %46 ek satış.','+4.600 $ · 17 sn ek süre, +0,4 puan ve %128 ek satış.'][plan.scope])+'</div>'+
 '<div class="stack tight"><b>Tanıtım</b>'+options('campaign',E.campaign,plan.campaign)+sub(['Organik erişim ücretsiz.','+550 $ · %85 daha çok hayran, +%6 satış.','+1.200 $ · %28 ek satış, +%18 hayran.'][plan.campaign])+'</div>'+
 (lock?sub('Konsol ve büyük kapsam için Ar-Ge’de Amiral gemisi gerekli.'):'')+
 '<div class="metrics">'+metric('Bütçe',money(p.cost))+metric('Süre',(p.end-p.start)/1000+' sn')+metric('Net tahmin',money(r.gross-p.cost))+metric('Hayran tahmini','+'+fmt(r.fans))+'</div>'+
 sub('Katkı, anlaşma ve kredi ödemesi öncesi tahmin. Ayarlar bu proje için geçerli.')+btn('home','Planı kullan','primary')+btn('basic','Varsayılana dön');
}
function direction(p){
 if(!p.plan)return '';
 if(p.choice)return note(p.choice===1?'Cila · +0,4 puan, −%14 hayran':'Viral demo · +%13 satış, −0,2 puan');
 const open=time()>=p.start+(p.end-p.start)*.35;
 return '<div id="decision" class="inset stack tight" '+(open?'':'hidden')+'><b>Son rötuşlar</b>'+
 sub('Bir yön seç veya oyunu olduğu gibi bırak.')+
 btn('direction-1','Cila · +0,4 puan, −%14 hayran')+btn('direction-2','Viral demo · +%13 satış, −0,2 puan')+'</div>';
}

function run(){
 const p=s.project,done=time()>=p.end;
 let body=top('Studio IDE &nbsp; / &nbsp; '+p.id+'. oyun',E.name(p))+
 '<div class="stack tight">'+pair(done?'Geliştirme tamamlandı':'Geliştiriliyor','<span id="seconds"></span>')+'<div class="rail"><i id="progress"></i></div></div>';
 if(done)return body+note("Oyunun hazır. Yayınladığında satış geliri kasaya geçecek.")+sub((p.test?'Hata düzeltmeleri +'+rating(p.test*3)+' puan. ':'')+(p.diary?'Günlük +45 temel hayran. ':'')+bonus(p))+btn('release','Oyunu yayınla','primary');
 body+=sub('Sen ayrıldığında da proje ilerler. '+(s.team>1?'Ada ile iki işi de yapabilirsin.':'İstersen bu sırada bir katkı seç.'));
 if(s.career.contract)body+=note(E.offer(s).goal+' · '+(E.meets(E.offer(s),p,E.estimate(s,p).rating)?'Hedef hazır':'+'+money(E.offer(s).pay)));

 if(focus||p.test){
 if(p.test===3)body+=note('3 hata giderildi · +0,9 puan');
 else{
 const spot=[2,4,7][p.test];
 body+='<div class="stack tight inset"><b>Hatayı yakala · '+p.test+'/3</b>'+sub("Her tur turuncu böceğe dokun. Her düzeltme +0,3 puan.")+'<div class="buggrid">'+Array.from({length:8},(_,i)=>`<button data-act="${i===spot?'bug':'miss'}" aria-label="${i===spot?'Hatayı gider':'Temiz kod'}" class="${i===spot?'bug':''}">${icon(i===spot?'bug':'code')}</button>`).join('')+'</div>'+(!p.test?btn('unfocus','Geri dön','naked'):'')+'</div>';
 }
 }else if(!p.diary||s.team>=2)body+=btn('focus',icon('bug')+'Oyun testi · en çok +0,9 puan','secondary');
 if(p.diary)body+=note("Günlük paylaşıldı · +45 temel hayran");
 else if(s.team>=2||!p.test&&!focus)body+=btn('diary',icon('fans')+'Geliştirici günlüğü · +45 temel hayran');
 return body+direction(p);
}
function review(r){
 if(r.repeat)return "Önceki oyununla aynı türde. Kitle yenilik aradığı için bu kez daha az ilgi gördü.";
 if(r.rating>=80)return "Oyuncular son rötuşları sevdi. Sıradaki projede yeni bir kitleye ulaşmayı deneyebilirsin.";
 if(r.test<3)return "İlk izlenim iyi. Bir sonraki oyunda test yaparak puanını yükseltebilirsin.";
 return "Testlerin karşılığını aldın. Sonraki oyunda bir günlükle hayran kitleni büyütebilirsin.";
}
const metric=(k,v)=>'<div class="inset"><span>'+k+'</span><b>'+v+'</b></div>';
function outcome(){
 const r=s.log[0],d=r.gross-(r.cost||ideas[r.k].cost),prev=s.log[1];
 return top("Yayın raporu &nbsp; / &nbsp; #"+r.id,E.name(r))+
 '<div class="metrics">'+metric('İnceleme',rating(r.rating)+' / 10')+metric('Yeni hayran','+'+fmt(r.fans))+metric(fmt(r.units)+' kopya',money(r.gross))+metric('Bütçe sonrası fark',(d>0?'+':'')+money(d))+'</div>'+
 sub('+50 XP · +1 araştırma puanı · İtibar +'+r.rep)+
 (r.deal?note(r.reward?'Anlaşma tamamlandı · +'+money(r.reward):'Teklifin hedefi tutmadı. Ek ödeme yok.'):'')+
 (r.paid?sub('Kredi taksiti −'+money(r.paid)):'')+note(review(r))+(r.gear.length?sub('<b>Ofisin katkısı</b> · '+bonus(r)):'')+
 (prev?sub('Önceki oyuna göre '+fmt(Math.abs(r.units-prev.units))+' kopya '+(r.units>=prev.units?'fazla':'az')+' sattın.'):sub('İlk ekipmanını ücretsiz alabilirsin.'))+
 btn('continue',E.free(s)?'Ekipmanını seç':'Sıradaki oyunu planla','primary')+
 (r.id>=3?nav('festival',icon('win')+(r.festival===undefined?'Festivale başvur':'Festival sonucu')):'')+(E.free(s)?btn('skip','Daha sonra seç'):'');
}
function equipment(){
 if(choose!==null){
 const k=choose,a=gear[k],placed=s.slots.includes(k),price=E.price(s,k);
 return top("Ofis &nbsp; / &nbsp; Yerleşim",a.name)+'<div class="card">'+pic(k,true)+'<div>'+a.desc+'</div></div>'+
 sub('Ofiste işaretli alana veya aşağıdaki konumlardan birine dokun. '+(placed?'Dolu bir konum seçersen iki eşya yer değiştirir.':'Yerleşimle birlikte onaylanır.'))+
 pair(placed?'Taşıma':price?'Ekipman bedeli':'İlk yayın ödülü',price?money(price):'Ücretsiz')+
 '<div class="stack tight">'+positions.map((x,i)=>btn('slot-'+i,(i+1)+' · '+x+(s.slots[i]!==null?' · '+gear[s.slots[i]].name:''),'secondary',s.slots[i]===k||!placed&&s.slots[i]!==null)).join('')+'</div>'+btn('cancel','Vazgeç');
 }
 return (E.free(s)?note("İlk yayının için bir ekipman seç. İlk yerleştirme ücretsiz."):sub(!E.total(s)?"İlk oyununu yayınlayınca bir ekipman kazanacaksın.":"Ekipmanlar sıradaki oyunda etkinleşir. Taşımak ücretsiz."))+
 '<div class="stack tight">'+gear.map((a,k)=>{
 const owned=s.slots.includes(k),cost=E.price(s,k),blocked=!E.total(s)||cost>0&&s.cash-cost<1000;
 return `<button class="card" data-act="buy-${k}" ${blocked?'disabled':''}>${pic(k,true)}<span class="copy"><b>${a.name}</b><small>${a.desc}</small><small class="highlight">${owned?'Taşı · '+positions[s.slots.indexOf(k)]:!E.total(s)?'İlk yayında açılır':blocked?money(cost)+' · Bütçe yetersiz':cost?money(cost):'Ödülünü kullan'}</small></span></button>`
 }).join('')+'</div>'+sub("Yeni oyun için 1.000 $ kasada kalır.")+back();
}
const afford=cost=>s.cash-cost>=1000;
const textCard=(title,description,tail='',badge='')=>`<div class="inset stack tight"><div class="split"><b>${title}</b>${badge}</div>${sub(description)}${tail}</div>`;
function office(){
 if(choose!==null)return equipment();
 const c=s.career;
 let out=top('Office Store',E.offices[c.expansion].name)+options('room',['Ekipman','Dekor','Genişlet'],officeTab);
 if(!officeTab)return out+equipment();
 if(officeTab===1)return out+'<b>Işık ve renk</b>'+options('theme',['Gün batımı','Gece','Nane'],c.theme)+sub('Renkler ücretsiz. Dekor bonusları sonraki oyunda geçerli.')+
 E.decor.map((a,k)=>{
   const owned=c.decor.includes(k),lock=c.expansion<k;
   return `<button data-act="decorate-${k}" class="card" ${owned||lock||!afford(a.price)?'disabled':''}><img class="cover" src="${collectibles[k]}" alt=""><span class="copy"><b>${a.name}</b><small>${a.desc}</small><small class="highlight">${owned?'Kuruldu':lock?E.offices[k].name+' gerekli':money(a.price)}</small></span></button>`;
 }).join('')+back();
 return out+sub('Her genişletme yeni bir işe alıma ve koleksiyon parçasına yer açar.')+
 E.offices.slice(1).map((o,i)=>{
  const k=i+1,owned=c.expansion>=k;
  const requirement=E.total(s)<o.need?o.need+' oyun yayınla':k>c.expansion+1?'Önce tasarım katını aç':!afford(o.cost)?'1.000 $ yedek bütçe gerekli':'';
  return textCard(o.name,(k===1?'Mert ve mercan resifi':'Lina ve sanat galerisi')+' · '+money(o.cost),owned?note('Kat açık'):btn('expand-'+k,requirement||'Alanı genişlet','primary',!!requirement));
 }).join('')+back();
}
function team(){
 const c=s.career;
 return top("Talent","Ekibin")+
 sub('Kurucu olarak kararlar sende. Her işe alımın tek seferlik bir maliyeti var.')+
 E.staff.map((person,k)=>{
   const joined=s.team>k+1,action=k?'recruit-'+k:'hire';
   const reason=s.team<k+1?'Önce '+E.staff[k-1].name+' ekibe katılmalı':c.expansion<k?E.offices[k].name+' gerekli':E.total(s)<2?'İki oyun yayınla':s.project?'Aktif projeyi bitir':!afford(person.cost)?'Bütçe yetersiz':'';
   return textCard(person.name+' · '+person.role,person.desc,joined?'':btn(action,reason||'İşe al · '+money(person.cost),'secondary',!!reason),
     joined?chip('tick','Ekipte'):'');
 }).join('')+nav('gear','Ofisi yönet')+back();
}
function lab(){
 const t=s.career.tech;
 return top("Research &nbsp; / &nbsp; "+t.length+" / 7","Teknoloji ağacı")+
 note('<b>'+E.rp(s)+' AP</b> · Her yayın 1 araştırma puanı kazandırır. Etkiler yeni yapımlarda başlar.')+
 E.tech.map((a,k)=>{
  const have=t.includes(k),need=[a.req,a.extra].filter(i=>i!==undefined&&!t.includes(i));
  const state=have?'Açık':need.length?'Önce '+need.map(i=>E.tech[i].name).join(' ve '):a.cost+' AP';
  const track=['Tasarım','','Altyapı','','Ses ve dağıtım','','Ustalık'][k];
  return (track?'<b class="group">'+track+'</b>':'')+`<button class="card tech ${have?'owned':''}" data-act="research-${k}" ${have||need.length||E.rp(s)<a.cost?'disabled':''}><span class="stamp">${icon(have?'tick':need.length?'lock':'lab')}</span><span class="copy"><b>${a.name}</b><small>${a.desc}</small><small class="highlight">${state}</small></span></button>`;
 }).join('')+back();
}
function bank(){
 const c=s.career;
 return top('Bank','Finans')+'<div class="metrics">'+metric('Nakit',money(s.cash))+metric('Kalan borç',money(c.debt))+'</div>'+
 textCard('Stüdyo kredisi',c.debt?'Yayın başına en fazla 1.400 $ tahsil edilir. Taksit sonrası en az 1.000 $ kasada kalır.':'5.000 $ al, toplam 5.600 $ geri öde. Yayın başına en fazla 1.400 $ kesilir. Birikmiş borç varken yeni kredi açılmaz.',
 c.debt?btn('pay','Krediyi kapat · '+money(c.debt),'secondary',!afford(c.debt)):btn('borrow',E.total(s)?'Kredi al · +5.000 $':'İlk yayında açılır','secondary',!E.total(s)))+
 '<h2>Hesap hareketleri</h2>'+sub('En yeni işlem üstte. Son 60 hareket saklanır.')+
 c.ledger.map(t=>'<div class="entry">'+pair(esc(t.label),(t.amount>0?'+':'')+money(t.amount))+'<small>Kalan '+money(t.balance)+'</small></div>').join('')+back();
}
const claimed=i=>s.career.claims.includes(i);
const complete=i=>E.missions[i][1](s)>=E.missions[i][2];
function company(){
 const c=s.career;
 const value=Math.round(s.cash+25000*c.trophies.length-c.debt+s.fans*7+s.rep*550+c.tech.length*1000+(s.team-1)*1800+c.expansion*4500);
 return top('Company &nbsp; / &nbsp; Seviye '+E.rank(s),c.studio)+
 '<div class="metrics">'+metric('Şirket değeri',money(value))+metric('Yayın sayısı',E.total(s))+'</div>'+
 sub('Değer tahmini net nakit, hayranlar, itibar, ekip, ofis ve teknolojine dayanır. Her farklı kupa +25.000 $.')+
 nav('festival',icon('win')+'Ödül vitrini · '+c.trophies.length+' / 3')+
 '<label>Stüdyo adı<input id="studioName" maxlength="28" value="'+esc(c.studio)+'"></label>'+btn('rename','Adı kaydet')+
 '<h2>Hedefler · '+c.claims.length+' / '+E.missions.length+'</h2>'+
 E.missions.map((m,i)=>[m,i]).sort((a,b)=>Number(claimed(a[1]))-Number(claimed(b[1]))||Number(complete(b[1]))-Number(complete(a[1]))).map(([[name,f,n,bonus],i])=>{
 const unit=['oyun','anlaşma','itibar','ekip üyesi','ekipman','hayran','teknoloji','hayran'][i];
 return textCard(name,fmt(Math.min(f(s),n))+' / '+fmt(n)+' '+unit,claimed(i)?'':complete(i)?btn('claim-'+i,'Ödülü al · '+money(bonus),'primary'):'<div class="rail"><i style="width:'+100*f(s)/n+'%"></i></div>',claimed(i)?chip('tick','Alındı'):chip('win',money(bonus)));
 }).join('')+back();
}
function inbox(){
 const o=E.offer(s),accepted=s.career.contract;
 return top('Inbox','Gelen kutusu')+(o?textCard(o.label,'#'+o.id+' · '+o.goal+'. Bonus '+money(o.pay)+'. Hedef tutmazsa ödeme yapılmaz. Teklif sadece bu proje için geçerli.',
 accepted?note('İmzalandı · '+o.goal):btn('sign',s.project?'Proje başladı, teklif kapandı':'Anlaşmayı kabul et','primary',!!s.project)):note('İlk yayından sonra her oyun için yeni bir teklif alacaksın.'))+
 textCard('Mentor · '+(E.total(s)?'Yeni hedefler':'Hoş geldin'),E.total(s)?'Hedef ödüllerini şirket ekranından topla. Teknoloji ağacında bir dal seç ve yeni türler aç.':'Önce Studio IDE’de bir oyun seç. Test yaparak puanını, günlük paylaşarak hayranlarını artırabilirsin.',nav(E.total(s)?'company':'desk',E.total(s)?'Hedefleri gör':'Studio IDE’yi aç'))+
 s.log.slice(0,5).map(r=>textCard('Basın · '+esc(E.name(r)),review(r)+(r.deal?(r.reward?' Anlaşma ödemesi alındı.':' Hedef kaçtı.'):''),
 '',chip('rep',rating(r.rating)))).join('')+back();
}
function festival(){
 const r=s.log[0],c=s.career;
 const labels=['İnceleme','Satış','Hayran'];
 let html=top('Festival &nbsp; / &nbsp; '+c.trophies.length+' kupa','Ödül vitrini')+
 '<div class="metrics cups">'+E.circuits.map((t,i)=>'<div class="inset '+(c.trophies.includes(i)?'won':'')+'">'+icon('win')+'<span>'+t.name+'</span></div>').join('')+'</div>';
 if(!r||r.id<3)return html+note('Üçüncü oyununu yayınlayınca festival başvuruları açılır.')+back();
 const entered=r.festival!==undefined;
 html+=sub('<b>'+esc(E.name(r))+'</b> · '+labels[(r.id-1)%3]+' ağırlıklı yarışma. Rakipler simülasyondur.');
 if(entered){
   const {score,place,standings,fans}=E.contest(r,r.festival);
   standings.splice(place-1,0,{name:c.studio,score,player:true});
   return html+note('<b>'+E.circuits[r.festival].name+' · '+place+'. sıra</b> · +'+fmt(fans)+' hayran')+
     standings.map((a,i)=>'<div class="entry '+(a.player?'highlight':'')+'">'+pair((i+1)+'. '+esc(a.name),a.score+' puan')+'</div>').join('')+
     sub('Sonraki oyununla yeni bir yarışmaya katılabilirsin.')+back();
 }
 if(s.project)return html+note('Yeni proje başladı. Sıradaki oyununu yayınladıktan sonra başvurabilirsin.')+back();
 return html+sub('Her oyun sadece bir festivale katılabilir. 100 puan kupayı getirir. Puan eşitliğinde sen öndesin.')+
 E.circuits.map((t,k)=>{
  if(r.id<t.need)return textCard(t.name,t.need+'. yayınla açılır.');
  const a=E.contest(r,k);
  return textCard(t.name,'Hedefler · '+rating(t.goals[0])+' puan, '+fmt(t.goals[1])+' satış, '+fmt(t.goals[2])+' hayran.',
  pair('Beklenen sıra · '+a.place+'.','+'+fmt(a.fans)+' hayran')+btn('enter-'+k,'Başvur · '+money(t.cost),'secondary',!afford(t.cost)),chip('win',a.score+' puan'));
 }).join('')+back();
}
function archive(){
 return top('Katalog &nbsp; / &nbsp; '+E.total(s)+' oyun','Yayınların')+nav('festival',icon('win')+'Festivaller · '+s.career.trophies.length+' / 3')+
 (s.log.length?sub("Son 30 oyun · Gelir ve hayran kazanımı.")+s.log.map(r=>'<div class="card archive">'+pic(r.k)+'<div class="copy"><b>'+esc(E.name(r))+'</b><small>'+rating(r.rating)+' / 10 · '+money(r.gross)+' · +'+fmt(r.fans)+' hayran</small><small>'+planText(r.plan||E.basic())+'</small></div></div>').join(''):sub('İlk oyununu yayınladığında kapağı ve satışları burada görünecek.'))+back();
}
function help(){
 return top('Founder OS &nbsp; / &nbsp; Mighthawk Studios','Ayarlar')+
 btn('sound',icon('music')+(muted?'Sesi aç':'Sesi kapat'))+
 btn('quality',icon('gear')+(quality?'2D ofise geç':'3D ofise geç'))+
 sub(room?'3D görünüm açık. Ekipmana veya masaya dokunabilirsin.':quality?'3D açılamadı. Oyun 2D ofiste sürüyor.':'2D görünüm açık. 3D görünümde yeni katları ve dekoru görebilirsin.')+
 note(canSave?'İlerlemen bu tarayıcıda otomatik kaydedilir. Tek sekme kullan.':'Kayıt kullanılamıyor. Yalnız bu oturumda oynayabilirsin.')+
 textCard('Nasıl oynanır?','Oyunu seç, ayarlarını düzenle ve geliştirmeye başla. Sekmeyi kapatsan da proje ilerler. Gelir için oyunu kendin yayınla. İlk ekipman ücretsiz. İkinci yayında Ada ekibe katılabilir.')+
 sub('Kayıtlar başka cihazlara veya Unity sürümüne aktarılmaz.')+back();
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
function pickRoom(kind,k){
 if(kind==='slot'){
  if(choose!==null){
   const option=$('#paper [data-act="slot-'+k+'"]');
   if(option?.disabled)notify('İşaretli bir konum seç.');else option?.click();
  }
  else if(s.slots[k]!==null)$('#props [data-act="buy-'+s.slots[k]+'"]')?.click();
 }else if(['desk','team'].includes(kind))$('nav [data-page="'+kind+'"]')?.click();
}
let gpuLost=false;
$('#studio3d').addEventListener('webglcontextlost',()=>{
 gpuLost=true;
 $('#scene').classList.remove('rendered');
 notify('3D bağlantısı kesildi. 2D ofise geçildi.');
});
$('#studio3d').addEventListener('webglcontextrestored',()=>{
 gpuLost=false;$('#scene').classList.toggle('rendered',!!room);
});
function syncRoom(){
 const c=s.career;
 document.body.dataset.theme=c.theme;
 if(!quality&&room){room.dispose();room=null}
 if(quality&&window.THREE&&window.createStudio3D){
  try{
   if(!room)room=window.createStudio3D($('#studio3d'),pickRoom);
   roomProps={slots:s.slots.map(i=>i??-1),team:s.team,expansion:c.expansion,theme:c.theme,active:!!s.project,progress:0,
    choosing:choose!==null,allowed:s.slots.map(item=>item!==choose&&(item===null||s.slots.includes(choose))),game:(s.project||s.log[0])?.k??-1,devices:E.decor.map((_,k)=>c.decor.includes(k))};
   room.sync(roomProps);
  }catch(error){
   room?.dispose();room=null;quality=false;
   notify("3D yüklenemedi. 2D görünüm açık.");
  }
 }
 $('#scene').classList.toggle('rendered',!!room&&!gpuLost);
 $('#scene').dataset.expansion=c.expansion;
 $('#scene').dataset.team=s.team;
}
const menu=[['desk','Oyun'],['gear','Ofis'],['team','Ekip'],['lab','Ar-Ge'],['bank','Banka'],['company','Şirket'],['log','Katalog']];
function paint(keep=false){
 if(choose!==null&&page!=='gear')choose=null;
 const before=keep?$("#paper").scrollTop:0;
 ready=!!s.project&&time()>=s.project.end;
 const c=s.career;
 $("#help").innerHTML=icon('help');
 $('#mail').innerHTML=icon('mail')+(E.total(s)>c.read?'<i></i>':'');
 $("#stats").innerHTML=[['cash','Cash',money(s.cash),'#85e4bb','bank'],['rep','Reputation',s.rep,'#ffc66b','company'],['fans','Fans',fmt(s.fans),'#f59cad','log'],['team','Team',s.team+'/'+(2+c.expansion),'#b5a7ff','team']].map(([i,t,v,color,to])=>`<button data-page="${to}" class="stat"><span style="color:${color}">${icon(i)}</span><span>${t}<strong>${v}</strong></span></button>`).join('');
 $("#rank").textContent=E.rank(s);$('#company').textContent=c.studio;
 $("#xp").textContent="Seviye "+E.rank(s)+" · "+s.points%100+' / 100 XP';$("#xpbar").style.width=s.points%100+'%';
 const claim=E.missions.findIndex((_,i)=>!claimed(i)&&complete(i));
 const task=claim<0?E.missions.findIndex((_,i)=>!claimed(i)):claim;
 $('#quest').hidden=task<0||!!s.project||choose!==null;
 if(task>=0){
  const m=E.missions[task];
  $('#quest').innerHTML=icon('win')+'<span>'+(claim>=0?'Ödülü al · '+money(m[3]):['İlk oyununu yayınla','Anlaşma tamamla','20 itibar kazan','Ekibini büyüt','Üç ekipman kur','1.500 hayran kazan','Ar-Ge ağacını tamamla','10.000 hayran kazan'][task])+'</span>';
 }
 $("nav").innerHTML=menu.map(([k,v])=>`<button data-page="${k}" aria-pressed="${page===k||page==='plan'&&k==='desk'}">${icon(k==='desk'&&s.project?'code':k)}<span>${k==='desk'&&s.project?'Proje':v}</span>${k==='gear'&&E.free(s)||k==='company'&&claim>=0||k==='lab'&&E.rp(s)&&c.tech.length<7?'<i></i>':''}</button>`).join('');
 const content={desk:s.project?run:s.receipt?outcome:pitch,gear:office,team,log:archive,help,company,mail:inbox,plan:planning,lab,bank,festival}[page]();
 $('#paper').dataset.page=page;
 $("#paper").innerHTML='<div class="stack">'+content+'</div>';$("#paper").scrollTop=before;
 paintRoom();syncRoom();tick();
}
function tick(){
 const p=s.project,status=$("#status");
 status.hidden=!p&&!(E.free(s)&&page!=='gear'&&!s.receipt);
 if(!p){status.textContent="İlk ekipmanın hazır";return}
 const ms=Math.max(0,p.end-time()),pct=Math.max(0,100-100*ms/(p.end-p.start));
 if(ms===0&&!ready){ready=true;sound([659,784]);if(page==='desk'){paint();return}}
 status.textContent=ms===0?'Yayına hazır':Math.ceil(ms/1000)+' sn · Proje';
 if($("#seconds"))$("#seconds").textContent=ms===0?'Hazır':Math.ceil(ms/1000)+' sn';
 for(const id of ['#progress','#mini'])if($(id))$(id).style.width=pct+'%';
 if(room&&roomProps&&roomProps.progress!==pct/100){roomProps.progress=pct/100;room.sync(roomProps)}
 if($("#decision"))$("#decision").hidden=pct<35;
}
function resetDraft(){sel=E.hot(s);plan=E.basic();title=''}
function savePrefs(){try{localStorage.setItem(prefs,JSON.stringify({muted,quality}))}catch{}}
document.addEventListener('input',e=>{
 if(e.target.id==='title'){
  title=e.target.value.replace(/[<>\u0000-\u001f\u007f]/g,'').slice(0,28);
  if(e.target.value!==title)e.target.value=title;
 }
});
document.addEventListener('click',ev=>{
 const b=ev.target.closest('button');if(!b||b.disabled||b.getAttribute('aria-disabled')==='true'||!b.isConnected)return;
 const p=s.project;let keep=false;
 if(b.dataset.page){
  page=b.id==='status'&&!p?'gear':b.dataset.page;choose=null;focus=false;
  if(page==='gear')officeTab=0;
  if(page==='mail'&&E.total(s)>s.career.read&&!act('read'))return;
 }else{
 const [a,k]=(b.dataset.act||'').split('-'),id=Number(k);
 switch(a){
 case 'home':page='desk';choose=null;break;
 case 'pick':sel=id;keep=true;break;
 case 'platform':case 'scope':case 'campaign':plan[a]=id;keep=true;break;
 case 'basic':plan=E.basic();title='';break;
 case 'start':if(!act('start',{k:sel,plan,title}))return;focus=false;title='';plan=E.basic();break;
 case 'focus':focus=true;break;case 'unfocus':focus=false;break;
 case 'miss':notify('Temiz kod. Turuncu böceği bul.');return;
 case 'bug':if(!act('test',{id:p.id,step:p.test}))return;keep=true;break;
 case 'diary':if(!act('diary',{id:p.id}))return;break;
 case 'direction':if(!act(a,{k:id,id:p.id}))return;break;
 case 'release':if(!act('release',{id:p.id}))return;focus=false;resetDraft();break;
 case 'continue':case 'skip':if(!act('ack',{id:s.receipt}))return;officeTab=0;page=a==='continue'&&E.free(s)?'gear':'desk';break;
 case 'reward':officeTab=0;page='gear';break;
 case 'buy':officeTab=0;page='gear';choose=id;break;
 case 'cancel':choose=null;break;
 case 'slot':{
 const old=s.slots.includes(choose);
 if(!act('place',{slot:id,k:choose,cost:E.price(s,choose)}))return;
 notify(gear[choose].name+(old?' taşındı.':' kuruldu.'));choose=null;page=old?'gear':'desk';break;
 }
 case 'room':officeTab=id;break;
 case 'enter':if(!act('enter',{id:s.log[0].id,k:id}))return;sound([440,660,880]);break;
 case 'sign':if(!act(a,{id:E.total(s)+1}))return;notify('Teklif kabul edildi.');break;
 case 'rename':if(!act(a,{title:$('#studioName').value}))return;notify('Şirket adı kaydedildi.');break;
 case 'borrow':case 'pay':if(!act(a))return;notify(a==='pay'?'Kredi kapatıldı.':'5.000 $ kasaya geçti.');break;
 case 'hire':if(!act('hire'))return;notify('Ada ekibine katıldı.');break;
 case 'claim':case 'expand':case 'decorate':case 'theme':case 'recruit':case 'research':
 if(!act(a,{k:id}))return;
 keep=true;
 notify(({claim:'Ödül kasaya geçti.',expand:'Stüdyo büyüdü!',decorate:'Dekor kuruldu.',theme:'Ofis ışığı değişti.',recruit:'Ekibin büyüdü!',research:'Teknoloji açıldı.'})[a]);break;
 case 'sound':muted=!muted;savePrefs();sound([523,659,784]);break;
 case 'quality':quality=!quality;syncRoom();savePrefs();break;
 default:return;
 }
 }
 paint(keep);
 if(!keep&&window.matchMedia?.('(orientation: portrait) and (max-width: 1000px), (max-width: 620px)').matches){
   const el=choose!==null||b.dataset.act?.startsWith('slot-')?$('.world'):$('nav');
   el.scrollIntoView({block:'start'});
 }
 if(ev.detail===0){
  const again=Array.from(document.querySelectorAll('#paper button:not(:disabled)')).find(x=>b.dataset.act&&x.dataset.act===b.dataset.act);
  (again||$("#paper")).focus({preventScroll:true});
 }
});
document.addEventListener('keydown',e=>{if(e.key==='Escape'){if(choose!==null)choose=null;else{page='desk';focus=false}paint()}});
window.addEventListener('storage',e=>{if(e.key===key){
 try{const next=JSON.parse(e.newValue);if(next&&next.revision===s.revision)return}catch{}
 restore();focus=false;choose=null;page="desk";resetDraft();paint()}});
function saveClock(){if(s.project&&canSave)try{persist(s)}catch{paint()}}
document.addEventListener('visibilitychange',()=>{if(document.hidden)saveClock();else tick()});
window.addEventListener('pagehide',saveClock);
paint();setInterval(tick,240);
if(!canSave)notify("Kayıt alınamadı. Bu oturum geçici.");
})();
