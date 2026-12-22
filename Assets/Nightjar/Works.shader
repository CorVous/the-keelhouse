Shader "Nightjar/Outer Works" {
 Properties{
 [HideInInspector] _KeelSolidCull ("Checked faces", Float) = 0
 [NoScaleOffset] _VaultSkin("Lime and shell",2D)="white"{}
 [NoScaleOffset] _PaintSkin("Marine paint",2D)="white"{}
 [NoScaleOffset] _GripSkin("Polished bronze",2D)="white"{}
 [NoScaleOffset] _SaltSkin("Salt bloom",2D)="black"{}
 _FinishKind("Structure",Float)=0
 _NewSkins("Pigment set",Float)=0
 _MainTex ("Finish",2D)="white"{}
 _Map ("Scale gain amount metal",Vector)=(1,1,1,0)
 _Zone ("Zero outside, one dry, two underwater, three gate",Float)=0
 _Ink ("Apply painted sheet",Float)=0
 _Vehicle ("Lock grain to vehicle",Float)=0
 [Toggle(_QUAY_LIGHT)] _QuayLit ("Lockwater workshop lighting",Float)=0
 [NoScaleOffset] _QuayLight ("Sky, sun, lanterns",2D)="white"{}
 [NoScaleOffset]_Crown ("Crown daylight",2D)="black"{}
 [NoScaleOffset]_Dock ("Slip daylight",2D)="black"{}
 }
 SubShader{
 Tags{"RenderType"="Opaque" "Queue"="Geometry"}
 Pass{
 Tags{"LightMode"="ForwardBase"}
 Cull [_KeelSolidCull]
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #pragma shader_feature_local _QUAY_LIGHT
 #pragma target 4.5
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
 #include "Assets/Nightjar/BasinAir.cginc"
 #define NIGHTJAR_BRANCH_GRIP
 #include "Assets/Nightjar/KeelSurface.cginc"
 #include "Assets/Nightjar/DeckGrain.cginc"
 #include "Assets/Nightjar/KeelLocal.cginc"
 sampler2D _MainTex;
 sampler2D _Crown,_Dock;
 #if defined(_QUAY_LIGHT)
 sampler2D _QuayLight;
 #endif
 // The atlas belongs to the fixed painted structures at Lockwater.
 // Its vertex channel 1 carries light coordinates. The vehicles, printed
 // panels and board-strip meshes all use the general material path.
 #if defined(_QUAY_LIGHT)
 static const float _Ink=0, _Zone=0, _Vehicle=0;
 #else
 float _Ink,_Zone,_Vehicle;
 #endif
 #if defined(_QUAY_LIGHT)
 // Lockwater daylight is the only material using this keyword. Keep in
 // sync with its _Map and leave these values free of renderer overrides.
 static const float4 _Map=float4(2,6.8,.64,.88);
 #else
 float4 _Map;
 #endif
 struct vi{float4 v:POSITION;float3 n:NORMAL;float4 c:COLOR;float2 uv:TEXCOORD0;float2 quay:TEXCOORD1;float4 deck:TEXCOORD3;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vf{float4 pos:SV_POSITION;float3 p:TEXCOORD0;half3 n:TEXCOORD1;half4 c:COLOR;float3 uv:TEXCOORD2;float4 deck:TEXCOORD6;half3 localN:TEXCOORD4;float acrossBoard:TEXCOORD7;UNITY_VERTEX_OUTPUT_STEREO};
 vf vert(vi a){
 UNITY_SETUP_INSTANCE_ID(a);vf o;UNITY_INITIALIZE_OUTPUT(vf,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 o.pos=UnityObjectToClipPos(a.v);o.p=mul(unity_ObjectToWorld,a.v).xyz;
 o.localN=a.n;o.n=UnityObjectToWorldNormal(a.n);o.c=half4(GammaToLinearSpace(a.c.rgb),a.c.a);
 o.uv=_Vehicle>.5?a.v.xyz:float3(a.uv,abs(a.n.x)*step(0,a.v.x));
 // Lift falls have unit height, with the car end at local y=-1.
 // Keep grain at that attachment as cable pays out at the sheave.
 if(_Vehicle>.5)o.uv.y+=(a.v.y+1)*(length(unity_ObjectToWorld._m01_m11_m21)-1);
 #if defined(_QUAY_LIGHT)
 o.uv.xy=a.quay;
 #endif
 o.deck=a.deck;o.acrossBoard=frac(a.deck.y/64)*64;return o;
 }
 float hash(float2 p){float3 t=frac(p.xyx*float3(.1031,.103,.0973));t+=dot(t,t.yzx+33.33);return frac((t.x+t.y)*t.z);}
 float noise(float2 p){float2 f=frac(p);f=f*f*(3-2*f);float2 j=floor(p);
 return lerp(lerp(hash(j),hash(j+float2(1,0)),f.x),lerp(hash(j+float2(0,1)),hash(j+1),f.x),f.y);}
 half4 frag(vf i):SV_Target{
 UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
 float3 p=i.p,n=normalize(i.n),v=_WorldSpaceCameraPos-p;
 float dist=length(v);v/=max(.001,dist);n*=dot(n,v)<0?-1:1;
 float f=pow(1-saturate(dot(n,v)),4);
 // Projection coordinates and axes must turn together. Lighting stays in world space.
 float3 grain=_Vehicle>.5?i.uv:p;
 float3 axisNormal=_Vehicle>.5?i.localN:n;
 float2 uv=grain.zy+grain.x*float2(.781,.339);
 float m=noise(uv*.53)+noise(uv*3.1)*.42;
 half3 albedo=i.c.rgb*(.76+.34*m);
 if(_Map.z>0){
 float3 nn=axisNormal*axisNormal; float3 w=nn*nn*nn;w/=max(.001,w.x+w.y+w.z);
 float3 a=grain/_Map.x;
 // Skip zero-weight projections on the axial faces of girders and walls.
 float3 dx=ddx(a),dy=ddy(a);
 half3 base=0;
 [branch] if((w.x>0?1:0)+(w.y>0?1:0)+(w.z>0?1:0)==1){
   float2 tc=w.x>0?a.zy:w.y>0?a.xz:a.xy;
   float2 gx=w.x>0?dx.zy:w.y>0?dx.xz:dx.xy;
   float2 gy=w.x>0?dy.zy:w.y>0?dy.xz:dy.xy;
   base=tex2Dgrad(_MainTex,tc,gx,gy).rgb*(w.x+w.y+w.z);
 }else{
 [branch] if(w.x>0)base+=tex2Dgrad(_MainTex,a.zy,dx.zy,dy.zy).rgb*w.x;
 [branch] if(w.y>0)base+=tex2Dgrad(_MainTex,a.xz,dx.xz,dy.xz).rgb*w.y;
 [branch] if(w.z>0)base+=tex2Dgrad(_MainTex,a.xy,dx.xy,dy.xy).rgb*w.z;
 }
 #if !defined(_QUAY_LIGHT)
 if(i.deck.w>40)base=DeckGrain(_MainTex,i.deck,i.acrossBoard);
 #endif
 albedo*=lerp(1,clamp(base*_Map.y,.3,2),_Map.z);}
 if(_FinishKind>.5)albedo*=KeelFinishProjected(grain,axisNormal,n,i.c.rgb,dist,v);
 if(_Ink>.5)albedo=lerp(i.c.rgb,tex2D(_MainTex,i.uv.xy).rgb*1.23,smoothstep(.19,.83,i.uv.z));
 float3 l=YardBeam(normalize(float3(-.42,1,-.295)));
 float3 sky=lerp(half3(.18,.26,.28),half3(.43,.55,.68),.5+.5*n.y);
 half3 radiance=sky+half3(1,.83,.59)*saturate(dot(n,l));
 half3 air=half3(.40,.57,.67);float density=.00066;
 float spec=pow(saturate(dot(n,normalize(l+v))),29);
 if(_Zone<.5){
 float2 proj=p.xz+float2(.42,.295)*p.y;
 float2 sunUv=(proj-float2(866,1680))/float2(216,198);
 float2 dockUv=(proj-float2(186,-3412))/float2(170,240);
 float shade=0;
 float2 sunX=ddx(sunUv),sunY=ddy(sunUv);
 [branch] if(all(abs(sunUv-.5)<.5))shade=smoothstep(.21,.82,tex2Dgrad(_Crown,sunUv,sunX,sunY).r*120+924-p.y);
 float2 dockX=ddx(dockUv),dockY=ddy(dockUv);
 [branch] if(all(abs(dockUv-.5)<.5))shade=smoothstep(.11,.49,tex2Dgrad(_Dock,dockUv,dockX,dockY).r*51-4-p.y);
 float belly=(1-smoothstep(145,239,abs(p.z+2856)))*(1-smoothstep(93,167,abs(p.x-530)));
 radiance=lerp(radiance,sky*.71,shade);
 spec*=(1-shade)*(1-belly);
 radiance=lerp(radiance,float3(.127,.279,.31)+float3(.06,.14,.16)*saturate(1-n.y),belly);
 #if defined(_QUAY_LIGHT)
 // The atlas holds visibility, not albedo. Leave Light Volumes and emission live.
 float3 access=tex2D(_QuayLight,i.uv.xy).rgb;
 float vault=.12+.88*access.r*access.r;
 float3 lamp=float3(2.18,1.17,.46)*access.b;
 float3 bounce=lerp(float3(.115,.079,.057),float3(.073,.108,.12),saturate(n.y));
 radiance=(sky+bounce*(1-access.r))*vault
     +half3(1,.83,.59)*saturate(dot(n,l))*access.g*(.41+.59*access.r)+lamp;
 spec*=access.g+.14*access.b;
 sky*=vault;
 #endif
 }else if(_Zone<1.5){
 // Below the roof, spill from the viewing ports and pools of tungsten at the actual lamps.
 float h=11-23*saturate((p.z-186)/88)+40.074*saturate((p.z-470)/166);
 float3 a=float3(p.x-222,p.y-h,p.z);
 float hood=smoothstep(181,194,p.z)*(1-smoothstep(630,643,p.z));
 float rib=abs(frac((p.z-186)/8+.5)-.5)*8;
 float d=length(float3(a.x+.76,a.y-3.18,rib));
 float port=smoothstep(263,278,p.z)*(1-smoothstep(470,483,p.z));
 float window=port*(.3+.7*saturate(1-abs(a.y-1.68)*.43))*(.45+.55*saturate(.5+n.x));
 float shade=(1-.32*exp(-abs(a.y)*5))*(1-.36*exp(-max(3.1-abs(a.x),0)*3));
 float3 wash=float3(.054,.075,.091)+float3(.13,.72,.59)*window;
 float3 lamp=float3(1,.56,.25)*(4.1/(.6+d*d))*(.32+.68*saturate(dot(n,normalize(float3(-.76-a.x,3.18-a.y,0)))));
 float bed=min(abs(p.z-302),abs(p.z-414));
 wash+=float3(1,.46,.19)*1.75/(.61+bed*bed+pow(abs(a.x+2.35),2)+pow(abs(a.y-1.4),2));
 radiance=lerp(radiance,(wash+lamp)*shade,hood);spec*=.2+.4*lamp.r;
 air=float3(.12,.23,.22);density=.0045;
 }else if(_Zone>2.5){
 // West Heel. Light from the two sea slots falls across the burnished ball.
 float3 q=p-float3(125,25,-3250);
 float2 wall=q.xz;
 float a=atan2(q.z,q.x);
 float radius=length(wall);
 float2 wash=float2(dot(wall,float2(.8660254,.5)),dot(wall,float2(-.5,.8660254)));
 float3 glintDir=normalize(float3(.33,.38,-1));
 float3 railPos=float3(radius-35.8,abs(frac(q.y/20-.147+.5)-.5)*20,(frac(a*3.81971863+.5)-.5)*9.37);
 float3 servicePos=float3(wash.x-35.46,q.y-2.88,abs(frac(wash.y/3+.5)-.5)*3);
 float lamps=3.3/(.76+dot(railPos,railPos));
 lamps+=2.2*(1-smoothstep(6.1,8,abs(wash.y)))/(.78+dot(servicePos,servicePos));
 float slot=smoothstep(9,20,abs(q.z))*(1-smoothstep(7,14,abs(q.x-15)));
 float shaft=(1-smoothstep(4,11,abs(q.x+.33*q.z-1.18)))*saturate(dot(n,glintDir));
 float dark=.3+.7*smoothstep(.0,.63,abs(frac((q.y+.58)/20+.5)-.5)*20);
 radiance=(.46+.31*n.y)*float3(.22,.36,.46)+float3(.26,.46,.59)*slot+float3(1,.79,.47)*shaft;
 radiance+=float3(1,.58,.25)*lamps+float3(.1,.46,.41)*saturate((11-p.y)/12);
 float toe=smoothstep(37,53,q.x)*saturate(1-abs(q.z)*.092);
 radiance+=toe*float3(1,.74,.42)*(.45+.7*saturate(n.x));
 float2 seam=abs(frac(wash*.89+.5)-.5);
 float grate=smoothstep(.005,.033,min(seam.x,seam.y));
 albedo*=lerp(1,.75+.25*grate,smoothstep(26,31,radius)*saturate(1-abs(q.y)*9));
 float galley=(1-smoothstep(8.6,10,abs(wash.y)))*smoothstep(32,34, wash.x);
 float railShadow=saturate(1-abs(radius-31.18)*2.1);
 float floorShade=1-smoothstep(.075,.49,abs(q.y));
 float2 legs=abs(wash-float2(35.22,0));
 legs.y=min(abs(legs.y-1.55),abs(legs.y-3.027));
 float toeShade=1-smoothstep(.06,1.49,length(legs));
 float overhang=1-smoothstep(.0,2.3,abs(wash.x-36.77));
 radiance*=1-floorShade*(.27*railShadow+min(.84,galley*(.79*toeShade+.61*overhang)));
 float3 tiles=abs(frac(float3(wash.y*.74,q.y*2.42,wash.x*1.62)+.5)-.5);
 albedo*=1-.25*galley*(1-smoothstep(.008,.022,min(tiles.x,tiles.y)))*saturate(q.y-1.9);
 radiance+=float3(.51,.29,.092)*galley*smoothstep(36,38,wash.x)*(1-smoothstep(1,3,abs(q.y-1.9)));
 radiance*=lerp(1,dark,smoothstep(29,32,radius));
 float3 ref=reflect(-v,n);
 float shine=pow(saturate(dot(n,normalize(glintDir+v))),58);
 float joint=1-smoothstep(15.85,16.15,radius);
 float slit=pow(saturate(1-abs(ref.x-.36)*1.6),14)*saturate(1-abs(ref.y)*.92);
 float reflection=slit+.55*pow(saturate(1-abs(ref.y+.14)),18);
 spec=spec*.21+shine+reflection*joint*.83;
 float oil=.59+.41*sin(123*a+noise(float2(81*a,q.y*.49))*3.1+sin(a*94+q.y*.31));
 albedo*=1-.32*oil*joint;
 spec*=1-.37*oil*joint;
 air=float3(.15,.24,.28);density=.0039;
 }else if(_Zone>1.5){
 float caustic=pow(saturate(.5+.5*sin(p.z*1.5+sin(p.x*3.7+p.y)+_Time.y*.43)*sin(p.x*3+p.y*.74+_Time.y*.39)),5);
 float ray=.62+.38*sin(p.z*.72+p.x*.33+p.y*.36+sin(p.x*.52));
 radiance=lerp(float3(.026,.13,.12),float3(.42,1.36,1.01),saturate((p.y+27)/25)*(.56+ray*.47+caustic*.3)*(.69+.35*n.y));
 density=.049;air=half3(.028,.28,.249);spec*=.23;}
 half3 col=albedo*radiance+half3(.8,.64,.48)*spec*_Map.w*.42+sky*f*(.07+.49*_Map.w);
 [branch] if(dist<45)col+=YardLocal(min(2,KeelLocalL0(p,n*.025,n,2))*(albedo+.1)*saturate(1-dist/45));
 if(i.c.a<.12)col=YardLocal(i.c.rgb*3);
 // Local mist belongs only to the air segment. Underwater the piers,
 // their fittings and the hull share one attenuation curve.
 [branch] if(_WorldSpaceCameraPos.y>=-.608)col=lerp(col,air,1-exp(-dist*density));
 else{
 float submerged=BasinWetPath(dist,p.y);
 col=lerp(col,air,1-exp(-(dist-submerged)*density));
 col=BasinWaterLight(col,submerged,p.y);
 }
 col=YardLit(col);
 #ifdef UNITY_COLORSPACE_GAMMA
 col=LinearToGammaSpace(col);
 #endif
 return half4(col,1);}
 ENDCG
 }
 UsePass "Hidden/Nightjar/Solid Depth/SHADOWCASTER"
 }
 FallBack "Diffuse"
}
