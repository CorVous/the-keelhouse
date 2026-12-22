function tow(folder, title, theatre=false, wet=true) {
  const root='C:/Program Files/Image-Line/FL Studio 2026/Data/Patches/';
  const voices=[
    ['Ferry reed','Wind/Hot air flute',12, .04,'#3D9097',.19],
    ['Bottle mouth','Wind/Blown bottle',-12, -.11,'#529AA4',.14],
    ['Towing wire','Guitar/Acoustic nylon',0, -.29,'#BF8155',.18],
    ['Thin course','Plucked/Steel',-12, -.18,'#D59F66',.13],
    ['Shell cups','Chromatics/Marimba',0, .30,'#B26A42',.23],
    ['The reply','Bell/Glass',0, .39,'#7C98BA',.19],
    ['Haul','Orchestral/Pizzicato',0, -.075,'#53746C',.09],
    ['Keel','Bass/Wood',12, .0,'#406267',.012],
    ['Heel','Percussion/Talking drum',0, .09,'#AB5D45',.12],
    ['Tide air','Pad/Misty',0, -.13,'#717595',.06],
    ['Underwater','Percussion/Celesta',0, .24,'#8B7C9F',.24],
    ['Wire echo','Plucked/Smooth',0, -.38,'#C08B65',.14]
  ];
  const channels=voices.map(([name,path,tr,pan,color],i)=>({name,kind:'generator',plugin:'Sytrus',patch_path:root+'Plugin presets/Generators/Sytrus/'+path+'.fst',mixer_track:i+1,color}));
  const names=['A lantern opens','Both banks','Below the lock','Tow them home'];
  const tracks=['Reed and bottle','Paired wire','Shell cups','The reply','Tow line','Heels','Air in the vault','Glass under water'];
  const lane=[0,0,1,1,2,3,4,4,5,6,7,1];
  const A=[69,71,74,76,79,76,73,74];
  const first=[
    [38,57,62,64],[43,59,62,67],[47,62,66,69],[45,61,64,69],
    [43,59,62,67],[38,57,62,66],[45,57,64,67],[38,57,62,66]];
  const verse=[
    [38,54,57,64],[35,54,59,62],[43,55,59,66],[42,54,57,64],
    [40,55,59,62],[43,55,59,64],[45,55,61,64],[38,54,57,62]];
  const below=[
    [35,54,59,62],[33,52,57,61],[43,54,59,62],[38,54,57,64],
    [40,52,55,62],[35,54,57,62],[43,55,59,64],[45,55,62,64]];
  const home=[
    [38,54,57,64],[43,55,59,62],[35,54,62,66],[42,57,61,64],
    [43,55,59,66],[40,55,59,62],[45,55,61,64],[38,54,57,62]];
  const cuts=theatre?1:4, bars=8, ppq=96;
  const patterns=[], placements=[],markers=[];
  function mapping(names){return Object.fromEntries(names.map((n,i)=>[String(i+1),n]))}
  for(let s=0;s<cuts;s++) {
    let parts=tracks.map(()=>[]);
    markers.push({name:names[s],position_ticks:s*8*288});
    let b=0;
    function n(c,t,p,l,v,pan=0,detune=0){
      let tick=b*288+Math.round(t*96);
      let end=Math.min(8*288,tick+Math.round(l*96));
      if(tick<0||tick>=8*288||v<=0||end<=tick)return;
      parts[lane[c]].push({channel:c,midi:p+voices[c][2],position_ticks:tick,length_ticks:end-tick,velocity:Math.min(.94,+v.toFixed(3)),pan:+(voices[c][3]+pan).toFixed(2),fine_pitch:120+detune})
    }
    function string(t,p,v,l=.75,bright=true) {
      n(2,t,p,l,v*.89); if(bright)n(3,t+.018,p,l*.82,v*.34,.04,1);
    }
    function reed(t,p,l,v,air=.73) {
      n(0,t,p,l,v*.91); n(1,t+.04,p,l*.94,v*air,.015,-1)
    }
    function call(t,p,l,v) {
      n(5,t,p,l,v);n(4,t+.012,p-12,Math.min(l,.4),v*.79,-.08)
    }
    for (b=0;b<8;b++){
      const [bass,lo,mid,hi]=[first,verse,below,home][s][b];
      let k=[1,.88,1.02,.85,1.05,.95,.86,.88][b],last=b===7,fin=s===3&&last;
      // A three-step tow. The reed plays across the beat only after the feet know it.
      const w = [1,.92,.97,.87,1.02,.92,.97,.83][b];
      function weight(v,sub=0) {
        n(6,0,bass,.94,v*w);
        if(sub)n(7,.01,bass,1.55,sub*w);
      }
      function hands(u,top=hi,soft=false) {
        string(1,lo,u,.65,!soft);
        n(2,1.02,mid,.55,.36*w,.10);
        string(2,top,u*.83,.55,false);
      }
      if(s===0){
        weight(.58);
        if(!last) hands(.57*w,hi,b===3||b===6);
        else { string(1,57,.51,1.58,false); n(11,1.022,66,1.24,.32) }
        // Two phrases. A single intake of breath at the end of each.
        reed(.012,A[b],[1.72,1.35,2.26,1.28,1.84,1.33,1.6,2.1][b],.71*w,.55);
        if(b===1) reed(1.50,73,.60,.44,.4);
        if(b===3){n(4,2,69,.41,.44);n(4,2.5,74,.32,.36)}
        if(b===5) reed(1.50,74,.81,.52,.51);
        if(b===6)n(10,2,69,.55,.34);
        if(b===7) n(5,1.005,74,1.04,.32);
      }
      if(s===1){
        weight(.52,.23);
        if(b!==3&&!last)n(8,0,47,.31,.22*w);
        if(!last) hands(.52*w,hi,b%2===1);
        else {string(1,54,.44,1.27,false);n(2,1.01,62,1.32,.35)}
        call(0,A[b],b%2?1.2:1.55,.62*w);
        // On alternate bars the wire player lifts the hand so the flute can reply.
        if(b===0||b===2||b===4){string(1.5,mid,.39,.37,false); n(4,2.5,hi,.28,.33)}
        if(b===1){reed(1,66,.44,.54);reed(1.5,69,.4,.48);reed(2,71,.65,.58)}
        if(b===3){reed(1,73,.86,.55);reed(2,76,.63,.54)}
        if(b===5){reed(1,71,.92,.55);reed(2,69,.42,.49);reed(2.5,67,.4,.39)}
        if(b===6){n(10,1.50,67,.68,.35);reed(2,64,.67,.49)}
        if(last)reed(.016,66,1.7,.47,.48)
      }
      if(s===2){
        n(2,0,bass+12,1.4,.62);
        if(!last)n(7,0,bass,1.86,.25*w);
        for(let j=0;j<3;j++) n(9,.015*j,[lo,mid,hi][j],2.82,.49*w);
        const inv=[74,73,76,79,76,74,71,69][b];
        n(10,.012,inv,1.91,.52*w);
        n(11,1,mid,.84,.38*w);
        if(b===0||b===2||b===4) n(5,1.5,inv-12,1.13,.34);
        if(!last)string(2,hi,.49,.75,false);
        if(b===3||b===5)n(1,1, b===3?69:66,1.55,.48);
        if(b===6)reed(1,64,1.55,.47);
        if(last){reed(0,67,.90,.48);reed(1,66,.81,.46);reed(2,64,.62,.50)}
      }
      if(s===3){
        weight(last?.47:.55,last?0:.22);
        if(!last) hands(.55*w,hi,b===6);
        if(b<6)n(8,0,48,.27,.25*w);
        const melody=[
          [[0,69,1.37],[1.5,71,.42],[2,73,.77]],
          [[0,71,1.93],[2,69,.71]],
          [[0,74,1.36],[1.5,76,.43],[2,78,.76]],
          [[0,76,1.79]],
          [[0,79,1.65],[2,78,.75]],
          [[0,76,.89],[1,74,.88],[2,71,.80]],
          [[0,73,1.58],[2,69,.66]],[[0,74,2.17]]];
        for(const [t,p,l] of melody[b])reed(t,p,l,(t===0?.69:.52)*w,.60);
        if(b===1||b===5) n(4,2.5,mid,.32,.34);
        if(b===3){n(4,2,73,.33,.43);n(4,2.5,74,.31,.37)}
        if(b<6)n(9,0,lo,2.68,.47);
        if(b===0||b===4)call(0,A[b],1.12,.42);
        if(last){
          string(1,57,.52,1.54,false); n(11,1.02,66,1.43,.37);
          n(5,2,74,.93,.41);
        }
      }
    }
    parts.forEach((notes,i)=>{
      if(!notes.length)return;
      const index=patterns.length+1;
      patterns.push({index,name:(s+1)+'  '+tracks[i],notes});
      placements.push({pattern:index,track:i+1,position_ticks:s*2304,length_ticks:2304});
    })
  }
  if(theatre) {
    const used=[...new Set(patterns.flatMap(p=>p.notes.map(n=>n.channel)))].sort((a,b)=>a-b);
    for(const p of patterns)for(const n of p.notes)n.channel=used.indexOf(n.channel);
    const pick=used.map(i=>voices[i]), instruments=used.map((i,j)=>({...channels[i],mixer_track:j+1}));
    channels.splice(0,channels.length,...instruments);
    voices.splice(0,voices.length,...pick);
  }
  const bus=voices.length+1;
  const mixer_tracks=mapping([...voices.map(v=>v[0]),'Wet stone']);
  return {output_path:folder+'\\'+title+'.flp',tempo:100,title:'Tow Song  /  '+(theatre?'The Long Fish II':'Both Banks II'),genre:'Lockwater',time_sig_num:3,time_sig_den:4,channels,patterns,placements,markers,track_names:mapping(tracks),mixer_tracks,
    ...(wet?{mixer_chains:{[bus]:root+'Mixer presets/Reverb send.fst'},mixer_routes:voices.map((v,i)=>({src:i+1,dst:bus,level:v[5]}))}:{}),dry_run:false}
}
if(require.main===module){
 const dir=process.argv[2]||__dirname;
 console.log(JSON.stringify([tow(dir,'Both Banks'),tow(dir,'The Long Fish',true)],null,2));
}
