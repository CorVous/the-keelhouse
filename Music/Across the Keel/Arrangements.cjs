function arrange(title,notes,dir){
 const lib='C:/Program Files/Image-Line/FL Studio 2026/Data/Patches/';
 const [bpm,beats,bars]=({'Apron Strings':[198,6,32],'Five Pans':[131,5,24],'The Leeward Branch':[60,4,16],'Under the Silk':[53,4,16],'Letters Aloft':[91,4,24],'Plum Stones':[82,3,24]})[title];
 const school=bpm===198,forest=bpm===60,soil=bpm===82,pan=bpm===131,post=bpm===91,pool=bpm===53;
 const voices=[],lanes=[],sheet=[];
 function voice(name,patch,oct,stereo,send,colour){
  let id=voices.length;
  voices.push({name,patch,oct,stereo,send,colour});lanes.push(name);sheet.push([]);
  return (q,p,d,g,drift=0)=>{
    let start=Math.round(q*96), end=Math.min(96*beats*bars, start+Math.round(d*96));
    if(end<=start||g<=0) return;
    sheet[id].push({position_ticks:start,length_ticks:end-start,midi:p+oct,velocity:Math.max(.08,Math.min(.88,+g.toFixed(3))),fine_pitch:120+drift,pan:stereo,channel:id});
  }
 }
 let wire=voice('Strung cedar','Guitar/Acoustic nylon',0,-.27,.14,'#BE8359');
 let hull=voice('The keel','Orchestral/Pizzicato',0,0,.11,'#52756F');
 let bottle=voice('Bottle stop','Wind/Blown bottle',-12,.16,.21,'#569A92');
 let reed=voice('Membrane reed','Wind/Hot air flute',12,-.08,.17,'#509092');
 let bowl=voice('Rolled rim','Bell/Glass',0,.24,pool?.36:.20,'#719AB3');
 let cup=voice('Fired clay','Chromatics/Marimba',0,.26,.17,'#CF7652');
 let tide=voice('Vault strings','Pad/Misty',0,-.14,.13,'#787398');
 let pearl=voice('Nacre bead','Percussion/Celesta',0,.07,.19,'#B7819C');
 let heel=voice('Wooden last','Percussion/Talking drum',0,.03,.085,'#AC6044');
 let echo=voice('Doubled wire','Plucked/Smooth',0,-.34,.23,'#CDA364');
 let brass=voice('Low speaking tube','Wind/Syntheish bassoon',12,.02,.16,'#AC804E');
 let tin=voice('Fine edge','Plucked/Steel',-12,-.19,.16,'#879C99');
 let cloud=voice('Upper vault','Pad/Distant',0,.32,.23,'#8185AE');
 for(let [b,t,part,p,sec,d,g] of notes){
  const time=(sec-.18)*bpm/60;
  let at=Math.max(0,Math.round(time*96)/96);
  const grid=Math.round(time*2)/2;
  const strong=(b%4===0?1.03:b%4===3?.89:1);
  if(school){
    if(part==='bass') hull(grid,p,1.26,g*1.37*strong);
    if(part==='lute'){
     if(g>.27){wire(grid,p,d*.84,.68);echo(grid+.03,p,d,.34)}
     else if([1,2,4].includes(Math.round(t))||t>4.9&&b%2){
       wire(grid,p,.84,g*2.69); if(Math.round(t)===2&&b%4===2)tin(grid+.02,p,.63,.22,1)
     }
    }
    if(part==='reed'){reed(grid,p,d*.86,g*1.79);bottle(grid+.035,p,d*.76,g*1.25,-1)}
    if(part==='bellows'){echo(grid,p,d*.86,g*1.80);if(g>.17)reed(grid,p-12,d*.76,g*1.48)}
    if(part==='skin')heel(grid,48,.51,.25*strong);
    if(part==='wood')cup(grid,p,.35,.34);
    if(part==='brush'&&b%2)cup(grid,57,.26,.24)
  }
  if(forest){
    if(part==='bow'){tide(at,p+12,d,.47*g/.144);if(g>.12){echo(at,p+12,1.48,.36);hull(at,p,.87,.36)}}
    if(part==='glass'){bowl(at,p,d*.78,g*1.94); if(g>.17)pearl(at,p-12,.61,g*1.39)}
    if(part==='flute'){bottle(at,p,d*.93,g*2.24);reed(at,p,d*.80,g*1.19,-1)}
  }
  if(soil){
    if(part==='clay'){cup(at,p,d*.81,.55*g/.132); if(g>.1&&b%2===0)pearl(at,p,.36,.22)}
    if(part==='pluck'){wire(grid,p,d*.80,g*1.94);if(g>.32)tin(grid+.02,p,.73,.23,1)}
    if(part==='bowl')bowl(grid,p,d*.7,g*1.76);
    if(part==='bow')hull(grid,p,1.45,.46);
    if(part==='flute'){reed(grid,p,d*.85,.51);bottle(grid+.02,p,d*.85,.32)}
    if(part==='brush')heel(grid,60,.15,.17)
  }
  if(pan){
    if(part==='skin')heel(at,48,.31,g*1.25);
    if(part==='wood')cup(at,p-12,.20,.31);
    if(part==='rim')tin(at,p-12,.28,g*2.17);
    if(part==='clay'){cup(grid,p,d*.72,g*1.54);if(g>.25)bowl(grid+.012,p,d*.85,g*.94)}
    if(part==='bass')hull(grid,p,d*.87,g*2.22);
    if(part==='bowl'){bowl(grid,p,d,g*1.67);pearl(grid,p-12,.42,g*1.17)}
    if(part==='pluck'){wire(grid,p,d*.85,.62);echo(grid+.03,p,d,.43)}
    if(part==='glass'||part==='drop')pearl(grid,p,d,g*2.36);
  }
  if(post){
    if(part==='horn'){brass(at,p,d*.83,g*1.28);reed(at,p,d*.89,g*1.69,-1);if(g>.23)echo(at,p+12,.62,.26)}
    if(part==='flute'){bottle(grid,p,d*.75,g*2.6);reed(grid,p,d*.82,g*1.87)}
    if(part==='pluck'&&t<3){wire(b*4+Math.floor(t)+1,p,d*.73,g*3.87)}
    if(part==='skin')heel(grid,47,.34,.27);
    if(part==='bow'){tide(grid,p+12,d,.48);hull(grid,p,1.48,.49)}
  }
  if(pool){
    if(part==='drop'){pearl(at,p,d*.96,g*2.38);bowl(at+.015,p,d*1.03,g*1.85,1)}
    if(part==='glass'){bowl(at,p,d*.96,g*2.84); if(g>.16){bottle(at+.04,p-12,d*.85,.35);echo(at,p-12,d*.68,.30)}}
    if(part==='bow'){tide(at,p+12,d*1.11,.54);cloud(at+.05,p+12,d*.82,.29)}
    if(part==='bowl'){pearl(at,p,d,.51);bowl(at+.02,p,d,.39);tide(at,p,d,.40)}
  }
 }
 // Mark each phrase boundary while keeping long tones across the barline.
 const channels=[],patterns=[],placements=[],mixer_routes=[],mixer_tracks={},track_names={},markers=[];
 const used=voices.map((_,i)=>i).filter(i=>sheet[i].length),bus=used.length+1;
 
 const chunk=school?8:4, width=chunk*beats*96;
 for(let b=0;b<bars;b+=chunk)markers.push({name:title+'  /  '+(1+b/chunk),position_ticks:b*beats*96});
 for(let i of used){
  const {name,patch,send,colour}=voices[i], id=channels.length;
  channels.push({name,plugin:'Sytrus',kind:'generator',patch_path:lib+'Plugin presets/Generators/Sytrus/'+patch+'.fst',color:colour,mixer_track:id+1});
  track_names[id+1]=mixer_tracks[id+1]=name;
  mixer_routes.push({src:id+1,dst:bus,level:send});
  for(let b=0;b<bars/chunk;b++){
   const ns=sheet[i].filter(n=>Math.floor(n.position_ticks/width)===b).map(n=>({...n,channel:id,position_ticks:n.position_ticks-width*b}));
   if(!ns.length)continue;
   const index=patterns.length+1;
   patterns.push({index,name:name+' '+(b+1),notes:ns});
   placements.push({pattern:index,track:id+1,position_ticks:width*b,length_ticks:width})
  }
 }
 mixer_tracks[bus]='Stone return';
 return {output_path:dir+'\\'+title+'.flp',title,genre:'The Keelhouse',tempo:bpm,time_sig_num:beats,time_sig_den:4,channels,patterns,placements,markers,track_names,mixer_tracks,mixer_chains:{[bus]:lib+'Mixer presets/Reverb send.fst'},mixer_routes,dry_run:false}
}
if (require.main===module) {
 const fs=require('node:fs'),path=require('node:path');
 const scores=path.resolve(__dirname,'../../Concepts/Keelhouse/Refrain/Masters');
 const rows={};
 for (const f of fs.readdirSync(scores).filter(f=>f.endsWith('.tsv'))) {
  for (const line of fs.readFileSync(path.join(scores,f),'utf8').split(/\r?\n/)) {
   const [n,bar,beat,v,p,t,l,g,tag]=line.split('\t');
   if(g) (rows[n]??=[]).push([+bar-1,+beat,v,+p,+t,+l,+g,tag]);
  }
 }
 for (const [title,notes] of Object.entries(rows)) {
  const spec=arrange(title,notes,__dirname);
  fs.mkdirSync(path.join(__dirname,'Renders'),{recursive:true});
  fs.writeFileSync(path.join(__dirname,'Renders',title+'.json'),JSON.stringify(spec,null,2));
  console.log(title,spec.patterns.reduce((s,p)=>s+p.notes.length,0));
 }
}
module.exports=arrange;

