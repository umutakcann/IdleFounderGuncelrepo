// UI-INT 01 kontrolü. Kullanım: node denge.mjs <wwwroot> [sonuclar.csv]
import assert from 'node:assert/strict'
import fs from 'node:fs'
import path from 'node:path'
import {pathToFileURL} from 'node:url'
const {dotnet}=await import(pathToFileURL(path.resolve(process.argv[2], '_framework/dotnet.js')))
const runtime=await dotnet.create()
const bridge=(await runtime.getAssemblyExports(runtime.getConfig().mainAssemblyName)).Bridge
const run=(cmd,a='',g='',t='',p='',z='',b=0)=>JSON.parse(bridge.Run(cmd,a,g,t,p,z,b))
function ok(...a){const s=run(...a);assert.equal(s.error,'');return s}
const start=ok('new')
const opts=key=>start[key].map(x=>x.split('|')).filter(a=>!a[2]).map(a=>a[0])
const rows=[]
let samePlatform=0,betterMedium=0,matched=0
for(const g of opts('genres'))for(const t of opts('topics'))for(let b=start.min;b<=start.max;b+=start.step){
 let small=[]
 for(const z of opts('sizes')){
  const group=[]
  for(const p of opts('platforms')){
   const a=ok('new')
   const plan=['IF',g,t,p,z,b]
   const {estimate}=ok('plan',...plan)
   const begun=ok('start',...plan)
   assert.equal(begun.cash,a.cash-b)
   ok('advance');ok('advance')
   const w=ok('publish')
   assert.equal(w.cash,a.cash-b+w.revenue)
   assert.equal(w.games,1)
   const row={genre:g,topic:t,budget:b,size:z,platform:p,duration:estimate[0],review:w.best,units:w.revenue/4,revenue:w.revenue,net:w.cash-a.cash,newFans:w.fans-a.fans,repGain:w.rep-a.rep}
   group.push(row);rows.push(row)
  }
  if(new Set(group.map(r=>[r.revenue,r.review,r.newFans,r.repGain].join('|'))).size===1)samePlatform++
  if(z==='s')small=group
  if(z==='m')for(const r of group){matched++; if(r.net>small.find(x=>x.platform===r.platform).net)betterMedium++}
 }
}
assert.equal(rows.length,684)
const keys=Object.keys(rows[0])
if(process.argv[3])fs.writeFileSync(process.argv[3],[keys.join(','),...rows.map(r=>keys.map(k=>r[k]).join(','))].join('\r\n')+'\r\n',{flag:'wx'})
console.log(JSON.stringify({cases:rows.length,samePlatform,groups:rows.length/3,betterMedium,matched,positive:rows.filter(r=>r.net>0).length,min:Math.min(...rows.map(r=>r.net)),max:Math.max(...rows.map(r=>r.net)),sample:rows.filter(r=>r.genre==='sim'&&r.budget===5500&&r.platform==='pc'&&r.topic!=='space')},null,2))
ok('new');ok('buy','pro-station')
const w=ok('hire','ayse')
const blocked=run('start','IF','sim','farm','pc','s',start.min)
console.log('Cash',w.cash,'min',w.min,'error',blocked.error)
assert.equal(w.cash,500);assert.ok(blocked.error);assert.equal(w.games,0);assert.equal(w.cash,blocked.cash)
process.exit(0)
