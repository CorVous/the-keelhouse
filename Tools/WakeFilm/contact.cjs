const fs=require("fs"), path=require("path"),sharp=require("sharp");
process.chdir(path.join(__dirname,"Output"));
(async()=>{
const [label,from="0",limit="40",nw="5",wid="256",mode="see"]=process.argv.slice(2);
let start=+from, cols=+nw,w=+wid,h=Math.round(w*9/16),a=[];
if(mode==="see")a=fs.readFileSync(label+".txt","utf8").trim().split(/\r?\n/).map((v,i)=>[label+(""+i).padStart(3,"0")+"/0000.jpg",v]);
else for(let dir of fs.readFileSync(label+".txt","utf8").trim().split(/\r?\n/)){
 if(!fs.existsSync(dir))continue;
 const files=fs.readdirSync(dir).filter(f=>f.endsWith(".jpg"));
 for(let i=0;i<cols;++i){
 const file=files[Math.round((files.length-1)*i/(cols-1))];a.push([dir+"/"+file,dir+" "+file]);
 }
}
a=a.slice(start,start+ +limit).filter(r=>fs.existsSync(r[0]));
let parts=[],l=[];
for(let k=0;k<a.length;k++){
 let [src,tag]=a[k],x=k%cols*w,y=Math.floor(k/cols)*(h+18);
 parts.push({left:x,top:y,input:await sharp(src).resize(w,h).png().toBuffer()});
 l.push('<text x="'+(x+5)+'" y="'+(y+h+13)+'">'+tag+'</text>');
}
let width=cols*w,height=Math.ceil(a.length/cols)*(h+18);
parts.push({left:0,top:0,input:Buffer.from('<svg xmlns="http://www.w3.org/2000/svg" width="'+width+'" height="'+height+'"><g font-family="Arial" font-size="13" fill="#ededed">'+l.join('')+'</g></svg>')});
await sharp({create:{width,height,channels:3,background:'#151718'}}).composite(parts).jpeg({quality:89}).toFile(label+from+".jpg");
})();
