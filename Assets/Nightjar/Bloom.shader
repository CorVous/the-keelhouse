Shader "Nightjar/Bank nacre"{
 Properties{
 _Growth("Shell plate relief",2D)="gray"{}
 _Roof("Sun field",2D)="black"{}
 _SunBounds("Sun offset and span",Vector)=(63,58,432,230)
 _SunBase("Sun field base",Float)=-3
 _Steps("Steps",Float)=0
 }
 SubShader{
 Tags{"RenderType"="Opaque" "Queue"="Geometry"}
 Pass{
 Tags{"LightMode"="ForwardBase"}
 Cull Off
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
 #include "Assets/Nightjar/BasinAir.cginc"
 sampler2D _Growth,_Roof;
 float _Steps;
 float4 _SunBounds;
 float _SunBase;
 struct I {float4 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;float4 c:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct O {float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;float4 c:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
 O vert(I i){
    O o;
    UNITY_SETUP_INSTANCE_ID(i);
    UNITY_INITIALIZE_OUTPUT(O,o);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.p=UnityObjectToClipPos(i.p);o.w=mul(unity_ObjectToWorld,i.p).xyz;
    o.n=UnityObjectToWorldNormal(i.n);o.c=i.c;o.uv=i.uv;
    return o;
 }
 float4 frag(O i,float facing:VFACE):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 p=i.w,n=normalize(i.n)*(facing>0?1:-1),v=_WorldSpaceCameraPos-p;
    float d=length(v);v/=max(d,.001);
    float2 basis=p.xz+float2(.513,1.21)*p.y;
    float2 planar=basis/max(.2,i.uv.y);
    float4 cloud=tex2D(_Growth,planar*.087)-.5;
    float4 chips=tex2D(_Growth,basis*1.57)-.5;
    float g=i.uv.x+.13*cloud.a+.044*cloud.b+.021*chips.b;
    float l=6.283185*(g*1.59+.09*sin(g*5.2));
    float band=saturate(1-fwidth(g)*2.1);
    float growthBand=smoothstep(.65,1,cos(l))*band;
    float fine=smoothstep(.79,1,cos(g*75+cloud.b*.7))*saturate(1-fwidth(g)*15);
    float3 facet=normalize(n+float3(cloud.x+.55*chips.r,.21*sin(l)*band+chips.g*.28,cloud.y)*.232);
    float3 L=YardBeam(normalize(float3(-.52,.83,-.42)));
    float3 h=normalize(L+v);
    float face=saturate(dot(facet,v)),glance=pow(1-face,3);
    float sky=saturate(facet.y*.5+.5);
    float3 day=lerp(float3(.074,.177,.192),float3(.41,.565,.713),sky);
    day+=float3(1.04,.784,.492)*saturate(dot(facet,L));
    float3 rgb;
    if(_Steps>.5){
      rgb=i.c.rgb*day*(.81+.32*chips.b+.14*cloud.a)+float3(.51,.36,.17)*pow(saturate(dot(h,facet)),28);
      if(p.z>89&&p.z<152&&p.x<69&&p.x>-44&&p.y>4.99){
         float height=p.y-5;
         float grain=tex2D(_Growth,float2(p.x+p.z,height*7)*.312).b;
         float joint=abs(frac(height*3.88)-.5);
         float wall=(1-abs(n.y))*saturate(1-fwidth(height)*14);
         rgb*=.88+.34*cloud.a+.33*chips.g+.23*grain;
         rgb*=1-wall*.38*smoothstep(.46,.5,joint);
         rgb*=lerp(float3(.53,.44,.395),1,smoothstep(.0,.54,height+cloud.b*.18));
         rgb*=1-.22*smoothstep(2.18,3.01,height)*(1-abs(n.y));
      }
    }else{
      float light=i.c.r,inside=i.c.g,id=i.c.b;
      float phase=7.8*face+.85*sin(g*2.4)+cloud.b*2.3+cloud.a*2+id*7+dot(planar,float2(.82,.42));
      float3 film=.49+.5*cos(phase+float3(.3,2.41,4.57));
      float3 heel=lerp(float3(.77,.461,.29),float3(.29,.574,.522),id);
      float root=1-smoothstep(-.48,1.62,p.y);
      float3 ivory=lerp(float3(.91,.763,.633),heel,.11+.41*root+.093*growthBand);
      float pane=smoothstep(.2,.68,inside);
      float3 lining=lerp(float3(1.12,.674,.292),float3(.27,.674,.589),smoothstep(.57,.91,id));
      float glow=pane*(.56+.44*sky)*(.78+.22*sin(g*2.7+.93*cloud.b));
      float3 tint=lerp(ivory,lining,.37*pane);
      rgb=(day*tint*(.71+.18*cloud.a+.13*chips.a-.136*growthBand-.088*fine)+lining*glow*.29*lerp(1.,float3(2.4,1.98,1.31),_Udon_KeelWatch.y));
      rgb+=film*film*(.048+.116*glance+.05*growthBand+.039*inside);
      rgb+=float3(1,.84,.59)*(.51*pow(saturate(dot(facet,h)),26)+1.3*pow(saturate(dot(facet,h)),111));
      rgb+=glance*float3(.143,.226,.256);
      rgb=lerp(rgb,dot(rgb,float3(.25,.65,.1)).xxx,.24);rgb*=light*light*(1-.38*root);
    }
    float2 roof=(p.xz+p.y*float2(.42,.295)+_SunBounds.xy)/_SunBounds.zw;
    if(all(roof>0)&&all(roof<1)){
        float occ=0;
        for(int a=-1;a<=1;a++)for(int b=-1;b<=1;b++){
            float top=tex2Dlod(_Roof,float4(roof+float2(a,b)*.00041,0,0)).r*48+_SunBase;
            occ+=smoothstep(.18,.62,top-p.y)/9;
        }
        rgb*=1-occ*float3(.53,.45,.38);
    }
    float3 local=p-float3(-194,0,-304);
    float shellRadius=length(local.xz/float2(55,61));
    float inset=(1-smoothstep(1.08,1.17,shellRadius))*(1-smoothstep(56,62,local.y));
    if(_Steps<.5&&i.uv.y>5.95&&shellRadius<1.2&&i.c.g>.11)inset=max(inset,1-smoothstep(56,62,local.y));
    if(inset>.001){
       float3 ray=normalize(float3(-.64,1,.12));
       float3 axis=normalize(local+float3(.3,6,.2));
       float rim=pow(1-saturate(dot(n,v)),2);
       float shaft=1-smoothstep(3,32,length(local.xz-ray.xz*(local.y-31)));
       float gloss=pow(saturate(dot(n,normalize(v+ray))),17);
       float wall=smoothstep(.65,.94,shellRadius);
       float3 room=(.037+.106*sky+.35*saturate(dot(n,ray)))*float3(.64,.78,1.01)*rgb;
       room+=float3(.46,.63,.81)*(.07+.81*shaft)*(.095+.61*rim+gloss);
       room*=1-.84*wall;
       if(_Steps<.5&&wall<.2)room+=.096*(.1+(.52+.48*cos(10*dot(n,v)+cloud.b*4+local.y+float3(0,2.1,4.2))))*(.28+rim+gloss);
       if(_Steps>.5){
          float fromSeat=length(local.xz-float2(0,21));
          float occlude=1-smoothstep(.11,.67,abs(length(local.xz-float2(-.29,19.19))-3.07));
          occlude*=1-smoothstep(1.75,2.28,abs(local.x+.29));
          room*=.89+.37*chips.x+.47*cloud.a;
          room*=1-.81*occlude*(1-smoothstep(.66,.99,p.y));
          room+=float3(.071,.084,.091)*smoothstep(.19,.79,n.y)*saturate(i.c.rgb)*(1-smoothstep(3,7,fromSeat));
       }
       float3 delta=local-float3(2.88,1.56,20.92);
       room+=float3(1,.47,.124)*.54/(.144+dot(delta,delta))*(.13+.87*saturate(dot(n,-normalize(delta))))*(.42+i.c.rgb);
       if(_Steps>.5&&length(delta.xz)<.107&&abs(delta.y)<.171)room+=float3(1.8,.91,.18);
       float air=1-exp(-max(0,d-13)*.008);
       room=lerp(room,float3(.057,.103,.151),air);
       rgb=lerp(rgb,room,inset);
    }
    rgb=BasinAir(rgb,d);
    rgb=YardLit(BasinSightline(rgb,p));
    #ifdef UNITY_COLORSPACE_GAMMA
    rgb=LinearToGammaSpace(rgb);
    #endif
    return float4(rgb,1);
 }
 ENDCG
 }
 UsePass "Hidden/Nightjar/Yard Depth/SHADOWCASTER"
 }
}
