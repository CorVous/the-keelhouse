const fs=require('node:fs'),vm=require('node:vm'),assert=require('node:assert/strict');
const base='Concepts/Keelhouse/Long sightlines/';
const page=fs.readFileSync(base+'Index.html','utf8');
const controls=new Map(),buttons=[100,50,0].map(v=>({dataset:{v}}));
function item(id){
 if(!controls.has(id))controls.set(id,{value:'50',selectedIndex:0,options:[],add(o){this.options.push(o)},style:{}});
 return controls.get(id);
}
vm.runInNewContext(page.split('<script>')[1].split('</script>')[0],{
 document:{getElementById:item,querySelectorAll:()=>buttons},Option:function(n,i){this.title=n;this.value=i}
});
assert.equal(item('view').options.length,19);
for(let i=0;i<19;i++){
 for(let side of ['before','after'])assert(fs.statSync(base+item(side).src).size>1000);
 assert(item('count').textContent.length>0);
 item('next').onclick();
}
assert.equal(item('view').selectedIndex,0);
item('prev').onclick();assert.equal(item('view').selectedIndex,18);
for(let b of buttons){b.onclick();assert.equal(item('edge').hidden,b.dataset.v!==50);}
console.log('19 pairs, navigation and split controls OK');
