const $=s=>document.querySelector(s);
const panel=$('#story'),start=$('#start'),intro=$('#intro');
let park,role=0,step=0,sent=[false,false],choice=['',''],clue=['',''],answer=['',''];
const icons=['铃铛','小鱼','月亮'];
let audio,muted=true;
$('#sound').onclick=()=>{
  audio??=new AudioContext();
  audio.resume();muted=!muted;
  $('#sound').textContent='声音 · '+(muted?'关':'开');
  if(!muted)tone(660);
};
function tone(hz,delay=0){
  if(!audio||muted)return;
  const o=audio.createOscillator(),g=audio.createGain(),t=audio.currentTime+delay;
  o.frequency.value=hz;
  g.gain.setValueAtTime(.001,t);
  g.gain.exponentialRampToValueAtTime(.08,t+.015);
  g.gain.exponentialRampToValueAtTime(.0001,t+1.1);
  o.connect(g);g.connect(audio.destination);o.start(t);o.stop(t+1.2);
}
function card(num,title,text,buttons,more=''){
  panel.innerHTML='<div class="kicker">'+num+'</div><h2>'+title+'</h2><p>'+text+'</p>'+more+'<div class="actions"></div><div class="note" role="status"></div>';
  for(const [i,[word,fn]] of buttons.entries()){
    const el=document.createElement('button');
    el.textContent=word;
    if(buttons.length===1)el.className='next';
    el.onclick=()=>{tone(494+i*78);fn()};
    panel.querySelector('.actions').append(el);
  }
}
function note(s){$('.note').textContent=s}
function world(i,train=false){
  role=i;park?.switchTo(i===0?1:0,train);
  $('#scene').textContent=i===0?'A　/　废弃园区':'B　/　十年前的星梦游乐园';
}
function book(i){
  let first=i===0;
  card('01　/　就一圈',first?'找一匹木马':'轮到 B 选座了',first?'B 一直攥着 A 的袖口。\n「一号掉红漆，我坐二号啊。」\nA 摊开手里的两张连号票。':'「坐好了没？」\nA 冲身后招了招手。\n替 B 选好她刚才说的那匹木马。',[1,2].map(n=>['给 '+(first?'A':'B')+' 选 0'+n,()=>{
    if(n!==i+1){note(first?'「哎，那匹我刚订了！」':'「挤不下啦，旁边那匹才是我的。」');return}
    if(first)book(1);
    else{
      step=1;
      card('01　/　就一圈','木马转了起来','B 在栏杆上敲了两下。\nA 摸出钥匙，照旧回了一下。',[]);
      tone(293,.25);tone(293,.48);tone(880,1.1);
      const done=()=>{
        world(0);
        card('02　/　缺了个角的星星','二号木马上没人了','转回原处时，A 喊了两声。\n没有人应。兜里的手机却震了一下。',[['打开 QQ',()=>{step=2;exchange(0)}]],'<div class="bubble">B　你在哪儿？我怎么到正门口了</div>');
      };
      if(park)park.turn(done);else setTimeout(done,1800);
    }
  }]));
}
function exchange(i){
  world(i,step===3);
  const other=1-i,who='AB'[i],buddy='AB'[other];
  const msg=sent[other]?buddy+'　你的车票是「'+clue[other]+'」那趟。':'还没收到 '+buddy+' 的消息。';
  let more='<div class="roles"><button data-i="0">A · 现在</button><button data-i="1">B · 过去</button></div>';
  more+='<div class="bubble">QQ　 /　'+msg+'</div>';
  let buttons=[],title,body;
  if(step===2){
    title='把车票翻过来';
    body=who+' 的票背面写着\n「同行人 '+buddy+' 请乘坐'+clue[i]+'号列车。」';
    if(!sent[i])buttons=[['发给 '+buddy,()=>{
      sent[i]=true;
      if(sent[other]){step=3;exchange(i)}
      else exchange(i);
    }]];
    else buttons=[['切换到 '+buddy,()=>exchange(other)]];
  }else{
    title='选对两条轨道';
    body='两边都到了缺角星星底下。\n看对方发来的消息，替 '+who+' 选车。';
    if(choice[i])buttons=[['切换到 '+buddy,()=>exchange(other)]];
    else buttons=icons.map(v=>[v,()=>{
      if(v!==answer[i]){note('闸机退了票。你收到了哪条消息？');return}
      choice[i]=v;
      if(choice[other])end();else exchange(other);
    }]);
    more+='<small>A　'+(choice[0]||'待检票')+'　　 B　'+(choice[1]||'待检票')+'</small>';
  }
  card('02　/　双时空检票',title,body,buttons,more);
  for(const b of panel.querySelectorAll('[data-i]')){
    b.classList.toggle('active',+b.dataset.i===i);
    b.onclick=()=>exchange(+b.dataset.i);
  }
  if(step===2&&sent[i])note('消息已送达，替另一位朋友回信吧。');
}
function end(){
  step=4;
  world(1);tone(660,.1);tone(784,.32);tone(988,.62);
  card('序章完成　/　19:42','鱼尾巴画反了','车进站了。值班室的窗上积着厚厚的灰。\nA 看见有人从另一边画了一条鱼。\n\n「尾巴怎么又画到眼睛这头了？」\n「……你看得见我？」',[['再玩一次',begin]],'<p><small>网页改编试玩到此结束。完整九章、自由探索与本地双人模式收录于 Windows 版。</small></p>');
  const link=$('.download').cloneNode(true);link.textContent='下载完整版 ↓';$('.actions').prepend(link);
}
function begin(){
  step=0;sent=[false,false];choice=['',''];
  const n=Math.floor(Math.random()*3);
  clue=[icons[n],icons[(n+1)%3]];answer=[clue[1],clue[0]];
  intro.hidden=true;panel.hidden=false;world(0);book(0);
}
start.onclick=begin;
addEventListener('keydown',e=>{
  if(e.repeat||e.altKey||e.ctrlKey||e.metaKey)return;
  if(e.key==='Escape'&&step!==1){intro.hidden=false;panel.hidden=true;world(1);step=0;return}
  if(panel.hidden)return;
  if((step===2||step===3)&&e.code==='Space'){e.preventDefault();exchange(1-role)}
  if(/^[1-3]$/.test(e.key))panel.querySelectorAll('.actions button')[Number(e.key)-1]?.click();
});
try{
  const {createPark}=await import('./park.js');
  park=await createPark();
  start.textContent='领取旧票　 →';
}catch(err){
  console.warn('3D park unavailable',err);
  start.textContent='进入文字试玩　 →';
  $('#guide').textContent='当前设备未加载 3D 场景，仍可完成谜题';
}
start.disabled=false;
