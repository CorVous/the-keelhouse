const f=require('fs'),vm=require('vm'),path='Concepts/Keelhouse/Saltlines/';
const html=f.readFileSync(path+'Index.html','utf8'), elements={};
function elem(){return {style:{},children:[],add(v){this.children.push(v)},appendChild(v){this.add(v)},setAttribute(){},scrollIntoView(){}}}
for(let m of html.matchAll(/id="([a-z0-9]+)"/g))elements[m[1]]=elem();
const ctx=vm.createContext({document:{getElementById:id=>elements[id],createElement:elem,querySelector:elem},Option:function(){}});
vm.runInContext(html.split('<script>')[1].split('</script>')[0],ctx);
const files=new Set();
for(let i=0;i<68;i++){
 if(i===34)elements.test.onclick();
 for(let k of ['before','after']){let v=elements[k].src;if(!f.existsSync(path+v))throw Error(v);files.add(v)}
 elements.next.onclick()
}
for(let b of elements.stops.children)b.onclick();
let total=0;
for(let m of html.matchAll(/onclick="(go\('[^']+'\))"/g)){vm.runInContext(m[1],ctx);total++}
elements.prev.onclick();elements.old.onclick();elements.new.onclick();elements.slider.value=40;elements.slider.oninput();
if(total!==0||files.size!==102||elements.place.children.length!==34||elements.stops.children.length!==8)throw Error('Coverage')
console.log(files.size,elements.place.children.length,elements.stops.children.length,total,elements.after.style.clipPath)
for(let j=0;j<6;j++){
 elements['g'+j].onclick()
 if(Math.floor(elements.place.value/4)!==j)throw Error(j)
}
if(!elements.after.src.includes('6.jpg'))throw Error('wrong photo')
ctx.document.onkeydown({target:{tagName:'BUTTON'},key:'ArrowRight'})
if(elements.place.value!==21)throw Error(elements.place.value)
console.log('all marks and keyboard passed')
