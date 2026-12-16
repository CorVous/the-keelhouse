const fs=require('fs'),vm=require('vm'),root='Concepts/Keelhouse/Three moons/';
const page=fs.readFileSync(root+'Index.html','utf8'),nodes={};
const node=()=>({children:[],appendChild(b){this.children.push(b)},setAttribute(k,v){this[k]=v}});
const ctx=vm.createContext({document:{getElementById:id=>nodes[id]??=node(),createElement:node},setInterval:()=>{}});
vm.runInContext(page.split('<script>')[1].split('</script>')[0],ctx);
const verify=(condition,msg)=>{if(!condition)throw Error(msg)};
const dates=fs.readFileSync('Tools/Syzygy/Output/Clock.tsv','utf8').trim().split(/\r?\n/).slice(1);
let max=0;
for(const row of dates){
 const [key,date,points]=row.split('\t');
 let expected=Array.from(points.matchAll(/-?\d+\.\d+/g),m=>Number(m[0]));
 const actual=vm.runInContext("sky("+Date.parse(date.replace(' ','T'))/1000+").flat()",ctx);
 verify(expected.length===12,key);
 expected.forEach((v,j)=>max=Math.max(max,Math.abs(v-actual[j])));
}
verify(max<.0001,'orbit mismatch '+max);
for(const button of nodes.plates.children){
 button.onclick();
 verify(fs.existsSync(root+nodes.shot.src)&&nodes.shot.src===nodes.full.href,'photo');
 const a=nodes.stamp.textContent;
 nodes.back.onclick();nodes.next.onclick();verify(a===nodes.stamp.textContent,'scrub');
 nodes.later.onclick();verify(a!==nodes.stamp.textContent,'next day');
 nodes.now.onclick();nodes.frame.onclick();verify(a===nodes.stamp.textContent,'restore photo');
}
console.log(nodes.plates.children.length+' plates. UTC scrub and orbital components agree with Unity within '+max);
