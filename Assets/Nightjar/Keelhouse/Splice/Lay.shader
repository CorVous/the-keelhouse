Shader "Nightjar/Ropewalk" {
 Properties {
 _MainTex("Surface",2D)="white"{}
 _Field("Raking sun",2D)="black"{}
 _Detail("Winding bench",2D)="black"{}
 _Grade("Metres gain gloss",Vector)=(1,1,0,0)
 _Arc("Angle",Float)=0
 }
 SubShader {
 Tags{"RenderType"="Opaque" "Queue"="Geometry"}
 Pass {
 Tags{"LightMode"="ForwardBase"}
 Cull Off
 CGPROGRAM
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   #include "Assets/Nightjar/BasinAir.cginc"
 #include "Assets/Nightjar/DeckGrain.cginc"
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 4.5
 #pragma multi_compile_instancing
 float4 _Grade;
 float _Arc;
 sampler2D _MainTex,_Field,_Detail;
 struct A{float4 p:POSITION;float3 n:NORMAL;half4 c:COLOR;float2 t:TEXCOORD0;float4 deck:TEXCOORD3;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct B{float4 clip:SV_POSITION;float3 p:TEXCOORD0;half3 n:TEXCOORD1;float3 local:TEXCOORD2;half4 c:COLOR;float4 deck:TEXCOORD6;half3 localN:TEXCOORD4;UNITY_VERTEX_OUTPUT_STEREO};
 B vert(A a){
    UNITY_SETUP_INSTANCE_ID(a);B b;UNITY_INITIALIZE_OUTPUT(B,b);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(b);
    b.local=a.p.xyz;b.localN=a.n;
    if(_Grade.w==5){
       float fraction=saturate(a.p.x/4.2);
       float phase=_Arc*(1-fraction)+a.t.x;
       float s,c;sincos(phase,s,c);
       float l=sqrt(max(.001,17.64-(_Arc*.042)*(_Arc*.042)));
       float3 radial=float3(0,c,s);
       float3 axial=normalize(float3(l,.042*_Arc*s,-.042*_Arc*c));
       float3 lateral=cross(axial,radial);
       float2 k=float2(cos(a.t.y),sin(a.t.y));
       a.n=radial*k.x+lateral*k.y;
       a.p.xyz=float3(l*fraction,0,0)+radial*.042+a.n*.034;
    }
    b.n=UnityObjectToWorldNormal(a.n);
    b.p=mul(unity_ObjectToWorld,a.p).xyz;b.clip=UnityObjectToClipPos(a.p);b.c=a.c;
    #ifndef UNITY_COLORSPACE_GAMMA
    b.c.rgb=GammaToLinearSpace(b.c.rgb);
    #endif
    b.deck=a.deck;
    // The three 280 m bays share four end sections. Keep one phase even
    // when a combined mesh drops the locally numbered board coordinates.
    // The lift aprons meet this edge at the same elevation. Tagging only
    // their two inner vertices interpolated a false board axis across them.
    float bay=(b.p.x-110)/280.0;
    if(_Grade.w==1 && abs(b.n.y)>.999 &&
       abs(b.p.y-575)<.012 && abs(abs(b.p.z+2526)-3)<.012 &&
       abs(b.p.x-530)<420.012 && abs(bay-round(bay))<.00005)
        b.deck=float4(b.p.z+2529,round(bay)*1049,6,42);
    return b;
 }
 half4 frag(B i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 p=i.p-float3(530,575,-2526),eye=_WorldSpaceCameraPos-i.p;
    float d=length(eye);float3 v=eye/max(.0001,d);
    float3 n=normalize(i.n);if(dot(n,v)<0)n=-n;
    float3 w=pow(abs(i.localN),5);w/=max(.00001,w.x+w.y+w.z);
    float3 q=i.local/_Grade.x;
    float3 albedo=tex2D(_MainTex,q.zy).rgb*w.x+tex2D(_MainTex,q.xz).rgb*w.y+tex2D(_MainTex,q.xy).rgb*w.z;
    if(i.deck.w>40)albedo=DeckGrain(_MainTex,i.deck);
    float g=saturate(dot(albedo,float3(.299,.587,.114))*_Grade.y*.5)*2;
    float3 c=i.c.rgb*lerp(1,clamp(g,.26,1.9),.8);
    if(_Grade.w==0||_Grade.w==2){
        float exposed=smoothstep(1.28,1.67,g)*.59;
        c=lerp(c,float3(.344,.163,.047),exposed);
    }
    if(_Grade.w==3){
        float2 cell=frac(p.xz*float2(.81,1.17));
        float seam=min(min(cell.x,1-cell.x),min(cell.y,1-cell.y));
        c*=.94-.13*(1-smoothstep(.003,.013,seam))*saturate(1-d*.026);
        c+=float3(.095,.058,.021)*g;
    }
    if(_Grade.w==1&&i.deck.w<40){
        float board=p.z*5.25;
        float2 tile=float2(board,(p.x+floor(board)*1.83)*.21);
        float2 r=abs(frac(tile+.5)-.5);
        float2 gap=(1-smoothstep(.001,float2(.021,.0014)+.54*fwidth(tile),r))*saturate(.21/max(.00001,fwidth(tile)));
        c*=1-.64*max(gap.x,gap.y);
        c*=.91+.11*cos(floor(board)*13.81);
    }
    if(_Grade.w>=4){
        float a=i.local.x*76+9*dot(i.local.yz,float2(5.3,8.3));
        c*=.86+.14*sin(a)*saturate(1.6/max(.001,fwidth(a)));
    }
    float2 st=p.xz-p.y*float2(.59,-.83);
    float2 large=(st+float2(640,25))/float2(1280,80);
    float2 nearUV=(st-float2(235,-6))/float2(32,16);
    float sun=1;
    if(p.y>-8&&all(large>=0)&&all(large<=1)){
        float map=tex2D(_Field,large).r;
        sun=1-smoothstep(.18,.7,map*40-8-p.y);
        if(all(nearUV>0)&&all(nearUV<1))sun=1-smoothstep(.018,.083,tex2D(_Detail,nearUV).r*16-4-p.y);
    }
    float3 l=YardBeam(normalize(float3(.59,1,-.83)));
    float3 h=normalize(l+v);
    float facing=saturate(dot(n,l));
    float3 ambient=lerp(float3(.29,.22,.165),float3(.54,.735,.9),n.y*.5+.5);
    float3 light=ambient+float3(2.35,1.83,1.15)*facing*sun;
    if(_Grade.w==3)light+=float3(1.1,.766,.25)*saturate(-dot(n,l));
    float polish=pow(saturate(dot(n,h)),55)*sun;
    float fres=pow(1-saturate(dot(n,v)),4);
    float3 rgb=c*light*float3(1.055,1.012,.974)+_Grade.z*(polish*float3(2.75,2.1,1.4)+fres*float3(.27,.39,.51)+.135*pow(saturate(reflect(-v,n).y),4));
    if(i.c.a<.1)rgb=YardLocal(i.c.rgb*5);
    rgb=rgb/(1+.59*rgb);
    rgb=lerp(rgb,float3(.32,.46,.53),1-exp(-d*.00066));
    rgb=YardLit(BasinSightline(rgb,i.p));
    #ifdef UNITY_COLORSPACE_GAMMA
    rgb=LinearToGammaSpace(rgb);
    #endif
    return half4(rgb,1);
 }
 ENDCG
 }
 UsePass "Hidden/Nightjar/Yard Depth/SHADOWCASTER"
 }
 FallBack Off
}
