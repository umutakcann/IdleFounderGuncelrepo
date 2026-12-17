// Run with the published wwwroot as argument. Uses the actual trimmed WebAssembly module.
import assert from 'node:assert/strict'
import path from 'node:path'
import {pathToFileURL} from 'node:url'
const {dotnet}=await import(pathToFileURL(path.resolve(process.argv[2], '_framework/dotnet.js')))
const runtime=await dotnet.create()
const bridge=(await runtime.getAssemblyExports(runtime.getConfig().mainAssemblyName)).Bridge
const execute=(command,arg='',genre='',topic='',platform='',size='',budget=0)=>JSON.parse(bridge.Run(command,arg,genre,topic,platform,size,budget))
const plan=['Lale & Co','sim','farm','pc','s',3500]
const actions=[['new'],['read','m3'],['buy','plant'],['hire','mert'],['start',...plan],['advance'],['advance'],['publish'],['start','Lunar Garden','puzzle','space','pcm','m',2500],['advance'],['advance'],['publish']]
let s=execute('new')
assert.equal(s.cash,12500);assert.equal(s.unread,2)
assert.equal(execute('plan',...plan).estimate.length,2)
assert.ok(execute('start',...plan.slice(0,-1),1100).error)
for(let a of actions){
 s=execute(...a);assert.equal(s.error,'');assert.equal(s.cash,s.ledger.reduce((n,r)=>n+Number(r[2]),0))
 if(a[0]==='start')assert.ok(execute(...a).error)
 if(a[0]==='publish'){assert.equal(s.title,s.result[0]);assert.ok(execute(...a).error);console.log(s.title,s.cash,s.games)}
}
assert.equal(s.games,2);assert.equal(s.team,4);assert.equal(s.unread,3)
let last=actions.reduce((prev,a)=>execute(...a),null)
assert.deepEqual(last,s)
assert.equal(execute('sample').title,'Pixel Valley')
console.log('PASS · WebAssembly · 2 launches, duplicate actions, budget, hire, purchase, inbox, ledger, replay, sample')
process.exit(0)
