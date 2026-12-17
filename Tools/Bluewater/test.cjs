const fs=require("fs"),vm=require("vm"),assert=require("node:assert/strict")
const path="Concepts/Keelhouse/Blue water/",doc=fs.readFileSync(path+"Index.html","utf8")
const parts={}
for(const match of doc.matchAll(/id="([a-z]+)"/g)){
 parts[match[1]]={selectedIndex:0,children:[],add(x){this.children.push(x)},setAttribute(k,v){this[k]=String(v)}}
}
parts.clock.value="High"
const ctx=vm.createContext({document:{getElementById:id=>parts[id]},Option:function(label,key){this.label=label;this.key=key}})
vm.runInContext(doc.split("<script>")[1].split("</script>")[0],ctx)
const seen=new Set()
assert.equal(parts.locations.children.length,16)
for(let i=0;i<16;i++){
 assert.equal(parts.locations.selectedIndex,i)
 for(const time of ["High","Afternoon","Sunset","Last","Night","Dawn"]){
  parts.clock.value=time
  parts.clock.onchange()
  const compare=time==="High"||time==="Night"
  assert.equal(parts.old.hidden,!compare)
  assert.equal(parts.right.href,parts.after.src)
  const names=[parts.after.src]
  if(compare){assert.equal(parts.left.href,parts.before.src);names.push(parts.before.src)}
  for(const file of names){
   assert.ok(fs.statSync(path+file).size>2000)
   seen.add(file)
  }
 }
 parts.next.onclick()
}
assert.equal(parts.locations.selectedIndex,0)
parts.prev.onclick()
assert.equal(parts.locations.selectedIndex,15)
assert.equal(seen.size,128)
console.log("Checked all six times, navigation and",seen.size,"images")
