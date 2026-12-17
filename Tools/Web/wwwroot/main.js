const $=s=>document.querySelector(s), main=$('#game'),app=$('#app'),modal=$('#modal')
let api,s,win='',category='Desks',openMail='',events=[],low=false,reduce=false,toastTimer,hasSave=false
const slot='if.mighthawk.preview.v1', prefs='if.mighthawk.prefs.v1'
const esc=t=>String(t??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]))
const fmt=n=>Number(n).toLocaleString('en-US'), money=n=>(n<0?'−':'')+'$'+fmt(Math.abs(n))
const paths={
 ide:'M8 6 2 12l6 6m8-12 6 6-6 6M14 3l-4 18',
 talent:'M15 21v-2a5 5 0 0 0-5-5H7a5 5 0 0 0-5 5v2M8.5 3a4 4 0 1 0 0 8 4 4 0 1 0 0-8M16 3a4 4 0 0 1 0 8m2 4q4 1 4 6',
 office:'M5 12V6q0-3 3-3h8q3 0 3 3v6M6 14h12v-1a2 2 0 1 1 4 0v4q0 2-2 2H4q-2 0-2-2v-4a2 2 0 1 1 4 0zM6 19v2m12-2v2',
 shop:'M3 4h2l3 12h11l3-9H6M10 20a1 1 0 1 0 0 .1m9-.1a1 1 0 1 0 0 .1',
 research:'M9 3h6m-5 0v6L3.5 19q-.6 2 2 2h13q2.6 0 2-2L14 9V3M7 14h10',
 bank:'M2 9 12 3l10 6H2zm3 3v6m5-6v6m4-6v6m5-6v6M2 21h20',
 inbox:'M4 5h16q2 0 2 2v10q0 2-2 2H4q-2 0-2-2V7q0-2 2-2zm-1 2 9 7 9-7',
 company:'M3 21h18m-16 0V3h10v18m0-12h5v12M8 7h.1m3.8 0h.1M8 11h.1m3.8 0h.1M8 15h.1m3.8 0h.1',
 cash:'M2 5h20v14H2zM12 9a3 3 0 1 0 .1 0M6 12h.1M18 12h.1',
 rep:'m12 2 3.1 6.4 7 1-5 5 1.2 7-6.3-3.3-6.3 3.3 1.2-7-5-5 7-1z',
 fans:'M12 21 3.4 12a5.8 5.8 0 0 1 8.6-8 5.8 5.8 0 0 1 8.6 8z',
 settings:'m10 2-.6 2.6-2.3 1.3-2.5-.7-2 3.6L4.4 11v2l-1.8 2.2 2 3.6 2.5-.7 2.3 1.3L10 22h4l.6-2.6 2.3-1.3 2.5.7 2-3.6-1.8-2.2v-2l1.8-2.2-2-3.6-2.5.7-2.3-1.3L14 2zM12 8.5a3.5 3.5 0 1 0 .01 0',
 goals:'M12 3a9 9 0 1 0 9 9M12 7a5 5 0 1 0 5 5m-5 0 9-9m-4 1v3h3',
 complete:'M21 12a9 9 0 1 1-18 0 9 9 0 0 1 18 0zM8 12l3 3 5-6',
 ring:'M21 12a9 9 0 1 1-18 0 9 9 0 0 1 18 0z',
 plus:'M4 12h16M12 4v16',close:'m5 5 14 14M19 5 5 19',lock:'M5 10h14v11H5zM8 10V7a4 4 0 0 1 8 0v3',
 rocket:'M8 15 4 11l4-3h3m-2 8 5 4 2-4v-3M7 13C11 4 17 2 22 2c0 5-3 12-11 15zM6 17l-3 4 4-2M16 7a1 1 0 1 0 .1 0',
}
const names={ide:'Studio IDE',talent:'Talent',office:'Office',shop:'Shop',research:'Research',bank:'Bank',inbox:'Inbox',company:'Company'}
const tones=['#927fff,#5133cc','#45b8fd,#216ac5','#ffa950,#bf5734','#46d1a3,#128364','#ac8cff,#6f51a3','#39b7c8,#205d9f','#ff8c87,#ce3d61','#8295fa,#4657bb']
const icon=k=>`<svg aria-hidden="true" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.9" stroke-linecap="round" stroke-linejoin="round"><path d="${paths[k]}"/></svg>`
const appicon=k=>{let [a,b]=(tones[Object.keys(names).indexOf(k)]||tones[0]).split(',');return `<span class="appicon" style="--tone:${a};--dark:${b}">${icon(k)}</span>`}
const btn=(label,act,kind='primary',extra='')=>`<button class="btn ${kind}" data-act="${act}" ${extra}>${label}</button>`
const track=p=>`<span class="track"><i style="width:${Math.min(100,p)}%"></i></span>`
const row=(k,v,cl='')=>`<div class="line entry"><span>${k}</span><b class="${cl}">${v}</b></div>`
function notice(t){const n=$('#status');n.textContent=t;n.hidden=false;clearTimeout(toastTimer);toastTimer=setTimeout(()=>n.hidden=true,3000)}
function read(key,fallback){try{return JSON.parse(localStorage.getItem(key))??fallback}catch{return fallback}}
function write(key,value){try{localStorage.setItem(key,JSON.stringify(value));return true}catch{notice('Browser storage unavailable. Progress lasts until you close this tab.');return false}}
function invoke([cmd,a='',g='',t='',p='',z='',b=0]){return JSON.parse(api.Run(cmd,a,g,t,p,z,b))}
function act(...args){
 const next=invoke(args)
 if(next.error){notice(next.error);return false}
 s=next
 if(args[0]==='new'||args[0]==='sample')events=[]
 events.push(args);hasSave=true;write(slot,events);hud()
 return true
}
function restore(){
 s=invoke(['new'])
 const old=read(slot,[])
 if(!Array.isArray(old)||!old.length)return
 try{
  if(old.length>2000)throw Error()
  for(let a of old){
   if(!Array.isArray(a)||!['new','sample','read','buy','hire','start','advance','publish'].includes(a[0]))throw Error()
   const n=invoke(a);if(n.error)throw Error();s=n
  }
  hasSave=true;events=old
 }catch{s=invoke(['new']);notice('Preview save could not be read. A new session is ready.')}
}
function hud(){
 const chip=(glyph,title,value,color)=>`<div class="currency" title="${title}" aria-label="${title} ${value}"><span style="color:${color}">${icon(glyph)}</span><div><small>${title}</small><b>${value}</b></div></div>`
 $('#top').innerHTML=`<button class="brand glass" data-act="menu" aria-label="Indie Founder main menu"><img src="hawk.svg" alt=""><div><h2>Indie Founder</h2><small>${esc(s.studio)}</small><div class="xp">Lv. ${s.level} ${track(81.7)} XP</div></div></button><div class="resources"><div class="strip glass">${chip('cash','Cash',money(s.cash),'#71edb5')}${chip('rep','Reputation',s.rep,'#ffce60')}${chip('fans','Fans',fmt(s.fans),'#ff91ad')}${chip('talent','Team',s.team+'/'+s.cap,'#bba6ff')}</div><button data-act="settings" aria-label="Settings" class="iconBtn glass">${icon('settings')}</button></div>`
 let goal=(label,n,max)=>`<div class="goal ${n>=max?'done':''}"><div class="line">${icon(n>=max?'complete':'ring')} ${label}<b>${fmt(Math.min(n,max))}/${fmt(max)}</b></div>${max>1?track(100*n/max):''}</div>`
 const active=!['None','Released'].includes(s.phase),ready=s.phase==='ReadyToPublish'
 $('#rail').innerHTML=`<div class="goals glass"><h3>${icon('goals')} Main goals</h3>${goal('Publish your first game',s.games,1)}${goal('Reach 20K fans',s.fans,20000)}${goal('Hire a teammate',s.team-3,1)}</div>
 <div class="project glass"><span class="tag">${icon(active?'ide':'rocket')} ${active?'Active project':s.games?'Next project':'Studio mentor'}</span>
 ${active?`<h2>${esc(s.title)}</h2><p>${esc(s.details)}</p>${track(s.percent)}<div class="line"><small>${ready?'Ready to publish':s.phase}</small><b>${s.percent}%</b></div>${btn(ready?icon('rocket')+' Publish':'Continue',ready?'publish':'advance','primary full')}`:
 `<h2>${s.games?'What’s next?':'Your first game'}</h2><p>${s.cash<s.min?'You need $1,000 to start. Open the studio menu for a fresh demo.':s.games?'Read your latest review in Inbox or plan another release.':'Plan a game in Studio IDE. Check Inbox for a market tip before you start.'}</p>${btn(s.cash<s.min?'Studio menu':icon('plus')+' New game',s.cash<s.min?'menu':'open:ide','primary full')}`}</div>`
 $('nav').innerHTML=Object.entries(names).map(([k,v])=>`<button class="tile" data-act="open:${k}" aria-pressed="${win===k}" aria-label="${v}${k==='research'?', preview only':''}">${appicon(k)}${v}${k==='inbox'&&s.unread?`<span class="badge">${s.unread}</span>`:k==='research'?`<span class="badge locked">${icon('lock')}</span>`:''}</button>`).join('')
}
function frame(k,html){
 app.hidden=false;app.innerHTML=`<div class="line bar"><div class="group">${appicon(k)}<h2>${names[k]||'Settings'}</h2></div><button class="iconBtn" data-act="close" aria-label="Close">${icon('close')}</button></div><div class="scroll">${html}</div>`
 app.querySelector('[data-act="close"]').focus({preventScroll:true})
}
function closeWin(){
 const prev=win;win='';app.hidden=true;app.replaceChildren();hud()
 document.querySelector('[data-act="'+(prev==='settings'?prev:'open:'+prev)+'"]')?.focus({preventScroll:true})
}
function openWin(k){
 win=k;hud()
 if(k==='ide')return planner()
 if(k==='settings')return frame(k,`<div class="stack"><label class="cell line" style="flex-direction:row">Low graphics<input type="checkbox" id="low" ${low?'checked':''}></label><label class="cell line" style="flex-direction:row">Reduced motion<input type="checkbox" id="reduce" ${reduce?'checked':''}></label><p>Founder OS · Web demo<br>Progress is stored in this browser. Your Unity saves stay separate.</p>${btn('Main menu','menu','')}</div>`)
 if(k==='research')return frame(k,`<div class="stack"><div class="tag">${icon('lock')} Design preview</div><h2>Technology tree</h2><p>Research is locked in this demo. These proposed upgrades show how a branch could work.</p>${['Developer tools','Automated testing','Cross-platform builds'].map((v,i)=>`<div class="cell group">${icon('lock')}<div><strong>${v}</strong><small>${['Starting node','Requires Developer tools','Requires Automated testing'][i]}</small></div></div>`).join('')}</div>`)
 if(k==='talent')return frame(k,`<div class="stack"><div class="line"><h3>Candidates</h3><b>Team ${s.team}/${s.cap}</b></div><div class="grid">${s.talent.map(([id,n,r,skill,cost,sal,reason])=>`<div class="cell"><div class="group"><span class="circle">${esc(n[0])}</span><div><strong>${esc(n)}</strong><small>${esc(r)} · Skill ${skill}</small></div></div><small>Salary ${money(sal)} / month</small>${btn('Hire for '+money(cost),'askhire:'+id,'primary full',reason?'disabled':'')}${reason?`<small>${esc(reason)}</small>`:''}</div>`).join('')}</div><h3>Studio team</h3>${s.staff.map(([n,r])=>row(esc(n),esc(r))).join('')}<small>Demo salaries are shown for comparison. Only the hiring fee is charged.</small></div>`)
 if(k==='bank')return frame(k,`<div class="stack"><div class="line cell"><h3>Cash</h3><b class="good">${money(s.cash)}</b></div><h3>Latest transactions</h3><div>${s.ledger.map(([n,cat,a])=>row(esc(n)+'<small>'+esc(cat)+'</small>',(a>0?'+':'')+money(a),a>0?'good':'accent')).join('')}</div></div>`)
 if(k==='company')return frame(k,`<div class="stack"><div class="group"><img width="58" alt="" src="hawk.svg"><div><h2>${esc(s.studio)}</h2><small>Independent studio · Lv. ${s.level}</small></div></div><div>${row('Games released',s.games)}${row('Best review',s.best?s.best+' / 10':'—')}${row('Lifetime revenue',money(s.revenue))}${row('Cash',money(s.cash))}${row('Reputation',s.rep+' / 100')}${row('Fans',fmt(s.fans))}${row('Team',s.team+' / '+s.cap)}</div></div>`)
 if(k==='inbox')return frame(k,`<div class="stack">${s.inbox.map(([id,n,sender,body,state])=>`<button data-act="read:${id}" aria-expanded="${openMail===id}" class="mail cell ${openMail===id?'active':''}"><div class="line"><strong>${esc(n)}</strong><span class="accent">${state==='new'?'New':''}</span></div><small>${esc(sender)}</small>${openMail===id?`<p>${esc(body)}</p>`:''}</button>`).join('')}</div>`)
 if(k==='office')return frame(k,`<div class="stack"><h3>Office inventory</h3><p>${s.shop.some(x=>x[5]==='owned')?'Your purchased items are listed here.':'No purchases yet. Pick a desk or a chair in Shop.'} Placement and expansion are unavailable in this demo.</p>${s.shop.filter(x=>x[5]==='owned').map(x=>`<div class="cell"><strong>${esc(x[1])}</strong><small>${esc(x[6])}</small></div>`).join('')}${btn('Office Store','open:shop')}</div>`)
 if(k==='shop')return frame(k,`<div class="stack"><div class="line"><h3>Office Store</h3><b>${money(s.cash)}</b></div><div class="pills">${[...new Set(s.shop.map(a=>a[2]))].map(c=>`<button data-act="cat:${c}" class="pill ${category===c?'active':''}">${c}</button>`).join('')}</div><div class="grid">${s.shop.filter(x=>x[2]===category).map(([id,n,cat,cost,tier,reason,bonus])=>`<div class="cell"><div class="line"><strong>${esc(n)}</strong><span class="accent" title="${tier}">${({Basic:'★',Good:'★★',Premium:'★★★'})[tier]}</span></div><small>${esc(bonus)}</small>${btn(reason==='owned'?'Owned':'Buy for '+money(cost),'askbuy:'+id,'primary full',reason?'disabled':'')}${reason&&reason!=='owned'?`<small>${esc(reason)}</small>`:''}</div>`).join('')}</div><small>Dev Speed contributes to the demo review score. Other bonuses are previews.</small></div>`)
}
function planner(){
 if(!['None','Released'].includes(s.phase))return frame('ide',`<div class="stack"><h2>${esc(s.title)}</h2><p>Finish this game before starting another.</p>${btn('Back to project','close')}</div>`)
 const select=(id,label,opts)=>`<label>${label}<select id="${id}">${opts.map(o=>{let [v,n,lock]=o.split('|');return `<option value="${v}" ${lock?'disabled':''}>${esc(n)} ${lock?'· '+lock:''}</option>`}).join('')}</select></label>`
 frame('ide',`<form id="plan" class="stack"><div class="line"><h3>New game</h3><small id="counter">0 / 30</small></div><label>Game name<input autocomplete="off" id="title" required maxlength="30" placeholder="Name your game"></label><div class="grid">${select('genre','Genre',s.genres)}${select('topic','Topic',s.topics)}${select('platform','Platform',s.platforms)}${select('size','Size',s.sizes)}</div><label class="range"><span class="line">Budget <output id="amount"></output></span><input type="range" min="${s.min}" max="${s.max}" step="${s.step}" value="${Math.min(5500,Math.floor(s.cash/s.step)*s.step)}" id="budget"></label><div class="line tips" id="estimate"></div><div class="alert" role="status" id="issue"></div><button type="submit" class="btn primary" id="start">${icon('ide')} Start development</button></form>`)
 $('#plan').oninput=refresh;$('#plan').onsubmit=e=>{e.preventDefault();if(act('start',...draft())){closeWin();notice('Development started. Continue to the next milestone.')}};refresh()
}
function draft(){return [$('#title').value,$('#genre').value,$('#topic').value,$('#platform').value,$('#size').value,+$('#budget').value]}
function refresh(){
 const d=draft(),n=invoke(['plan',...d]);$('#counter').textContent=d[0].length+' / 30';$('#amount').textContent=money(d[5])
 $('#estimate').innerHTML=`<span>Game time ${esc(n.estimate[0])}</span><span>Review ★ ${esc(n.estimate[1])}</span>`
 $('#issue').textContent=n.error;$('#issue').hidden=!n.error;$('#start').disabled=!!n.error
}
function popup(title,content){
 modal.innerHTML=`<div class="stack"><h2 id="caption">${title}</h2>${content}</div>`
 if(!modal.open)modal.showModal()
}
function ask(title,desc,yes,command){popup(title,`<p>${desc}</p><div class="row">${btn('Cancel','dismiss','')}${btn(yes,command)}</div>`)}
function settings(){document.body.classList.toggle('solid',low);document.body.classList.toggle('static',reduce)}
document.addEventListener('change',e=>{if(e.target.matches('#low,#reduce')){low=$('#low').checked;reduce=$('#reduce').checked;write(prefs,[low,reduce]);settings()}})
document.addEventListener('keydown',e=>{if(e.key==='Escape'&&!modal.open&&win)closeWin()})
document.addEventListener('click',e=>{
 const target=e.target.closest('[data-act]');if(!target)return
 const [cmd,id]=target.dataset.act.split(':')
 switch(cmd){
 case 'menu':
  if(win)closeWin()
  return popup('Indie Founder',`<img alt="" src="hawk.svg"><p>Mighthawk Studios · Founder OS demo</p>${btn('Continue · Lv. '+s.level+' · '+money(s.cash),'dismiss','')}${btn('+ New company','new')}${!hasSave?btn('Try Pixel Valley','sample',''):''}${btn('Settings','settings','')}<small>This preview uses your browser’s local storage.</small>`)
 case 'new':if(hasSave)return ask('New company?','This replaces only the web demo progress in this browser.','Start fresh','reset')
 case 'reset':case 'sample':modal.close();openMail='';category='Desks';act(cmd==='sample'?'sample':'new');return closeWin()
 case 'dismiss':return modal.close()
 case 'settings':modal.close();return win==='settings'?closeWin():openWin('settings')
 case 'open':return win===id?closeWin():openWin(id)
 case 'close':return closeWin()
 case 'read':{let m=s.inbox.find(x=>x[0]===id);if(m[4]==='new')act('read',id);openMail=openMail===id?'':id;openWin('inbox');app.querySelector('[data-act="read:'+id+'"]').scrollIntoView({block:'nearest'});return}
 case 'cat':category=id;return openWin('shop')
 case 'advance':if(act('advance')){closeWin();notice(s.phase==='Polishing'?'Polishing your game…':'Your game is ready to publish.')}return
 case 'publish':if(act('publish')){
  closeWin();const [name,score,sales,cash,fans,rep,line,profit]=s.result
  popup('Game released!',`<h3 class="accent">${esc(name)}</h3><div class="score">${score}<small> / 10</small></div><div>${row('First 24h sales',sales)}${row('Revenue',cash)}${row('After development',profit,'good')}${row('New fans',fans)}${row('Reputation',rep)}</div><p>${esc(line)}</p>${btn('Continue','dismiss')}`)
 }return
 case 'askbuy':case 'askhire':{
  const hire=cmd==='askhire',item=(hire?s.talent:s.shop).find(r=>r[0]===id),cost=+item[hire?4:3]
  return ask((hire?'Hire ':'Buy ')+esc(item[1])+'?',`Spend ${money(cost)}. You’ll have ${money(s.cash-cost)} left. ${s.cash-cost<s.min&&['Released','None'].includes(s.phase)?'You will need a fresh demo to fund your next game.':''}`,hire?'Hire':'Purchase',(hire?'hire:':'buy:')+id)
 }
 case 'hire':case 'buy':modal.close();if(act(cmd,id)){openWin(win);notice(cmd==='hire'?'Welcome to the team!':'Added to office inventory.')}return
 }
})
async function boot(){
 let preferences=read(prefs,[]);if(Array.isArray(preferences))[low,reduce]=preferences;settings()
 const {dotnet}=await import('./_framework/dotnet.js')
 const runtime=await dotnet.create()
 api=(await runtime.getAssemblyExports(runtime.getConfig().mainAssemblyName)).Bridge
 restore();hud();$('#loading').hidden=true;main.hidden=false
}
boot().catch(e=>{console.error(e);$('#loadingText').textContent='Founder OS could not start. Reload in a browser with WebAssembly enabled.'})
