Shader "Nightjar/Shell passage" {
 Properties{
 _Surface("Surface",Float)=0
 _Layer ("Shared material",2D)="white"{}
 _LayerInfo ("Metres, gain, amount",Vector)=(1,0,0,0)
 [NoScaleOffset] _Depth("Daylight",2D)="black"{}
 }
 SubShader{
 Tags{"RenderType"="Opaque" "Queue"="Geometry"}
 Pass{
 Tags{"LightMode"="ForwardBase"}
 Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #pragma target 4.5
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   #include "Assets/Nightjar/BasinAir.cginc"
 #include "Assets/Nightjar/DeckGrain.cginc"
 #include "Packages/red.sim.lightvolumes/Shaders/LightVolumes.cginc"
 sampler2D _Depth;
 sampler2D _Layer;
 float4 _LayerInfo;
 float _Surface;
 struct vi{float4 v:POSITION;float3 n:NORMAL;float4 c:COLOR;float2 ao:TEXCOORD2;float4 deck:TEXCOORD3;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vf{float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;half4 c:COLOR;float ao:TEXCOORD2;float4 deck:TEXCOORD6;float3 local:TEXCOORD4;UNITY_VERTEX_OUTPUT_STEREO};
 vf vert(vi a){
 UNITY_SETUP_INSTANCE_ID(a);vf o;UNITY_INITIALIZE_OUTPUT(vf,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 o.local=a.v.xyz;
 // Match the moving end of the freight hoist falls, as in Works.
 o.local.y+=(a.v.y+1)*(length(unity_ObjectToWorld._m01_m11_m21)-1);
 o.pos=UnityObjectToClipPos(a.v);o.p=mul(unity_ObjectToWorld,a.v).xyz;
 o.ao=lerp(1,a.ao.x,a.ao.y);o.n=UnityObjectToWorldNormal(a.n);o.c=half4(GammaToLinearSpace(a.c.rgb),a.c.a);o.deck=a.deck;return o;
 }
 float hash(float2 p){
 float3 z=frac(p.xyx*float3(.1031,.103,.0973));z+=dot(z,z.yzx+33.33);return frac((z.x+z.y)*z.z);
 }
 float noise(float2 p){
 float2 f=frac(p);f=f*f*(3-2*f);float2 j=floor(p);
 return lerp(lerp(hash(j),hash(j+float2(1,0)),f.x),lerp(hash(j+float2(0,1)),hash(j+1),f.x),f.y);
 }
 half4 frag(vf i):SV_Target{
 UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
 float3 p=i.p;float3 v=_WorldSpaceCameraPos-p;float dist=length(v);v/=max(.0002,dist);
 float3 n=normalize(i.n);n*=dot(n,v)<0?-1:1;
 float hall=smoothstep(137,176,-p.z);
 float2 project=(p.xz+float2(.42,.295)*p.y+float2(40,320))/float2(264,336);
 float depth=tex2D(_Depth,project).r*128;
 float sun=1-smoothstep(.16,.53,depth-p.y);
 if(any(abs(project-.5)>.5))sun=1;
 float3 l=YardBeam(normalize(float3(-.42,1,-.295)));
 float spec=pow(saturate(dot(normalize(l+v),n)),32)*sun;
 float3 grainPos=_LayerInfo.z>0?p:i.local;
 float2 uv=grainPos.xz+float2(.392,1.267)*grainPos.y;
 float grit=noise(uv*27.92);float m=noise(uv*.64)+noise(uv*2.51)*.43;
 half3 tint=i.c.rgb;
 if(_LayerInfo.z>0){
 float3 a=p/_LayerInfo.x;
 float3 wt=pow(abs(n),6);wt/=max(.001,wt.x+wt.y+wt.z);
 float3 detail=tex2D(_Layer,a.zy).rgb*wt.x+tex2D(_Layer,a.xz).rgb*wt.y+tex2D(_Layer,a.xy).rgb*wt.z;
    if(i.deck.w>40)detail=DeckGrain(_Layer,i.deck);
 tint*=lerp(1,clamp(detail*_LayerInfo.y,.31,2.25),_LayerInfo.z);}
 float f=pow(1-saturate(dot(v,n)),3);
 float3 aux=0;
 if(_Surface>2.5){
 // Wind ripples fall away under the hoists.
 float2 w=p.xz;
 float time=_Time.y;
 float w1=noise(w*float2(1.87,4.3)+time*float2(.18,.32));
 float w2=noise(w*float2(1.3,5.7)-time*float2(.13,.26));
 float wave=(w1+w2-1)*.2;
 float caustic=pow(abs(sin(w.x*3+w.y*.29+wave*3)*cos(w.y*3.7+time*.26+wave*2)),9);
 float fres=pow(1-saturate(v.y+wave*.43),4);
 tint=lerp(half3(.035,.268,.256),half3(.005,.036,.064),hall);
 tint*=.55+sun*.82+wave;
 tint+=float3(.18,.43,.35)*caustic*sun*(1-hall)*.65;
 tint+=lerp(half3(.44,.64,.77),half3(.084,.18,.29),hall)*fres*(.24+.49*sun+wave);
 float shine=pow(saturate(dot(reflect(-v,normalize(float3(wave,1,wave*.73))),l)),175);
 aux+=shine*sun;
 for(int h=0;h<2;h++){
 float2 d=w-(h==0?float2(65,-220):float2(96,-244));
 aux+=half3(.012,.28,.196)*exp(-length(d)*.135)*(.75+wave*4);
 }
 }else{
 if(_Surface>1.5){
 float grain=noise(float2(uv.x*1.93,uv.y*64+3*m));
 if(i.deck.w>40)grain=.5;
 tint*=.57+grain*.36+m*.24+grit*.21;
 }else if(_Surface>.5){
 float band=sin(p.y*7+m*8+sin(uv.x*4)*.54);
 tint*=.74+.22*m+.15*grit+.065*band;
 tint=lerp(tint,half3(.13,.39,.32),.63*(1-smoothstep(-.4,1.2,p.y+.6*m)));
 tint+=f*half3(.19,.22,.23);
 }else{tint*=.7+.27*m+.19*grit;}
 float sky=saturate(.5+.5*n.y);
 float3 amb=lerp(half3(.196,.248,.255),half3(.54,.636,.747),sky)*lerp(1,.47,hall);
 amb+=half3(.018,.178,.159)*exp(-max(p.y,0)*.23)*saturate(.72-.7*n.y);
 float diffuse=sun*saturate(dot(n,l));
 float3 bright=lerp(half3(1.04,.859,.637),half3(.4,.65,.85),hall);
 tint*=amb*(.40+.60*i.ao)+bright*diffuse*(.71+.29*i.ao);
 tint+=spec*.13;
 if(i.c.a<.12)tint=YardLocal(i.c.rgb*3.6);
 }
 if(dist<60){
 float3 add=YardLocal(LightVolumeAdditiveSH_L0(p,n*.025,n,2));
 aux+=min(add,3)*(.21+tint)*saturate(1-dist/60);
 }
 float haze=(1-exp(-dist*.0026))*.54;
 half3 outCol=lerp(tint+aux,lerp(half3(.5,.64,.68),half3(.105,.22,.34),hall),haze);
 outCol=YardLit(BasinSightline(outCol,p));
 #ifdef UNITY_COLORSPACE_GAMMA
 outCol=LinearToGammaSpace(outCol);
 #endif
 return half4(outCol,1);
 }
 ENDCG
 }
 UsePass "Hidden/Nightjar/Yard Depth/SHADOWCASTER"
 }
 FallBack "Diffuse"
}
