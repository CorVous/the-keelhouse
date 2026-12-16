// Compile the project's watch room page layout and the Lettersea stroke font.
const fs = require('node:fs'), path = require('node:path'), sharp = require('sharp')
const {execFileSync} = require('node:child_process')
const layout = fs.readFileSync(path.join(__dirname,"Watch.layout.svg"),"utf8")
const {terms,font}=JSON.parse(execFileSync('python',['-B','-c',
  'from lettersea import terms,rib,mark,strokes;import json;print(json.dumps(dict(terms=terms,font={c+v:strokes(c+v) for c in rib for v in mark})))'
],{cwd:__dirname,encoding:'utf8'}))
Object.assign(terms,{n:'heki',gauge:'yeto',shell:'naki',run:'rala',cloth:'wefi',boat:'suri',well:'miku',ramp:'hara',foot:'dubo',station:'kuma',night:'nelo',car:'vira'})
const phrases={
 'the sound / watch 01':'lomu yera 01','boardwalks and public landings':'ra bi tika',
 'you are here':'ye mi','on foot':'ra','leave the watch':'yera pa','cross the reeds':'pilo rima',
 'fork right':'faro toki','follow the gold bars':'saya ri ra','at the shell beds':'naki guma',
 'turn left for the rise':'kiro teki ha','pass the orchard':'foma ra','market to your left':'no teki',
 'at the top':'ha so','turn right at seed':'nepi kiro toki','at the gauge':'yeto mi',
 'turn right again':'kiro toki ti','below the tracks':'ri du','double back up the ramp':'rota ha hara',
 'about 4 minutes on foot':'4 ne ra','listening station / 01':'yera kuma 01',
 'three knocks through the moorings':'tu supo furi','sound car empty rain in the shell beds':'lomu pa yamu guma',
 'found a fourth knock on the return':'fo supo rota','it s the kettle against the side of the tug':'biyo boku suri',
 'leave a cup for the next watch':'biku ne ti yera','hydrophone / east pile':'luti yaki tuki',
 'railways of the keelhouse':'domu ri','ring on board for the next stop':'kele ne ti ka'
}
terms.orchard ||= 'foma'
let count=0
const atlas=layout.replace(/<text\b([^>]*)>(.*?)<\/text>/g,(_,attrs,text)=>{
 count++
 const a=Object.fromEntries([...attrs.matchAll(/([\w-]+)="([^"]*)"/g)].map(m=>[m[1],m[2]]))
 const key=text.toLowerCase().replace(/&[^;]+;|[’']/g,' ').replace(/\.(?!\d)/g,'').replace(/\s+/g,' ').trim()
 const msg=phrases[key]??key.split(' ').map(w=>{
   if(/^[\d.]+$/.test(w)) return w
   if(!(w in terms))throw Error('Missing word '+w)
   return terms[w]
 }).filter(Boolean).join(' ')
 const height=+a['font-size'],y=+a.y,x=+a.x
 const width=y>1488? (x%512===297?365:449) : y>1050?(x===55?157:172) : x>=1420?557:x===973?262:x===940?285:x===1328?520:x>=1190?760:x===744?490:x===140?525:x===54?1010:181
 let glyphs=[],advance=0
 for(const word of msg.split(' ')){
   if(/^[\d.]+$/.test(word)){glyphs.push([advance,word]);advance+=word.length*.63}
   else{
    for(let i=0;i<word.length;i+=2){
     const syllable=word.slice(i,i+2)
     if(!font[syllable])throw Error(syllable+' in '+word)
     glyphs.push([advance+.54,font[syllable]]);advance+=1.17
    }
   }
   advance+=.47
 }
 advance-=.47
 const scale=Math.min(height*.87,width/advance)
 const left=x-scale*advance*({'start':0,'middle':.5,'end':1}[a['text-anchor']])
 let parts=[]
 for(const [dx,g] of glyphs){
  if(typeof g==='string')parts.push('<text x="'+dx+'" y="0.4" font-family="sans-serif" font-size="1" font-weight="bold" fill="'+a.fill+'">'+g+'</text>')
  else parts.push('<path fill="none" stroke="'+a.fill+'" stroke-width=".107" stroke-linecap="round" d="'+g.map(([x1,y1,x2,y2])=>'M'+(dx+x1)+' '+(-y1)+'L'+(dx+x2)+' '+(-y2)).join('')+'"/>')
 }
 return '<g transform="translate('+left+','+(y-height*.36)+') scale('+scale+')">'+parts.join('')+'</g>'
})
if(count!==95||atlas.includes('NaN'))throw Error('Layout mismatch')
sharp(Buffer.from(atlas)).png().toFile(process.argv[2]).then(info=>console.log(count,'labels',info.width,info.height))

