// Screen for viable LODs without moving boundary vertices or pruning islands.
const fs=require('node:fs'), path=require('node:path');
const {MeshoptSimplifier:S}=require('../Seventh/Output/node_modules/meshoptimizer');
async function run() {
 await S.ready;
 const folder=path.join(__dirname,'Output','ChalkExport');
 const data=fs.readFileSync(path.join(folder,'Bays.bin'));
 const lines=['section\tset\ttriangles\tquarter\terrorQuarter\tmetre\terrorMetre'];
 let offset=0;
 for(let i=0;offset<data.length;i++) {
   const n=data.readInt32LE(offset),m=data.readInt32LE(offset+4);
   offset+=8;
   const xyz=new Float32Array(data.buffer,data.byteOffset+offset,3*n);
   offset+=12*n;
   const tris=new Uint32Array(data.buffer,data.byteOffset+offset,m);
   offset+=4*m;
   const hold=i%4===3;
   if(hold!==process.argv.includes('--hold'))continue;
   const row=[i,hold?'reserved':'study',m/3];
   for(const cap of [.25,1]) {
     const [ids,error]=S.simplify(tris,xyz,3,0,cap,['ErrorAbsolute','LockBorder']);
     if(ids.length%3||ids.length>m||!ids.length||error>cap+1e-5)throw new Error('Bad section '+i);
     row.push(ids.length/3,error);
   }
   lines.push(row.join('\t'));
 }
 const sums=lines.slice(1).reduce((s,l)=>[2,3,5].map((k,j)=>s[j]+Number(l.split('\t')[k])),[0,0,0]);
 console.log(lines.length-1,sums);
 fs.writeFileSync(path.join(folder,process.argv.includes('--hold')?'Reserved.tsv':'Study.tsv'),lines.join('\n')+'\n');
}
run().catch(e=>{console.error(e);process.exitCode=1});

