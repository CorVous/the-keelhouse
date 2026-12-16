Shader "Nightjar/Landfall"
{
 Properties
 {
  [NoScaleOffset] _Front ("East squall and high ice", 2D) = "black" {}
  [NoScaleOffset] _Chalk ("Chalk face", 2D) = "white" {}
  _Sunward ("Yard sunlight", Vector) = (.6302226,.5299193,-.5674549,0)
  _Moonward ("Chalk bearing", Vector) = (-.862,.347,.369,0)
  _HalfAngle ("Moon angular radius in degrees", Range(1,12)) = 5.95
 }
 SubShader
 {
  Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
  Cull Off ZWrite Off
  Pass
  {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #pragma multi_compile_instancing
   #include "UnityCG.cginc"
   sampler2D _Front, _Chalk;
   float4 _Sunward,_Moonward;
   float _HalfAngle;
   struct appdata { float4 vertex:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
   struct v2f { float4 vertex:SV_POSITION; float3 dir:TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
   v2f vert(appdata v)
   {
    v2f o;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_INITIALIZE_OUTPUT(v2f, o);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.vertex=UnityObjectToClipPos(v.vertex);
    o.dir=v.vertex.xyz;
    return o;
   }
   half4 frag(v2f i):SV_Target
   {
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 d=normalize(i.dir);
    float3 s=normalize(_Sunward.xyz),m=normalize(_Moonward.xyz);
    float y=saturate(d.y);
    float facing=saturate(dot(d,s));
    float warmth=facing*facing;
    float3 horizon=lerp(float3(.599,.74,.793),float3(1.08,.865,.601),warmth);
    float3 blue=lerp(float3(.024,.071,.202),float3(.136,.353,.61),exp2(-2.95*y));
    float3 sky=lerp(blue,horizon,exp2(-7.9*y));
    float3 glow=float3(1,.759,.453);
    float delta=length(d-s);
    sky+=glow*(.132*pow(facing,7)+.257*pow(facing,48)+.18*exp2(-28*delta));
    float disk=1-smoothstep(.013,.015,delta);
    sky+=glow*(disk*5.3+1.7*exp2(-69*delta));

    // Disc normal and limb use the same sun direction as the yard.
    float3 east=normalize(cross(float3(0,1,0),m));
    float3 north=cross(m,east);
    float2 q=float2(dot(d,east),dot(d,north))/sin(radians(_HalfAngle));
    float rr=dot(q,q);
    float aa=max(.001,fwidth(rr)*.68);
    float face=(1-smoothstep(1-aa,1+aa,rr))*step(0,dot(d,m));
    float3 chalk=tex2D(_Chalk,.5+.5*q).rgb;
    float3 normal=east*q.x+north*q.y-m*sqrt(saturate(1-rr));
    normal=normalize(normal+.47*((chalk.g-.5)*east+(chalk.b-.5)*north));
    float phase=saturate(.052+dot(normal,s));
    float3 stone=chalk.r*(float3(.757,.855,.92)*.074+float3(1.1,1.02,.85)*sqrt(phase));
    sky=lerp(sky,sky*.791+stone*.875*(1-exp2(-6.35*y)),face);

    // Wrap the derivative at the back meridian so mip choice is continuous.
    float2 uv=float2(.5+atan2(d.x,d.z+1e-7)*.159154943,asin(y)*.636619772);
    float2 dx=ddx(uv),dy=ddy(uv);
    dx.x-=round(dx.x);dy.x-=round(dy.x);
    float3 cloud=tex2Dgrad(_Front,uv,dx,dy).rgb;
    float veil=cloud.b*.52*smoothstep(.01,.075,y);
    sky=lerp(sky,float3(.84,.846,.823)+.21*warmth,veil);
    float3 base=lerp(float3(.055,.099,.169),float3(.176,.177,.254),warmth);
    float3 beam=lerp(float3(.936,.868,.736),float3(1.297,.996,.69),warmth);
    float3 mass=base*cloud.r+beam*cloud.g;
    mass+=glow*(.25*pow(facing,18)*cloud.g);
    float haze=.31*exp2(-10*y)+.04;
    mass=lerp(mass,horizon*cloud.r,haze);
    sky=sky*(1-cloud.r)+mass;
    // Use the distant sea colour below the geometric horizon.
    float depth=saturate(-d.y);
    float3 sea=lerp(horizon,float3(.328,.414,.444),smoothstep(0,.071,depth));
    sky=lerp(sky,sea,smoothstep(0,.018,depth));
    #if defined(UNITY_COLORSPACE_GAMMA)
    sky=LinearToGammaSpace(sky);
    #endif
    return half4(sky,1);
   }
   ENDCG
  }
 }
 Fallback Off
}
