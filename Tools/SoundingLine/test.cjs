const fs=require("node:fs"),vm=require("node:vm"),path=require("node:path"),assert=require("node:assert");
const here=path.join(__dirname,"../../Concepts/Keelhouse/The sounding line");
const html=fs.readFileSync(path.join(here,"Index.html"),"utf8");
const build=()=>({setAttribute(k,v){this[k]=v}});
const el=Object.fromEntries([...html.matchAll(/ id="([^"]+)"/g)].map(m=>[m[1],build()]));
el.light.children=Array.from(html.matchAll(/data-mode="([^"]+)"/g),m=>Object.assign(build(),{dataset:{mode:m[1]}}));
const document={getElementById:id=>el[id]};
vm.runInNewContext(html.split("<script>")[1].split("</script>")[0],{document});
const shots=new Set();
for(const b of el.light.children){
 b.onclick();
 el.seek.oninput({target:{value:0}});
 for(let n=1;n<=12;n++){
  assert.equal(el.counter.textContent,n+" / 12");
  assert(fs.existsSync(path.join(here,el.shot.src)));
  assert(el.shot.src.startsWith(b.dataset.mode+"/"));
  assert(Number.isFinite(el.spot.cx)&&Number.isFinite(el.spot.cy));
  shots.add(el.shot.src);el.next.onclick();
 }
 el.seek.oninput({target:{value:64}});
 assert.equal(el.name.textContent,"At the shelf");
 document.onkeydown({key:"ArrowLeft",preventDefault(){}});
 assert.equal(el.name.textContent,"Into the silt");
}
assert.equal(shots.size,36);
console.log("All 36 cameras, three light settings, slider and keys passed.");
