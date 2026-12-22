#ifndef NIGHTJAR_KEELSURFACE
#define NIGHTJAR_KEELSURFACE
sampler2D _VaultSkin,_PaintSkin,_GripSkin,_SaltSkin;
#if defined(_QUAY_LIGHT)
// Lockwater daylight uses the enamel finish and the current pigment set.
static const float _FinishKind=2., _NewSkins=15.;
#else
float _FinishKind,_NewSkins;
#endif
float JointKS(float x,float w,float aa){
 return 1.-smoothstep(w-aa,w+aa,x);
}
// Coordinates stay in metres, including on sloping members. Moving stock supplies local p.
half3 KeelFinishProjected(float3 p,float3 axisNormal,float3 n,float3 tint,float range,float3 v){
 float3 a=abs(axisNormal);
 float2 q=a.y>max(a.x,a.z)?p.xz:a.x>a.z?p.zy:p.xy;
 // Take gradients before the range or finish diverges within a quad.
 float2 saltUV=q/float2(2.43,3.27)+.24*sin(q.yx*.39);
 float2 sx=ddx(saltUV),sy=ddy(saltUV);
 float2 dx=ddx(q),dy=ddy(q);
 [branch] if(range>=218.)return 1.;
 bool masonry=_FinishKind<1.5 && (_FinishKind>1.1 || (tint.g>.17 && tint.r<tint.g*1.66 && tint.b<tint.r*1.48));
 bool rail=!masonry && tint.r>tint.g*1.45 && tint.r>.12;
 float2 fw=max(abs(dx)+abs(dy),.00001);
 float fade=1-smoothstep(.011,.145,max(fw.x,fw.y));
 float3 surface;
 float3 l=normalize(float3(-.42,1.,-.295));
 float salt=tex2Dgrad(_SaltSkin,saltUV,sx,sy).r;
 salt=lerp(smoothstep(.27,.48,salt),salt,step(7.5,_NewSkins));
 float spread=tex2Dgrad(_VaultSkin,q.yx*.063+q*.022,dx.yx*.063+dx*.022,dy.yx*.063+dy*.022).g;
 float coarse=saturate(.72*spread+.22*cos(p.y*.77+spread)+.31);
 [branch] if(masonry){
    float3 cast=tex2Dgrad(_VaultSkin,q*.4,dx*.4,dy*.4).rgb;
    float mortar=dot(cast,float3(.30,.58,.12));
    float raw=clamp((mortar-.75)*2.85+1.,.52,1.42);
    surface=lerp(1.,raw,.74)*(.85+.24*coarse);
    float2 size=float2(3.66,1.83);
    float2 panel=frac(q/size);
    float2 d=min(panel,1-panel)*size;
    float2 edge=d+float2(.003,.002)*(mortar-.3);
    float seam=max(JointKS(edge.x,.009,fw.x),JointKS(edge.y,.011,fw.y));
    float hole=length(d-float2(.245,.207));
    float tie=JointKS(hole,.022,max(fw.x,fw.y));
    float edgeLight=JointKS(abs(hole-.027),.005,max(fw.x,fw.y));
    float3 t=frac(floor(q/size).xyx*float3(.127,.286,.674));
    surface*=.97+.067*frac((t.x+t.z)*6.71+t.y*5.36);
    surface*=1+fade*(.12*edgeLight-.39*seam-.63*tie);
    surface+=salt*.71*smoothstep(.2,.81,coarse)*float3(1,.98,.88);
 }else{
    float3 sampleE=tex2Dgrad(_PaintSkin,q*.977,dx*.977,dy*.977).rgb;
    #if defined(NIGHTJAR_BRANCH_GRIP)
    // Outer Works uses bronze only on rails. Enamel still supplies rust everywhere.
    float3 grip=0;
    [branch] if(rail)grip=tex2Dgrad(_GripSkin,q*2.857,dx*2.857,dy*2.857).rgb;
    #else
    float3 grip=tex2Dgrad(_GripSkin,q*2.857,dx*2.857,dy*2.857).rgb;
    #endif
    float enamel=dot(sampleE,float3(.28,.59,.13));
    float bronze=dot(grip,float3(.3,.55,.15));
    float wear=rail?bronze:enamel;
    float height=lerp(1.,clamp(.57+wear*(rail?2.35:10.3),.54,1.56),.77);
    surface=height*(.79+.27*coarse);
    float rust=saturate((sampleE.r-sampleE.g)*5.4)*step(1.5,fmod(_NewSkins,4.));
    surface*=lerp(float3(1,1,1),float3(2.4,.62,.32),rust*.88);
    float glint=pow(saturate(dot(reflect(-v,n),l)),21);
    float polish=saturate(.21+.72*n.y+.33*wear);
    surface+=polish*(.49*glint+.18*max(0.,reflect(-v,n).y));
    surface+=salt*.26*float3(.76,.95,1.)*(1-polish);
 }
 return lerp(1.,clamp(surface,.25,2.),1.-smoothstep(63.,218.,range));
}
half3 KeelFinish(float3 p,float3 n,float3 tint,float range,float3 v){
 return KeelFinishProjected(p,n,n,tint,range,v);
}
#endif
