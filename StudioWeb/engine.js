"use strict";
const StudioEngine=(()=>{
  const ideas=[
    {name:"Bulut Bahçesi",genre:"Simülasyon",cost:1000,duration:18,rating:68,sales:425,fans:36,angle:"Düşük bütçe",color:"#85ddae"},
    {name:"Gece Rotası",genre:"Yarış",cost:2800,duration:25,rating:65,sales:745,fans:98,angle:"Geniş kitle",color:"#ff9b84"},
    {name:"Yörünge 8",genre:"Bulmaca",cost:1900,duration:22,rating:73,sales:525,fans:53,angle:"Yüksek puan",color:"#aaa1ff"},
    {name:"Fener Vadisi",genre:"Macera",cost:3600,duration:31,rating:74,sales:1130,fans:115,angle:"Eleştirmenlerin gözdesi",color:"#68ded6"},
    {name:"Gökyüzü Kalesi",genre:"Strateji",cost:4900,duration:37,rating:71,sales:1450,fans:148,angle:"Geniş pazar",color:"#fac782"},
    {name:"Neon Ritim",genre:"Ritim",cost:3200,duration:28,rating:69,sales:980,fans:190,angle:"Sadık topluluk",color:"#fe9bca"}
  ];
  const gear=[
    {id:"arcade",name:"Test kabini",price:2200,desc:"İnceleme puanına +0,5"},
    {id:"camera",name:"Çekim köşesi",price:1800,desc:"Kazanılan hayranlara +%35"},
    {id:"server",name:"Derleme sunucusu",price:2600,desc:"Geliştirme süresine −%25"}
  ];
  const decor=[
    {name:"Plak kutusu",price:1600,desc:"Oyuncu buluşmaları · +%10 hayran"},
    {name:"Mercan resifi",price:2500,desc:"Yaratıcı mola · +0,2 puan"},
    {name:"Sanat galerisi",price:3800,desc:"Koleksiyon sergisi · +%8 satış"}
  ];
  const tech=[
    {name:'Hikâye motoru',desc:'Macera türü ve Fener Vadisi açılır.',cost:1},
    {name:'Oyun analitiği',desc:'Tüm projelerde +0,3 inceleme puanı.',cost:2,req:0},
    {name:'Paralel derleme',desc:'Üretim süresi %15 kısalır.',cost:1},
    {name:'Simülasyon çekirdeği',desc:'Strateji türü ve Gökyüzü Kalesi açılır.',cost:2,req:2},
    {name:'Ses laboratuvarı',desc:'Ritim türü ve Neon Ritim açılır.',cost:1},
    {name:'Yerelleştirme',desc:'Yeni pazarlardan %18 daha fazla satış.',cost:2,req:4},
    {name:'Amiral gemisi',desc:'Büyük ölçekli yapımlar ve konsol sürümleri açılır.',cost:3,req:3,extra:5}
  ];
  const platform=['PC','Mobil','Konsol'], scope=['Bağımsız','Geniş','Büyük'], campaign=['Organik','Festival','Reklam'];
  const staff=[
    {name:'Ada',role:'Topluluk yöneticisi',cost:2300,desc:'Aynı oyunda hem test hem günlük.'},
    {name:'Mert',role:'Motor geliştiricisi',cost:3500,desc:'Yeni projeler %15 daha hızlı tamamlanır.'},
    {name:'Lina',role:'Sanat yönetmeni',cost:4600,desc:'İnceleme puanı +0,4 ve hayranlar +%12.'}
  ];
  const offices=[{name:'Tavan arası',cost:0,need:0},{name:'Tasarım katı',cost:4500,need:3},{name:'Yayın merkezi',cost:8200,need:6}];
  const int=(n,max=Number.MAX_SAFE_INTEGER)=>Number.isSafeInteger(n)&&n>=0&&n<=max;
  const clean=x=>typeof x==='string'&&x.length<=28&&!/[<>\u0000-\u001f\u007f]/.test(x);
  const fresh=()=>({studio:'Mighthawk Studios',tech:[],expansion:0,theme:0,decor:[],debt:0,ledger:[],contract:null,won:0,claims:[],read:0,trophies:[]});
  const blank=()=>({schema:1,revision:0,cash:12500,rep:0,fans:0,team:1,slots:[null,null,null],log:[],project:null,receipt:null,seq:[0,0,0,0,0,0],points:0,career:fresh()});
  const total=s=>s.seq.reduce((a,b)=>a+b,0);
  const unique=a=>new Set(a).size===a.length;
  const indices=(a,max)=>Array.isArray(a)&&unique(a)&&a.every(x=>int(x,max));
  const prereq=(t,k)=>[tech[k].req,tech[k].extra].every(i=>i===undefined||t.includes(i));
  const rp=s=>total(s)-s.career.tech.reduce((a,i)=>a+tech[i].cost,0);
  const unlocked=(s,k)=>int(k,5)&&(k<3||s.career.tech.includes([0,3,4][k-3]));
  const free=s=>!!total(s)&&s.slots.every(x=>x===null);
  const price=(s,k)=>free(s)||s.slots.includes(k)?0:gear[k].price;
  const name=p=>p.title||ideas[p.k].name+(p.n===1?'':' · '+p.n);
  const rank=s=>1+Math.floor(s.points/100);
  const trends=s=>[0,2,1,2,0,1,3,5,4,1,5,3,0,4,2].filter(k=>unlocked(s,k));
  const hot=s=>trends(s)[total(s)%trends(s).length];
  const costMin=1000;
  const missions=[
    ['İlk alkış',s=>total(s),1,800],
    ['İlk imza',s=>s.career.won,1,1100],
    ['İyi bir başlangıç',s=>s.rep,20,1200],
    ['Bağımsız ekip',s=>s.team,3,1800],
    ['Stüdyo turu',s=>s.slots.filter(x=>x!==null).length,3,1300],
    ['Sadık kitle',s=>s.fans,1500,2200],
    ['Kendi motorun',s=>s.career.tech.length,7,3600],
    ['Dünya sahnesi',s=>s.fans,10000,8000],
  ];
  function offer(s){
    const n=total(s);
    if(n<1)return null;
    const kind=(n-1)%3;
    return {id:n+1,kind,label:['Deneme festivali','Yayıncı seçkisi','Küresel vitrin'][kind],
      goal:['En az iki hata düzelt','Geliştirici günlüğü paylaş','En az 7,5 puan al'][kind],pay:[920,700,1450][kind]};
  }
  const meets=(o,p,rating)=>!!o&&[p.test>=2,p.diary,rating>=75][o.kind];
  // One entry per release, judged against fictional rival studios. No network ranking.
  const circuits=[
    {name:'Kıyı Festivali',cost:1500,need:3,prize:300,goals:[78,1350,140]},
    {name:'Kutup Ödülleri',cost:6500,need:6,prize:1100,goals:[87,3600,410]},
    {name:'Dünya Finali',cost:23000,need:10,prize:4000,goals:[95,7000,850]}
  ];
  const rivals=['Paper Comet','Moss Pixel','Lunar Duck'];
  function contest(r,k){
    const t=circuits[k];
    const values=[r.rating,r.units,r.fans];
    const category=(r.id-1)%3;
    // The headline category counts for half. The other two each count for 25%.
    const score=Math.round(100*values.reduce((n,v,i)=>n+Math.min(1.2,v/t.goals[i])*(i===category?2:1),0)/4);
    const scores=[100,88,72];
    const standings=scores.map((n,i)=>({name:rivals[(r.id+i)%3],score:n}));
    const place=1+scores.filter(n=>n>score).length;
    return {score,place,standings,category,values,goals:t.goals,fans:Math.round([0,1,.3,.1,0][place]*t.prize)};
  }
  const budget=(k,p)=>ideas[k].cost+[0,300,1400][p.platform]+[0,1400,4600][p.scope]+[0,550,1200][p.campaign];
  function valid(s){
    if(!s||s.schema!==1||!int(s.revision)||!int(s.cash)||!int(s.fans)||!int(s.rep,100)||!int(s.points)||!int(s.team,4)||s.team<1)return false;
    if(!Array.isArray(s.slots)||s.slots.length!==3||!indices(s.slots.filter(x=>x!==null),2))return false;
    const old=s.career===undefined;
    if(!Array.isArray(s.seq)||s.seq.length!==(old?3:6)||!s.seq.every(x=>int(x)))return false;
    const count=total(s),next=s.seq.slice(),c=old?fresh():s.career;
    if(!c||!clean(c.studio)||!c.studio.trim()||!indices(c.tech,6)||!c.tech.every(i=>prereq(c.tech,i))||(!old&&rp(s)<0)
      ||!indices(c.trophies,2)||c.trophies.some(k=>circuits[k].need>count)
      ||!int(c.expansion,2)||offices[c.expansion].need>count||!int(c.theme,2)||!indices(c.decor,2)||c.decor.some(i=>i>c.expansion)
      ||!int(c.debt,5600)||!indices(c.claims,missions.length-1)||!int(c.won,count)||!int(c.read,count)||s.team>2+c.expansion
      ||!Array.isArray(c.ledger)||c.ledger.length>60||!c.ledger.every(t=>t&&clean(t.label)&&Number.isSafeInteger(t.amount)&&int(t.balance))
      ||c.contract!==null&&(!count||c.contract!==count+1))return false;
    if(!Array.isArray(s.log)||s.log.length!==Math.min(count,30)||s.points!==50*count||(!count&&s.slots.some(x=>x!==null))||s.team>=2&&count<2)return false;
    const job=(x,id)=>!!x&&int(x.k,old?2:5)&&(old||unlocked(s,x.k))&&x.id===id&&x.n>0&&int(x.start)&&int(x.end)&&x.end>x.start&&int(x.hot,5)&&int(x.test,3)
      &&typeof x.diary==='boolean'&&typeof x.repeat==='boolean'&&indices(x.gear,2)&&x.gear.every(g=>s.slots.includes(g))&&!(x.diary&&x.test&&s.team===1)
      &&(x.plan===undefined?x.title===undefined&&x.k<3:!!x.plan&&clean(x.title)&&int(x.plan.platform,2)&&int(x.plan.scope,2)&&int(x.plan.campaign,2)
        &&int(x.cost)&&x.cost===budget(x.k,x.plan)&&indices(x.tech,6)&&indices(x.decor,2)
        &&x.tech.every(k=>c.tech.includes(k)&&prereq(x.tech,k))&&x.decor.every(k=>c.decor.includes(k))
        &&(x.plan.platform<2&&x.plan.scope<2||x.tech.includes(6))
        &&(x.k<3||x.tech.includes([0,3,4][x.k-3]))&&int(x.crew,s.team)&&x.crew>=1&&int(x.choice,2));
    if(!s.log.every((x,i)=>job(x,count-i)&&x.n===next[x.k]--&&int(x.gross)&&int(x.units)&&x.units>0&&x.gross===x.units*4&&int(x.fans)&&int(x.rating,100)&&int(x.rep,100)
      &&(x.festival===undefined||int(x.festival,2)&&x.id>=circuits[x.festival].need)
      &&(x.reward===undefined||int(x.reward,1450))&&(x.paid===undefined||int(x.paid,1400))))return false;
    if(s.receipt!==null&&(!count||s.receipt!==count))return false;
    return s.project===null||(s.receipt===null&&job(s.project,count+1)&&s.project.n===s.seq[s.project.k]+1);
  }
  function upgrade(raw){
    if(!valid(raw))throw Error("Kayıt okunamadı.");
    if(raw.career)return raw;
    return {...raw,seq:raw.seq.concat(0,0,0),career:fresh()};
  }
  const basic=()=>({platform:0,scope:0,campaign:0});
  function forecast(s,k,now,plan=basic(),title=''){
    const {platform:a,scope:b,campaign:d}=plan,c=s.career;
    if(!unlocked(s,k)||![a,b,d].every(n=>int(n,2))||(!c.tech.includes(6)&&(a===2||b===2))||!clean(title))throw Error("Bu plan henüz kullanılamıyor.");
    const idea=ideas[k],cost=budget(k,plan);
    const duration=Math.ceil((idea.duration+[0,8,17][b])*(s.slots.includes(2)?.75:1)*(c.tech.includes(2)?.85:1)*(s.team>=3?.85:1));
    return {id:total(s)+1,k,n:s.seq[k]+1,start:now,end:now+duration*1000,hot:hot(s),repeat:s.log[0]?.k===k,
      gear:s.slots.filter(x=>x!==null),test:0,diary:false,plan:{platform:a,scope:b,campaign:d},title:title.trim(),cost,
      tech:[...c.tech],decor:[...c.decor],crew:s.team,choice:0};
  }
  const seconds=(s,k)=>forecast(s,k,0).end/1000;
  function estimate(s,p){
    const base=ideas[p.k],active=p.hot===p.k,has=k=>p.gear.includes(k);
    const {platform:a,scope:b,campaign:d}=p.plan||basic(),t=p.tech||[],f=p.decor||[];
    const fit=a===1?[0,2,5].includes(p.k):a===2?[1,3,4].includes(p.k):true;
    const rating=Math.min(100,base.rating+(active?4:0)+p.test*3+(has(0)?5:0)-(p.repeat?5:0)
      +(t.includes(1)?3:0)+(f.includes(1)?2:0)+(p.crew===4?4:0)+b*2+(p.choice===1?4:p.choice===2?-2:0));
    const demand=base.sales+Math.min(140,s.fans*.06)+s.rep*1.5;
    const boost=[1,fit?1.16:.91,fit?1.53:1.08][a]*[1,1.46,2.28][b]*[1,1.06,1.28][d]*(t.includes(5)?1.18:1)*(f.includes(2)?1.08:1)*(p.choice===2?1.13:1);
    const units=Math.round(demand*(rating/70)*(active?1.21:1)*(p.repeat?.70:1)*boost);
    const gross=units*4;
    const fans=Math.round((base.fans+(active?18:0)+(p.diary?45:0))*(has(1)?1.35:1)*(p.repeat?.72:1)
      *[1,1.6,1.15][a]*[1,1.38,1.9][b]*[1,1.85,1.18][d]*(f.includes(0)?1.1:1)*(p.crew===4?1.12:1)*(p.choice===1?.86:1));
    return {rating,units,gross,fans,rep:Math.min(100-s.rep,Math.max(1,Math.floor((rating-51)/5)))};
  }
  function act(state,cmd,now){
    if(!int(now))throw Error("Saat okunamadı.");
    const s=JSON.parse(JSON.stringify(upgrade(state))),p=s.project,k=cmd.k,c=s.career;
    const fail=message=>{throw new Error(message)};
    const check=(cond,msg="Bu işlem şu anda kullanılamıyor.")=>{if(!cond)fail(msg)};
    const post=(label,amount)=>{
      s.cash+=amount;
      c.ledger.unshift({label,amount,balance:s.cash});
      c.ledger.length=Math.min(60,c.ledger.length);
    };
    const buy=(label,amount)=>{
      check(s.cash-amount>=costMin,"Sıradaki oyun için 1.000 $ ayır.");
      post(label,-amount);
    };
    check(cmd.rev===s.revision,"Bu işlem zaten değişti. Güncel durumu kontrol et.");
    switch(cmd.type){
      case "start":{
        check(!p&&s.receipt===null&&unlocked(s,k),"Önce aktif oyuna dön.");
        const draft=forecast(s,k,now,cmd.plan,cmd.title);
        check(s.cash>=draft.cost,"Bütçe yetersiz.");
        s.project=draft;post("Yapım · #"+draft.id,-draft.cost);break;
      }
      case "test":case "diary":
        if(!p||p.id!==cmd.id||now>=p.end)fail("Geliştirme tamamlandı.");
        if(cmd.type==="test"){
          if(p.test>=3||(p.diary&&s.team===1))fail("Test hakkı kalmadı.");
          if(cmd.step!==p.test)fail("Bu hata zaten düzeltildi.");
          p.test++;
        }else{
          if(p.diary||(p.test&&s.team===1))fail("Bu oyunda odak seçildi.");
          p.diary=true;
        }
        break;
      case "direction":
        check(p&&p.plan&&p.id===cmd.id&&!p.choice&&[1,2].includes(k)&&now>=p.start+(p.end-p.start)*.35&&now<p.end);
        p.choice=k;break;
      case "release":{
        check(p&&p.id===cmd.id&&now>=p.end,"Henüz yayına hazır değil.");
        const r={...p,...estimate(s,p)},o=c.contract?offer(s):null;
        r.reward=meets(o,p,r.rating)?o.pay:0;r.deal=!!o;
        post("Satış · #"+p.id,r.gross);
        if(r.reward){post("Yayın anlaşması",r.reward);c.won++}
        c.contract=null;
        r.paid=Math.min(c.debt,1400,Math.max(0,s.cash-costMin));
        if(r.paid){post('Kredi taksiti',-r.paid);c.debt-=r.paid}
        s.rep+=r.rep;s.fans+=r.fans;s.seq[p.k]++;s.points+=50;
        s.log.unshift(r);s.log.length=Math.min(s.log.length,30);
        s.project=null;s.receipt=r.id;break;
      }
      case "ack":
        check(s.receipt&&s.receipt===cmd.id,"Bu inceleme kapandı.");
        s.receipt=null;break;
      case "place":{
        check(int(k,2)&&int(cmd.slot,2)&&total(s),"Önce ilk oyununu yayınla.");
        const old=s.slots.indexOf(k),to=cmd.slot,cost=price(s,k);
        check(old!==to&&(s.slots[to]===null||old>=0),"Boş bir konum seç.");
        check(cost===cmd.cost,"Fiyat değişti.");
        if(cost)buy(gear[k].name,cost);
        if(old>=0)s.slots[old]=s.slots[to];s.slots[to]=k;break;
      }
      case "hire":case "recruit":{
        const person=cmd.type==="hire"?0:k;
        check(total(s)>=2&&int(person,2)&&s.team===person+1&&person<=c.expansion&&!p,"İki yayın, yeterli ofis alanı ve boş proje sırası gerekli.");
        buy("İşe alım · "+staff[person].name,staff[person].cost);s.team++;break;
      }
      case "research":
        check(int(k,6)&&!c.tech.includes(k)&&prereq(c.tech,k)&&rp(s)>=tech[k].cost);
        c.tech.push(k);break;
      case "expand":
        check(int(k,2)&&k===c.expansion+1&&total(s)>=offices[k].need);
        buy(offices[k].name,offices[k].cost);c.expansion=k;break;
      case "decorate":
        check(int(k,2)&&!c.decor.includes(k)&&k<=c.expansion);
        buy(decor[k].name,decor[k].price);c.decor.push(k);break;
      case "theme":check(int(k,2));c.theme=k;break;
      case "sign":
        check(!p&&!c.contract&&offer(s)?.id===cmd.id&&!!cmd.id);
        c.contract=cmd.id;c.read=total(s);break;
      case "read":c.read=total(s);break;
      case "enter":{
        const r=s.log[0],t=circuits[k];
        check(int(k,2)&&!p&&r&&r.id===cmd.id&&r.id>=t.need&&r.festival===undefined);
        buy(t.name,t.cost);
        r.festival=k;
        const result=contest(r,k);
        s.fans+=result.fans;
        if(result.place===1&&!c.trophies.includes(k))c.trophies.push(k);
        break;
      }
      case "claim":
        check(int(k,missions.length-1)&&!c.claims.includes(k)&&missions[k][1](s)>=missions[k][2]);
        post("Hedef · "+missions[k][0],missions[k][3]);c.claims.push(k);break;
      case "borrow":
        check(!c.debt&&total(s)>0);post('Stüdyo kredisi',5000);c.debt=5600;break;
      case "pay":
        check(c.debt>0);buy('Kredi kapama',c.debt);c.debt=0;break;
      case "rename":
        check(clean(cmd.title)&&cmd.title.trim(),"1–28 karakterlik bir stüdyo adı yaz.");
        c.studio=cmd.title.trim();break;
      default:fail("İşlem geçersiz.");
    }
    s.revision++;
    if(!valid(s))fail("Tutarsız kayıt.");
    return s;
  }
  return {ideas,gear,blank,valid,upgrade,total,hot,free,price,name,seconds,rank,forecast,estimate,act,missions,tech,rp,prereq,unlocked,decor,staff,offices,platform,scope,campaign,offer,meets,basic,contest,circuits};
})();
if(typeof module!=="undefined"&&module.exports)module.exports=StudioEngine;
