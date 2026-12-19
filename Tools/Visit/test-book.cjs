const assert=require('node:assert/strict'),fs=require('node:fs'),vm=require('node:vm')
const source=fs.readFileSync(__dirname+'/Fieldbook.html','utf8').split('<script>')[1].split('</script>')[0]
const elements={}
class Element {
 constructor(){this.value='';this.children=[]}
 replaceChildren(...rows){this.children=rows}
 append(...rows){this.children.push(...rows)}
 setAttribute(k,v){this[k]=v}
 add(item){this.children.push(item)}
}
const document={createElement:()=>new Element(),getElementById:k=>elements[k]??=new Element(),addEventListener(){},querySelector:k=>elements[k]??=new Element()}
const location={hash:'#BelowWorks021'}
const ctx={document,window:{addEventListener(){}},location,Image:Element,Option:Element}
vm.runInNewContext(source,ctx)
const e=elements
assert.equal(e.item.children.length,989)
assert.equal(e.item.value,'BelowWorks021')
assert.equal(e.views.children.length,2)
e.mode.children.find(x=>x.textContent==='Lamp spill').onclick()
assert.match(e.views.children[1].children[0].href,/Spill\/Night\/BelowWorks021/)
e.next.onclick();assert.equal(e.item.value,'BelowWorks022')
e.back.onclick();assert.equal(e.item.value,'BelowWorks021')
e.group.value='Pier rails';e.group.onchange();assert.equal(e.item.children.length,31)
e.query.value='unlikely query';e.query.oninput();assert.equal(e.article.hidden,true)
e.group.value='';e.query.value='Visit239';e.query.oninput();assert.equal(e.item.value,'Visit239')
e.mode.children.find(x=>x.textContent==='Detail').onclick()
assert.match(e.views.children[0].children[0].href,/DetailBVisit239/)
console.log('OK · index, dive lighting, next and previous, piers, no matches, search and alternate angles')


for(const button of e.stories.children){
 button.onclick()
 assert.equal(e.item.children.length,7)
 for(let i=1;i<=7;i++){
  assert.ok(e.name.textContent.startsWith(i+' of 7'))
  assert.equal(e.views.children.length,2)
  assert.match(e.views.children[1].children[0].href,/Craft\d+/)
  e.next.onclick()
 }
}
console.log('OK · 21 craft stages')
