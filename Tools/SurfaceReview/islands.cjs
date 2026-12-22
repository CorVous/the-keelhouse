// Find whole pieces lost by the original simplification. Use exactly welded
// positions to connect faces split at UV, color and normal seams.
module.exports=function restore(v,src,old,threshold) {
 const count=v.length/3;
 const parent=new Int32Array(count),byPosition=new Map();
 for(let i=0;i<count;i++){
   let key=v[3*i]+','+v[3*i+1]+','+v[3*i+2];
   if(!byPosition.has(key))byPosition.set(key,i);
   parent[i]=byPosition.get(key);
 }
 function root(i){
   while(i!==parent[i]) {parent[i]=parent[parent[i]];i=parent[i]}
   return i;
 }
 for(let i=0;i<src.length;i+=3){
   const a=root(src[i]);parent[root(src[i+1])]=a;parent[root(src[i+2])]=a;
 }
 const kept=new Uint8Array(count);
 for(let i of old)kept[root(i)]=1;
 const lost=new Map();
 for(let i=0;i<src.length;i+=3){
   const id=root(src[i]);if(kept[id])continue;
   const part=lost.get(id)??{start:[],lo:[Infinity,Infinity,Infinity],hi:[-Infinity,-Infinity,-Infinity]};
   lost.set(id,part);
   part.start.push(i);
   for(let j=0;j<3;j++)for(let k=0;k<3;k++){
     const p=v[3*src[i+j]+k];
     part.lo[k]=Math.min(part.lo[k],p);part.hi[k]=Math.max(part.hi[k],p);
   }
 }
 const extra=[];
 let max=0,restored=0;
 for(let {start,lo,hi} of lost.values()){
    const size=hi.map((n,i)=>n-lo[i]).sort((a,b)=>b-a);
    // Keep long structural members and large panels. A detached bolt at the
    // edge of an asset can change its AABB by hundreds of metres on its own.
    if(size[0]<threshold && size[0]*size[1]<threshold*threshold*.25)continue;
    max=Math.max(max,size[0]); restored++;
    for(let i of start)extra.push(src[i],src[i+1],src[i+2]);
 }
 const result=new Uint32Array(old.length+extra.length);
 result.set(old); result.set(extra,old.length);
 return {result,restored,max};
};
