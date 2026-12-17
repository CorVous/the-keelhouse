const fs=require("fs"),vm=require("vm"),assert=require("node:assert/strict")
const path="Concepts/Keelhouse/Lamp light/",doc=fs.readFileSync(path+"Index.html","utf8")
const parts={}
for(const match of doc.matchAll(/id="([a-z]+)"/g)){
 parts[match[1]]={selectedIndex:0,children:[],add(x){this.children.push(x)},setAttribute(k,v){this[k]=String(v)}}
}
const ctx=vm.createContext({document:{getElementById:id=>parts[id]},Option:function(label,key){this.label=label;this.key=key}})
vm.runInContext(doc.split("<script>")[1].split("</script>")[0],ctx)
const seen=new Set()
assert.equal(parts.locations.children.length,8)
for(let i=0;i<8;i++){
 assert.equal(parts.locations.selectedIndex,i)
 for(const btn of [parts.noon,parts.night]){
  btn.onclick()
  assert.equal(btn["aria-pressed"],"true")
  assert.equal(parts.left.href,parts.before.src)
  assert.equal(parts.right.href,parts.after.src)
  for(const file of [parts.before.src,parts.after.src]){
   assert.ok(fs.statSync(path+file).size>2000)
   seen.add(file)
  }
 }
 parts.next.onclick()
}
assert.equal(parts.locations.selectedIndex,0)
parts.prev.onclick()
assert.equal(parts.locations.selectedIndex,7)
assert.equal(seen.size,32)
console.log("Checked both time buttons, navigation and",seen.size,"images")
