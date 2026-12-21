Shader "Nightjar/Landfall"
{
 Properties
 {
  [NoScaleOffset] _Front ("East squall and high ice", 2D) = "black" {}
  [NoScaleOffset] _Chalk ("Chalk face", 2D) = "white" {}
  [NoScaleOffset] _Hours ("Dawn, dusk, lunar scattering", 2D) = "black" {}
  [NoScaleOffset] _Stars ("Sidereal field", 2D) = "black" {}
  [NoScaleOffset] _Companions ("Oxide and ice", 2D) = "grey" {}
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
   #include "Assets/Nightjar/Daywatch.cginc"
   #include "Assets/Nightjar/BasinAir.cginc"
   sampler2D _Front, _Chalk, _Hours, _Stars, _Companions;
   float4 _Udon_KeelRust,_Udon_KeelIce;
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
   // Inverse orthographic view of a stereographic relief chart. The chart
   // preserves local angles on the sphere, so a small circular crater on
   // the surface has projected radial/tangential ratio z at the limb.
   float2 MoonChart(float2 disk,float r2,out float z)
   {
    z=sqrt(saturate(1-r2));
    return disk/(1+z);
   }
   float3 MoonRelief(float2 disk,float z,float3 m,float3 east,float3 north,float2 slope)
   {
    float3 radial=east*disk.x+north*disk.y;
    float3 bump=east*slope.x+north*slope.y;
    // Carry both tangent axes onto the hemisphere, including the component
    // towards the horizon. No angular seam or singularity at the centre.
    bump+=(m-radial/(1+z))*dot(slope,disk);
    return normalize(radial-m*z+bump);
   }
   float MoonLight(float light)
   {
    // The square root has infinite slope at first light. Bound that
    // amplification on fine crater rims in the last few degrees of shadow.
    float a=saturate(light);
    return a*rsqrt(max(.0324,a));
   }
   // The distant companion is drawn first. The main moon can cover either.
   float3 Companion(float3 sky,float3 airSky,float3 d,float3 s,float3 m,float angularSin,float ice,float day)
   {
    float3 tangent=cross(float3(0,1,0),m);
    float3 east=tangent*rsqrt(max(1e-9,dot(tangent,tangent)));
    float3 north=cross(m,east);
    float2 uv=float2(dot(d,east),dot(d,north))/angularSin;
    float r2=dot(uv,uv);
    float aa=max(fwidth(r2)*.63,.001);
    float cover=(1-smoothstep(1-aa,1+aa,r2))*step(0,dot(d,m))*smoothstep(-.005,.016,d.y);
    float z;
    float2 chart=MoonChart(uv,r2,z);
    // A grazing pixel can span a large part of the chart. Keep both
    // trilinear levels inside this half of the 1024x512 atlas (mip <= 4).
    // Reserve 19.8 texels at each atlas seam for oblique samples.
    // Only the very outer horizontal limb reaches this guard.
    float2 at=float2(.25+.5*ice,.5)+clamp(chart,float2(-.953125,-1),float2(.953125,1))*float2(.242,.484);
    float2 limit=float2(.010,.020);
    float3 detail=tex2Dgrad(_Companions,at,clamp(ddx(at),-limit,limit),clamp(ddy(at),-limit,limit)).rgb;
    float3 normal=MoonRelief(uv,z,m,east,north,.5*(detail.gb-.5));
    float phase=MoonLight(.026+dot(normal,s));
    float3 oxide=lerp(float3(.36,.086,.047),float3(1.46,.705,.343),detail.r)*(.35+.97*detail.r);
    float3 frost=lerp(float3(.025,.145,.323),float3(.898,1.66,1.96),detail.r*detail.r);
    float3 body=lerp(oxide,frost,ice)*(.048+phase)*lerp(1,.76,day);
    float air=1-exp2(-7.2*saturate(d.y));
    return lerp(sky,airSky*lerp(.09,.766,day)+body*air,cover);
   }
   half4 frag(v2f i):SV_Target
   {
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 d=normalize(i.dir);
    float active=_Udon_KeelSun.w;
    float3 s=lerp(normalize(_Sunward.xyz),_Udon_KeelSun.xyz,active);
    float3 m=lerp(normalize(_Moonward.xyz),_Udon_KeelMoon.xyz,active);
    float day=lerp(1,_Udon_KeelWatch.x,active);
    float night=_Udon_KeelWatch.y;
    float rose=_Udon_KeelWatch.z;
    float phaseTurn=_Udon_KeelWatch.w;
    float y=saturate(d.y);
    float facing=saturate(dot(d,s));
    float warmth=facing*facing;
    float3 horizon=lerp(float3(.599,.74,.793),float3(1.08,.865,.601),warmth);
    float3 blue=lerp(float3(.024,.071,.202),float3(.136,.353,.61),exp2(-2.95*y));
    float3 sky=lerp(blue,horizon,exp2(-7.9*y));
    float edge=exp2(-7.8*y);
    float sunset=pow(facing,5);
    float3 band=lerp(float3(.196,.09,.151),float3(1.76,.365,.069),sunset)*edge;
    float3 lilac=lerp(float3(.118,.105,.246),float3(.505,.152,.101),sunset)*exp2(-3.3*y);
    float3 twilight=lerp(float3(.046,.073,.17)+lilac,float3(.014,.04,.111),night)+band*rose;
    float3 midnight=lerp(float3(.0028,.006,.023),float3(.041,.073,.118),edge);
    float moonMask=saturate(dot(d,m));
    midnight+=float3(.051,.086,.142)*pow(moonMask,32);
    sky=lerp(lerp(twilight,midnight,night),sky,day);
    sky+=rose*(band+float3(.4,.091,.039)*pow(facing,10));
    float3 pole=normalize(float3(-.302268,.9135455,.272164));
    float sa,ca;
    sincos(phaseTurn*6.2831853,sa,ca);
    float3 spin=d*ca-cross(pole,d)*sa+pole*dot(d,pole)*(1-ca);
    float2 starUv=float2(.5+atan2(spin.x,spin.z+1e-7)*.159154943,.5+asin(clamp(spin.y,-1,1))*.318309886);
    float2 sx=ddx(starUv),sy=ddy(starUv);
    sx.x-=round(sx.x);sy.x-=round(sy.x);
    float3 stars=tex2Dgrad(_Stars,starUv,sx,sy).rgb;
    float3 dust=lerp(float3(.044,.108,.18),float3(.209,.094,.133),stars.b)*stars.g;
    float3 starlight=night*(1-pow(moonMask,19))*smoothstep(.035,.345,y)*(dust+stars.r*stars.r*3.8);
    horizon=lerp(lerp(float3(.186,.163,.33)+band*rose,float3(.041,.073,.118),night),horizon,day);
    float3 glow=float3(1,.759,.453);
    float delta=length(d-s);
    float warmthFade=smoothstep(-.125,.098,s.y);
    glow=lerp(float3(1,.275,.057),glow,smoothstep(.006,.38,s.y));
    sky+=glow*warmthFade*(.132*pow(facing,7)+.257*pow(facing,48)+.18*exp2(-28*delta));
    float disk=1-smoothstep(.013,.015,delta);
    sky+=glow*(disk*5.3*smoothstep(-.012,.008,d.y)+1.7*exp2(-69*delta)*warmthFade);

    float3 rust=lerp(normalize(float3(-.920,.184,.247)),_Udon_KeelRust.xyz,_Udon_KeelRust.w);
    float3 ice=lerp(normalize(float3(-.739,.481,.547)),_Udon_KeelIce.xyz,_Udon_KeelIce.w);
    float3 airSky=sky;
    sky=Companion(sky+starlight,airSky,d,s,ice,.02618,1,day);
    sky=Companion(sky,airSky,d,s,rust,.04972,0,day);

    // Disc normal and limb use the same sun direction as the yard.
    float3 east=normalize(cross(float3(0,1,0),m));
    float3 north=cross(m,east);
    float2 q=float2(dot(d,east),dot(d,north))/sin(radians(_HalfAngle));
    float rr=dot(q,q);
    float aa=max(.001,fwidth(rr)*.68);
    float face=(1-smoothstep(1-aa,1+aa,rr))*step(0,dot(d,m));
    float z;
    float3 chalk=tex2D(_Chalk,.5+.486*MoonChart(q,rr,z)).rgb;
    float3 normal=MoonRelief(q,z,m,east,north,.47*(chalk.gb-.5));
    float phase=MoonLight(.052+dot(normal,s));
    float3 stone=chalk.r*(float3(.757,.855,.92)*.074+float3(1.1,1.02,.85)*phase);
    sky=lerp(sky,airSky*lerp(.13,.791,day)+stone*lerp(1.26,.875,day)*(1-exp2(-6.35*y)),face);

    // Wrap the derivative at the back meridian so mip choice is continuous.
    float2 uv=float2(.5+atan2(d.x,d.z+1e-7)*.159154943,asin(y)*.636619772);
    float2 dx=ddx(uv),dy=ddy(uv);
    dx.x-=round(dx.x);dy.x-=round(dy.x);
    float3 cloud=tex2Dgrad(_Front,uv,dx,dy).rgb;
    float3 times=tex2Dgrad(_Hours,uv,dx,dy).rgb;
    float edgeLight=lerp(times.r,times.g,smoothstep(.455,.545,1-phaseTurn));
    float lit=lerp(edgeLight,cloud.g,smoothstep(.016,.53,s.y));
    cloud.g=lerp(lit,times.b,smoothstep(.03,.92,night));
    float veil=cloud.b*.52*smoothstep(.01,.075,y);
    float3 silk=lerp(float3(.065,.109,.182),float3(.84,.846,.823)+.21*warmth,day);
    silk+=rose*float3(.74,.208,.084);
    sky=lerp(sky,silk,veil);
    float3 base=lerp(float3(.055,.099,.169),float3(.176,.177,.254),warmth);
    float3 beam=lerp(float3(.936,.868,.736),float3(1.297,.996,.69),warmth);
    base=lerp(lerp(float3(.052,.032,.071),float3(.009,.016,.036),night),base,day);
    beam=lerp(lerp(float3(.272,.153,.236),float3(.086,.141,.217),night),beam,day);
    beam+=rose*float3(.9,.213,.047)*(.48+sunset);
    float3 mass=base*cloud.r+beam*cloud.g;
    mass+=glow*warmthFade*(.25*pow(facing,18)*cloud.g);
    float haze=.31*exp2(-10*y)+.04;
    mass=lerp(mass,horizon*cloud.r,haze);
    sky=sky*(1-cloud.r)+mass;
    // Use the distant sea colour below the geometric horizon.
    float depth=saturate(-d.y);
    float3 sea=lerp(horizon,float3(.328,.414,.444)*YardAmbient(),smoothstep(0,.071,depth));
    sky=lerp(sky,sea,smoothstep(0,.018,depth));
    // A submerged ray that misses the shelf still crosses the water column.
    // The sky is already clock-lit, so only the in-scattered light needs the tint.
    if (_WorldSpaceCameraPos.y < -.608) {
     float elevation=_WorldSpaceCameraPos.y+46000.*d.y;
     float wet=BasinWetPath(46000.,elevation);
     sky=YardLit(BasinWaterLight(YardLocal(sky),wet,elevation));
    }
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
