// Score data only. FL Studio's Sytrus instances generate all sounds.
// Run with Node to print the inputs for fl_flp(action="flp_build").
// Use a fresh folder and render each project in FL Studio before mastering.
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
      if(s===0){
        n(6,.074,bass,.53,.51*k);
        n(6,.597,bass+12,.41,.34*k);
        string(.963,lo,.57*k,.91);
        string(1.426,mid,.56*k,.79,b%2===0);
        string(1.885,hi,.62*k,.86);
        if(!last) n(2,2.54,mid,.36,.44*k);
        reed(.55,A[b],last?1.92:b%2===0?1.29:1.69,.725*k);
        if(b%2===0) n(1,2.108,A[b]+2,.47,.34*k);
        if([1,3,5].includes(b)) n(4,2.48,[0,66,0,69,0,66][b],.33,.38);
        if(b>=4) n(5,.59,A[b],.95,.37);
        if(b===7)n(10,.045,62,1.25,.35);
      }
      if(s===1){
        n(6,.035,bass,.73,.52*k); n(7,.07,bass,1.28,.23*k);
        n(6,1.98,bass+12,.6,.34);
        n(8,.013,47,.32,.24*k);
        if(!last)n(8,2.54,59,.17,b%2?.21:.24);
        string(.515,mid,.61,.66);string(1.003,hi,.62,.59);string(1.54,lo,.62,.62,false);
        if(!last) {string(2.07,mid,.53,.44,false);string(2.52,hi,.45,.42,false)}
        call(.04,A[b],b%2?1.32:1.0,.62*k);
        if(!last)call(1.55,[71,69,71,78,78,74,71][b],.54,.42);
        let answers=[
          [[1.96,66,.81]],[[.53,67,.90],[1.52,66,.4],[2,64,.87]],
          [[.49,62,.89],[1.99,67,.74]],[[.08,69,1.42],[2.03,73,.79]],
          [[.51,74,1.35],[2.05,71,.48],[2.55,69,.35]],[[.06,67,1.33],[1.53,66,.83]],
          [[.03,64,.84],[1,67,.42],[1.56,69,1.05]],[[.055,66,1.87]]];
        for(const [t,p,l] of answers[b])reed(t,p,l,.56*k,.39);
        if(b%2===0){n(4,1.026,hi+12,.37,.34);n(4,2.525,mid+12,.29,.33)}
      }
      if(s===2){
        if(b!==7) n(7,.065,bass,1.93,.26*k);
        n(2,.03,bass+12,1.28,.59);
        for(let j=0;j<3;j++)n(9,.06*j,[lo,mid,hi][j],2.74,.47*k);
        let inv=[74,73,76,79,76,74,71,69][b];
        n(10,.39,inv,1.31,.50*k);
        if(b%2===0)n(10,1.36,inv-12,.86,.31);
        n(11,1.57,mid,.98,.39);string(2.05,hi,.50,.82,false);
        if(b<7)n(5,2.25,inv,.64,.28);
        if(b===2||b===5){n(4,.925,hi+12,.4,.35);n(4,1.27,mid+12,.26,.29);n(10,2.66,mid+7,.26,.19)}
        if(b===3||b===5) n(1,.08,b===3?69:66,1.6,.42);
        if(b===6) reed(1.54,64,1.15,.47);
        if(last){reed(.0,67,.71,.50); reed(.8,66,.53,.46);reed(1.51,64,.86,.52);n(8,2.62,54,.16,.22)}
      }
      if(s===3){
        n(6,.013,bass,.86,(last?.45:.55)*k);
        if(!fin)n(7,.072,bass,1.07,.25*k);
        if(!last){n(6,1.53,bass+12,.41,.41);n(8,.008,48,.35,.32*k)}
        if(b<6) n(8,1.99,57,.19,.19);
        const melody=[
          [[.07,69,1.25],[1.52,71,.41],[2.06,73,.73]],
          [[.06,71,1.89],[2.06,69,.44],[2.57,71,.39]],
          [[.02,74,1.28],[1.52,76,.56],[2.16,78,.69]],
          [[.06,76,1.39],[1.55,73,.65],[2.34,74,.39]],
          [[.016,79,1.81],[2.04,78,.76]],[[.02,76,1.21],[1.56,74,.48],[2.06,71,.73]],
          [[.08,73,1.6],[1.91,71,.38],[2.41,69,.39]],[[.12,74,1.69]]];
        for(const [t,p,l] of melody[b])reed(t,p,l,(t<.3?.68:.53)*k,.63);
        if(!last){
          string(.55,lo,.58,.49);string(.99,mid,.62,.82);string(1.49,hi,.56,.88);
          string(2.04,mid,.55,.71,false);string(2.52,hi,.42,.38,false)
          n(4,.45,A[b]-12,.33,.40);
          n(10,1.53,[66,67,71,69,71,67,64][b],.64,.34);
          if(b<6)n(9,.03,lo,2.6,.46);
        }else{
          string(.38,57,.48,1.16,false); string(.66,62,.46,1.1,false);
          n(11,.94,66,1.14,.36);
          n(9,.01,57,1.3,.41);
          n(10,1.31,69,.65,.38);n(5,1.84,74,.88,.42);
        }
        if([0,2,4].includes(b))call(.04,A[b],1.22,.45);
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
  return {output_path:folder+'\\'+title+'.flp',tempo:100,title:'Tow Song  /  '+(theatre?'The Long Fish':'Both Banks'),genre:'Lockwater',time_sig_num:3,time_sig_den:4,channels,patterns,placements,markers,track_names:mapping(tracks),mixer_tracks,
    ...(wet?{mixer_chains:{[bus]:root+'Mixer presets/Reverb send.fst'},mixer_routes:voices.map((v,i)=>({src:i+1,dst:bus,level:v[5]}))}:{}),dry_run:false}
}

const mallet = {
  "output_path": "Hide.flp",
  "tempo": 100,
  "title": "The Long Fish  /  Hide",
  "time_sig_num": 3,
  "time_sig_den": 4,
  "channels": [
    {
      "name": "Skin",
      "kind": "generator",
      "plugin": "Sytrus",
      "patch_path": "C:\\Program Files\\Image-Line\\FL Studio 2026\\Data\\Patches\\Plugin presets\\Generators\\Sytrus\\Percussion\\Talking drum.fst",
      "mixer_track": 1,
      "color": "#3D7773"
    },
    {
      "name": "Wood rim",
      "kind": "generator",
      "plugin": "Sytrus",
      "patch_path": "C:\\Program Files\\Image-Line\\FL Studio 2026\\Data\\Patches\\Plugin presets\\Generators\\Sytrus\\Chromatics\\Marimba.fst",
      "mixer_track": 2,
      "color": "#3D7773"
    },
    {
      "name": "Tongue",
      "kind": "generator",
      "plugin": "Sytrus",
      "patch_path": "C:\\Program Files\\Image-Line\\FL Studio 2026\\Data\\Patches\\Plugin presets\\Generators\\Sytrus\\Orchestral\\Pizzicato.fst",
      "mixer_track": 3,
      "color": "#3D7773"
    }
  ],
  "patterns": [
    {
      "name": "One mallet strike",
      "index": 1,
      "notes": [
        {
          "channel": 0,
          "midi": 52,
          "position_ticks": 0,
          "length_ticks": 60,
          "velocity": 0.62
        },
        {
          "channel": 1,
          "midi": 50,
          "position_ticks": 1,
          "length_ticks": 20,
          "velocity": 0.38
        },
        {
          "channel": 2,
          "midi": 38,
          "position_ticks": 2,
          "length_ticks": 33,
          "velocity": 0.36
        },
        {
          "channel": 1,
          "midi": 57,
          "position_ticks": 4,
          "length_ticks": 11,
          "velocity": 0.18
        }
      ]
    }
  ],
  "placements": [
    {
      "pattern": 1,
      "track": 1,
      "position_ticks": 0,
      "length_ticks": 288
    }
  ],
  "mixer_tracks": {
    "1": "Skin",
    "2": "Wood rim",
    "3": "Tongue"
  },
  "dry_run": false
};
if(require.main===module){
 const path=require("node:path");
 const dir=path.resolve(process.argv[2]||path.join(__dirname,"Studio"));
 mallet.output_path=path.join(dir,"Hide.flp");
 console.log(JSON.stringify([tow(dir,"Take 2"),tow(dir,"Stage",true),mallet],null,2));
}
