const fs=require("fs"),vm=require("vm");
const root='Concepts/Keelhouse/Daywatch/',page=fs.readFileSync(root+'Index.html','utf8');
const controls={};
function item(){return {children:[],appendChild(x){this.children.push(x)},setAttribute(k,v){this[k]=v}}}
for(const m of page.matchAll(/id="([a-z]+)"/g))controls[m[1]]=item();
const ctx=vm.createContext({document:{getElementById:id=>controls[id],createElement:item},Option:function(){}});
vm.runInContext(page.split('<script>')[1].split('</script>')[0],ctx);
const files=new Set();
for(let i=0;i<22;i++){
 for(const phase of controls.times.children){
  phase.onclick();
  const name=root+controls.view.src;
  if(!fs.existsSync(name)||controls.photo.href!==controls.view.src||phase['aria-pressed']!=='true')throw Error(name);
  files.add(name);
 }
 controls.next.onclick();
}
controls.prev.onclick();
if(controls.place.selectedIndex!==21)throw Error('Reverse');
controls.place.onchange({target:{value:'7'}});
controls.dial.oninput({target:{value:4}});
if(controls.place.selectedIndex!==7||controls.photo.href!=='Night-Moon.jpg'||files.size!==132||controls.place.children.length!==22)throw Error('Coverage');
console.log('132 images, chooser, previous, next, phases, slider and file targets passed');
