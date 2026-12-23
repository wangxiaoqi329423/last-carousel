import * as T from './vendor/three.module.min.js';

const PI=Math.PI;
const host=document.querySelector('#park');
const lamp=new T.MeshBasicMaterial({color:0xffedbe});
const paint=new T.MeshBasicMaterial({vertexColors:true,side:T.DoubleSide});
const loader=new TextDecoder();

async function models(name){
  const r=await fetch('./'+name+'.bin');
  if(!r.ok) throw Error('场景加载失败');
  const raw=await new Response(r.body.pipeThrough(new DecompressionStream('gzip'))).arrayBuffer();
  const b=new DataView(raw), groups={};
  let ptr=0;
  while(ptr<raw.byteLength){
    const key=loader.decode(new Uint8Array(raw,ptr,16)).replaceAll('\0','');
    const n=b.getUint32(ptr+16,true), count=b.getUint32(ptr+20,true);
    ptr+=24;
    const p=Float32Array.from(new Int16Array(raw,ptr,3*n),x=>x/512);
    const c=Float32Array.from(new Uint8Array(raw,ptr+n*6,3*n),x=>Math.pow(x/255,2.15));
    ptr+=(n*9+3)&~3;
    const geo=new T.BufferGeometry();
    geo.setAttribute('position',new T.BufferAttribute(p,3));
    geo.setAttribute('color',new T.BufferAttribute(c,3));
    geo.setIndex(new T.BufferAttribute(new Uint32Array(raw,ptr,count),1));
    ptr+=count*4;
    (groups[key]??=new T.Group()).add(new T.Mesh(geo,paint));
  }
  return groups;
}

async function makeEra(ruin){
  const parts=await models(ruin?'Embers':'Solstice');
  const root=new T.Group();
  function put(name,x,y,z,parent=root){
    const obj=parts[name].clone();
    obj.position.set(x,y,z);parent.add(obj);
    return obj;
  }
  const ride=put('Carousel',0,0,0);
  const horses=[];
  for(let i=0;i<8;i++){
    const a=i*PI/4+.19;
    const pony=put('Pony',Math.cos(a)*4.77,1.05,Math.sin(a)*4.77,ride);
    pony.rotation.y=-a;
    horses.push(pony);
  }
  const wheel=put('WheelRim',-17,18.17,-39);
  put('WheelSupports',-17,0,-39);
  const cabins=[];
  for(let i=0;i<10;i++)cabins.push(put('Cabin',0,0,0));
  put('Manor',8,0,-46);
  put('Stall',0,0,-9);
  put('PhotoBooth',10,0,-6).rotation.y=-.52;
  put('Track',-29,0,-43);
  const train=new T.Group();
  root.add(train);train.position.set(0,.12,26);
  for(let i=0;i<4;i++)put('CoasterCar',i*2.14-3.21,.14,0,train).rotation.y=PI/2;
  function beam(x,y,z,w,h,d,c){
    const bar=new T.Mesh(new T.BoxGeometry(w,h,d),new T.MeshBasicMaterial({color:c}));
    bar.position.set(x,y,z);train.add(bar);
  }
  for(let j=-13;j<=13;j++)beam(j*.77,-.042,0,.22,.12,1.8,0x422942);
  for(let side of [-1,1]){
    beam(0,.062,side*.57,20,.118,.13,ruin?0x796580:0xd2a46c);
    beam(0,-.012,side*1.96,20,.19,1.82,ruin?0x47455c:0x854749);
    beam(0,.092,side*1.15,20,.025,.1,0xe3b56b);
  }
  const ground=new T.Mesh(new T.CircleGeometry(95,84),new T.MeshBasicMaterial({color:ruin?0x34314a:0xb77666}));
  ground.rotation.x=-PI/2;ground.position.y=-.03;root.add(ground);
  for(let i=0;i<14;i++){
    let r=6.5+i*.72;
    const ring=new T.Mesh(new T.RingGeometry(r,r+(i%3===0?.105:.022),128),new T.MeshBasicMaterial({color:ruin?0x584b60:i%3?0x914f4a:0xffbc77}));
    ring.rotation.x=-PI/2;root.add(ring);
  }
  const dots=new T.InstancedMesh(new T.SphereGeometry(.067,6,4),lamp,ruin?13:72);
  for(let i=0;i<dots.count;i++){
    const a=i*PI/36+(ruin?i*.94:0);
    dots.setMatrixAt(i,new T.Matrix4().makeTranslation(6.36*Math.sin(a),5.14,6.36*Math.cos(a)));
  }
  ride.add(dots);
  return {root,ride,horses,train,wheel,cabins};
}

export async function createPark(){
  const gl=new T.WebGLRenderer({alpha:true,antialias:true,powerPreference:'high-performance'});
  gl.setPixelRatio(Math.min(devicePixelRatio,1.5));
  host.append(gl.domElement);
  const scene=new T.Scene(),cam=new T.PerspectiveCamera(43,1,.15,110);
  const worlds=await Promise.all([makeEra(false),makeEra(true)]);
  worlds.forEach(w=>scene.add(w.root));
  let mobile,era=0,angle=.28,zoom=1,held,spin=0,rideStart=0,finish,station=false,last=0;
  function resize(){
    mobile=innerWidth<=780||innerWidth/innerHeight<.8;
    gl.setSize(innerWidth,innerHeight);
    cam.aspect=innerWidth/innerHeight;
    cam.fov=mobile?65:43;
    cam.updateProjectionMatrix();
  }
  addEventListener('resize',resize);resize();
  function switchTo(i,train=false){
    era=i;station=train;
    worlds.forEach((w,k)=>w.root.visible=i===k);
    document.body.classList.toggle('night',i===1);
    scene.fog=new T.FogExp2(i?0x59517d:0xe5a49a,i?.029:.018);
    angle=train?-.25:.28;zoom=1;
  }
  switchTo(0);
  const el=gl.domElement;
  el.onpointerdown=e=>{held=e.clientX;el.setPointerCapture(e.pointerId)};
  el.onpointermove=e=>{if(held!=null){angle-=(e.clientX-held)*.005;held=e.clientX}};
  el.onpointerup=el.onpointercancel=()=>held=null;
  el.onwheel=e=>{zoom=T.MathUtils.clamp(zoom+e.deltaY*.0006,.74,1.23);e.preventDefault()};
  function frame(now){
    requestAnimationFrame(frame);
    if(document.hidden||now-last<31)return;
    const dt=Math.min(.05,(now-last)*.001);last=now;
    const t=now*.001;
    const w=worlds[era];
    if(finish){
      const f=Math.min(1,(now-rideStart)/4800);
      spin=2*PI*f*f*(3-2*f);
      if(f===1){const done=finish;finish=null;spin=0;done();return}
    }
    w.ride.rotation.y=spin+(era?0:-t*.062);
    w.horses.forEach((pony,i)=>pony.position.y=1.05+.16*Math.sin(i+spin*2+(era?0:t*1.2)));
    const turn=era?0:t*.04;
    w.wheel.rotation.z=turn;
    w.cabins.forEach((cab,i)=>{
      const a=i*PI/5+turn;
      cab.position.set(-17+Math.sin(a)*14.6,18.17-14.6*Math.cos(a),-39);
    });
    let a=angle+.065*Math.sin(t*.24);
    if(station){
      cam.position.set(7*Math.sin(a),3.1,26+7*Math.cos(a));
      cam.lookAt(0,1.4,26);
    }else{
      let r=(mobile?Math.max(17,12/cam.aspect):17.4)*zoom;
      cam.position.set(Math.sin(a)*r,3.5+.15*Math.cos(t*.4),Math.cos(a)*r);
      cam.lookAt(0,4.65,0);
    }
    // Offset the principal point to leave space for the story without skewing the horizon.
    cam.projectionMatrix.elements[8]=mobile?0:-.36;
    cam.projectionMatrix.elements[9]=mobile?-.45:.02;
    gl.render(scene,cam);
  }
  requestAnimationFrame(frame);
  return {switchTo,turn(done){rideStart=performance.now();finish=done}};
}
