Shader "Nightjar/White Forest"{
 Properties{
 [HideInInspector] _KeelSolidCull ("Checked faces", Float) = 0
 _Growth("Shell plate relief",2D)="gray"{}
 }
 SubShader{
 Tags{"RenderType"="Opaque" "Queue"="Geometry"}
 Pass{
 Tags{"LightMode"="ForwardBase"}
 Cull [_KeelSolidCull]
 CGPROGRAM
 #pragma target 4.5
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
 #include "Assets/Nightjar/BasinAir.cginc"
 #include "Assets/Nightjar/KeelLocal.cginc"
 sampler2D _Growth;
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
    float3 p=i.w,n=normalize(i.n),v=_WorldSpaceCameraPos-p;
    float d=length(v);v/=max(d,.001);n*=dot(n,v)<0?-1:1;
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
    float patina=1-smoothstep(-.4,2.8,p.y+.52*cloud.a);
    rgb*=lerp(float3(1,1,1),float3(.42,.84,.76),patina);
    [branch] if(d<65)rgb+=YardLocal(min(KeelLocalL0(p,n*.025,n,2),3)*(.21+rgb)*saturate(1-d/65));
    // Use the same wavelength-dependent water column as the silt shelf.
    // Only the submerged part of a ray contributes to absorption.
    float dz=-.608-p.y;
    if(dz>0){
      float sun=exp2(-.071*dz);
      float3 filtered=lerp(float3(.14,.34,.41),float3(1.03,1.05,1.06),sun);
      rgb*=filtered;
      // Pale bands line the underside of each growth plate. Narrow seams
      // fade out before they turn into sparkling lines in the distance.
      float age=smoothstep(.6,3.1,dz);
      float r=g*7.83+.82*cloud.g+.59*cloud.b+.39*chips.b;
      float span=fwidth(r);
      float crest=smoothstep(.53,.995,cos(r))*saturate(1-span*1.18);
      float grain=smoothstep(.58,.98,cos(5*r+cloud.b*3))*saturate(1-span*3.6);
      float3 tissue=lerp(float3(.64,.34,.21),float3(.13,.6,.55),id);
      float3 mosaic=lerp(tissue,float3(.91,.79,.57),smoothstep(-.22,.38,cloud.r+cloud.g));
      float3 glint=(.11+.24*crest+.083*grain+.26*glance)*(.52+.48*light)*mosaic;
      rgb+=age*(.24+sun)*(glint+.17*film*film*glance);
      rgb+=age*float3(.88,.76,.52)*(.04+.05*inside)*sun;
      float lightTip=saturate(1-i.c.a);
      float3 tip=lerp(float3(1.21,.30,.065),float3(.14,.9,.85),smoothstep(.17,.44,id));
      rgb+=tip*lightTip*lightTip*(1.7+.38*cloud.r);
    }
    rgb=BasinColumn(rgb,d,p.y);
    rgb=YardLit(rgb);
    #ifdef UNITY_COLORSPACE_GAMMA
    rgb=LinearToGammaSpace(rgb);
    #endif
    return float4(rgb,1);
 }
 ENDCG
 }
 UsePass "Hidden/Nightjar/Solid Depth/SHADOWCASTER"
 }
}
