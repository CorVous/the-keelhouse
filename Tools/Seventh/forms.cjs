const fs = require('fs');
const {MeshoptSimplifier:S} = require('./Output/node_modules/meshoptimizer');
process.chdir(__dirname+'/Output');
const mode=process.argv[2]||'Coarse';
const input=fs.openSync('Forms.bin','r'), output=fs.openSync(mode+'.bin','w');
const records=fs.readFileSync('Forms.tsv','utf8').trim().split(/\r?\n/);
async function run(){
 await S.ready;
 let offset=0, counts=[], totals={}, tmp=Buffer.alloc(0);
 const out=fs.openSync(mode+'.tsv','w');
 for(let row of records){
  const [n,k,mesh,mat,v,t,s,r,d]=row.split('\t'), start=offset;
  offset+=12*(1+Number(v)+Number(t));
  if(t<200) continue;
  let metres=0;
  if(k==='proxy')metres=Math.max(250,+d);
  if(k==='last'||k==='mid')metres=Math.max(20,+d);
  if(k==='ind'||k==='control'||k==='mobile')metres=465;
  if(k==='first'&&t>2500)metres=15;
  if(metres<=0)continue;
  let size=offset-start;
  if(tmp.length<size)tmp=Buffer.alloc(size);
  if(fs.readSync(input,tmp,0,size,start)!=size||tmp.readInt32LE()!=n)throw Error(n);
  let xyz=new Float32Array(tmp.buffer,12,v*3), idx=new Uint32Array(tmp.buffer,12*(1+Number(v)),t*3);
  let threshold=metres/s*(mode==='Coarse'?.0024:.00098);
  let [a,err]=S.simplify(idx,xyz,3,Math.max(24,Math.floor(t*.12)*3),threshold,['ErrorAbsolute','Prune']);
  if(a.length<12||a.length>idx.length*.80)continue;
  let key=Number(n), st=totals[k]??=[0,0,0];
  st[0]++;st[1]+=Number(t);st[2]+=a.length/3;
  fs.writeSync(output,new Int32Array([key,+v,+t,a.length]));
  fs.writeSync(output,a);
  fs.writeSync(out,[key,k,+t,a.length/3,metres,err*s,mesh].join('\t')+'\n');
 }
 console.log(mode,totals);
}
run().catch(e=>{console.error(e);process.exitCode=1});
