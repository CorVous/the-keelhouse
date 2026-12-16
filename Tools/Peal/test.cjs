const fs=require('fs'),vm=require('vm'),base='Concepts/Keelhouse/Bronze tide/';
const page=fs.readFileSync(base+'Index.html','utf8');
const element=()=>({style:{},items:[],appendChild(n){this.items.push(n)},setAttribute(k,v){this[k]=v}});
const buttons=[0,12,24,36].map(start=>({...element(),dataset:{start}}));
const player={currentTime:0,play:()=>Promise.resolve()},stage=element(),note=element();
const sandbox={document:{getElementById:id=>({player,stage,note})[id],querySelectorAll:()=>buttons,createElement:element}};
vm.runInNewContext(page.split('<script>')[1].split('</script>')[0],sandbox);
for(const b of buttons){
 b.onclick();
 if(player.currentTime!=b.dataset.start||b['aria-current']!=='true')throw Error('Jump');
}
let count=0;
for(const row of fs.readFileSync('Tools/Peal/Output/Strikes.tsv','utf8').trim().split(/\r?\n/)){
 const [n,b]=row.split('\t').map(Number);
 player.currentTime=n/24000;player.onseeked();
 if(stage.items[b].style.opacity!==1||!note.textContent.includes(String(++count).padStart(2,'0')+' / 42'))throw Error('Pulse');
}
for (const a of page.matchAll(/(?:src|href)="([^"]+)"/g))if(!fs.existsSync(base+a[1]))throw Error(a[1]);
console.log(count,'onsets, four passages and local files passed');
