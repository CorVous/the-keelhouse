const fs=require('fs'),vm=require('vm'),base='Concepts/Keelhouse/The rain collector/';
const page=fs.readFileSync(base+'Index.html','utf8'),controls={};
function item(){return {style:{},children:[],setAttribute(){},add(x){this.children.push(x)},appendChild(x){this.add(x)}}}
for(const m of page.matchAll(/id="([a-z]+)"/g))controls[m[1]]=item();
const ctx=vm.createContext({document:{getElementById:id=>controls[id],createElement:item},Option:function(){}});
vm.runInContext(page.split('<script>')[1].split('</script>')[0],ctx);
let files=new Set();
for(const mode of [controls.high,controls.night]){
 mode.onclick();
 for(let i=0;i<20;i++){
 for(const k of ['before','after']){
  const name=base+controls[k].src;
  if(!fs.existsSync(name))throw Error(name);
  files.add(name);
 }
 controls.next.onclick();
}
}
for(const b of controls.jumps.children)b.onclick();
controls.old.onclick();controls.now.onclick();controls.slider.value=36;controls.slider.oninput();
if(files.size!==80||controls.after.style.clipPath!=='inset(0 64% 0 0)'||controls.pick.children.length!==20||controls.jumps.children.length!==5)throw Error('Coverage');
console.log('80 images, 5 jumps, selector and reveal slider passed');
