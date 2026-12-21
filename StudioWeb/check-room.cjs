'use strict';
// Run node check-room.cjs [index.html] with jsdom 26 installed.
// A deterministic clock drives real page handlers. No game internals are called.
const fs = require('node:fs');
const path = require('node:path');
const assert = require('node:assert/strict');
const { JSDOM, VirtualConsole } = require('jsdom');
const target = process.argv[2] ? path.resolve(process.argv[2]) : path.resolve(__dirname, 'index.html');
const key = 'mighthawk.if02b.room.v1';
const other = 'if.mighthawk.preview.v1';
const original = '{"prior":"preserve"}';
const html = fs.readFileSync(target, 'utf8');
let timer,win,wall=1800000000000,elapsed=0;
const errors=[];
function load(save=null){
  elapsed=0;
  timer=null;
  const vc=new VirtualConsole();
  for (const ev of ['error','jsdomError','warn']) vc.on(ev,(...args)=>errors.push(args.map(String).join(' ')));
  const dom=new JSDOM(html,{
    runScripts:'dangerously', url:'https://local.example/studio.html', virtualConsole:vc,
    beforeParse(w){
      w.Date.now=()=>wall;
      w.performance.now=()=>elapsed;
      w.setInterval=fn=>{timer=fn;return 10};
      w.localStorage.setItem(other,original);
      if(save!=null)w.localStorage.setItem(key,save);
    }
  });
  win=dom.window;
  assert.deepEqual(errors,[]);
  assert.equal(typeof timer,'function');
}
function check(){
  assert.deepEqual(errors,[]);
  assert.equal(win.localStorage.getItem(other),original);
}
function close(){
  win.dispatchEvent(new win.Event('pagehide'));
  const save=win.localStorage.getItem(key);
  check();win.close();return save;
}
function reopen(delay=0){const save=close();wall+=delay;load(save)}
function tick(ms){wall+=ms;elapsed+=ms;timer();check()}
const get=css=>win.document.querySelector(css);
function find(css){const b=get(css);assert.ok(b,'Missing '+css+' / panel '+get('#paper').textContent);return b}
const all=css=>Array.from(win.document.querySelectorAll(css));
const state=()=>JSON.parse(win.localStorage.getItem(key));
const text=()=>find('#paper').textContent;
function click(css){
  const b=find(css);assert(!b.disabled && !b.hidden, 'Unavailable '+css);
  b.click();check();return b;
}
const act=(a,parent='#paper')=>click(parent+' [data-act="'+a+'"]');
const page=k=>click('nav [data-page="'+k+'"]');
const cash=()=>Number(find('#stats .stat strong').textContent.replace(/\D/g,''));
const ok=msg=>console.log('PASS',msg);
function release(){
  const before=state(), id=before.project.id, button=act('release');
  assert.equal(state().receipt,id);
  assert.equal(state().log[0].id,id);
  assert.equal(state().project,null);
  assert.equal(cash(),before.cash+state().log[0].gross);
  assert.equal(get('[data-act=release]'),null);
  const done=state();
  button.click();check();
  assert.deepEqual(state(),done);
}
if (require.main === module) try {
  load();
  assert.equal(cash(),12500);
  assert.equal(all('[data-act^=pick-]').length,3);
  page('gear');assert(find('#paper [data-act=buy-0]').disabled);
  page('team');assert(find('[data-act=hire]').disabled);
  page('log');assert.equal(all('.archive').length,0);
  page('desk');
  act('pick-1');assert.match(text(),/9\.700/);
  assert.equal(cash(),12500);
  act('pick-2');assert.equal(find('[data-act=pick-2]').getAttribute('aria-pressed'),'true');
  assert.match(text(),/10\.600/);
  act('start');
  assert.equal(state().project.k,2);assert.equal(cash(),10600);
  assert.equal(get('[data-act=release]'),null);
  act('focus');act('unfocus');act('focus');act('miss');
  assert.equal(state().project.test,0);
  for(let n=1;n<=3;n++){
    const bug=act('bug');
    assert.equal(state().project.test,n);
    bug.click();check();assert.equal(state().project.test,n);
    tick(300);
  }
  assert(!get('[data-act=bug]')&&!get('[data-act=diary]'));
  assert.match(text(),/0,9/);
  ok('Three selections, one budget, three bug fixes, solo focus lock');
  tick(21100-1);
  assert(!get('[data-act=release]'));
  tick(1);assert(find('[data-act=release]'));
  assert.equal(cash(),10600);
  reopen(-5000);assert(find('[data-act=release]'));
  assert.equal(state().log.length,0);
  release();assert.equal(state().log[0].rating,82);
  const receipt=state();
  page('log');assert.equal(all('.archive').length,1);
  page('desk');reopen(10000);
  assert.deepEqual(state(),receipt);
  assert.equal(find('.metrics b').textContent,'8,2 / 10');
  ok('Exact finish, earlier clock on reopen, manual release, single receipt and payout');
  act('continue');
  act('buy-2');
  assert.equal(all('.spot').length,3);act('cancel');
  assert.deepEqual(state().slots,[null,null,null]);
  act('buy-0');act('slot-1','#props');
  assert.equal(cash(),receipt.cash);
  assert.deepEqual(state().slots,[null,0,null]);
  assert.equal(all('#props .prop').length,1);
  assert.match(text(),/Kabin \+0,5/);
  reopen();
  assert.equal(all('#props .prop').length,1);
  assert.equal(cash(),receipt.cash);
  ok('Free equipment, cancellation, placement from the room, saved preview');
  act('pick-0');act('start');act('diary');
  assert(state().project.diary);
  assert(!get('[data-act=focus]'));
  const active=state().project, reserve=cash();
  assert.deepEqual(active.gear,[0]);
  page('gear');act('buy-1');
  assert(find('#paper [data-act=slot-1]').disabled);
  assert.match(text(),/1\.800/);assert.equal(cash(),reserve);
  act('cancel');assert.equal(cash(),reserve);
  act('buy-1');act('slot-0');
  assert.deepEqual(state().slots,[1,0,null]);
  assert.equal(cash(),reserve-1800);
  act('buy-1','#props');act('slot-1','#props');
  assert.deepEqual(state().slots,[0,1,null]);
  assert.equal(cash(),reserve-1800);
  assert.deepEqual(state().project,active);
  ok('Diary, paid placement, occupied slot guard and free swap, in-flight bonuses frozen');
  tick(4500);reopen(20000);
  assert.equal(cash(),reserve-1800);assert.equal(state().log.length,1);
  assert.equal(state().receipt,null);assert(find('[data-act=release]'));
  release();
  assert.equal(state().log[0].rating,73);
  assert.equal(state().log[0].fans,81);
  assert.match(text(),/Kabin \+0,5/);assert.doesNotMatch(text(),/Kamera \+/);
  const afterSecond=cash();
  page('log');assert.equal(all('.archive').length,2);
  assert.match(all('.archive')[0].textContent,/Bulut/);
  assert.match(all('.archive')[1].textContent,/Yörünge/);
  page('desk');act('continue');
  assert.match(text(),/Kamera \+/);
  assert.equal(cash(),afterSecond);
  ok('Closed tab waits, second release has only old gear, archive order and next forecast');
  page('team');act('hire');
  assert.equal(cash(),afterSecond-2300);assert.equal(state().team,2);assert(!get('[data-act=hire]'));
  page('gear');act('buy-2');act('slot-2');
  assert.deepEqual(state().slots,[0,1,2]);
  assert.equal(all('#props .prop').length,3);
  act('pick-1');
  assert.match(text(),/Sunucu −6 sn/);
  act('start');act('diary');act('focus');act('bug');
  assert.equal(state().project.test,1);assert.equal(state().project.diary,true);
  assert.equal(state().project.end-state().project.start,19000);
  tick(19000);release();
  assert.match(text(),/Kamera \+56 hayran/);
  assert.match(text(),/Kabin \+0,5/);
  assert.match(text(),/Sunucu −6 sn/);
  assert.equal(state().log[0].fans,217);
  const saved=state();
  reopen(86400000);assert.deepEqual(state(),saved);
  click('#help');
  assert.equal(all('#paper a').length, 0);
  assert(!html.includes('sprint.html'));
  assert(!html.includes('.zip'));
  act('home');
  assert.deepEqual(state(),saved);
  ok('Hire, two contributions, all three gear effects, repeated 24h reopen, help');
  close();load();
  act('pick-0');act('start');
  const before=state();reopen(3600000);
  assert.equal(state().log.length,0);assert.equal(state().cash,before.cash);
  release();act('skip');assert(find('[data-act=reward]'));
  assert(!find('#gift').hidden);click('#gift');act('buy-2');act('slot-2');
  assert.equal(state().slots[2],2);assert(find('#gift').hidden);
  const fresh=state();close();load(JSON.stringify(fresh));
  assert.equal(all('#props .prop').length,1);
  close();
  ok('Hands-off development, skipped reward reclaim and gear persistence');
  load('{broken');
  assert.match(find('#message').textContent,/Kayıt/);
  act('start');tick(60000);act('release');
  assert.equal(close(),'{broken');
  ok('Unreadable local progress remains untouched, session can still play');
  assert.deepEqual(errors,[]);
  console.log('All checks passed. No jsdom warnings or errors.');
} finally {win?.close()}

module.exports={load,check,close,reopen,tick,get,find,all,state,text,click,act,page,cash,ok}
