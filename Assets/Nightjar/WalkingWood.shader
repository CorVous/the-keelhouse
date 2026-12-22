Shader "Nightjar/Walking Wood" {
 Properties{
 [NoScaleOffset] _VaultSkin("Lime and shell",2D)="white"{}
 [NoScaleOffset] _PaintSkin("Marine paint",2D)="white"{}
 [NoScaleOffset] _GripSkin("Polished bronze",2D)="white"{}
 [NoScaleOffset] _SaltSkin("Salt bloom",2D)="black"{}
 _FinishKind("Structure",Float)=0
 _NewSkins("Pigment set",Float)=0
  _MainTex("Surface",2D)="white"{}
  _Boughs("Sun through the canopy",2D)="black"{}
  _Wood("Scale Gain Lustre Kind",Vector)=(1,1,0,0)
 }
 SubShader{
  Tags{"RenderType"="Opaque" "Queue"="Geometry"}
  Pass{
   Tags{"LightMode"="ForwardBase"}
   Cull Off
   CGPROGRAM
   #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   #include "Assets/Nightjar/BasinAir.cginc"
   #include "Assets/Nightjar/KeelSurface.cginc"
   #include "Packages/red.sim.lightvolumes/Shaders/LightVolumes.cginc"
   #include "DeckGrain.cginc"
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 4.5
   #pragma multi_compile_instancing
   sampler2D _MainTex,_Boughs;
   float4 _Wood;
   struct A{float4 v:POSITION;float3 n:NORMAL;half4 c:COLOR;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
   struct B{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;half4 c:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
   B vert(A a){
    UNITY_SETUP_INSTANCE_ID(a);B b;UNITY_INITIALIZE_OUTPUT(B,b);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(b);
    b.clip=UnityObjectToClipPos(a.v);b.p=mul(unity_ObjectToWorld,a.v).xyz;b.n=UnityObjectToWorldNormal(a.n);b.c=a.c;b.uv=a.uv;
    #ifndef UNITY_COLORSPACE_GAMMA
    b.c.rgb=GammaToLinearSpace(b.c.rgb);
    #endif
    return b;
   }
   float Cast(float2 uv,float y){
    float top=tex2Dlod(_Boughs,float4(uv,0,0)).r*32-4;
    return 1-smoothstep(.053,.19,top-y);
   }
   float Shade(float3 p){
    float2 uv=(p.xz-p.y*float2(-.67,.39)+float2(32,55))/float2(72,104);
    if(any(uv<0)||any(uv>1.)||p.y< -3.)return 1;
    float2 px=float2(2048,3072),q=uv*px-.5,st=frac(q),b=(floor(q)+.5)/px,d=1./px;
    return lerp(lerp(Cast(b,p.y),Cast(b+float2(d.x,0),p.y),st.x),
                lerp(Cast(b+float2(0,d.y),p.y),Cast(b+d,p.y),st.x),st.y);
   }
   half4 frag(B i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 p=i.p-float3(774,0,-550),ray=_WorldSpaceCameraPos-i.p;
    float dist=length(ray);float3 v=ray/max(.00001,dist);
    float3 n=normalize(i.n);if(dot(v,n)<0)n=-n;
    float3 l=YardBeam(normalize(float3(-.67,1,.39))),h=normalize(v+l);
    float3 a=abs(n);float2 uv=(a.y>max(a.x,a.z)?p.xz:a.x>a.z?p.zy:p.xy)/_Wood.x;
    float kind=_Wood.w;
    if(kind==1)uv=float2(i.uv.y,i.uv.x*.76);
    if(kind==7)uv=i.uv;
    float3 pig=tex2D(_MainTex,uv).rgb;
    float g=clamp(dot(pig,float3(.31,.58,.11))*_Wood.y,.14,2.15);
    float3 c=i.c.rgb*lerp(1.,g,.73);
    float nl=dot(n,l),light=Shade(p);
    float rim=pow(1-saturate(dot(n,v)),4);
    float3 sky=reflect(-v,n);
    float3 amb=lerp(float3(.185,.224,.19),float3(.265,.418,.54),.54+.46*n.y);
    float3 beam=float3(3.24,2.56,1.53)*light;
    float3 spec=0;
    float wet=1-smoothstep(.02,.74,p.y+.193*g+.077*sin(p.z*8.3));
    if(kind==1){
     float angle=i.uv.y*6.2831853;
     float groove=.54+.225*sin(angle*17+.41*sin(i.uv.x*3.2))+.19*cos(angle*7+sin(i.uv.x*6.2));
     float grit=.5+.5*sin(angle*63+sin(angle*11)+g*7+i.uv.x*3);
     float moss=smoothstep(.54,.76,groove+.24*g-.21*i.uv.x)*.65;
     c=pig*(.61+1.82*i.c.r)*lerp(.65,1.19,groove+.14*grit);
     c=lerp(c,float3(.142,.202,.062),moss*.64);
     c=lerp(c,float3(.107,.068,.032),.68*wet);
     spec+=float3(.34,.6,.58)*wet*(.12+.22*rim+.19*pow(saturate(sky.y),3));
    }
    if(kind==2){
     float2 q=i.uv;
     float r=q.y-.21*abs(q.x);
     float detail=1-smoothstep(.015,.21,max(fwidth(q.x),fwidth(q.y)));
     c*=.69+.45*q.y+.169*detail*pow(saturate(cos(r*62)),9);
     c+=float3(.13,.12,.022)*(1-smoothstep(.014,.057,abs(q.x)))*detail;
     spec+=c*float3(1.56,1.25,.23)*saturate(-nl+.24)*(.28+1.45*light);
     spec+=float3(.38,.33,.15)*rim*light;
    }
    if(kind==3){
     float seams=p.y*17+1.41*sin(p.z*2.36+p.x*.47)+sin(p.x*3.3)*1.11+g;
     float stain=smoothstep(.3,.86,sin(p.z*3+p.x*4)*.27+.34*g+.31*cos(seams*.421));
     c=lerp(c,float3(.381,.152,.066),.44*stain);
     c*=1.-.23*pow(saturate(cos(seams*3.36)),6);
     c=lerp(c,float3(.075,.105,.059)*g,.92*wet);
     float3 pearl=.5+.49*cos(16*dot(n,v)+seams*.4+float3(.6,2.7,4.6));
     spec+=pearl*(.18+.26*rim)*saturate(n.y+.21);
    }
    if(kind==4){
     if(_FinishKind>.5&&dist<218)c*=KeelFinish(i.p,n,i.c.rgb,dist,v);
     float roll=pow(saturate(.5+.5*cos(sky.x*6+sky.y*4)),5);
     c=lerp(c,float3(.38,.14,.055),smoothstep(1.21,1.89,g)*.71);
     spec+=c*(.12+.52*roll)+float3(.11,.16,.182)*roll*saturate(sky.y+.48);
    }
    if(kind==5){
     c=i.c.rgb*DeckGrain(_MainTex,float4(i.uv,2.84,42))*_Wood.y;
     c*=.89+.11*saturate(2.84-abs(i.uv.x-1.42)*1.96);
    }
    if(kind==7){
     float border=min(i.uv.x,.98-i.uv.x);
     float selvedge=(1-smoothstep(.008,.016,border))*.24;
     c=pig*float3(1.25,1.04,.81)*(1-selvedge);
     spec+=.032*saturate(n.y+.6);
    }
    if(kind==6){
     float fleck=sin(p.y*401+p.z*18)*.1;
     c*=.98+fleck*(1-smoothstep(3.,14.,dist));
    }
    float glint=pow(saturate(dot(n,h)),kind==2?42:63);
    float3 bounce=float3(.04,.21,.2)*saturate(1.-p.y*.21)*(.75-.51*n.y);
    float3 col=c*(amb+bounce+beam*saturate(nl))+spec+_Wood.z*(rim*float3(.32,.52,.54)+beam*glint);
    if(dist<42)col+=YardLocal(min(1.4,LightVolumeAdditiveSH_L0(i.p,n*.019,n,2))*(c+.062)*saturate(1-dist/42));
    col=col/(1+.58*col);
    col=lerp(col,float3(.267,.457,.488),1-exp(-dist*.00161));
    col=YardLit(BasinSightline(col,i.p));
    #ifdef UNITY_COLORSPACE_GAMMA
    col=LinearToGammaSpace(col);
    #endif
    return half4(col,1);
   }
   ENDCG
  }
 UsePass "Hidden/Nightjar/Yard Depth/SHADOWCASTER"
 }
 FallBack Off
}
