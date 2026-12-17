const fs=require('fs'),vm=require('vm'),assert=require('node:assert/strict');
const dir=process.argv.includes('--preview')?'Tools/Departure/Output/Pilot':'Concepts/Keelhouse/First crossing';
const disk=new Map();
let blob;
function item(){
 return {style:{setProperty(k,v){this[k]=v}},children:[],value:'',attrs:{},setAttribute(k,v){this.attrs[k]=v},
 add(x){if(!this.children.length)this.value=x.value;this.children.push(x)},append(...xs){this.children.push(...xs)},
 appendChild(x){this.add(x)},replaceChildren(){this.children=[];this.value=''},click(){},scrollIntoView(){}}
}
function open(p='',hash='',offline=false){
 const page=fs.readFileSync(dir+p+'/Index.html','utf8'),controls={};
 for(const m of page.matchAll(/\bid="([\w-]+)"/g))controls[m[1]]=item();
 const ctx=vm.createContext({document:{getElementById:id=>controls[id],createElement:item,querySelector:item},Option:function(t,v){this.value=v;this.label=t},location:{hash},innerWidth:1280,
  setInterval(){},setTimeout(){},Blob,URL:{createObjectURL(b){blob=b;return 'blob:test'}},
  localStorage:{getItem(k){if(offline)throw Error();return disk.get(k)},setItem(k,v){if(offline)throw Error();disk.set(k,v)}}});
 vm.runInContext(page.split('<script>')[1].split('</script>')[0],ctx);
 return [controls,s=>vm.runInContext(s,ctx)]
}
async function verify(){
 let [c,run]=open();
 assert.equal(c.trials.children.length,2);assert.equal(c.world.children.length,8);
 assert.match(c.counter.textContent,/10 untested/);
 run("panels[0].buttons[0].onclick();panels[1].buttons[1].onclick()");
 assert.match(c.counter.textContent,/1 passed · 1 to revisit · 8 untested/);
 run("const test=panels[1].card.children[2].children[2];test.value='Pier <test>';test.oninput()");
 c.open.onclick();assert.equal(c.trials.children[0].style.display,'none');c.open.onclick();
 [c,run]=open();assert.match(c.counter.textContent,/1 passed/);c.export.onclick();
 assert.match(await blob.text(),/Pier <test>/);
 const links=run("stops.map(t=>t[4]).filter(k=>k.startsWith('Atlas'))");
 for(const l of links){
  const key=l.split('#')[1];const [x,a]=open('/Atlas','#'+key);
  assert.equal(x.to.value,key);
  assert.ok(x.journey.children.length);x.side.onclick();x.journey.children[0].onclick();x.whole.onclick();x.reverse.onclick();
  assert.equal(a('legs[legs.length-1].to'),'Start');
 }
 ;[c,run]=open('/Atlas');
 assert.equal(run('keys.length'),283);
 run("for(const k of keys){destination(k);if(!get('map').innerHTML||get('map').innerHTML.includes('NaN'))throw Error(k);get('reverse').onclick();if(!get('map').innerHTML||get('map').innerHTML.includes('NaN'))throw Error(k);get('reverse').onclick()}");
 assert.equal(run("Object.values(tours).flat(2).filter(l=>['Sound','Salt','Gale'].includes(l.mode)&&/ring/i.test(l.hint)).length"),0);
 c.group.value='trials';c.group.onchange();assert.ok(c.to.children.length);
 ;[c,run]=open('/Sky');
 assert.equal(c.plates.children.length,8);
 for(const b of c.plates.children){b.onclick();assert.ok(fs.existsSync(dir+'/Sky/'+c.shot.src));assert.doesNotMatch(c.bodies.innerHTML,/NaN/)}
 for(const k of ['now','later','back','next','frame'])c[k].onclick();
 ;[c,run]=open('/Rain');
 const images=new Set();
 for(const m of [c.high,c.night]){m.onclick();for(let i=0;i<19;i++){for(const k of [c.before,c.after]){assert.ok(fs.existsSync(dir+'/Rain/'+k.src));images.add(k.src)}c.next.onclick()}}
 assert.equal(images.size,76);
 ;[c,run]=open('/Fog');
 const frames=new Set();
 assert.equal(c.sites.children.length,5);
 for(const site of c.sites.children){
  site.onclick();
  for(const btn of [c.Left,c.Right,c.Reflect]){
   btn.onclick();c.off.onclick();c.on.onclick();c.slide.value=60;c.slide.oninput();
   assert.equal(c.now.style.clipPath,'inset(0 40% 0 0)');
   for(const k of [c.old,c.now]){assert.ok(fs.existsSync(dir+'/Fog/'+k.src));frames.add(k.src)}
  }
 }
 assert.equal(frames.size,30);
 ;[c,run]=open('','',true);run("panels[0].buttons[1].onclick()");assert.match(c.save.textContent,/Save notes/);c.export.onclick();assert.match(await blob.text(),/Revisit/);
 console.log('Passed 566 route directions, all guide links to the atlas, 8 sky views, 76 Rain views, 30 fog frames, local notes, text export and storage-denied fallback.');
}
verify().catch(e=>{console.error(e);process.exitCode=1});
