// node test-engine.cjs
// Yalnız stüdyo prototipinin saf JS mantığını sınar. Unity kabulü ve gerçek cihazlar ayrıdır.
'use strict'
const a = require('node:assert/strict')
const E = require('./engine.js')
const startTime = 1700000000000
const copy = s => JSON.parse(JSON.stringify(s))
const clock = s => s.project?.start ?? (s.log.length ? s.log[0].end + 2 : startTime)
const checks = []
const check = (title, fn) => checks.push([title, fn])

function run(s, cmd, t = clock(s)) {
  const before = copy(s)
  const next = E.act(s, {rev:s.revision, ...cmd}, t)
  a.deepEqual(s, before, 'Komut eski kaydı değiştirdi')
  a.equal(next.revision, before.revision + 1)
  a.equal(E.valid(copy(next)), true, 'Yeni kayıt tekrar okunamadı')
  return next
}
function deny(s, cmd, t = clock(s)) {
  const before = copy(s)
  a.throws(() => E.act(s, {rev:s.revision, ...cmd}, t))
  a.deepEqual(s, before, 'Reddedilen komut kayıt değiştirdi')
}
const begin = (s, k, t = clock(s)) => run(s, {type:'start', k}, t)
const publish = (s, t = s.project.end) => run(s, {type:'release', id:s.project.id}, t)
const close = s => run(s, {type:'ack', id:s.receipt}, s.log[0].end + 1)
const place = (s,k,slot,t) => run(s, {type:'place', k, slot, cost:E.price(s,k)}, t)
const first = () => close(publish(begin(E.blank(),0)))
const second = () => close(publish(begin(first(),2,startTime + 30000)))

check('İlk teklifler, aritmetik ve defter', () => {
  const original = E.blank()
  a.equal(original.cash, 12500)
  a.equal(E.total(original), 0)
  a.equal(E.free(original), false)
  const expected = [
    [1000,18,72,529,2116,54,4],
    [2800,25,65,692,2768,98,2],
    [1900,22,73,548,2192,53,4]
  ]
  expected.forEach(([budget,duration,rating,units,gross,fans,rep],k)=>{
    const preview = E.forecast(original,k,startTime)
    const s = begin(original,k)
    a.deepEqual(s.project, preview)
    a.equal(s.cash, 12500-budget)
    a.equal(s.project.end, startTime+duration*1000)
    a.deepEqual(E.estimate(original, preview),{rating,units,gross,fans,rep})
    const issued = publish(s)
    a.equal(issued.cash, 12500-budget+gross)
    a.deepEqual([issued.fans,issued.rep,issued.points], [fans,rep,50])
    a.equal(issued.log[0].units,units)
    a.equal(E.free(issued),true)
    a.equal(E.hot(issued),2)
    a.equal(close(issued).cash, issued.cash)
  })
  a.deepEqual(original,E.blank())
})

check('Zaman sınırı, kayıt dönüşü, eski komut ve tek tahsilat', () => {
  const running = begin(E.blank(),2)
  const end = running.project.end
  deny(running, {type:'start',k:0})
  deny(running, {type:'start',k:2,rev:0})
  deny(running, {type:'release',id:1},end-1)
  deny(running, {type:'release',id:2},end)
  deny(running, {type:'diary',id:1},end)
  deny(running, {type:'test',id:1,step:0},end+1)
  const ready = copy(copy(running))
  a.equal(ready.cash, 10600)
  a.equal(ready.log.length, 0)
  const issued = publish(ready)
  a.deepEqual(issued,publish(copy(running),end+86400000))
  deny(issued,{type:'release',id:1,rev:running.revision},end)
  deny(issued,{type:'release',id:1},end)
  deny(issued,{type:'ack',id:2},end)
  deny(issued,{type:'start',k:0},end)
  a.equal(issued.log.length,1)
  const seen = close(copy(issued))
  deny(seen,{type:'ack',id:1},end+2)
  deny(seen,{type:'release',id:1},end+2)
  const next = begin(seen,2,end+3)
  deny(next,{type:'release',id:1},next.project.end)
  a.equal(next.project.id,2)
  a.equal(next.project.n,2)
  a.equal(next.project.repeat,true)
})

check('Tek kişilik stüdyoda iki farklı odak ve üç test adımı', () => {
  const s = begin(E.blank(),0)
  const base = publish(s).log[0]
  const diary = run(s,{type:'diary',id:1},s.project.end-1)
  deny(diary,{type:'diary',id:1},s.project.end-1)
  deny(diary,{type:'test',step:0,id:1},s.project.end-1)
  const promoted = publish(diary).log[0]
  a.equal(promoted.fans,base.fans+45)
  a.equal(promoted.rating,base.rating)
  let tests = s
  for(let step=0;step<3;step++){
    const cmd={type:'test',step,id:1}
    tests=run(tests,cmd,startTime+step)
    deny(tests,cmd,startTime+step)
    deny(tests,{type:'diary',id:1},startTime+step)
    a.equal(publish(tests).log[0].rating,base.rating+3*(step+1))
  }
  deny(tests,{type:'test',step:3,id:1},startTime+3)
  a.equal(publish(tests).fans,base.fans)
})

check('Ücretsiz hak, iptal, yer değiştirme, dolu konum ve eski fiyat', () => {
  deny(E.blank(),{type:'place',k:0,slot:0,cost:0})
  const s=first()
  for(let k=0;k<3;k++)a.equal(E.price(s,k),0)
  const gifted=place(copy(s),0,1)
  a.equal(gifted.cash,s.cash)
  a.equal(E.free(gifted),false)
  deny(gifted,{type:'place',k:1,slot:2,cost:0})
  deny(gifted,{type:'place',k:1,slot:1,cost:1800})
  deny(gifted,{type:'place',k:0,slot:1,cost:0})
  const moved=place(gifted,0,0)
  a.deepEqual(moved.slots,[0,null,null])
  const pair=place(moved,1,2)
  a.equal(pair.cash,s.cash-1800)
  const swapped=place(copy(pair),0,2)
  a.deepEqual(swapped.slots,[1,null,0])
  a.equal(swapped.cash,pair.cash)
  const full=place(swapped,2,1)
  a.equal(full.cash,pair.cash-2600)
  a.deepEqual(place(full,1,2).slots,[0,2,1])
  a.equal(E.free(close(publish(begin(full,0)))),false)
})

check('Devam eden proje ekipmanı sabitler, sonraki proje yenisini alır', () => {
  const s=begin(first(),1,startTime+30000)
  let office=s
  for(let k=0;k<3;k++)office=place(office,k,k,s.project.start+1+k)
  a.deepEqual(office.project,s.project)
  a.deepEqual(publish(office).log[0],publish(s).log[0])
  const next=begin(close(publish(office)),2,s.project.end+10)
  a.deepEqual(next.project.gear,[0,1,2])
  a.equal(next.project.end-next.project.start,17000)
})

check('Para koruması ve ikinci ekip üyesi', () => {
  deny(first(),{type:'hire'})
  const solo=second()
  deny(begin(solo,0),{type:'hire'})
  const singleItem=place(first(),0,0)
  for(let delta=-1;delta<=1;delta++){
    const owner={...singleItem,cash:2800+delta}
    const boss={...solo,cash:3300+delta}
    if(delta<0){
      deny(owner,{type:'place',k:1,slot:1,cost:1800})
      deny(boss,{type:'hire'})
    }else{
      a.equal(place(owner,1,1).cash,1000+delta)
      a.equal(run(boss,{type:'hire'}).cash,1000+delta)
    }
  }
  const team=run(solo,{type:'hire'})
  a.equal(team.cash,solo.cash-2300)
  a.equal(team.team,2)
  deny(team,{type:'hire'})
  const p=begin(team,0,startTime+60000)
  const diary={type:'diary',id:3}
  const test={type:'test',id:3,step:0}
  const t=p.project.start
  const both=run(run(p,diary,t),test,t+1)
  a.deepEqual(both,run(run(p,test,t),diary,t+1))
  a.equal(both.project.diary,true)
  a.equal(both.project.test,1)
  deny(both,diary,t+2)
})

check('8 ekipman kümesi × 3 fikir × 5 tek kişilik katkı = 120 yayın', () => {
  let count=0
  for(let mask=0;mask<8;mask++){
    let home=first()
    for(let k=0;k<3;k++)if(mask & (1<<k))home=place(home,k,k)
    for(let k=0;k<3;k++)for(let n=-1;n<4;n++){
      const beginAt=startTime+30000
      let s=begin(home,k,beginAt)
      const dur=(mask&4?[14,19,17]:[18,25,22])[k]
      a.equal(s.project.end-beginAt,dur*1000)
      if(n===-1)s=run(s,{type:'diary',id:2},beginAt+1)
      for(let step=0;step<n;step++)s=run(s,{type:'test',id:2,step},beginAt+step)
      const issue=publish(copy(s))
      const r=issue.log[0]
      a.equal(r.rating,[63,65,77][k]+(mask&1?5:0)+Math.max(0,n)*3)
      const fans=([36,98,71][k]+(n===-1?45:0))*(mask&2?1.35:1)*(k===0?.72:1)
      a.equal(r.fans,Math.round(fans))
      a.equal(issue.cash,home.cash-E.ideas[k].cost+r.units*4)
      a.equal(E.rank(issue),2)
      a.equal(issue.receipt,2)
      count++
    }
  }
  a.equal(count,120)
})

check('Bütçe sınırı, arka arkaya 60 düşük maliyetli yayın, son 30 oyun', () => {
  deny({...E.blank(),cash:999},{type:'start',k:0})
  let s={...E.blank(),cash:1000}
  for(let i=0;i<60;i++){
    const p=begin(s,0,startTime+i*30000)
    a.equal(p.cash,s.cash-1000)
    s=close(publish(copy(p)))
    a.ok(s.cash>=1000)
    a.ok(s.rep<=100)
    a.equal(E.total(s),i+1)
    a.equal(s.log.length,Math.min(30,i+1))
    a.equal(s.log[0].id,i+1)
  }
  a.equal(s.rep,100)
  a.equal(s.log.at(-1).id,31)
  a.equal(E.rank(s),31)
  a.equal(E.name(s.log[0]),'Bulut Bahçesi · 60')
})

check('Bozuk alanlar ve geçersiz giriş', () => {
  const b=E.blank()
  for(const bad of [null,{},0,{...b,schema:2},{...b,cash:-1},{...b,cash:1.5},
    {...b,rep:101},{...b,revision:NaN},{...b,slots:[1,1,null]},{...b,seq:[]},
    {...b,team:3},{...b,receipt:1},{...b,project:{}},{...b,log:[{}]}]){
    a.equal(E.valid(bad),false)
    a.throws(()=>E.act(bad,{type:'start',rev:0,k:0},startTime))
  }
  for(const k of [-1,0.5,3,'0',null])deny(b,{type:'start',k})
  deny(b,{type:'start',k:1},-1)
  deny(b,{type:'start',k:1},Number.NaN)
  deny(b,{type:'unknown'})
})

check('Eksik geçmiş, tutarsız proje kimliği ve yinelenen ekipman', () => {
  const b=E.blank()
  const s=begin(b,0)
  const released=first()
  const owned=begin(place(released,0,0),1)
  for(const bad of [{...released,log:[null]}, {...b,seq:[0,8,0],points:400},
    {...s,project:{...s.project,id:99}}, {...s,project:{...s.project,gear:[0,0]}},
    {...owned,project:{...owned.project,gear:[0,0]}},
    {...released,log:[{...released.log[0],gross:124}]} ,
    {...released,log:[{...released.log[0],units:null}]}]){
    a.equal(E.valid(bad),false)
  }
})

let passed=0
for(const [title,fn] of checks){
  try{fn();passed++;console.log('GEÇTİ  '+title)}
  catch(err){console.error('HATA   '+title,err);process.exitCode=1}
}
console.log(passed+'/'+checks.length+' prototip test grubu geçti.')
