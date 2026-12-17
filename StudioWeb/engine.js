"use strict";
const StudioEngine=(()=>{
  const ideas=[
    {name:"Bulut Bahçesi",genre:"Simülasyon",cost:1000,duration:18,rating:68,sales:425,fans:36,angle:"Düşük bütçe",color:"#85ddae"},
    {name:"Gece Rotası",genre:"Yarış",cost:2800,duration:25,rating:65,sales:745,fans:98,angle:"Geniş kitle",color:"#ff9b84"},
    {name:"Yörünge 8",genre:"Bulmaca",cost:1900,duration:22,rating:73,sales:525,fans:53,angle:"Yüksek puan",color:"#aaa1ff"}
  ];
  const gear=[
    {id:"arcade",name:"Test kabini",price:2200,desc:"İnceleme puanına +0,5"},
    {id:"camera",name:"Çekim köşesi",price:1800,desc:"Kazanılan hayranlara +%35"},
    {id:"server",name:"Derleme sunucusu",price:2600,desc:"Geliştirme süresine −%25"}
  ];
  const blank=()=>({schema:1,revision:0,cash:12500,rep:0,fans:0,team:1,slots:[null,null,null],log:[],project:null,receipt:null,seq:[0,0,0],points:0});
  const int=(n,max=Number.MAX_SAFE_INTEGER)=>Number.isSafeInteger(n)&&n>=0&&n<=max;
  function valid(s){
    if(!s||s.schema!==1||!int(s.revision)||!int(s.cash)||!int(s.fans)||!int(s.rep,100)||!int(s.points)||![1,2].includes(s.team))return false;
    const unique=a=>new Set(a).size===a.length;
    if(!Array.isArray(s.slots)||s.slots.length!==3||!s.slots.every(x=>x===null||int(x,2))||!unique(s.slots.filter(x=>x!==null)))return false;
    if(!Array.isArray(s.seq)||s.seq.length!==3||!s.seq.every(x=>int(x)))return false;
    const count=total(s),next=s.seq.slice();
    if(!Array.isArray(s.log)||s.log.length!==Math.min(count,30)||s.points!==50*count||(!count&&s.slots.some(x=>x!==null))||s.team===2&&count<2)return false;
    const job=(x,id)=>!!x&&int(x.k,2)&&x.id===id&&x.n>0&&int(x.start)&&int(x.end)&&x.end>x.start&&int(x.hot,2)&&int(x.test,3)&&typeof x.diary==='boolean'&&typeof x.repeat==='boolean'&&Array.isArray(x.gear)&&unique(x.gear)&&x.gear.every(g=>int(g,2)&&s.slots.includes(g))&&!(x.diary&&x.test&&s.team===1);
    if(!s.log.every((x,i)=>job(x,count-i)&&x.n===next[x.k]--&&int(x.gross)&&int(x.units)&&x.units>0&&x.gross===x.units*4&&int(x.fans)&&int(x.rating,100)&&int(x.rep,100)))return false;
    if(s.receipt!==null&&(!count||s.receipt!==count))return false;
    return s.project===null||(s.receipt===null&&job(s.project,count+1)&&s.project.n===s.seq[s.project.k]+1);
  }
  const total=s=>s.seq.reduce((a,b)=>a+b,0);
  const hot=s=>[0,2,1,2,0,1][total(s)%6];
  const free=s=>!!total(s)&&s.slots.every(x=>x===null);
  const price=(s,k)=>free(s)||s.slots.includes(k)?0:gear[k].price;
  const name=p=>ideas[p.k].name+(p.n===1?'':' · '+p.n);
  const nowGear=s=>s.slots.filter(x=>x!==null);
  const seconds=(s,k)=>Math.ceil(ideas[k].duration*(s.slots.includes(2)?.75:1));
  const rank=s=>1+Math.floor(s.points/100);
  const forecast=(s,k,now)=>({id:total(s)+1,k,n:s.seq[k]+1,start:now,end:now+seconds(s,k)*1000,hot:hot(s),repeat:s.log[0]?.k===k,gear:nowGear(s),test:0,diary:false});
  const costMin=1000;
  function estimate(s,p){
    const base=ideas[p.k],active=p.hot===p.k,has=k=>p.gear.includes(k);
    const rating=Math.min(100,base.rating+(active?4:0)+p.test*3+(has(0)?5:0)-(p.repeat?5:0));
    const units=Math.round((base.sales+Math.min(140,s.fans*.06)+s.rep*1.5)*(rating/70)*(active?1.21:1)*(p.repeat?.70:1));
    const gross=units*4;
    const fans=Math.round((base.fans+(active?18:0)+(p.diary?45:0))*(has(1)?1.35:1)*(p.repeat?.72:1));
    return {rating,units,gross,fans,rep:Math.min(100-s.rep,Math.max(1,Math.floor((rating-51)/5)))};
  }
  function act(state,cmd,now){
    if(!valid(state)||!int(now))throw Error("Kayıt okunamadı.");
    const s=JSON.parse(JSON.stringify(state)),p=s.project,k=cmd.k;
    const fail=message=>{throw new Error(message)};
    if(cmd.rev!==s.revision)fail("Bu işlem zaten değişti. Güncel durumu kontrol et.");
    switch(cmd.type){
      case "start":
        if(p||s.receipt!==null||!int(k,2))fail("Önce aktif oyuna dön.");
        if(s.cash<ideas[k].cost)fail("Bütçe yetersiz.");
        s.project=forecast(s,k,now);s.cash-=ideas[k].cost;break;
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
      case "release":{
        if(!p||p.id!==cmd.id||now<p.end)fail("Henüz yayına hazır değil.");
        const r={...p,...estimate(s,p)};
        s.cash+=r.gross;s.rep+=r.rep;s.fans+=r.fans;s.seq[p.k]++;s.points+=50;
        s.log.unshift(r);s.log.length=Math.min(s.log.length,30);
        s.project=null;s.receipt=r.id;break;
      }
      case "ack":
        if(!s.receipt||s.receipt!==cmd.id)fail("Bu inceleme kapandı.");
        s.receipt=null;break;
      case "place":{
        if(!int(k,2)||!int(cmd.slot,2)||!total(s))fail("Önce ilk oyununu yayınla.");
        const old=s.slots.indexOf(k),to=cmd.slot,cost=price(s,k);
        if(old===to||s.slots[to]!==null&&old<0)fail("Boş bir konum seç.");
        if(cost!==cmd.cost)fail("Fiyat değişti.");
        if(cost&&s.cash-cost<costMin)fail("En az 1.000 $ oyun bütçesi ayır.");
        if(old>=0)s.slots[old]=s.slots[to];s.slots[to]=k;s.cash-=cost;break;
      }
      case "hire":
        if(total(s)<2||s.team>1||s.cash-2300<costMin||p)fail("İşe alım için iki yayın ve 3.300 $ gerekli. Aktif proje olmamalı.");
        s.team=2;s.cash-=2300;break;
      default:fail("İşlem geçersiz.");
    }
    s.revision++;
    if(!valid(s))fail("Tutarsız kayıt.");
    return s;
  }
  return {ideas,gear,blank,valid,total,hot,free,price,name,seconds,rank,forecast,estimate,act};
})();
if(typeof module!=="undefined"&&module.exports)module.exports=StudioEngine;
