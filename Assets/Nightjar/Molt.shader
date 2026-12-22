Shader "Nightjar/Pen Shell" {
Properties{
 _Growth("Plate",2D)="gray"{}
 _Roof("Cast",2D)="black"{}
}
SubShader{
 Tags{"Queue"="Geometry" "RenderType"="Opaque"}
 Pass {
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
  struct IN {float4 p:POSITION; float3 n:NORMAL;float2 uv:TEXCOORD0;float4 c:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
  struct OUT {float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;float4 c:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
  OUT vert(IN v){
    OUT o;UNITY_SETUP_INSTANCE_ID(v);UNITY_INITIALIZE_OUTPUT(OUT,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.p=UnityObjectToClipPos(v.p);o.w=mul(unity_ObjectToWorld,v.p).xyz;
    o.n=UnityObjectToWorldNormal(v.n);o.uv=v.uv;o.c=v.c;return o;
  }
  float4 frag(OUT i,float face:VFACE):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 v=_WorldSpaceCameraPos-i.w;float d=length(v);v/=max(.001,d);
    float3 n=normalize(i.n)*(face>0?1:-1);
    float3 l=YardBeam(normalize(float3(-.42,1,-.295))),h=normalize(v+l);
    float u=i.uv.x,t=i.uv.y,k=i.c.y;
    float4 grain=tex2D(_Growth,i.uv*float2(1.62,1.85)+k)-.5;
    float4 fleck=tex2D(_Growth,i.w.xz*.91+i.w.y*float2(.62,.83))-.5;
    float s=u*6.28318+grain.g*.39;
    float ring=t*69+sin(u*.88+k*8)+grain.a*2.81+grain.r*.89+fleck.g*.39;
    float band=1-saturate(fwidth(ring)*.54);
    float stria=sin(s*5)*saturate(1-fwidth(s)*1.65);
    float rib=cos(s)*saturate(1-fwidth(s)*.27);
    float3 nn=normalize(n+.066*float3(grain.r,stria+band*cos(ring),grain.b));
    float fres=pow(1-saturate(dot(v,nn)),2.3);
    float high=pow(saturate(dot(h,nn)),37);
    float3 film=.5+.5*cos(6.2*dot(v,n)+ring*.22+k*7+float3(.26,2.34,4.61));
    float3 bark=lerp(float3(.192,.066,.099),float3(.545,.179,.066),k);
    bark=lerp(bark,float3(.112,.033,.087),smoothstep(.39,.92,t)*(.37+.29*k));
    float molt=band*smoothstep(.65,1,sin(ring));
    bark*=.92+.29*rib+.12*stria+.66*grain.b+.39*molt+.49*fleck.a;
    float banding=1-smoothstep(.29,.39,abs(t-.62+.061*sin(2*u+k)) * 5);
    bark+=float3(.076,.038,.033)*banding*(.56+.35*stria+fleck.b);
    bark+=float3(.25,.109,.034)*smoothstep(.41,.95,rib)*(.64+grain.g)*(.71+.35*sin(t*18)+fleck.b);
    float3 lining=float3(.63,.448,.29)+.18*film+.052*stria;
    float3 mantle=float3(.931,.357,.044)*(.75+.16*stria+.19*rib+.39*grain.g);
    float pearl=smoothstep(.1,.44,i.c.r);
    float3 base=lerp(lerp(bark,lining,pearl),mantle,smoothstep(.8,.98,i.c.r));
    float2 uv=(i.w.xz+i.w.y*float2(.42,.295)+float2(154,-126))/float2(348,260);
    float top=tex2Dlod(_Roof,float4(uv,0,0)).r*48-4;
    float sun=1-.74*smoothstep(.17,.65,top-i.w.y);
    float3 day=lerp(float3(.114,.199,.23),float3(.49,.549,.64),.5+.5*n.y);
    float warm=saturate(dot(nn,l));
    day+=sun*float3(1.21,1.01,.74)*warm;
    float3 c=base*day*i.c.b;
    c+=sun*(high*(float3(1,.8,.6)+film)*.69+fres*film*.14);
    c+=sun*pow(saturate(dot(-v,l)),3)*float3(.66,.264,.052)*smoothstep(.21,1,t);
    c+=float3(.16,.062,.013)*smoothstep(.85,1,i.c.r);
    c*=lerp(.42,1,smoothstep(-.7,.64,i.w.y+grain.a*.21));
    c=lerp(c,float3(.195,.318,.405),1-exp(-d*.00014));
    c=YardLit(BasinSightline(c,i.w));
    #ifdef UNITY_COLORSPACE_GAMMA
    c=LinearToGammaSpace(c);
    #endif
    return float4(c,1);
  }
  ENDCG
 }
 UsePass "Hidden/Nightjar/Yard Depth/SHADOWCASTER"
}
}
