// Typeset new railway enamel from the vector dies and the watch room syllabary.
const fs = require('node:fs'), path = require('node:path'), sharp = require('sharp')
const {execFileSync}=require('node:child_process')
const {terms,font}=JSON.parse(execFileSync('python',['-B','-c',
 'from lettersea import terms,rib,mark,strokes;import json;print(json.dumps(dict(terms=terms,font={c+v:strokes(c+v) for c in rib for v in mark})))'
],{cwd:path.join(__dirname,'../Lockwater'),encoding:'utf8'}))
const base='Assets/Nightjar/Keelhouse/Crown/'
const stops=fs.readFileSync(base+'Stops.tsv','utf8').trim().split(/\r?\n/).map(l=>l.split('\t'))
const layout=fs.readFileSync(path.join(__dirname,'Stations.layout.svg'),'utf8')
const words=['domu ku','ka ri','ye mi','ra rima','soro ra','fela fudo','yamu piki','saka','ha ri','lomu','vaha']
// Two lines of directions under each local landmark. Retain the original
// station order so the brass map pointers and individual pictograms agree.
const notes=[
 ['fela fudo','suri ra ha heki','nuki ha ne taso'],
 ['rima ne saka','mi rima','yaki ra miti'],
 ['duna ra','mero haku ne nara','soro ra saka'],
 ['neku','pilo rima na domu','vaha ra yamu piki'],
 ['ta luyo','yeto ra heki','mu rima na furu'],
 ['bomu','su furu kiro','vira na bomu'],
 ['mu tuma','laki da yaki','ye na melo'],
 ['mero haku','toki ha ra','ta rima'],
 ['fela nu','ra pa tuki','toki na funo'],
 ['mi kuma','ra pa da','saka ku du'],
 ['rota tuki','rima na soro','tuma du yema'],
 ['mi tika','du ye ne tavu','suri kuma'],
 ['po gaya','laki rika na mi','kiro rima'],
 ['va luyo','tu va da ra','di ne kiro'],
 ['muku','mu ra','lune na yeto'],
 ['yema maka','rota ra nuki','boku na gaya'],
 ['yamu piki','da rima','mu ra na guma'],
 ['sifo ku','mi ha riku','weku ku du'],
 ['faro tuma','ri du rota','ve na mu'],
 ['mu soku','du ra tuma','ha ye pilo']]
for(const [i,[line,name,x,y]] of stops.entries()){
 const n=terms[name.toLowerCase()],l=terms[line.toLowerCase()]
 if(!n||!l||!layout.includes('x="'+x+'" y="'+(+y+(line==='Sound'?-48:76))+'"'))throw Error(name)
 words.push(n,l+' ri '+n,...notes[i])
}
// Automatic service, boarding, the next stop and walking connections.
words.push('vira bi ka','ve ne nara','ti ka poda','ra ne rima')
let j=0
const svg=layout.replace(/<text\b([^>]*)>(.*?)<\/text>/g,(_,attrs,src)=>{
 const a=Object.fromEntries([...attrs.matchAll(/([\w-]+)="([^"]*)"/g)].map(m=>[m[1],m[2]]))
 const x=+a.x,y=+a.y,h=+a['font-size'],i=j++,msg=words[i]
 const limit=i<11?[510,486,250,283,235,235,235,105,140,105,105][i]:i>=111?[337,264,560,392][i-111]:[172,296,339,447,447][(i-11)%5]
 let w=0,d=''
 for(const word of msg.split(' ')){
  for(let k=0;k<word.length;k+=2){
   const glyph=font[word.slice(k,k+2)]
   if(!glyph)throw Error(msg)
   for(const [u,v,r,s] of glyph)d+='M'+(w+.49+u)+' '+(-v)+'L'+(w+.49+r)+' '+(-s)
   w+=1.17
  }
  w+=.46
 }
 w-=.65
 const scale=Math.min(h*.89,limit/w),left=x-(a['text-anchor']==='middle'?w*scale/2:0)
 return '<path transform="translate('+left+' '+(y-h*.35)+') scale('+scale+')" fill="none" stroke="'+a.fill+'" stroke-width=".105" stroke-linecap="round" d="'+d+'"/>'
})
if(j!==115||svg.includes('<text')||svg.includes('NaN'))throw Error('Unexpected type layout')
sharp(Buffer.from(svg)).png().toFile(base+'Press.png').then(info=>console.log(info.width,info.height,j))

