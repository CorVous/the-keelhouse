Shader "Nightjar/Witness" {
 Properties{
 _MainTex ("Body",2D)="white"{}
 _Kiln ("Kiln clay",2D)="white"{}
 _Laid ("Laid brick",Float)=0
 _Field ("Direct shade",2D)="black"{}
 _Feet ("Contact",2D)="black"{}
 _Finish ("Finish",Vector)=(1,1,1,0)
 _Origin ("Yard",Vector)=(0,0,0,0)
 _Kind ("Material",Float)=0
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
 #include "Packages/red.sim.lightvolumes/Shaders/LightVolumes.cginc"
 sampler2D _MainTex,_Field,_Feet,_Kiln;
 float _Laid;
 float _Kind;
 float4 _Finish,_Origin;
 struct vi{float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vf{float4 clip:SV_POSITION;float3 pos:TEXCOORD0;half3 n:TEXCOORD1;half4 c:COLOR;float3 local:TEXCOORD2;half3 localN:TEXCOORD4;UNITY_VERTEX_OUTPUT_STEREO};
 vf vert(vi v){
    UNITY_SETUP_INSTANCE_ID(v);vf f;UNITY_INITIALIZE_OUTPUT(vf,f);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(f);
    f.clip=UnityObjectToClipPos(v.p);f.pos=mul(unity_ObjectToWorld,v.p).xyz;
    f.local=v.p.xyz;f.localN=v.n;f.n=UnityObjectToWorldNormal(v.n);f.c=half4(GammaToLinearSpace(v.c.rgb),v.c.a);return f;
 }
 float cover(float2 uv,float h){return smoothstep(.096,.31,tex2D(_Field,uv).r*50-4-h);}
 float hash2(float2 p){float3 r=frac(p.xyx*float3(.1031,.103,.0973));r+=dot(r,r.yzx+33.33);return frac((r.x+r.y)*r.z);}
 half4 frag(vf f):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
    float3 p=f.pos-_Origin.xyz,n=normalize(f.n),v=_WorldSpaceCameraPos-f.pos;
    float dist=length(v);v/=max(.001,dist);n*=dot(n,v)<0?-1:1;
    float3 w=pow(abs(_Kind==4?f.localN:n),8);w/=max(.001,w.x+w.y+w.z);
    float3 a=(_Kind==4?f.local:p)/_Finish.x;
    half3 grain=tex2D(_MainTex,a.zy).rgb*w.x+tex2D(_MainTex,a.xz).rgb*w.y+tex2D(_MainTex,a.xy).rgb*w.z;
    half3 base=f.c.rgb*lerp(1,clamp(grain*_Finish.y,.21,2.11),_Finish.z);
    if(_Kind==0){
        float2 tile=p.xz*float2(2.61,5.22);
        tile.x+=.5*fmod(floor(tile.y),2);
        float2 edge=abs(frac(tile)-.5);
        float grout=smoothstep(.435,.488,max(edge.x,edge.y));
        base*=float3(.59,.67,.66)*(.59+.56*hash2(floor(tile)))*lerp(1,.37,grout*(1-smoothstep(10,41,dist)));
        base*=1+.26*smoothstep(.37,.49,frac(tile.y))*(1-smoothstep(10,42,dist));
    }
    if(_Kind==1){
        float2 d=p.xz-(p.z>35?float2(-9,45):float2(-7.8,24));
        float course=p.y*6.25;
        float2 b=float2(atan2(d.y,d.x)*15.278875+.5*fmod(floor(course),2),course);
        float2 q=abs(frac(b)-.5);
        float mortar=1-smoothstep(.003,.025,min(.477-q.x,.46-q.y));
        float3 clay=base*(.67+.62*hash2(floor(b)));
        base=lerp(base,lerp(clay,base*.31+float3(.089,.072,.064),mortar),1-smoothstep(23,67,dist));
        // The shell and its lining have their own vertex colours, distinct from metal, oven and arch stones.
        float3 colour=f.c.rgb;
        bool wall=distance(colour,float3(.491,.095,.041))<.014 || distance(colour,float3(.521,.171,.078))<.014;
        bool inner=distance(colour,float3(.319,.080,.035))<.014;
        float2 dx=ddx(d),dy=ddy(d);
        float2 hy=float2(ddx(p.y),ddy(p.y));
        if(_Laid>.5&&(wall||inner)){
            // Whole repeats across the angle seam. Reduce the count at the hoops as the neck narrows.
            float tall=p.z>35?36:28;
            float repeats=p.y<tall*.44?12:(p.y<tall*.56?10:(p.y<tall*.68?7:(p.y<tall*.84?5:4)));
            float angle=repeats*.159154943;
            float2 along=angle*float2(-d.y,d.x)/max(.01,dot(d,d));
            float freq=p.z>35?.6927:.63662;
            float2 st=float2(atan2(d.y,d.x)*angle,p.y*freq);
            float2 gx=float2(dot(along,dx),hy.x*freq);
            float2 gy=float2(dot(along,dy),hy.y*freq);
            float3 painted=tex2Dgrad(_Kiln,st,gx,gy).rgb;
            float ash=1-.24*smoothstep(tall*.65,tall,p.y);
            base=painted*ash*(inner?float3(.76,.72,.67):(p.z>35?float3(1.24,1.22,1.05):float3(1.15,.91,.83)));
            base*=lerp(.92,1.08,saturate(.5+.33*sin(dot(p,float3(1.3,.68,-.44)))+.16*sin(p.y*1.72)));
        }
        base*=.73+.27*smoothstep(.02,1.71,p.y);
    }
    float2 uv=(p.xz+float2(.42,.295)*p.y+float2(28,2))/66;
    float2 px=float2(.00057,.00057);
    float shade=(cover(uv,p.y)*2+cover(uv+px,p.y)+cover(uv-px,p.y)+cover(uv+float2(-px.x,px.y),p.y)+cover(uv+float2(px.x,-px.y),p.y))/6;
    float3 sun=YardBeam(normalize(float3(-.42,1,-.295)));
    float3 sky=lerp(float3(.18,.11,.105),float3(.56,.52,.61),.5+.5*n.y);
    float3 light=sky*(1-.54*shade)+float3(1.94,1.17,.66)*saturate(dot(n,sun))*(1-shade);
    float3 bulb=p-float3(3.4,2.38,17);
    light+=float3(4.1,1.91,.54)/(1+.65*dot(bulb,bulb));
    bulb=p-float3(-6.4,2.31,22.6);
    light+=float3(6.51,2.08,.61)/(1+.58*dot(bulb,bulb));
    bulb=p-float3(8.5,2.15,27.4);
    light+=float3(3.86,1.59,.43)/(1+.48*dot(bulb,bulb));
    bulb=p-float3(-7.31,1.02,45);
    light+=float3(17,4.68,.61)/(1+.71*dot(bulb,bulb));
    float2 feet=tex2D(_Feet,(p.xz-float2(0,34))/48+.5).rg;
    light*=1-.79*saturate(dot(feet,1-smoothstep(.04,.54,abs(p.y-float2(0,5.4)))));
    float rim=pow(1-saturate(dot(n,v)),4);
    float3 spec=float3(1.21,.84,.49)*pow(saturate(dot(n,normalize(sun+v))),42)*(1-shade);
    if(_Kind==6){
        float3 refl=reflect(-v,n);
        spec+=float3(.78,1.14,1.16)*(.5*rim+.39*smoothstep(.19,.35,refl.y)+1.34*pow(saturate(dot(refl,normalize(float3(-.46,.58,-.82)))),32));
        base*=.82+.47*grain.g;
    }
    float3 c=light*base+_Finish.w*spec+sky*.067*rim;
    c=c/(1+lerp(.57,.94,step(5.5,_Kind))*c);
    if(f.c.a<.12)c=YardLocal(f.c.rgb*3.23);
    c=lerp(c,float3(.19,.276,.329),1-exp(-dist*.00237));
    c=YardLit(BasinSightline(c,f.pos));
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
