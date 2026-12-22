Shader "Nightjar/Pigeon post" {
 Properties {
 _PostPaint ("Pigeon projection",2D)="white"{}
 _Painted ("Use four views",Float)=0
 _MainTex ("Grain",2D)="white"{}
 _Bench ("Rafters",2D)="black"{}
 _Cellar ("Lower and upper",2D)="black"{}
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
 #include "Assets/Nightjar/DeckGrain.cginc"
 sampler2D _PostPaint;
 float _Painted;
 sampler2D _MainTex,_Bench,_Feet,_Cellar;
 float4 _Map;
 float _Finish;
 struct vi{float4 p:POSITION;float4 bird:TEXCOORD0;float3 n:NORMAL;float4 c:COLOR;float4 deck:TEXCOORD3;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vf{float4 clip:SV_POSITION;float4 bird:TEXCOORD4;float3 p:TEXCOORD0;float3 u:TEXCOORD1;half3 n:TEXCOORD2;half3 local:TEXCOORD3;half4 c:COLOR;float4 deck:TEXCOORD6;float acrossBoard:TEXCOORD7;UNITY_VERTEX_OUTPUT_STEREO};
 vf vert(vi v){
    UNITY_SETUP_INSTANCE_ID(v);vf f;UNITY_INITIALIZE_OUTPUT(vf,f);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(f);
    f.bird=v.bird;
    f.p=mul(unity_ObjectToWorld,v.p).xyz;f.u=v.p.xyz/_Map.x;
    f.n=UnityObjectToWorldNormal(v.n);f.local=v.n;f.c=half4(GammaToLinearSpace(v.c.rgb),v.c.a);
    f.clip=UnityObjectToClipPos(v.p);f.deck=v.deck;f.acrossBoard=frac(v.deck.y/64)*64;return f;
 }
 float shadeAt(float2 uv,float h){return smoothstep(.105,.235,tex2D(_Bench,uv).r*35-12-h);}
 half4 frag(vf f):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
    float3 p=f.p-float3(500,806,2340);
    float3 v=_WorldSpaceCameraPos-f.p;
    float dist=length(v);v/=max(dist,.001);
    float3 n=normalize(f.n);n*=dot(v,n)<0?-1:1;
    float3 w=pow(abs(f.local),6);w/=max(.001,w.x+w.y+w.z);
    float3 a=f.u;if(_Finish==0)a.x*=.47;
    float3 g=tex2D(_MainTex,a.zy).rgb*w.x+tex2D(_MainTex,a.xz).rgb*w.y+tex2D(_MainTex,a.xy).rgb*w.z;
    if(f.deck.w>40)g=DeckGrain(_MainTex,f.deck,f.acrossBoard);
    float grain=dot(g,float3(.299,.587,.114))*_Map.y;
    float3 base=f.c.rgb*lerp(1,clamp(grain,.22,2.1),_Map.z);
    if(_Finish==0){
        float fiber=tex2D(_MainTex,(a.xz+float2(.41,.89)*a.y)*float2(2.2,5)).r;
        base*=clamp(.39+2.78*fiber,.43,1.91)*float3(1,1.025,1.11);
    }
    float2 uv=(float2(25,25)+p.xz+p.y*float2(.42,.295))/50;
    float2 d=float2(.00051,.00051);
    float shade=0;
    if(all(uv>0)&&all(uv<1)&&p.y>=-11&&p.y<22){
        shade=(2*shadeAt(uv,p.y)+shadeAt(uv+d,p.y)+shadeAt(uv-d,p.y)+shadeAt(uv+float2(d.x,-d.y),p.y)+shadeAt(uv+float2(-d.x,d.y),p.y))/6;
    }
    float3 sun=YardBeam(normalize(float3(-.42,1,-.295)));
    float radius=length(p.xz);
    float night=(1-smoothstep(12.8,15,radius))*(1-smoothstep(11.65,12.55,p.y));
    float openWest=saturate((-p.x-1)*.087)*saturate(1.5-abs(p.z)*.12);
    float3 irr=lerp(float3(.182,.172,.14),float3(.63,.801,1.13),.5+.5*n.y);
    irr*=1-.37*shade;
    irr+=float3(2.87,1.985,1.224)*saturate(dot(n,sun))*(1-shade);
    irr+=night*(float3(.341,.221,.168)+openWest*float3(1.06,.779,.51)*(.64-.36*n.x));
    float3 bulb=p-float3(5.443,1.923,-4.862);
    irr+=float3(1.966,1.033,.407)*(.58-.42*dot(n,normalize(bulb)))/(.144+dot(bulb,bulb));
    float3 archLight=float3(radius-11.72,p.y+5.76,0);
    irr+=float3(1.17,.61,.282)*night/(1.13+dot(archLight,archLight));
    if(all(abs(p.xz)<23.9)){
        float2 feet=tex2D(_Feet,p.xz/48+.5).rg;
        float2 below=tex2D(_Cellar,p.xz/48+.5).rg;
        float contact=dot(feet,1-smoothstep(.016,.211,abs(p.y-float2(0,.911))));
        contact+=dot(below,1-smoothstep(.017,.23,abs(p.y-float2(-8,12.7))));
        irr*=1-.74*saturate(contact);
        irr*=1-.29*night*(1-smoothstep(0,1.81,abs(radius-13.69)))*(1-smoothstep(0,2.35,abs(p.y)));
    }
    float rim=pow(1-saturate(dot(v,n)),4);
    float glint=pow(saturate(dot(n,normalize(v+sun))),47)*(1-.81*shade);
    if(_Finish==0&&radius>18&&n.y>.79){
        float2 board=float2(p.x*.235,p.z*2.58);
        board.x+=floor(board.y)*.442;
        float2 joint=min(frac(board),1-frac(board));
        float2 dboard=max(fwidth(board),.0001);
        float2 edges=(1-smoothstep(.002,float2(.004,.021)+dboard*.5,joint))*saturate(float2(.009,.048)/dboard);
        base*=.98-.71*max(edges.x,edges.y);
    }
    if(_Finish==2){
        float2 st=p.xz;
        if(abs(n.y)<.67)st=float2(dot(p.xz,float2(.812,.583)),p.y);
        float2 cell=st*float2(2.083,abs(n.y)>.67?2.083:3.21);
        cell.x+=.5*fmod(abs(floor(cell.y)),2);
        float2 edge=min(frac(cell),1-frac(cell));
        float2 dd=max(fwidth(cell),.00001);
        float2 grout=(1-smoothstep(.006,.016+.72*dd,edge))*saturate(.05/dd);
        float tint=frac(dot(floor(cell),float2(.2121,.6714)));
        float g=max(grout.x,grout.y);
        base=lerp(base*(.82+tint*.34),float3(.38,.21,.13),.46*g);
    }
    float fade=1-smoothstep(-6.91,-3.86,p.y);
    float pool=1-smoothstep(2.8,6.4,radius);
    irr+=fade*pool*float3(.61,.97,1.12)*(.76+.24*n.y);
    irr+=float3(.58,.31,.15)*night*(1-smoothstep(0,3,abs(radius-13)))*(.45+.55*saturate(.4+.09*p.y));
    if(_Finish==5&&_Painted>.5){
        // Camera axes of the four source views. Keep eyes and leg bands on the profile projection.
        float3 bird=f.bird.xyz;
        float3 xyz=bird*(.5/.464);
        float si,co;sincos(f.bird.w,si,co);
        float3 nb=float3(dot(n.xz,float2(co,si)),n.y,dot(n.xz,float2(-si,co)));
        float3 profileA=tex2D(_PostPaint,float2(.25,.75)+float2(-xyz.x,xyz.y)).rgb;
        float3 profileB=tex2D(_PostPaint,float2(.75,.75)+xyz.xy).rgb;
        float3 profile=lerp(profileB,profileA,smoothstep(-.0015,.0015,bird.z));
        float3 dorsal=tex2D(_PostPaint,float2(.25,.25)+float2(-xyz.z,xyz.x)).rgb;
        float3 front=tex2D(_PostPaint,float2(.75,.25)+xyz.zy).rgb;
        float head=smoothstep(.062,.096,bird.y);
        float feet=1-smoothstep(-.095,-.065,bird.y);
        float up=smoothstep(.27,.97,nb.y)*smoothstep(-.015,.035,bird.y)*(1-head+head*smoothstep(.118,.132,bird.y));
        float face=smoothstep(.05,.113,bird.x)*(1-smoothstep(.014,.05,abs(bird.z)))*smoothstep(.23,.83,nb.x)*(1-head*.23);
        float3 paint=lerp(lerp(profile,dorsal,up),front,face);
        float valid=smoothstep(.018,.041,max(paint.r,max(paint.g,paint.b)));
        // Leave the thin silhouette, beak and the actual jewellery in vertex colour.
        float detail=step(.161,bird.x)*smoothstep(.051,.083,bird.y)+feet;
        base=lerp(base,paint*float3(1.08,1.06,1.035)*(.91+.104*grain),valid*(1-saturate(detail))*.985);
    }
    if(_Finish==5&&base.g>base.r*1.2)base*=lerp(float3(.88,.66,1.26),float3(.65,1.47,1.15),rim*.89+.07);
    float3 c=base*irr+_Map.w*(glint*2.32+rim*.521);
    if(f.c.a<.12)c=YardLocal(f.c.rgb*5.42);
    c=c/(1+.67*c);
    c=lerp(c,float3(.23,.39,.48),1-exp(-dist*.00127));
    c=YardLit(c);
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
