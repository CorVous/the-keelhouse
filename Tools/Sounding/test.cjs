const fs=require('fs'),vm=require('vm'),base='Concepts/Keelhouse/The Listening Strand/';
const page=fs.readFileSync(base+'Index.html','utf8'),controls={};
for(const m of page.matchAll(/id="([a-z]+)"/g))controls[m[1]]={style:{},add(){}};
const ctx=vm.createContext({document:{getElementById:id=>controls[id],addEventListener(){}},Option:function(){}});
vm.runInContext(page.split('<script>')[1].split('</script>')[0],ctx);
const files=new Set();
for(let i=0;i<20;i++){
 for(const k of ['sky','old']){
  const name=base+controls[k].src;
  if(!fs.existsSync(name))throw Error(name);
  files.add(name);
 }
 if(controls.photo.href!==controls.sky.src)throw Error('Image target');
 controls.split.oninput({target:{value:42}});
 if(controls.line.style.left!=='42%')throw Error('Slider');
 controls.next.onclick();
}
if(files.size!==40||controls.place.selectedIndex!==0)throw Error('Navigation');
console.log(files.size+' frames checked');
