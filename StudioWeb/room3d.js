/* Indie Founder / Founder OS. Original, locally generated diorama.
   World units: X along the back wall, Y up, Z along the window.
   Solid props are baked to one vertex-colour mesh per room configuration.
   A second batch carries contact shadows, window projections and glass. */
(function(){
'use strict';
window.createStudio3D=function(canvas,onPick){
 const T=window.THREE;
 if(!T)throw new Error('Three.js unavailable');
 const renderer=new T.WebGLRenderer({canvas,alpha:true,antialias:true,powerPreference:'low-power'});
 const camera=new T.OrthographicCamera(-8,8,5,-5,.1,100);
 const scene=new T.Scene(), interactive=[], textures=[], glows=[];
 const ray=new T.Raycaster(), mouse=new T.Vector2();
 const PI=Math.PI,cos=Math.cos,sin=Math.sin, min=Math.min,max=Math.max;
 const V=(x,y,z)=>new T.Vector3(x,y,z);
 const reduced=window.matchMedia?.('(prefers-reduced-motion: reduce)')?.matches;
 let lost=false,dead=false,frame=0,last=0,observer,config='',state,theme,mint,night;
 let solid,glass,seed,offset,leds,motes,beacon;
 const rnd=()=>((seed=Math.imul(seed,1664525)+1013904223>>>0)/4294967296);
 const palette=new Map();
 function color(c){
   if(typeof c!=='string')return c;
   if(!palette.has(c))palette.set(c,new T.Color(c));
   return palette.get(c);
 }
 const batch=()=>({points:[],colors:[]});
 function bake(data,transparent=false){
   const g=new T.BufferGeometry();
   g.setAttribute('position',new T.Float32BufferAttribute(data.points,3));
   g.setAttribute('color',new T.Float32BufferAttribute(data.colors,4));
   const mat=new T.MeshBasicMaterial({vertexColors:true,side:T.DoubleSide,transparent,depthWrite:!transparent});
   mat.forceSinglePass=true;
   scene.add(new T.Mesh(g,mat));
 }
 function at(x,y,z,f){
   const old=offset;offset=offset.clone().add(V(x,y,z));f();offset=old;
 }
 function face(a,b,c,d,paint,light=1,opacity=1){
   const data=Array.isArray(opacity)||opacity<1?glass:solid,rgb=color(paint);
   const points=[a,b,c,d];
   for(const i of d?[0,1,2,0,2,3]:[0,1,2]){
     const q=points[i],l=Array.isArray(light)?light[i]:light;
     data.points.push(q[0]+offset.x,q[1]+offset.y,q[2]+offset.z);
     data.colors.push(rgb.r*l,rgb.g*l,rgb.b*l,Array.isArray(opacity)?opacity[i]:opacity);
   }
 }
 // Solid with clipped corners, bevel and soft vertical shading.
 function block(x,y,z,w,h,d,c,b=.012,r=0){
   const u=w/2,v=d/2,k=min(b,u*.7,v*.7,h*.42),ca=cos(r),sa=sin(r);
   function ring(t,m){
     const X=u-t,Z=v-t,B=max(0,k-.6*t);
     return [[-X+B,-Z],[X-B,-Z],[X,-Z+B],[X,Z-B],[X-B,Z],[-X+B,Z],[-X,Z-B],[-X,-Z+B]]
       .map(([i,j])=>[x+i*ca-j*sa,m,z+i*sa+j*ca]);
   }
   const bot=ring(0,y),mid=ring(0,y+h-k),top=ring(k*.8,y+h);
   const g=[.75,.55,.57,.75,.97,1.1,1.03,.96];
   for(let i=0;i<8;i++){
     const j=(i+1)%8,L=g[i];
     if(k===0&&i%2)continue;
     face(bot[i],bot[j],mid[j],mid[i],c,[L*.76,L*.76,L,L]);
     if(k)face(mid[i],mid[j],top[j],top[i],c,L*1.45+.22);
     face(top[i],top[j],[x,y+h,z],null,c,1.26);
   }
 }
 function drum(x,y,z,r,h,c,rt=r,n=12){
   const pt=(a,R,H)=>[x+cos(a)*R,H,z+sin(a)*R];
   for(let i=0;i<n;i++){
     const a=i*PI*2/n,b=(i+1)*PI*2/n,A=pt(a,rt,y+h),B=pt(b,rt,y+h);
     const k=.78+.22*sin(a)-.15*cos(a);
     face(pt(a,r,y),pt(b,r,y),B,A,c,[k*.72,k*.72,k,k]);
     face(A,B,[x,y+h,z],null,c,1.3);
   }
 }
 function rod(a,b,r,c,n=6){
   const A=V(...a),B=V(...b),dir=B.clone().sub(A).normalize();
   const u=V(...(Math.abs(dir.y)>.9?[1,0,0]:[0,1,0])).cross(dir).normalize().multiplyScalar(r);
   const v=dir.clone().cross(u);
   const p=(i,P)=>P.clone().addScaledVector(u,cos(i*PI*2/n)).addScaledVector(v,sin(i*PI*2/n)).toArray();
   for(let i=0;i<n;i++)face(p(i,A),p(i,B),p(i+1,B),p(i+1,A),c,1+.26*sin(i*PI*2/n));
 }
 function shade(x,z,w,d,y=.008,a=.43){
   const p=(i,f=1)=>[x+w*f*cos(i*PI/10),y,z+d*f*sin(i*PI/10)];
   for(let i=0;i<20;i++){
     face([x,y,z],p(i,.6),p(i+1,.6),null,'#1c102b',1,[a,a*.8,a*.8]);
     face(p(i,.6),p(i),p(i+1),p(i+1,.6),'#1c102b',1,[a*.8,0,0,a*.8]);
   }
 }
 function hit(x,y,z,w,h,d,kind,id=0){
   interactive.push({kind,id,box:new T.Box3(V(x-w/2,y,z-d/2).add(offset),V(x+w/2,y+h,z+d/2).add(offset))});
 }
 function texture(w,h,draw){
   const c=document.createElement('canvas');c.width=w;c.height=h;draw(c.getContext('2d'),w,h);
   const map=new T.CanvasTexture(c);map.colorSpace=T.SRGBColorSpace;
   textures.push(map);return map;
 }
 function print(x,y,z,w,h,map,left=false){
   const mesh=new T.Mesh(new T.PlaneGeometry(w,h),new T.MeshBasicMaterial({map}));
   if(left)mesh.rotation.y=PI/2;
   mesh.position.set(x,y,z).add(offset);scene.add(mesh);
 }
 let halo;
 function light(x,y,z,w,c,intensity=.65,pulse=false){
   if(!halo)halo=texture(64,64,g=>{
     const grad=g.createRadialGradient(32,32,0,32,32,32);
     for(const [t,a] of [[0,1],[.18,.6],[.42,.23],[.8,.035],[1,0]])grad.addColorStop(t,'rgba(255,255,255,'+a+')');
     g.fillStyle=grad;g.fillRect(0,0,64,64);
   });
   const m=new T.SpriteMaterial({map:halo,color:c,opacity:intensity,blending:T.AdditiveBlending,depthWrite:false});
   const sprite=new T.Sprite(m);sprite.scale.set(w,w,1);sprite.position.set(x,y,z).add(offset);
   scene.add(sprite);if(pulse)glows.push({m,intensity});
 }
 // A multi-plane skyline painted onto the window, plus a custom cartridge illustration on each monitor.
 function picture(mode){
   const city=mode===-1;
   return texture(city?1440:640,400,(g,W,H)=>{
     const schemes=[['#844cad','#ff8762','#ffe499'],['#172351','#5253ad','#ff8691'],['#5ca4cd','#a1dfc3','#ffdd8a'],
       ['#0e676e','#68dca0','#ffde6c'],['#311372','#f74e8f','#ff995d'],['#181451','#6347ba','#e8a8ff'],
       ['#2a3744','#65a1dc','#b3fff9'],['#8c3370','#e9757b','#ffe4bf'],['#311357','#624272','#ffbe44']];
     const sky=schemes[city?theme:3+mode%6],grad=g.createLinearGradient(0,0,0,H*.75);
     grad.addColorStop(0,sky[0]);grad.addColorStop(.58,sky[1]);grad.addColorStop(1,sky[2]);
     g.fillStyle=grad;g.fillRect(0,0,W,H);
     function circle(x,y,r,c){g.fillStyle=c;g.beginPath();g.arc(x,y,r,0,PI*2);g.fill()}
     for(let i=0;i<80;i++)circle(rnd()*W,rnd()*H*.6,rnd()*2.4,'#ffffffad');
     if(mode===6){
       g.fillStyle='#11122c';g.fillRect(0,0,W,H);
       const colors=['#ffa75e','#b4a8ff','#67e4ca','#ece6fe'];
       for(let i=0;i<18;i++){
         let x=65+(i%4)*23;
         for(let j=0;j<4;j++){
           g.fillStyle=colors[(i+j)%4];
           const w=28+92*rnd();g.fillRect(x,31+i*18,w,9);x+=w+22;
         }
       }
       return;
     }
     const X=W*(city ? .34 : .7),Y=city?116:144,R=city?54:68;
     g.shadowColor=sky[2];g.shadowBlur=65;circle(X,Y,R,'#fff8cf');g.shadowBlur=0;
     if(city){
       for(let i=0;i<24;i++){
         const x=rnd()*W,y=rnd()*200;
         g.fillStyle='#fff9ed60';g.fillRect(x,y,rnd()*160,1+rnd()*4);
         for(let j=0;j<4;j++)circle(x+25*j,y-4,rnd()*15,'#ffdfc62a');
       }
       const cs=night?['#56569d','#263565','#16244e']:mint?['#78aaa8','#568590','#46617b']:['#ec9176','#b86971','#65476c'];
       cs.forEach((c,k)=>{
         for(let x=-8;x<W;){
           const w=23+rnd()*66,y=249+k*48-rnd()*94;
           g.fillStyle=c;g.fillRect(x,y,w,H);g.fillRect(x+w*.16,y-9,w*.6,10);
           if(rnd()>.48)g.fillRect(x+w*.55,y-43,3,40);
           g.fillStyle=night?'#87ccff35':'#ffcd865a';g.fillRect(x,y+1,w*.29,H);
           for(let u=x+4;u<x+w-7;u+=11)for(let v=y+9;v<H;v+=13){
             g.fillStyle=rnd()>.56?'#ffedabb8':'#30214969';g.fillRect(u,v,5,7);
           }
           x+=w+3+rnd()*15;
         }
       });
     }else if(mode===2){
       g.strokeStyle='#ffb2ba';g.lineWidth=17;
       g.fillStyle='#221942';g.fillRect(0,0,W,H);
       for(let i=0;i<85;i++)circle(rnd()*W,rnd()*H,rnd()*3,'#edefff');
       g.beginPath();g.ellipse(316,200,240,39,-.31,0,2*PI);g.stroke();
       circle(316,200,115,'#8682ef');
       circle(294,189,98,'#a998f5');
       g.beginPath();g.ellipse(316,200,240,39,-.31,0,PI);g.stroke();
       circle(138,85,28,'#ffd66d');
     }else{
       for(let i=0;i<3;i++){
         g.fillStyle=['#483575','#211b50','#151332'][i];g.beginPath();g.moveTo(0,H);
         for(let x=-10;x<W+120;x+=45)g.lineTo(x,160+i*76+rnd()*100);
         g.lineTo(W,H);g.fill();
       }
       g.fillStyle=sky[2];g.beginPath();g.moveTo(150,H);g.lineTo(412,270);g.lineTo(260,H);g.fill();
     }
   });
 }
 function plant(x,y,z,size=1){
   at(x,y,z,()=>{
     const r=size*.24,h=size*.43;
     shade(0,0,r*2.2,r*1.77,.009,.51);
     drum(0,0,0,r*.74,h,'#bd5f45',r);drum(0,h*.7,0,r,.035*size,'#ffd5a1',r*1.01);
     drum(0,h,0,r,.08*size,'#ef9063',r*1.04);drum(0,h*1.19,0,r*.9,.01,'#49253b');
     for(let i=0;i<24;i++){
       const a=i*2.399,rr=(.12+rnd()*.51)*size,L=(.53+rnd()*1.2)*size-rr*.46;
       const pts=(t,w,ds=0)=>[cos(a)*rr*t-sin(a)*w*size,h+size*.02+L*(1-(1-t)**2)+size*ds,sin(a)*rr*t+cos(a)*w*size];
       const A=pts(0,0),B=pts(.62,.123),C=pts(1,0,-.048),D=pts(.62,-.123),M=pts(.56,0,.1);
       const c=['#53bc77','#88cf6e','#52a981','#206864','#177466'][i%5];
       face(A,B,M,null,c,.78);face(B,C,M,null,c,1.24);face(A,D,M,null,c,.48);face(D,C,M,null,c,.88);
     }
   });
 }


 const ink='#26233e',deep='#17172c',steel='#474665',wood='#b26942',honey='#e59954';
 function office(w,d,art,game){
   const x=(w-10)/2,z=(d-10)/2,X=w-5,Z=d-5,H=3.64;
   const accent=night?'#955edf':mint?'#4fbb91':'#ff9455';
   const wall=night?'#292553':mint?'#397a73':'#245062';
   const rim=night?'#c474ff':mint?'#7ff4ca':'#ffd586';
   block(x,-.4,z,w+.28,.29,d+.28,'#392337',.08);block(x,-.21,z,w+.29,.042,d+.29,accent);
   block(x,-.13,z,w+.22,.12,d+.22,'#673643',.04);
   const woodColors=night?['#73516f','#765577','#665175','#826078']:mint?['#ce9861','#cea46d','#e5b679','#d49762']:['#c77a45','#cf8853','#c07744','#df9954'];
   const n=Math.round(d/.52);
   for(let i=0;i<n;i++){
     let a=-5;
     while(a<X){
       let b=min(X,a+2.3+rnd()*1.4);
       if(X-b<.8)b=X;
       block((a+b)/2,-.058,-5+(i+.5)*d/n,b-a-.01,.058,d/n-.01,woodColors[Math.floor(rnd()*4)],.009);
       // Fine irregular plank grain; keep these slivers in the contact-shadow draw.
       for(let t=0;t<4;t++){
         const u=a+.13+rnd()*(b-a)*.31,v=b-.15-rnd()*(b-a)*.52,j=-5+(i+.16+rnd()*.66)*d/n;
         face([u,.001,j],[v,.001,j+.014],[u+.131,.001,j+.024],null,t%2?deep:'#fff3ae',1,.105);
       }
       a=b;
     }
   }
   block(x,-.02,-5,w+.18,H,.16,wall,.03);block(-5,-.02,z,.16,H,d+.18,night?'#614269':mint?'#7d9c86':'#b87053',.03);
   for(let i=0;i<3;i++){
     const y=[.01,3.44,3.58][i],h=[.23,.14,.044][i],c=[wood,wood,rim][i];
     block(x,y,-4.96,w+.22,h,.27,c);block(-4.96,y,z,.27,h,d+.22,c);
   }
   for(const [a,b] of [[-4.86,-4.86],[-4.96,Z],[X,-4.96]]){
     block(a,0,b,.21,H,.21,wood,.022);
     block(a+.1,0,b+.1,.026,H,.026,rim);
   }
   face([-5,0.002,-5],[X,.002,-5],[X,.002,-3.2],[-5,.002,-3.2],deep,1,[.6,.6,0,0]);
   face([-5,.003,-5],[-5,.003,Z],[-3.3,.003,Z],[-3.3,.003,-5],deep,1,[.62,.62,0,0]);
   seed=14885;
   const len=7.28;
   print(-4.82,1.99,0,len,2.34,picture(-1),true);
   for(const t of [-1,0,1])block(-4.74,[.74,1.66,3.18][t+1],0,.17,t?.11:.055,len+.13,'#6a3840');
   for(let i=-2;i<=2;i++)block(-4.75,.78,i*len/4,.16,2.48,.076,'#6a3840');
   for(let i=0;i<4;i++)block(-4.54,3.29-i*.115,0,.39,.052,len+.38,honey);
   block(-4.67,.68,0,.52,.123,len+.45,honey);
   for(const t of [-3.26,3.26])block(-4.42,2.63,t,.018,.69,.018,wood,0);
   if(!night){
     for(let i=0;i<4;i++){
       const z0=-3.55+len*i/4;
       face([-3.87,.006,z0],[-3.87,.006,z0+1.68],[1.56,.006,z0+2.37],[1.56,.006,z0+.69],'#fff5aa',1,[.48,.48,.11,.11]);
     }
   }
   for(let i=0;i<3;i++)light(-4.34,1.94,i*2.42-2.4,night?2.4:3.86,night?'#9d87fe':'#ff9f36',night ? .3 : .43);
   light(-4.42,2.43,1.34,2.43,night?'#74b8ff':'#ffb347',.75,true);
   seed=274815;
   plant(-4.28,0,4.16,1.11);plant(4.34,0,-2.25,.91);
   // Framed prints, fairy lights and floating library.
   for(let i=0;i<(art?3:1);i++){
     const a=art?-3.69+i*2.34:1.73, y=art?2.19:2.13;
     block(a,y-.71,-4.81,1.52,1.49,.17,art?accent:'#473045');
     block(a,y-.65,-4.7,1.4,1.37,.07,'#f6ddba');
     print(a,y,-4.657,1.26,1.2,picture(art?3+i:2));
   }
   if(!art){
     // Pin-up sketches clipped to the light cord.
     for(let i=0;i<3;i++){
       const x=-3.23+i*.716,y=3.23-.33*Math.abs(sin((2+i)*PI/6));
       block(x,y-.37,-4.553,.36,.417,.031,'#ffddb9',.008);
       block(x,y-.267,-4.528,.303,.27,.032,[accent,'#8278ce','#72b7b7'][i]);
       face([x-.15,y-.265,-4.504],[x-.012,y-.12,-4.504],[x+.15,y-.265,-4.504],null,ink);
       block(x,y-.042,-4.466,.056,.189,.053,wood);
     }
   }
   block(3.7,1.78,-4.54,2.09,.11,.63,wood);
   seed=112233;
   for(let i=0;i<8;i++)block(2.89+i*.132,1.89,-4.57,.115,.28+rnd()*.44,.36,[accent,'#ffd064','#9cd9db','#df705b'][i%4]);
   plant(4.35,1.895,-4.56,.53);
   for(let i=0;i<13;i++){
     const pt=j=>[-4.66+j*.72,3.37-.33*Math.abs(sin(j*PI/6)),-4.5];
     const [a,b,c]=pt(i);if(i<12)rod(pt(i),pt(i+1),.012,ink);
     drum(a,b-.125,c,.063,.12,'#fff1bd',.036,7);
     light(a,b-.077,c+.094,.63,rim,.89,true);
   }
   // Rug.
   shade(-.73,-1.94,4.3,2.49,.008,.37);
   // Border shadows and trim where the walls meet the floor.
   const haze=night?'#100828':'#392035';
   face([-5,0,-4.914],[-5,3.47,-4.914],[X,3.47,-4.914],[X,0,-4.914],haze,1,[.67,.035,0,.56]);
   face([-4.91,0,-5],[-4.91,3.47,-5],[-4.91,3.47,Z],[-4.91,0,Z],haze,1,[.54,0,0,.56]);
   face([-4.91,0,-4.909],[-4.91,3.44,-4.909],[-3.36,3.44,-4.909],[-3.36,0,-4.909],haze,1,[.56,.47,0,0]);
   face([2.53,1.756,-4.91],[4.66,1.756,-4.91],[4.94,1.29,-4.91],[2.88,1.29,-4.91],haze,1,[.58,.44,0,0]);
   block(-.7,.017,-1.98,5.77,.036,3.95,ink,.026);
   block(-.7,.054,-1.98,5.63,.012,3.8,accent,0);
   block(-.7,.067,-1.98,5.57,.012,3.74,night?'#362e61':mint?'#354f50':'#59364a',0);
   for(let i=0;i<16;i++)block(-3.22+i*.34,.082,-.26,.133,.015,.133,i%3===0?'#fff3ac':accent,0,.785);
   // Studio workstation.
   at(-.82,.08,-2.88,()=>{
     hit(0,0,.26,5.04,2.41,2.25,'desk');
     shade(0,.32,3.3,1.62,.006,.73);
     for(const t of [-1,1]){
       block(2.07*t,0,0,.68,.91,1.44,ink,.046);
       for(let i=0;i<3;i++){
         block(2.07*t,.05+i*.275,.745,.62,.25,.07,wood);
         block(2.07*t,.215+i*.275,.799,.25,.032,.048,ink);
       }
     }
     block(0,.9,0,5.1,.19,1.7,wood,.056);
     block(0,1.087,0,5.04,.027,1.64,honey);
     block(0,1.12,.34,2.6,.021,.88,ink);
     // Displays.
     for(const [a,W,Y,idx] of [[.21,2.24,1.4,game],[-1.46,.9,1.44,6]]){
       block(a,1.12,-.34,.72,.07,.46,steel);
       block(a,1.18,-.36,.14,.57,.12,deep);
       block(a,Y,-.38,W,1.14,.164,deep,.068);
       print(a,Y+.57,-.29,W-.135,.994,picture(idx));
     }
     leds=new T.Mesh(new T.PlaneGeometry(1,.065),new T.MeshBasicMaterial({color:'#fff196'}));
     leds.position.set(-.8,1.51,-.277).add(offset);
     scene.add(leds);
     beacon=new T.Mesh(new T.PlaneGeometry(.069,.042),new T.MeshBasicMaterial({color:'#57ffd4'}));
     beacon.position.set(1.122,1.435,-.284).add(offset);
     scene.add(beacon);
     block(-.12,1.14,.448,1.4,.071,.46,steel);
     for(let i=0;i<12;i++)for(let j=0;j<4;j++)
       block(i*.109-.727,1.212,.294+j*.096,.088,.024,.074,['#ff8664','#ffdf83','#61cebc','#96acfe'][i>>2],.007);
     block(.924,1.14,.46,.198,.089,.29,steel,.08);
     drum(1.76,1.12,.41,.158,.29,'#fff2d9');drum(1.76,1.41,.41,.131,.011,'#58362e');
     seed=523960;
     plant(2.2,1.12,-.3,.54);
     // Coffee, controller and a few studio props.
     rod([1.86,1.353,.41],[2.02,1.358,.41],.025,'#fff3e6');
     rod([1.86,1.21,.41],[2.02,1.206,.41],.025,'#fff3e6');
     rod([2.012,1.211,.41],[2.022,1.357,.41],.025,'#fff3e6');
     block(-1.876,1.124,.374,.744,.072,.518,'#7d5398',.014,.11);
     block(-1.876,1.199,.374,.706,.058,.482,'#fff1bd',.021,.11);
     block(-1.926,1.256,.374,.356,.026,.039,accent,0,-.093);
     // Boom lamp.
     drum(-2.26,1.115,-.39,.18,.061,ink);
     rod([-2.26,1.15,-.39],[-2.26,2.65,-.39],.04,ink);
     rod([-2.26,2.65,-.39],[-1.91,2.84,.15],.044,steel);
     drum(-1.91,2.55,.15,.33,.32,accent,.12);drum(-1.91,2.51,.15,.3,.055,'#fff09c');
     light(-1.91,2.48,.27,1.59,'#ffb837',.87);
   });
   at(-.83,.081,-1.14,()=>{
     shade(0,0,1.12,1.02,.013,.76);
     hit(0,0,0,1.13,1.94,1.08,'desk');
     for(let i=0;i<5;i++){
       const a=i*1.2566,x=.61*cos(a),z=.61*sin(a);
       drum(x,.008,z,.102,.13,deep);rod([0,.22,0],[x,.16,z],.06,steel);
     }
     drum(0,.138,0,.095,.42,deep);
     block(0,.51,0,1.03,.23,.99,ink,.11);
     block(0,.74,.01,1.02,.074,.87,steel,.05);
     for(const t of [-1,1]){
       block(t*.53,.56,0,.13,.407,.17,deep);
       block(t*.53,.95,0,.155,.095,.64,steel,.04);
     }
     block(0,.69,.49,1.15,1.28,.27,accent,.145);
     block(0,.72,.556,1.04,1.21,.26,ink,.108);
     block(0,.816,.658,.826,.99,.117,'#3d3b5a',.052);
     block(0,1.56,.723,.616,.151,.053,deep,.025);
     face([-.178,1.33,.742],[0,1.278,.742],[.178,1.33,.742],[0,1.09,.742],accent);
   });
 }


 function gear(i,item,choosing){
   const color=['#ff764b','#a585ff','#43cabd'][item]||'#ffae45';
   if(item>=0)shade(0,0,1.2,.95,.012,.61);
   if(item===0){
     block(0,.02,0,1.2,1.87,.87,ink,.076);
     block(0,0,0,1.24,.105,.922,'#473159');
     for(let j=-1;j<=1;j+=2)block(.59*j,.094,0,.088,1.899,.984,color,.04);
     block(0,1.88,0,1.25,.35,1.063,'#ffbf4b',.062);
     block(0,1.91,.53,1.094,.265,.073,'#672d58');
     for(let j=-2;j<3;j++)block(j*.192,2,.568,.105,.094,.038,j===0?'#77e7f7':'#ffda74',0);
     print(0,1.437,.449,.98,.737,picture(1));
     block(0,.8,.51,1.22,.19,.69,steel);
     drum(-.343,.98,.647,.037,.169,'#d1baed');drum(-.343,1.128,.647,.083,.115,'#ee455d');
     for(let j=0;j<2;j++)drum(.197+j*.2,.97,.644,.076,.081,j?color:'#80e6ff');
     for(let k=0;k<3;k++){
       const cy=.75+k*.225;
       face([.641,cy,-.3],[.641,cy+.21,.02],[.641,cy,.34],null,k===1?ink:'#ffd663');
     }
     block(0,.22,.47,.41,.42,.061,deep);
     block(0,.445,.503,.23,.046,.05,'#efd476',0);
     light(0,1.51,.61,1.36,'#ea5098',.34);
   }else if(item===1){
     for(let j=0;j<3;j++)rod([0,1.22,0],[.64*cos(j*PI*2/3),.05,.64*sin(j*PI*2/3)],.054,ink);
     drum(0,1.04,0,.134,.35,steel);block(0,1.35,0,.91,.498,.53,ink,.066);
     block(-.323,1.801,.06,.2,.178,.222,steel);
     for(const [z0,z1,r,c] of [[.261,.56,.185,steel],[.449,.61,.205,ink],[.61,.675,.174,'#8872ea'],[.675,.707,.099,deep]]){
       rod([0,1.6,z0],[0,1.6,z1],r,c,14);
     }
     for(let j=0;j<16;j++){
       const a=PI*j/8,b=PI*(j+1)/8,f=t=>[cos(t)*.63,1.63+.63*sin(t),.566];
       rod(f(a),f(b),.064,'#fcecd6');
     }
     block(.294,1.694,.282,.091,.083,.024,'#ff5985');
     light(0,1.66,.95,2,'#a899fb',.43,true);
   }else if(item===2){
     block(0,0,0,1.015,1.76,.988,deep,.087);
     block(.509,.26,0,.028,1.222,.74,steel);
     for(let k=0;k<5;k++)block(.529,.343,.126*k-.25,.022,1.024,.054,ink);
     for(let j=0;j<4;j++){
       block(0,.179+j*.367,.509,.901,.332,.056,steel);
       block(-.112,.231+j*.367,.539,.539,.219,.022,deep);
       for(let k=0;k<5;k++)block(-.28+k*.081,.261+j*.367,.556,.032,.16,.02,'#364060');
       block(.288,.295+j*.367,.546,.118,.063,.026,j===3?'#ff9a46':'#63ffd4');
     }
     block(0,1.667,.505,.803,.052,.045,color);
     light(0,1.723,.623,1.21,color,.48,true);
   }
   if(choosing){
     const y=item<0 ? .075 : 2.34;
     block(0,.016,0,1.5,.043,1.42,'#ed963c',.019);
     block(0,.061,0,1.42,.028,1.34,'#503561');
     const surface=texture(192,192,(g,w,h)=>{
       g.fillStyle='#ffba55';g.fillRect(0,0,w,h);
       g.strokeStyle='#fff8d6';g.lineWidth=12;g.strokeRect(6,6,180,180);
       g.fillStyle=ink;g.font='bold 128px sans-serif';g.textAlign='center';g.fillText(i+1,96,138);
     });
     const sign=new T.Sprite(new T.SpriteMaterial({map:surface,depthWrite:false}));
     sign.position.set(0,y+.41,.16).add(offset);sign.scale.set(.87,.87,1);scene.add(sign);
     light(0,y+.28,.19,1.88,'#ffba55',.42,true);
   }
   if(item>=0||choosing)hit(0,0,.03,1.64,choosing?item>=0?3.3:1.25:item===2?1.76:2.3,1.61,'slot',i);
 }
 function extras(devices,level,team){
   if(devices[0])at(-3.91,0,1.48,()=>{
     shade(0,0,.93,1.15);
     block(0,0,0,.81,1.69,1.47,'#a44141',.238);
     block(.395,.122,0,.112,1.426,1.31,'#ffc557',.078);
     block(.458,.17,0,.058,1.316,1.18,ink);
     block(0,.248,.741,.574,1.22,.021,ink);
     for(let j=0;j<3;j++){
       const y=.46+j*.394;
       for(let m=0;m<14;m++){
         const a=m*PI/7,b=a+PI/7;
         rod([.201*cos(a),y+.154*sin(a),.761],[.201*cos(b),y+.154*sin(b),.761],.025,'#ffba55',4);
       }
     }
     block(.498,.836,0,.039,.58,.93,'#2a998f');
     for(let m=-2;m<=2;m++)block(.541,.201,.196*m,.061,.514,.052,'#e99036');
     for(let m=0;m<9;m++)block(.54,.871,.084*m-.34,.04,.22+rnd()*.27,.054,'#ffc159');
     light(.66,1.149,0,1.2,'#57d5b8',.37,true);
   });
   if(devices[1])at(3.712,0,-3.98,()=>{
     seed=414141;
     shade(0,0,1.63,.96);
     block(0,0,0,1.973,.74,.917,wood,.047);
     block(0,.74,0,2.01,.119,.963,ink);
     for(let j=0;j<3;j++){
       block((j-1)*.639,.06,.473,.623,.631,.045,'#8e5340');
       block((j-1)*.639,.56,.506,.192,.061,.044,ink);
     }
     block(0,.857,0,1.926,.797,.92,'#38bace');
     block(0,1.65,0,2.017,.083,.967,ink);
     block(0,1.595,.463,1.92,.041,.024,'#9cffff');
     for(let j=0;j<11;j++)block(j*.169-.827,.864,.477,.167,.05+rnd()*.083,.04,'#0b919c');
     light(0,1.252,.529,1.4,'#41eeca',.42,true);
     for(let i=0;i<8;i++){
       const x=.4*(i%4)-.6+.079*rnd(),y=.97+.36*Math.floor(i/4)+rnd()*.21;
       block(x,y,.477,.169,.103,.065,i%3?'#ff9e47':'#ffdd95',.03);
       face([x-.06,y+.057,.499],[x-.146,y+.136,.499],[x-.146,y-.014,.499],null,'#ffcb6f');
     }
   });
   if(level>=1)at(6.19,0,-2.27,()=>{
     hit(0,0,0,2,2.2,4.32,'team');
     block(0,.01,.09,2.14,.032,4,'#5f5269',.016);
     shade(0,0,1.32,2.04,.05);
     block(.0,.88,-.85,2,.152,1.3,honey);
     for(const t of [-1,1])block(.819*t,.01,-.82,.17,.87,.972,ink);
     block(0,1.03,-1,.101,.41,.106,ink);
     block(0,1.354,-1,1.44,.827,.167,ink,.058);
     print(0,1.786,-.911,1.3,.689,picture(5));
     block(0,1.041,-.528,1,.058,.298,steel);
     drum(0,.063,.28,.357,.072,ink);
     drum(0,.11,.28,.073,.485,steel);
     block(0,.51,.28,.883,.178,.768,ink,.085);
     block(0,.68,.595,.892,.792,.162,'#579a91',.079);
     block(0,2.24,-2.526,1.43,.94,.14,ink);
     print(0,2.71,-2.444,1.31,.823,picture(6));
     block(-.89,0,.89,.203,.64,.23,wood);
     plant(-.89,.651,.89,.48);
   });
   if(level>=2)at(-1.31,0,6.08,()=>{
     hit(0,0,0,5.54,1.4,1.71,'team');
     block(-.198,.003,0,5.55,.037,1.844,ink,.013);
     block(-.198,.041,0,5.22,.018,1.65,'#8c5470',.009);
     shade(0,0,3,1.16,.06);
     const c=night?'#914e9d':mint?'#e38e50':'#409692';
     block(-.81,.111,0,3.991,.486,1.493,c,.19);
     for(const x of [-2.64,1.02])block(x,.488,0,.409,.49,1.472,c,.17);
     block(-.81,.562,-.576,3.875,.716,.446,c,.212);
     for(let j=-1;j<=1;j++)block(-.81+j*1.075,.56,.184,1.035,.14,.928,c,.07);
     for(const a of [-1.883,.35])block(a,.69,-.31,.674,.55,.269,a<0?'#febb55':'#ff8763',.135);
     drum(2,.053,0,.167,.62,ink);drum(2,.632,0,.796,.133,wood);
     plant(2,.774,0,.57);
   });
   if(team>1)at(-3.64,0,-1.2,()=>{
     hit(0,0,0,1.03,1.46,1.721,'team');
     shade(0,0,.85,1.142);
     block(0,.029,0,.76,.797,1.6,ink,.062);
     block(0,.824,0,1.027,.101,1.824,honey,.045);
     for(let j=0;j<team-1;j++){
       const z=-.54+.56*j;
       block(0,.937,z,.614,.074,.51,steel);
       block(-.28,1.014,z,.058,.428,.482,ink);
       block(-.248,1.05,z,.013,.357,.428,['#db9cfd','#ffc850','#56edce'][j]);
     }
   });
 }
 // Drifting particles in the light from the window. One small dynamic draw.
 function dust(){
   if(reduced)return;
   seed=43592;
   const positions=[];
   for(let i=0;i<44;i++)positions.push(-4.42+rnd()*4.13,.34+rnd()*2.55,-1.86+rnd()*5.84);
   const geometry=new T.BufferGeometry();
   geometry.setAttribute('position',new T.Float32BufferAttribute(positions,3));
   const material=new T.PointsMaterial({color:night?'#ccafff':'#fff7b6',transparent:true,
     size:4,sizeAttenuation:false,opacity:.64,map:halo,blending:T.AdditiveBlending,depthWrite:false});
   motes=new T.Points(geometry,material);
   scene.add(motes);
 }
 function clear(){
   for(const item of scene.children){
     if(!item.isSprite)item.geometry.dispose();
     item.material.dispose();
   }
   scene.clear();
   textures.forEach(m=>m.dispose());textures.length=interactive.length=glows.length=0;halo=null;
 }
 function draw(){
   if(dead||lost||!state)return;
   leds.visible=!!state.active;
   beacon.visible=!state.active||sin(last*.008)>-.35;
   leds.scale.x=max(.008,min(1,state.progress||0))*1.98;
   leds.position.x=-1.6+leds.scale.x*.5;
   renderer.render(scene,camera);
 }
 function animate(t){
   if(dead||lost)return;
   frame=requestAnimationFrame(animate);
   if(!state || t-last<(state.active||state.choosing?115:220))return;
   last=t;
   if(motes){
     motes.position.set(.11*sin(t*.00067),.125*sin(t*.00096),.09*cos(t*.00044));
     motes.material.opacity=.5+.22*sin(t*.0013);
   }
   for(let i=0;i<glows.length;i++){
     const {m,intensity}=glows[i];m.opacity=intensity*(.84+.16*sin(t*.003+i*.81));
   }
   draw();
 }
 function resize(){
   if(dead||lost)return;
   const w=canvas.clientWidth||1080,h=canvas.clientHeight||680;
   const scale=min(window.devicePixelRatio||1,1440/w,920/h);
   renderer.setSize(Math.round(w*scale),Math.round(h*scale),false);draw();
 }
 function sync(next){
   if(dead)return;
   const {expansion=0,slots=[-1,-1,-1],team=1,devices=[],choosing=false,game=-1}=next;
   state=next;
   const key=JSON.stringify([slots,team,expansion,next.theme,!!choosing,choosing&&next.allowed,game,devices]);
   if(key===config){if(reduced)draw();return}
   clear();config=key;theme=next.theme||0;night=theme===1;mint=theme===2;
   solid=batch();glass=batch();offset=V(0,0,0);seed=11921;
   const w=expansion>0?12.44:10,d=expansion>1?12.4:10;
   office(w,d,devices[2],game<0?1:game);
   extras(devices,expansion,team);
   [[-1.89,2.72],[1.67,2.32],[3.68,-.304]].forEach(([x,z],i)=>at(x,0,z,()=>gear(i,slots[i]??-1,choosing&&next.allowed?.[i]!==false)));
   bake(solid);bake(glass,true);solid=glass=null;dust();
   const target=V((w-10)/2,1.61,(d-10)/2);
   const half=(w+d+.69)/Math.SQRT2/2*1.035;
   const h=half*680/1080;
   camera.left=-half;camera.right=half;camera.top=h;camera.bottom=-h;
   camera.position.copy(target).add(V(21,11.85,21));
   camera.lookAt(target);camera.updateProjectionMatrix();
   draw();
 }
 function pick(e){
   if(lost||!state)return null;
   const rect=canvas.getBoundingClientRect();
   if(!rect.width||!rect.height)return null;
   mouse.set((e.clientX-rect.left)/rect.width*2-1,1-(e.clientY-rect.top)/rect.height*2);
   ray.setFromCamera(mouse,camera);
   const point=V(0,0,0);let found=null,best=Infinity;
   for(const entry of interactive){
     if(state.choosing&&entry.kind!=='slot')continue;
     if(!ray.ray.intersectBox(entry.box,point))continue;
     const d=ray.ray.origin.distanceTo(point);
     if(d<best){found=entry;best=d}
   }
   return found;
 }
 function click(e){const target=pick(e);if(target)onPick(target.kind,target.id)}
 function hover(e){canvas.style.cursor=pick(e)?'pointer':'default'}
 function stop(e){e.preventDefault();lost=true;cancelAnimationFrame(frame)}
 function start(){lost=false;resize();if(!reduced)frame=requestAnimationFrame(animate)}
 const events=[['click',click],['pointermove',hover],['webglcontextlost',stop],['webglcontextrestored',start]];
 events.forEach(([type,fn])=>canvas.addEventListener(type,fn));
 if(window.ResizeObserver){observer=new ResizeObserver(resize);observer.observe(canvas)}
 else window.addEventListener('resize',resize);
 start();
 return {sync,dispose(){
   if(dead)return;dead=true;
   cancelAnimationFrame(frame);observer?.disconnect();window.removeEventListener('resize',resize);
   events.forEach(([type,fn])=>canvas.removeEventListener(type,fn));
   clear();renderer.dispose();
 }};
};
})();
