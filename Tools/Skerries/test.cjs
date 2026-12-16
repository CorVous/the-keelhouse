const fs=require('fs'),vm=require('vm'),base='Concepts/Keelhouse/Strandlines/';
const page=fs.readFileSync(base+'Index.html','utf8'),controls={};
function item(){return {style:{},children:[],add(x){this.children.push(x)}}}
for(const m of page.matchAll(/id="([a-z]+)"/g))controls[m[1]]=item();
const ctx=vm.createContext({document:{getElementById:id=>controls[id]},Option:function(){}});
vm.runInContext(page.split('<script>')[1].split('</script>')[0],ctx);
const files=new Set();
for(let i=0;i<15;i++){
 for(const k of ['sky','old']){
  const name=base+controls[k].src;
  if(!fs.existsSync(name))throw Error(name);
  files.add(name);
 }
 if(controls.photo.href!==controls.sky.src)throw Error('Image target');
 for (const phase of ['rose','dark','day']){
  controls[phase].onclick();
  if(!fs.existsSync(base+controls.sky.src))throw Error(controls.sky.src);
  files.add(base+controls.sky.src);
 }
 controls.next.onclick();
}
controls.prev.onclick();
if(controls.place.selectedIndex!==14)throw Error('Reverse');
controls.place.onchange({target:{value:'5'}});
controls.b.onclick();controls.s.onclick();
controls.split.oninput({target:{value:36}});
if(controls.place.selectedIndex!==5||files.size!==60||controls.old.style.clipPath!=='inset(0 64% 0 0)'||controls.place.children.length!==15)throw Error('Coverage');
console.log('60 matched images, chooser, previous, next, slider and file targets passed');
