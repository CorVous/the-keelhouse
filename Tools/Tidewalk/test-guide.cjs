const fs=require("fs"),vm=require("vm"),assert=require("assert");
const html=fs.readFileSync("Index.html","utf8"),nodes={};
for(const m of html.matchAll(/ id="(.*?)"/g)){
 nodes[m[1]]={children:[],style:{},add(){},setAttribute(k,v){this[k]=v},replaceChildren(){this.children=[]},append(el){this.children.push(el)}};
}
const document={getElementById(id){assert(nodes[id]);return nodes[id]},createElement(){return{style:{},setAttribute(k,v){this[k]=v}}}};
function Option(){}
const ctx=vm.createContext({document,Option});vm.runInContext(html.split("<script>")[1].split("</script>")[0],ctx);
const seen=new Set();

const [keys,trips]=vm.runInContext('[keys,trips]',ctx);
let total=0,steps=0;
for(let a of keys)for(let b of keys){
 if(a===b)continue;
 ctx.setTrip(a,b);total++;
 const [length,path]=trips[a+'-'+b];
 assert.equal(nodes.from.value,a);assert.equal(nodes.to.value,b);
 assert.equal(nodes.stops.children.length,path.length);
 for(let i=0;i<path.length;i++){
  const here=path[i];steps++;
  assert.equal(nodes.stops.children[i]['aria-pressed'],'true');
  assert.equal(nodes.prev.disabled,i===0);
  assert.equal(nodes.next.disabled,i===path.length-1);
  for(let [key,dir] of [['view','Leaving/'],['read','Saved/Read'],['dial','Saved/Dial'],['old','Base/Dial']]){
   if(nodes[key].disabled){assert(['Wood','Sound'].includes(here));continue}
   nodes[key].onclick();
   const filename=nodes.photo.src;
   if(key==='view')assert.equal(filename,'Leaving/'+(i+1===path.length?path[i-1]+'-'+here:here+'-'+path[i+1])+'.jpg');
   else assert.equal(filename,dir+here+'.jpg');
   if(!seen.has(filename))assert(fs.existsSync(filename),filename);
   seen.add(filename);
  }
  nodes.next.onclick();
 }
 nodes.swap.onclick();assert.equal(nodes.from.value,b);assert.equal(nodes.to.value,a);
}
assert.equal(seen.size,116);
console.log(total,'trips',steps,'turn and arrival checks',seen.size,'photographs');
