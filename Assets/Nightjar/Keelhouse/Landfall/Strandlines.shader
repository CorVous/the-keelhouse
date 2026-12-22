Shader "Nightjar/Strandlines"
{
 Properties {
  [NoScaleOffset] _Rock ("Exposed stone",2D)="grey"{}
  [NoScaleOffset] _Vein ("Reef veins",2D)="grey"{}
  [NoScaleOffset] _Shelter ("Beach sky visibility",2D)="white"{}
 }
 SubShader {
  Tags {"RenderType"="Opaque" "Queue"="Geometry"}
  Pass {
   CGPROGRAM
   #pragma target 4.0
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_instancing
   #include "UnityCG.cginc"
   #include "Assets/Nightjar/Daywatch.cginc"
   #include "Assets/Nightjar/BasinAir.cginc"
   sampler2D _Rock,_Vein,_Shelter;
   struct Input {float4 p:POSITION;float3 n:NORMAL;float4 data:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID};
   struct V {float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float4 data:TEXCOORD2; UNITY_VERTEX_OUTPUT_STEREO};
   V vert(Input a) {
    UNITY_SETUP_INSTANCE_ID(a);V o;UNITY_INITIALIZE_OUTPUT(V,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.clip=UnityObjectToClipPos(a.p);o.p=mul(unity_ObjectToWorld,a.p).xyz;
    o.n=UnityObjectToWorldNormal(a.n);o.data=a.data;return o;
   }
   float2 field(float3 p,float3 a) {
    float2 st=tex2D(_Rock,p.zy).rg*a.x+tex2D(_Rock,p.xz).rg*a.y+tex2D(_Rock,p.xy).rg*a.z;
    return st;
   }
   half4 frag(V i):SV_Target {
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 p=i.p;float3 ray=p-_WorldSpaceCameraPos;float dist=max(.01,length(ray));ray/=dist;
    float3 facet=normalize(cross(ddy(p),ddx(p)));
    float3 interpolated=normalize(i.n);
    facet*=sign(dot(facet,interpolated));
    float3 n=normalize(lerp(interpolated,facet,.39));
    float3 a=n*n;a*=a;a/=max(.001,a.x+a.y+a.z);
    float kind=i.data.x;
    float rib=1-step(.49,abs(kind-2));
    float east=step(.5,kind);
    float sand=step(2.5,kind);
    float2 rock=field(p*.0038,a);
    float2 grain=field(p*.117,a);
    float fracture=tex2D(_Vein,float2((p.x+.63*p.z)*.009,p.y*.0023)).r;
    float crack=tex2D(_Vein,float2((p.x-.73*p.z)*.062,p.y*.019)).r;
    float2 debris=field(p*.019+float3(rock.g,0,rock.r)*.07,a);
    float veins=tex2D(_Vein,float2(.0015*(p.z-.4*p.x),.004*p.y)).g;
    float fleck=saturate(rock.g*1.3+grain.g*.53+debris.r*.89-.27);
    float faceLight=lerp(.26,1,i.data.z);
    float3 sun=YardBeam(normalize(float3(.63022,.52992,-.56745)));
    float crevice=saturate(.65+fracture*1.5-crack*.45);
    float height=p.y+.139*p.x-.081*p.z+32*rock.g+11*debris.r+2.8*grain.g+40*sin(.0008*p.x+.003*p.z)+11*cos(.006*p.x-.004*p.y);
    float rind=sin(.006*p.y+.009*p.z)*.33+rock.r+.76*veins;
    float seam=abs(frac(height/87)-.5);
    float band=1-smoothstep(.015,.09+fwidth(height)*.01,seam);
    float calcium=(1-smoothstep(.48,.66,n.y))*(.086+.43*east)*smoothstep(.3,.79,rind);
    float3 basalt=lerp(float3(.061,.064,.069),float3(.325,.203,.129),east*.59+.41*rock.r);
    basalt*=.46+1.03*fleck+.25*sin(.134*height)*rock.g;
    float3 reef=lerp(float3(.464,.33,.214),float3(.86,.738,.496),saturate(fleck));
    float3 stone=lerp(basalt,reef,calcium*band*.61);
    float greens=smoothstep(.31,.68,n.y+.85*rock.r+.31*debris.g-.26)*smoothstep(5,39,p.y+25*rock.g);
    float3 turf=lerp(float3(.035,.091,.065),float3(.438,.402,.118),saturate(fleck*.84));
    stone=lerp(stone,turf,greens);
    float snow=smoothstep(1180,1510,p.y+310*rock.g-100*fracture+210*(n.y-.62));
    stone=lerp(stone,float3(.77,.824,.84),snow*smoothstep(.24,.68,n.y));
    float3 lining=lerp(float3(.185,.119,.154),float3(.914,.823,.602),saturate(.15+fleck*.91+.18*sin(.09*height)+.06*sin(.3*height)));
    float glint=pow(1-saturate(dot(n,-ray)),3);
    lining+=float3(.109,.075,.066);
    lining*=lerp(float3(.5,.68,.8),float3(1.22,1.11,.86),smoothstep(.52,.88,i.data.y));
    lining+=glint*float3(.03,.145,.19);
    lining=lerp(lining,turf,greens*smoothstep(.41,.74,rind)*.84);
    stone=lerp(stone,lining,rib);
    stone=lerp(stone,lerp(float3(.157,.163,.131),reef,.48+grain.g*.27),sand);
    float scaleLip=step(3.5,kind);
    float3 flakes=lerp(float3(.064,.086,.093),float3(.82,.654,.387),smoothstep(.8,.92,i.data.y)*(.7+.3*grain.r));
    flakes=lerp(flakes,lerp(float3(.113,.062,.069),float3(.306,.147,.048),grain.r),step(4.5,kind));
    stone=lerp(stone,flakes,scaleLip);
    stone*=lerp(.34,1,smoothstep(-.8,3.6,p.y-1.1*grain.g));
    float2 swash=tex2D(_Vein,p.xz*.057+.065*debris).rg;
    float2 grit=tex2D(_Rock,p.xz*.82+.1*swash).rg;
    float wash=.5+.5*sin(.68*p.x+.93*p.z+swash.r*4+rock.r*7);
    float sandLight=.71+debris.r*.25+swash.g*.17+grit.g*.42+wash*.05;
    float3 flotsam=lerp(float3(.094,.051,.034),float3(.64,.29,.066),saturate((i.data.y-.38)*2));
    stone=lerp(stone,flotsam,step(5.5,kind));
    stone*=lerp(crevice,sandLight,saturate(sand+n.y*n.y))*i.data.y;
    float sky=n.y*.5+.5;
    float3 light=lerp(float3(.128,.186,.24),float3(.49,.609,.71),sky)*faceLight+float3(1.57,1.24,.84)*saturate(dot(sun,n))*lerp(faceLight,i.data.w,smoothstep(.54,.98,dot(sun,normalize(float3(.63,.53,-.567)))));
    float3 col=stone*light;
    // Local sky visibility under the stranded shell and its scattered plates.
    float2 island=(p.xz-float2(1200,4448))/float2(512,256);
    if(all(abs(island-.5)<.5)&&p.y<14){
     float cover=1-tex2Dlod(_Shelter,float4(island,0,max(0,log2(max(1,dist*.012))))).r;
     col*=1-cover*float3(.82,.73,.61)*saturate((14-p.y)*.25);
    }
    col=lerp(col,float3(.025,.113,.125),.77*saturate((-p.y-.6)/5));
    float warm=pow(saturate(dot(ray,sun)),4);
    float3 air=lerp(float3(.29,.467,.608),float3(.704,.597,.478),warm);
    float low=exp(-max(0,p.y)*.0064);
    float overhead=smoothstep(.02,.41,-ray.y);
    float wet=BasinWetPath(dist,p.y);
    float fog=1-exp(-(dist-wet)*(.000075+.000051*low)*(1-.51*overhead));
    air=lerp(air,float3(.096,.209,.252),overhead*low*.91);
    float hiss=1-smoothstep(.32,1.57+min(.006*dist,5),abs(p.y+.47-2*debris.g));
    col+=float3(.154,.254,.26)*hiss*(1-scaleLip)*(.55+grain.r)*(.4+.6*faceLight);
    col=YardLit(BasinWaterLight(lerp(col,air,fog),wet,p.y));
    #ifdef UNITY_COLORSPACE_GAMMA
     col=LinearToGammaSpace(col);
    #endif
    return half4(col,1);
   }
   ENDCG
  }
 UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
 Fallback Off
}
