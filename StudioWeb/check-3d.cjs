'use strict'
// Use Three's real geometry, projection matrices and raycaster. No GPU or browser required.
// This checks geometry and event routing, not the appearance of shaders or texture pixels.
const T = require('./media/three.min.js')
const W = 1296, H = 816
let scene, camera, last, raf
const receiver = {}
const canvas = {
  style: {},
  addEventListener: (k, fn) => { receiver[k] = fn },
  removeEventListener: k => { delete receiver[k] },
  getBoundingClientRect: () => ({left:0, top:0, width:W, height:H})
}
class Projection {
  setSize() {}
  render(s,c) {
    scene = s
    camera = c
    s.updateMatrixWorld()
    c.updateMatrixWorld()
  }
  dispose() {}
}
const gradient = () => ({addColorStop() {}})
const paint = {
  createRadialGradient:gradient, createLinearGradient:gradient, fillRect(){}, beginPath(){},
  arc(){}, fill(){}, strokeRect(){}, ellipse(){}, stroke(){}, moveTo(){}, lineTo(){}, fillText(){}
}
global.window = {
  THREE: {...T, WebGLRenderer: Projection},
  matchMedia: () => ({matches:false}),
  addEventListener(){}, removeEventListener(){}
}
global.document = {createElement: () => ({getContext: () => paint})}
global.requestAnimationFrame = fn => { raf = fn; return 1 }
global.cancelAnimationFrame = () => {}
require('./room3d.js')
const V = (x=0,y=0,z=0) => new T.Vector3(x,y,z)
const factory = window.createStudio3D(canvas, (kind,id) => {last = kind+id})
function hit(x,y,z,expect){
 const q=V(x,y,z).project(camera);last=null;
 receiver.click({clientX:(1+q.x)*W*.5,clientY:(1-q.y)*H*.5});
 if(last!==expect)throw Error('Expected '+expect+', got '+last);
}

const assert=require("node:assert/strict");
let frames=0,interactions=0;
for(let expansion=0;expansion<=2;expansion++){
 for(let theme=0;theme<=2;theme++){
  for(const choosing of [true,false]){
   const states=[
   {slots:[-1,-1,-1],team:1,expansion,theme,active:false,progress:0,choosing,game:-1,devices:[false,false,false]},
   {slots:[0,1,2],team:2+expansion,expansion,theme,active:true,progress:.5,choosing,game:theme+expansion*2,devices:[true,true,true]}];
   for(const state of states){
    if(state.game>5)state.game=5;
    factory.sync(state);
    if(!choosing){hit(-.9,1.2,-2.6,'desk0');interactions++}
    if(choosing||state.active){
      hit(-1.89,.58,2.72,'slot0');hit(1.67,.58,2.32,'slot1');hit(3.68,.58,-.304,'slot2');interactions+=3;
    }
    if(!choosing&&state.active){hit(-3.64,1,-1.2,'team0');interactions++}
    for(let t=0;t<3;t++){raf(880+frames++*250)}
    const objects=scene.children.slice();state.progress=1;
    factory.sync(state);assert.equal(scene.children.length,objects.length);
    objects.forEach((o,k)=>{
       assert.equal(o,scene.children[k]);
       const pos=o.geometry.attributes.position;
       for(let j=0;j<pos.count;j++) {
         const v=V().fromBufferAttribute(pos,j).applyMatrix4(o.matrixWorld).project(camera);
         assert(Number.isFinite(v.x+v.y+v.z));
         if(!o.material.transparent)assert(Math.abs(v.x)<=1&&Math.abs(v.y)<=1,'Outside viewport');
       }
    });
   }
  }
 }
}
receiver.webglcontextlost({preventDefault(){}});
receiver.webglcontextrestored();
factory.dispose();factory.dispose();assert.equal(scene.children.length,0);
assert.equal(Object.keys(receiver).length,0);
console.log('36 configurations passed', frames,'frames',interactions,'hit checks + simulated context loss and restore.');
