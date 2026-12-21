// Deterministic campaign tests. Run with node test-career.cjs.
'use strict'
const assert = require('node:assert/strict')
const E = require('./engine.js')
const copy = v => JSON.parse(JSON.stringify(v))
const epoch = 1700000000000
const currentTime = s => s.project?.start ?? ((s.log[0]?.end ?? epoch) + 1)
let passed = 0
function test(name, fn) {
  fn()
  passed++
  console.log('PASS', name)
}

function run(s, type, args = {}, now = currentTime(s)) {
  const before = copy(s)
  const next = E.act(s, {type, rev:s.revision, ...args}, now)
  assert.deepEqual(s, before, type + ' mutated the input')
  assert.equal(next.revision, before.revision + 1)
  assert(E.valid(copy(next)), type + ' emitted an unreadable save')
  const rows = next.career.ledger
  assert(rows.length <= 60)
  if (rows.length) assert.equal(rows[0].balance, next.cash)
  for (let i = 0; i + 1 < rows.length; i++) {
    assert.equal(rows[i].balance - rows[i].amount, rows[i+1].balance)
  }
  return next
}
function deny(s, type, args = {}, now = currentTime(s)) {
  const before = copy(s)
  assert.throws(() => E.act(s, {type, rev:s.revision, ...args}, now))
  assert.deepEqual(s, before)
}
const start = (s, k, plan=E.basic(), title='') => run(s, 'start', {k, plan, title})
const release = s => run(s, 'release', {id:s.project.id}, s.project.end)
const close = s => run(s,'ack',{id:s.receipt})
const finish = s => close(release(s))
const fix = s => run(s,'test',{id:s.project.id,step:s.project.test})
const sign = s => run(s,'sign',{id:E.offer(s).id})
const learn = (s, k) => run(s,'research',{k})
const simulate = n => {
  let s = E.blank()
  for(let i = 0; i < n; i++) s = finish(start(s, E.hot(s)))
  return s
}
const duration = p => p.end - p.start

// Real IF-02B shape before career fields were added. Includes a live project,
// a server earned on the first game and one bug fix on the second.
const legacy = {
  schema:1, revision:6, cash:11716, rep:4, fans:54, team:1, slots:[null,2,null],
  log:[{id:1,k:0,n:1,start:epoch,end:epoch+18000,hot:0,repeat:false,gear:[],
    test:0,diary:false,rating:72,units:529,gross:2116,fans:54,rep:4}],
  project:{id:2,k:2,n:1,start:epoch+20000,end:epoch+37000,hot:2,repeat:false,gear:[2],test:1,diary:false},
  receipt:null,seq:[1,0,0],points:50,stamp:epoch+21000
}

test('IF-02B save migration preserves the active job and pays the original amount once', () => {
  const raw = copy(legacy)
  const s = E.upgrade(raw)
  assert.deepEqual(raw, legacy)
  assert.deepEqual(E.upgrade(copy(s)), s)
  assert.deepEqual(s.seq,[1,0,0,0,0,0])
  assert.deepEqual(s.project,legacy.project)
  assert.deepEqual(s.slots,legacy.slots)
  assert.deepEqual(s.log,legacy.log)
  assert.equal(s.stamp,legacy.stamp)
  assert.equal(E.rp(s),1)
  deny(s,'release',{id:2},s.project.end - 1)
  const r = release(s)
  assert.deepEqual(release(legacy),r)
  assert.deepEqual([r.cash,r.fans,r.rep,r.log[0].rating,r.log[0].units],[14672,125,9,80,739])
  deny(copy(r),'release',{id:2})
  const next = start(close(r),0)
  assert.equal(duration(next.project),14000)
  const pending = {...legacy,project:null,receipt:1,cash:13616}
  assert.equal(close(E.upgrade(pending)).cash,13616)
  assert.throws(()=>E.upgrade({...legacy,seq:[1,0]}))
})

test('Names, budgets, audience, project duration, and the one-time creative choice', () => {
  let s=run(E.blank(),'rename',{title:'  Yıldız Atölyesi  '})
  assert.equal(s.career.studio,'Yıldız Atölyesi')
  for (const title of ['   ','x'.repeat(29),'<script>','a\nb']) deny(s,'rename',{title})
  for (const title of ['x'.repeat(29),'<b>','a\nb']) deny(s,'start',{k:0,title})
  const plan={platform:1,scope:1,campaign:1}
  for (const bad of [{},{...plan,platform:2},{...plan,scope:2},{...plan,campaign:3},{...plan,scope:0.5}]) {
    deny(s,'start',{k:0,plan:bad})
  }
  const cost=1000+300+1400+550
  deny({...s,cash:cost-1},'start',{k:0,plan})
  const p=E.forecast(s,0,currentTime(s),plan,'  Çiçek  ')
  const game=start(s,0,plan,'  Çiçek  ')
  assert.deepEqual(game.project,p)
  assert.equal(E.name(p),'Çiçek')
  assert.equal(game.cash,s.cash-cost)
  assert.equal(duration(p),26000)
  plan.campaign=2
  assert.equal(game.project.plan.campaign,1)
  const at=p.start+duration(p)*.35
  deny(game,'direction',{id:1,k:1},at-1)
  deny(game,'direction',{id:2,k:1},at)
  deny(game,'direction',{id:1,k:3},at)
  deny(game,'direction',{id:1,k:1},p.end)
  const polish=run(game,'direction',{id:1,k:1},at)
  const promote=run(game,'direction',{id:1,k:2},p.end-1)
  deny(polish,'direction',{id:1,k:2},at+1)
  const base=release(game).log[0], a=release(polish).log[0], b=release(promote).log[0]
  assert.equal(a.rating,base.rating+4)
  assert.equal(b.rating,base.rating-2)
  assert(a.fans<base.fans && b.units>base.units)
  assert.equal(E.name(a),'Çiçek')
})

test('Publisher offers expire on their own release and cannot be collected twice', () => {
  assert.equal(E.offer(E.blank()),null)
  deny(E.blank(),'sign',{id:1})
  let s=simulate(1)
  deny(s,'sign',{id:3})
  deny(start(s,0),'sign',{id:2})
  const unpaid=release(fix(start(sign(s),0)))
  assert.equal(unpaid.log[0].reward,0)
  assert.equal(unpaid.career.won,0)
  assert.equal(unpaid.career.contract,null)
  for(const [i,award] of [920,700,1450].entries()){
    const offer=E.offer(s)
    assert.equal(offer.id,i+2)
    assert.equal(offer.pay,award)
    const signed=sign(s)
    assert.equal(signed.career.read,E.total(s))
    deny(signed,'sign',{id:offer.id})
    let game=start(signed,i===1?0:2)
    if(i===1) game=run(game,'diary',{id:offer.id})
    else game=fix(fix(game))
    const done=release(copy(game))
    assert.equal(done.career.won,i+1)
    assert.equal(done.career.contract,null)
    assert.equal(done.cash,game.cash+done.log[0].gross+award)
    assert.equal(done.log[0].reward,award)
    deny(done,'release',{id:offer.id})
    deny(close(done),'sign',{id:offer.id})
    s=close(done)
  }
})

test('Milestones are opt-in, guarded by revision, and single-use across reloads',()=>{
  for(let k=0;k<E.missions.length;k++) deny(E.blank(),'claim',{k})
  const s=simulate(1)
  const a=run(s,'claim',{k:0})
  assert.equal(a.cash,s.cash+800)
  assert.equal(a.career.ledger[0].amount,800)
  deny(copy(a),'claim',{k:0})
  deny(a,'claim',{k:1})
  deny(a,'borrow',{rev:s.revision})
  const b=run(a,'read')
  assert.equal(b.career.read,1)
  assert.equal(b.cash,a.cash)
})

test('Research dependencies, points, unlocks and in-flight snapshots',()=>{
  deny(E.blank(),'research',{k:0})
  for (let k=3;k<6;k++) deny(E.blank(),'start',{k})
  const early=learn(simulate(1),0)
  assert.equal(E.rp(early),0)
  deny(early,'research',{k:1})
  const rich=simulate(12)
  for(const k of [1,3,5,6]) deny(rich,'research',{k})
  let s=start(rich,0)
  const old=copy(s.project)
  const oldOutcome=release(s).log[0]
  for (const k of [0,1,2,3,4,5,6]) {
    if(k===5) deny(s,'research',{k:6})
    s=learn(s,k)
    deny(s,'research',{k})
    assert.deepEqual(s.project,old)
  }
  assert.deepEqual(release(s).log[0],oldOutcome)
  assert.equal(E.rp(s),0)
  const closed=finish(s)
  assert.equal(E.rp(closed),1)
  const preview=E.forecast(closed,0,epoch)
  assert.equal(duration(preview),16000)
  const upgraded=E.estimate(closed,preview)
  const untrained=E.estimate(closed,{...preview,tech:[]})
  assert.equal(upgraded.rating,untrained.rating+3)
  assert(upgraded.units>untrained.units)
  for(let k=0;k<6;k++){
    const game=start(closed,k,{platform:2,scope:2,campaign:2})
    assert.equal(game.project.cost,E.ideas[k].cost+1400+4600+1200)
    assert(E.valid(finish(game)))
  }
})

test('Debt, early payoff, low-cash installments and the 1,000 reserve',()=>{
  deny(E.blank(),'borrow')
  const s=simulate(1)
  deny(s,'pay')
  const loan=run(s,'borrow')
  assert.equal(loan.cash,s.cash+5000)
  assert.equal(loan.career.debt,5600)
  deny(loan,'borrow')
  const paid=run(loan,'pay')
  assert.equal(paid.cash,s.cash-600)
  assert.equal(paid.career.debt,0)
  deny(paid,'pay')
  let a=copy(loan)
  for(let i=1;i<=4;i++){
    const game=start(a,E.hot(a))
    a=finish(game)
    assert.equal(a.career.debt,5600-i*1400)
    assert.equal(a.log[0].paid,1400)
    assert.equal(a.cash,game.cash+a.log[0].gross-1400)
  }
  assert.equal(run(a,'borrow').career.debt,5600)

  // A migrated one-game save without a ledger can start with just enough
  // for the cheapest title. Servicing debt may only take its surplus.
  const scarce=E.upgrade({...legacy,cash:1000,project:null,slots:[null,null,null]})
  const small=start(scarce,0)
  const next=finish(small)
  assert(next.cash>=1000)
  const financed=run(scarce,'borrow')
  deny(financed,'pay')
  const gear=run(financed,'place',{k:2,cost:0,slot:0})
  const cabinet=run(gear,'place',{k:0,cost:2200,slot:1})
  const office=run(cabinet,'place',{k:1,cost:1800,slot:2})
  const low=finish(start(office,0))
  assert.equal(low.cash,1000)
  assert(low.log[0].paid>0&&low.log[0].paid<1400)
  assert.equal(low.career.debt,5600-low.log[0].paid)
  assert.equal(start(low,0).cash,0)
})

test('Studio growth gates, decor, hiring, theme changes and ongoing projects',()=>{
  let s=simulate(2)
  deny(s,'expand',{k:1})
  deny(s,'recruit',{k:1})
  deny(s,'decorate',{k:1})
  deny(s,'theme',{k:3})
  const changed=run(s,'theme',{k:2})
  assert.equal(changed.career.theme,2)
  assert.equal(changed.cash,s.cash)
  const ada=run(changed,'hire')
  deny(ada,'recruit',{k:0})
  deny(ada,'recruit',{k:1})
  deny(ada,'expand',{k:2})
  const game=start(ada,E.hot(ada))
  const decorated=run(game,'decorate',{k:0})
  assert.deepEqual(decorated.project,game.project)
  assert.equal(decorated.cash,game.cash-1600)
  assert.deepEqual(release(decorated).log,release(game).log)
  deny(decorated,'decorate',{k:0})
  s=finish(decorated)
  const next=run(s,'expand',{k:1})
  assert.equal(next.cash,s.cash-4500)
  assert.equal(next.career.expansion,1)
  deny(next,'expand',{k:1})
  deny(next,'expand',{k:2})
  deny(next,'decorate',{k:2})
  deny(next,'recruit',{k:2})
  deny(start(next,0),'recruit',{k:1})
  const mert=run(next,'recruit',{k:1})
  assert.equal(mert.team,3)
  assert.equal(mert.cash,next.cash-3500)
  assert.equal(E.seconds(mert,0),16)
  const preview=E.forecast(mert,0,epoch)
  assert(E.estimate(mert,preview).fans>E.estimate(mert,{...preview,decor:[]}).fans)
})

test('Invalid indices, duplicate ownership, negative balances and corrupt career data',()=>{
  const s=simulate(6)
  for(const type of ['expand','recruit','decorate','research','claim','theme']){
    for(const k of [-1,0.2,9,'0',null,NaN]) deny(s,type,{k})
  }
  for(const bad of [{tech:[0,0]}, {tech:[3]}, {tech:[0,1,2,3,4]}, {decor:[2]},
    {decor:[0,0]}, {theme:-1}, {claims:[1,1]}, {expansion:3}, {studio:1},
    {ledger:[null]}, {contract:1}, {read:7}, {won:7}, {debt:-1}, {debt:5601}]){
    const save={...s,career:{...s.career,...bad}}
    assert.equal(E.valid(save),false,JSON.stringify(bad))
    assert.throws(()=>E.upgrade(save))
  }
  const draft=start(s,2)
  for(const bad of [{plan:{platform:9,scope:0,campaign:1}}, {crew:4}, {choice:3}, {cost:-1},
    {title:'<em>'}, {tech:[0,0]}, {gear:[2]}, {decor:[9]}]) {
    assert.equal(E.valid({...draft,project:{...draft.project,...bad}}),false)
  }
})

test('All 162 genre × platform × scope × campaign plans settle without leaving the studio insolvent',()=>{
  let s=simulate(12)
  for(const k of [0,1,2,3,4,5,6]) s=learn(s,k)
  let settled=0, losses=0
  for(let k=0;k<6;k++) for(let platform=0;platform<3;platform++)
    for(let scope=0;scope<3;scope++) for(let campaign=0;campaign<3;campaign++){
      const plan={platform,scope,campaign}
      const p=E.forecast(s,k,currentTime(s),plan)
      const preview=E.estimate(s,p)
      // Invest every dollar with outstanding debt, the most constrained case.
      const tight={...s,cash:p.cost,career:{...s.career,debt:5600,ledger:[]}}
      const game=start(tight,k,plan)
      assert.deepEqual(game.project,p)
      assert.equal(game.cash,0)
      const done=finish(game)
      assert.equal(done.log[0].units,preview.units)
      assert.equal(done.cash,preview.gross-Math.min(1400,preview.gross-1000))
      assert(done.cash>=1000)
      assert.doesNotThrow(()=>start(done,0))
      if(preview.gross<p.cost) losses++
      settled++
    }
  assert.equal(settled,162)
  assert(losses>0 && losses<settled, 'Plans should allow both profits and losses')
  console.log('Base forecasts at 12 releases:',settled-losses,'nonnegative,',losses,'losses')
})

test('40 consecutive launches from starter funds with every objective collected and all upgrades financed',()=>{
  let s=E.blank()
  const order=[0,2,4,3,5,6,1]
  const published=new Set()
  for(let i=0;i<40;i++){
    if(i===1) s=run(s,'borrow')
    for(let j=0;j<E.missions.length;j++){
      const [,value,goal,award]=E.missions[j]
      if(value(s)<goal||s.career.claims.includes(j))continue
      const before=s.cash
      s=run(s,'claim',{k:j})
      assert.equal(s.cash,before+award)
      deny(s,'claim',{k:j})
    }
    const nextTech=order.find(k=>!s.career.tech.includes(k))
    if(nextTech!==undefined&&E.rp(s)>=E.tech[nextTech].cost)s=learn(s,nextTech)
    if(i===1)s=run(s,'place',{k:0,cost:0,slot:0})
    for(const k of [1,2]){
      if(i>1&&!s.slots.includes(k)&&s.cash>=E.gear[k].price+6200)
        s=run(s,'place',{k,cost:E.price(s,k),slot:k})
    }
    const floor=s.career.expansion+1
    if(floor<=2&&i>=E.offices[floor].need&&s.cash>=E.offices[floor].cost+6200)
      s=run(s,'expand',{k:floor})
    const hire=s.team-1
    if(i>=2&&hire<3&&hire<=s.career.expansion&&s.cash>=E.staff[hire].cost+6200)
      s=run(s,'recruit',{k:hire})
    for(let k=0;k<=s.career.expansion;k++)
      if(!s.career.decor.includes(k)&&s.cash>=E.decor[k].price+6200)s=run(s,'decorate',{k})

    if(i>0)s=sign(s)
    let k=E.hot(s)
    if(i>=12) k=i%6
    const plan=E.basic()
    if(s.cash>14500&&s.career.tech.includes(6)){
      plan.scope=2
      plan.platform=[1,3,4].includes(k)?2:1
      plan.campaign=1
    }
    if(s.cash<E.ideas[k].cost)k=0
    const game=start(s,k,plan)
    published.add(k)
    let work=game
    if(s.team>1||E.offer(s)?.kind===1) work=run(work,'diary',{id:i+1})
    if(s.team>1||!work.project.diary) work=fix(fix(fix(work)))
    const receipt=release(copy(work))
    const r=receipt.log[0]
    assert.equal(receipt.cash,game.cash+r.gross+r.reward-r.paid)
    assert.equal(receipt.receipt,i+1)
    s=close(copy(receipt))
    assert.equal(E.total(s),i+1)
    assert(s.cash>=1000)
    assert(E.rp(s)>=0)
  }
  assert.equal(published.size,6)
  assert.equal(s.career.expansion,2)
  assert.equal(s.career.tech.length,7)
  assert.equal(s.career.decor.length,3)
  assert.equal(s.team,4)
  assert.equal(s.career.claims.length,E.missions.length)
  assert.equal(s.career.debt,0)
  assert.equal(s.career.ledger.length,60)
  assert.equal(s.log.length,30)
  assert.equal(s.log[29].id,11)
  assert.equal(E.rank(s),21)
  console.log('40 releases:',s.cash,'cash,',s.fans,'fans,',s.career.won,'completed deals')
})

test('Three festival tiers, exact ties, prizes and cooldowns',()=>{
  for(const [k,t] of E.circuits.entries()){
    let s=simulate(t.need-1)
    deny(s,'enter',{k,id:t.need-1})
    const next=start(s, E.hot(s))
    deny(next,'enter',{k,id:t.need-1})
    s=release(next)
    const r=s.log[0]
    const [rating,units,fans]=t.goals
    Object.assign(r,{rating,units,gross:units*4,fans})
    const funded={...s,cash:t.cost+1000,career:{...s.career,ledger:[]}}
    const award=E.contest(r,k)
    assert.equal(award.place,1)
    assert.equal(award.score,100)
    deny({...funded,cash:t.cost+999},'enter',{k,id:t.need})
    const result=run(funded,'enter',{k,id:t.need})
    assert.equal(result.cash,1000)
    assert.deepEqual(result.career.trophies,[k])
    assert.equal(result.fans,s.fans+t.prize)
    assert.equal(result.log[0].festival,k)
    for(let i=0;i<=k;i++)deny(result,'enter',{k:i,id:t.need})
    assert.doesNotThrow(()=>start(close(result),0))
  }
})
test('Corrupt plans cannot bypass unlocks or purchase fees',()=>{
  const draft=start(E.blank(),0)
  for(const bad of [{cost:1},{cost:1200},{tech:[5]},{decor:[2]},
    {plan:{platform:2,scope:0,campaign:0},cost:2400}]){
    assert.equal(E.valid({...draft,project:{...draft.project,...bad}}),false)
  }
})
console.log(passed+' career test groups passed.')
