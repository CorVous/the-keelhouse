Shader "Nightjar/Shellworks" {
 Properties {
 _Growth ("Nacre relief",2D)="gray"{}
 _Pearl ("Lustre",Float)=0
 _MainTex ("Grain",2D)="white"{}
 _StageOak ("Timber under canvas",2D)="white"{}
 _Bench ("Rafters",2D)="black"{}
 _Leaf ("Canopy",2D)="black"{}
 _Roots ("Root feet",2D)="black"{}
 _Feet ("Contacts",2D)="black"{}
 _Map ("Grain and gloss",Vector)=(1,1,1,0)
 _Finish ("Surface",Float)=0
 }
 SubShader {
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
 sampler2D _Growth;
 float _Pearl;
 sampler2D _MainTex,_Bench,_Feet,_Leaf,_Roots;
 sampler2D _StageOak;
 float4 _Map;
 float _Finish;
 struct vi{float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;float4 deck:TEXCOORD3;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vf{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 u:TEXCOORD1;half3 n:TEXCOORD2;half3 local:TEXCOORD3;half4 c:COLOR;float4 deck:TEXCOORD6;float acrossBoard:TEXCOORD7;UNITY_VERTEX_OUTPUT_STEREO};
 vf vert(vi v){
    UNITY_SETUP_INSTANCE_ID(v);vf f;UNITY_INITIALIZE_OUTPUT(vf,f);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(f);
    f.p=mul(unity_ObjectToWorld,v.p).xyz;f.u=v.p.xyz/_Map.x;
    f.n=UnityObjectToWorldNormal(v.n);f.local=v.n;f.c=half4(GammaToLinearSpace(v.c.rgb),v.c.a);
    f.clip=UnityObjectToClipPos(v.p);f.deck=v.deck;f.acrossBoard=frac(v.deck.y/64)*64;return f;
 }
 float shadeAt(float2 uv,float h,bool second){
    float depth=second?tex2D(_Leaf,uv).r*164+40:tex2D(_Bench,uv).r*246+35;
    return smoothstep(.58,1.34,depth-h);
 }
 half4 frag(vf f):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
    bool east=f.p.z>-1160;
    float3 p=f.p-(east?float3(632,104,-952):float3(437,154,-1510));
    float3 v=_WorldSpaceCameraPos-f.p;
    float dist=length(v);v/=max(dist,.001);
    float3 n=normalize(f.n);n*=dot(v,n)<0?-1:1;
    float3 w=pow(abs(f.local),6);w/=max(.001,w.x+w.y+w.z);
    float3 a=f.u;if(_Finish==0)a.x*=.47;
    float3 g=tex2D(_MainTex,a.zy).rgb*w.x+tex2D(_MainTex,a.xz).rgb*w.y+tex2D(_MainTex,a.xy).rgb*w.z;
    bool fitted=f.deck.w>40;
    // Platforms and their canopies share the Flax material. Only the
    // surveyed boards carry deck coordinates. Keep the fabric on the rest.
    bool stage=fitted&&_Finish==2;
    if(stage)g=DeckGrain(_StageOak,f.deck,f.acrossBoard);
    else if(fitted)g=DeckGrain(_MainTex,f.deck,f.acrossBoard);
    float grain=dot(g,float3(.299,.587,.114))*(stage?2.72:_Map.y);
    float3 base=f.c.rgb*lerp(1,clamp(grain,.22,2.1),_Map.z);
    // The surveyed deck already supplies grain, cross joints and fasteners.
    // Reserve the original world-aligned seams for unmarked timber.
    if(_Finish==0&&!fitted&&f.deck.w>=-60.5){
        float fiber=tex2D(_MainTex,(a.xz+float2(.41,.89)*a.y)*float2(2.2,5)).r;
        base*=clamp(.39+2.78*fiber,.43,1.91)*float3(1,1.025,1.11);
    }
    if((_Finish==0&&fitted)||stage)base*=float3(.73,.72,.71);
    if(_Finish==0&&!fitted&&f.deck.w>=-60.5&&abs(n.y)>.82){
        float2 board=float2((p.x+.001)*2.8,(p.z+.017)*.238);
        board.y+=.37*floor(board.x);
        float2 edge=min(frac(board),1-frac(board));
        float2 grad=max(fwidth(board),.00001);
        float2 seams=(1-smoothstep(float2(.008,.001),float2(.019,.003)+grad*.52,edge))*saturate(float2(.052,.009)/grad);
        float stain=frac(sin(dot(floor(board),float2(17.21,1.72)))*419.4);
        base*=float3(.73,.72,.71)*(.81+.34*stain)*(1-.67*max(seams.x,seams.y));
    }
    // Curved walks carry running metres, the board number at the top, and depth.
    // The outside and inside arcs have different lengths around every bend.
    if(_Finish==0 && f.deck.w < -60.5){
        float metre=f.deck.x, number=f.deck.y, depth=f.deck.z;
        float px=max(.0002,max(fwidth(metre),fwidth(depth)));
        float detail=1-smoothstep(.004,.024,px);
        float2 timber=float2(.385*metre,.74*depth);
        float3 elm=tex2Dgrad(_MainTex,timber,ddx(timber),ddy(timber)).rgb;
        float tone=clamp(dot(elm,float3(.299,.587,.114))*_Map.y,.31,1.74);
        float seam=abs(frac(metre/4.8+.5)-.5)*4.8;
        float gap=1-smoothstep(.001,.004+.6*px,seam);
        float strap=1-smoothstep(.037,.043+.54*px,seam);
        float head=length(float2(seam-.018,abs(depth-.253)-.096));
        float brass=1-smoothstep(.007,.011+px*.64,head);
        float3 bearer=f.c.rgb*float3(.31,.27,.32)*(.48+.52*tone);
        bearer=lerp(bearer,float3(.024,.057,.054),strap*detail);
        bearer=lerp(bearer,float3(.43,.239,.083),brass*detail);
        bearer*=1-.53*gap*detail;
        float bias=frac(floor(number)*.618034+.256);
        float across=frac(number)-.5;
        float ring=length(float2((across+.63*(bias-.5))*.257,depth+.018+.079*bias));
        float ripple=sin(ring*645+sin(depth*74+bias*8)+sin(number*25)*.36);
        float edge=(.5-abs(across))*.257;
        float joint=1-smoothstep(.0006,.003+.5*px,edge);
        float3 cut=f.c.rgb*float3(.83,.69,.55)*(.83+.24*bias+.132*ripple*detail);
        cut*=1-.64*joint*detail;
        float aa=clamp(fwidth(depth)*.62,.0004,.018);
        float lip=1-smoothstep(.058-aa,.058+aa,depth);
        float recess=1-smoothstep(.003,.008+aa,abs(depth-.063));
        base=lerp(bearer,cut,lip)*(1-.61*recess*detail);
    }
    float2 q=f.p.xz+f.p.y*float2(.42,.295);
    float2 uv=east?(q+float2(-549,1075))/float2(256,316):(q+float2(-366,1647))/float2(344,416);
    float2 d=float2(.00053,.00043);
    float shade=0;
    if(all(uv>0)&&all(uv<1)&&f.p.y>42){
        shade=(2*shadeAt(uv,f.p.y,east)+shadeAt(uv+d,f.p.y,east)+shadeAt(uv-d,f.p.y,east)+shadeAt(uv+float2(d.x,-d.y),f.p.y,east)+shadeAt(uv+float2(-d.x,d.y),f.p.y,east))/6;
    }
    float3 sun=YardBeam(normalize(float3(-.42,1,-.295)));
    float3 irr=lerp(float3(.144,.181,.196),float3(.71,.864,1.03),.5+.5*n.y)*(1-.38*shade);
    irr+=float3(2.47,1.81,1.09)*(1-shade)*saturate(dot(sun,n));
    float3 crack=p-float3(-32,21,31);
    float spill=east?0:1/(1+.0016*dot(crack,crack));
    irr+=float3(1.49,.776,.342)*spill*(.71-.29*dot(n,normalize(crack)));
    float3 glow=east?p-float3(0,14,3):p-float3(0,4,2);
    irr+=(east?float3(.8,1.27,.97):float3(1.37,.82,.52))*(.55-.45*dot(n,normalize(glow)))/(1+dot(glow,glow)*(east?.006:.026));
    if(!east&&abs(p.x+16)<10&&abs(p.z-31)<17&&abs(p.y-1.6)<.12){
        float2 dz=float2(p.x+19.5,abs(frac((p.z-31)/12+.5)-.5)*12-2.08);
        irr*=1-.67*(1-smoothstep(.44,2.75,length(dz)));
    }
    float3 lightPoint=east?float3(637.21,96.36,-948.74):f.p.z<-1500?float3(439.33,155.64,-1506.09):float3(420.26,156.36,-1490.6);
    float3 lightVec=lightPoint-f.p;
    irr+=float3(2.85,1.1,.34)*(.55+.45*dot(n,normalize(lightVec)))/(.15+dot(lightVec,lightVec));
    if(abs(p.x)<23&&abs(p.z)<23&&abs(p.y)<1.4){
        float2 ao=east?tex2D(_Roots,p.xz/48+.5).rg:tex2D(_Feet,p.xz/48+.5).rg;
        irr*=1-.76*saturate(dot(ao,1-smoothstep(.024,.24,abs(p.y-float2(0,east?.805:.88)))));
    }
    float nv=saturate(dot(v,n));
    float rim=pow(1-nv,4);
    float glint=pow(saturate(dot(n,normalize(v+sun))),49)*(1-.76*shade);
    float3 c=base*irr+_Map.w*(glint*2.4+rim*.43);
    if((_Finish==5||_Finish==6)&&_Pearl<.5){
        float band=p.z*.91+.33*p.y+.078*p.x+1.12*sin(p.y*.39+p.x*.12)+.49*sin(p.x*.39+p.z*.21);
        float layer=band+.085*grain;
        float striae=sin(layer*3.62)+.41*sin(layer*8.67);
        float3 gleam=.5+.5*cos(float3(0,2,4)+layer*.18+nv*12.2+striae*.15+grain*.32);
        float inside=saturate(1.28-.013*abs(p.y-16));
        float wet=lerp(.012,.164,saturate(1-nv+.084*striae))*smoothstep(-.96,.65,sin(layer*.37+p.x*.14));
        float root=exp(-abs(p.y-6)*.021);
        float tide=.5+.5*cos(layer*.13+grain*.47);
        c*=lerp(float3(.56,.77,.76),float3(.94,.88,.79),tide)*(.63+.24*root+.14*sin(layer*.036));
        float3 tint=lerp(float3(1.16,.82,.65),float3(.45,1.08,1.18),saturate(.63-.009*p.y+.18*sin(layer*.079)));
        c*=lerp(1,tint,inside)*(.94+.064*striae+.16*sin(layer*.52));
        c+=wet*gleam*(.45+grain*.43)+float3(.057,.088,.09)*rim;
    }
    if((_Finish==5||_Finish==6)&&_Pearl>.5){
        float3 s=f.p-(east?float3(632,121,-952):float3(475,156,-1485));
        float radius=east?75:117;
        float t=s.z/(radius*1.43);
        float2 r=float2(s.x-.135*t*radius,(s.y-.09*radius*cos(3.14159265*t))/.82);
        float theta=atan2(r.y,r.x),az=theta-(east?.53:.22);
        float thick=length(r)/((1-.32*t*t)*(1+.078*cos(9*az+.7*t)+.06*sin(3*az)));
        float inner=1-smoothstep(.73,.99,thick/radius);
        float arc=theta*.159154943;
        float2 normalArc=float2(-r.y,r.x)*(.159154943/max(dot(r,r),1));
        float2 da=float2(dot(ddx(r),normalArc),dot(ddy(r),normalArc));
        float wave=1.57*sin(4*az+s.z*.071)+.74*cos(12*az-s.z*.116)+.28*sin(29*az+s.z*.174);
        float grow=s.z+1.12*thick+wave;
        float crosscut=-.009*thick+.012*wave;
        float2 u=float2(grow/31,13*arc+crosscut);
        float2 dx=float2(ddx(u.x),13*da.x+ddx(crosscut));
        float2 dy=float2(ddy(u.x),13*da.y+ddy(crosscut));
        float4 shard=tex2Dgrad(_Growth,u,dx,dy)-.5;
        float4 fine=tex2Dgrad(_Growth,u*9+float2(.13,.78),dx*9,dy*9)-.5;
        float4 silk=tex2Dgrad(_Growth,u*82,dx*82,dy*82)-.5;
        float4 detail=shard+.56*fine+.42*silk;
        float cut=smoothstep(.51,.98,abs(n.z));
        float2 cutCoord=s.xy/3.38;
        float4 chip=tex2D(_Growth,cutCoord)-.5;
        detail=lerp(detail,.55*detail+.96*chip,cut);
        float patchLight=.5+.23*cos(.28*s.z+5*az)+.17*sin(.57*s.y-.18*s.x+.27*s.z)+.12*sin(21*az-.3*s.z)+.39*shard.a;
        float layer=grow*.092+.069*shard.b+.025*fine.b+.056*sin(s.z*.39+az*6);
        float4 micro=tex2Dgrad(_Growth,u*433,dx*433,dy*433)-.5;
        detail+=.39*micro;
        float lip=frac(layer);
        float ridge=1-smoothstep(.009,.063,min(lip,1-lip));
        float dip=sin(6.283185*(lip+.125));
        float3 side=float3(-sin(theta),cos(theta),0);
        float3 slope=float3(0,0,.22*dip+.32*detail.r-.34*ridge)+side*(.24*detail.g);
        float3 facet=normalize(n+slope-n*dot(slope,n));
        float facing=saturate(dot(v,facet));
        float3 refl=reflect(-v,facet);
        float opening=pow(abs(refl.z),6);
        float sparkle=pow(saturate(dot(facet,normalize(sun+v))),63)*(1-.81*shade);
        float shine=saturate(.46+.84*detail.a+.55*detail.b+.22*ridge);
        float phase=layer*1.21+2.53*detail.b+3.64*detail.a+facing*9.4+sin(az*5);
        float3 film=.56+.44*cos(phase+float3(0,2.16,4.18));
        float3 pool=lerp(float3(.25,.63,.57),float3(1.14,.98,.76),saturate(.52+.25*cos(.089*grow+3*az)+.12*sin(8*az)+spill-.28*abs(t)+(east?-.21:0)));
        float3 pigment=lerp(float3(.88,.88,.88),pool,inner);
        float3 diffuse=base*irr*pigment*(1.14+.26*dip+.4*detail.a+.21*detail.b-.34*ridge);
        float3 light=(.28+.76*irr);
        float nacre=(.54+.46*inner)*(.19+.81*shine);
        float3 gloss=(.035+.965*film*film)*(.14+.46*ridge+.22*(1-facing)+.24*opening)*shine;
        float flash=smoothstep(.49,.95,shine+.13*ridge+.14*dip+.22*opening-.13+.26*(patchLight-.5));
        gloss+=flash*(.19+.82*film*film)*(.34+.68*(1-facing)+.62*opening);
        gloss+=float3(.95,1,.94)*(.33*opening+.046+.09*ridge)*(.24+shine);
        float3 reflection=gloss*(.44+.89*patchLight);
        float lipLight=smoothstep(.25,.86,patchLight+.24*detail.a)*smoothstep(-.22,.84,dip);
        reflection+=float3(1,.94,.9)*lipLight*(.28+.48*ridge+.23*opening);
        c=diffuse+light*nacre*reflection+float3(1.2,.99,.85)*sparkle*(.32+shine);
    }
    if(f.c.a<.12)c=YardLocal(f.c.rgb*5.42);
    c=c/(1+.67*c);
    c=BasinAir(c,dist);
    c=YardLit(BasinSightline(c,f.p));
    #ifdef UNITY_COLORSPACE_GAMMA
    c=LinearToGammaSpace(c);
    #endif
    return half4(c,1);
 }
 ENDCG
 }
 UsePass "Hidden/Nightjar/Yard Depth/SHADOWCASTER"
 }
 FallBack "Diffuse"
}
