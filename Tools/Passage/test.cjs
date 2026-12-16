const f=require('fs'),vm=require('vm'),path='Concepts/Keelhouse/Passage/';
const html=f.readFileSync(path+'Index.html','utf8'), elements={};
function elem(){return {style:{},children:[],add(v){this.children.push(v)},appendChild(v){this.add(v)},setAttribute(){}}}
for(const m of html.matchAll(/id="([a-z]+)"/g)) elements[m[1]]=elem();
const pins=Array.from(html.matchAll(/data-key="([^"]+)"/g),m=>({dataset:{key:m[1]},classList:{toggle(){}}}));
const ctx=vm.createContext({document:{getElementById:id=>elements[id],createElement:elem,querySelectorAll:()=>pins},Option:function(){}});
vm.runInContext(html.split('<script>')[1].split('</script>')[0],ctx);
const files=new Set();
for(let i=0;i<58;i++){
 for(let k of ['before','after']){let v=elements[k].src;if(!f.existsSync(path+v))throw Error(v);files.add(v)}
 elements.next.onclick();
}
for(let b of elements.stops.children)b.onclick();
for(let p of pins){
 p.onkeydown({key:'Enter',preventDefault(){}});
 if(elements.after.src!='Saved/'+p.dataset.key+'.jpg') throw Error(p.dataset.key);
}
elements.prev.onclick();elements.old.onclick();elements.new.onclick();elements.slider.value=40;elements.slider.oninput();
if(elements.after.style.clipPath!='inset(0 60% 0 0)'||pins.length!==8||files.size!==116||elements.place.children.length!==58||elements.stops.children.length!==7)throw Error('Coverage');
console.log(files.size+' images, '+pins.length+' pins, 7 shortcuts, slider OK');
