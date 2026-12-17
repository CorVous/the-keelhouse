const fs=require('fs'),vm=require('vm'),base='Concepts/Keelhouse/The long water/';
const page=fs.readFileSync(base+'Index.html','utf8'),controls={};
function item(){return {children:[],setAttribute(){},add(x){this.children.push(x)},appendChild(x){this.add(x)}}}
for(const m of page.matchAll(/id="([a-z]+)"/g))controls[m[1]]=item();
const ctx=vm.createContext({document:{getElementById:id=>controls[id],createElement:item},Option:function(){}});
vm.runInContext(page.split('<script>')[1].split('</script>')[0],ctx);
const files=new Set();
for(let i=0;i<20;i++){
 const path=base+controls.plate.src;
 if(!fs.existsSync(path)||!controls.cost.textContent||!controls.caption.textContent)throw Error(path);
 files.add(path);controls.next.onclick();
}
for(const b of controls.jump.children)b.onclick();
for(const b of controls.strip.children)b.onclick();
controls.pick.selectedIndex=0;controls.pick.onchange();controls.prev.onclick();
if(files.size!==20||controls.pick.selectedIndex!==19||controls.strip.children.length!==20)throw Error('coverage');
console.log('20 photos, captions, navigation and counts verified');
