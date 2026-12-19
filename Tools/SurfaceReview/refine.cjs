// Build comparison meshes from the same vertex buffers, retaining separate islands.
// Use the meshoptimizer dependency already used by Tools/Seventh.
const fs=require('node:fs'),path=require('node:path');
const {MeshoptSimplifier:S}=require('../Seventh/Output/node_modules/meshoptimizer');
process.chdir(path.join(__dirname,'Output'));
function rows(name){return fs.readFileSync(name+'.jsonl','utf8').trim().split(/\r?\n/).map(JSON.parse)}
const byId=new Map(rows('source').flatMap(s=>s.ids.map(i=>[i,s])));
const refs=rows('distant/sub');
const a=fs.openSync('source.bin','r'), b=fs.openSync('distant/sub.bin','r');
function read(fd,row){
 const h=Buffer.alloc(12);
 fs.readSync(fd,h,0,12,row.offset);
 if(h.readInt32LE(0)!=row.n)throw Error('record');
 const v=h.readInt32LE(4),t=h.readInt32LE(8),data=Buffer.alloc((v*3+t)*4);
 if(fs.readSync(fd,data,0,data.length,row.offset+12)!=data.length)throw Error('truncated');
 return [new Float32Array(data.buffer,0,v*3),new Uint32Array(data.buffer,v*12,t)];
}
function bounds(v,t){
 let lo=[Infinity,Infinity,Infinity],hi=lo.map(x=>-x);
 for(const i of t)for(let j=0;j<3;j++){
   let x=v[i*3+j];lo[j]=Math.min(lo[j],x);hi[j]=Math.max(hi[j],x);
 }
 return [...lo,...hi];
}
function loss(before,after){
 return Math.max(...before.map((v,j)=>Math.abs(v-after[j])));
}
async function run(){
 await S.ready;
 const islands=process.argv[2]==='islands';
 const tag=islands?'islands':'refine';
 const out=fs.openSync(tag+'.bin','w');
 const log=fs.openSync(tag+'.tsv','w');
 fs.writeSync(log,"key\tsource\told\tnew\tedge_loss_before\tedge_loss_after\terror\tadded\tlongest\n");
 let totals=[0,0,0,0];
 for(const sub of refs){
   const full=byId.get(sub.ids[0]);
   const [v,ix]=read(a,full),[,old]=read(b,sub);
   const orig=bounds(v,ix);
   let diff=loss(orig,bounds(v,old));
   if(!islands&&diff<=1)continue;
   // Scale tolerance against the original span and cap it at 25 cm.
   const span=Math.max(orig[3]-orig[0],orig[4]-orig[1],orig[5]-orig[2]);
   const limit=Math.min(.25,span*.001);
   let indices,error,added=0,longest=0;
   if(islands){
     let r=require('./islands.cjs')(v,ix,old,Number(process.argv[3]||6));
     if(!r.restored)continue;
     indices=r.result;added=r.restored;longest=r.max;error=0;
   }else [indices,error]=S.simplify(ix,v,3,old.length,limit,['ErrorAbsolute']);
   const gap=loss(orig,bounds(v,indices));
   if((!islands&&gap>limit*1.5) || !indices.length || indices.length>ix.length)continue;
   fs.writeSync(out,Buffer.from(full.sha,'hex'));
   fs.writeSync(out,new Uint32Array([v.length/3,ix.length,indices.length]));
   fs.writeSync(out,indices);
   fs.writeSync(log,[full.sha,ix.length/3,old.length/3,indices.length/3,diff,gap,error,added,longest].join('\t')+'\n');
   totals[0]++;totals[1]+=ix.length/3;totals[2]+=old.length/3;totals[3]+=indices.length/3;
 }
 console.log('tested, original triangles, old triangles, new triangles',totals);
}
run().catch(e=>{console.error(e);process.exitCode=1});
