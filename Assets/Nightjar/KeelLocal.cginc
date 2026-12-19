#ifndef NIGHTJAR_KEEL_LOCAL
#define NIGHTJAR_KEEL_LOCAL
// Keelhouse's six custom receivers use analytic point lights. Recheck the
// Surface trial's scene assumptions before adding light types, LUTs, cookies,
// Light Volumes shadow textures or additive volumes. Unity shadows are separate.
#define VRCLV_DISABLE_SPOT_LIGHTS
#define VRCLV_DISABLE_AREA_LIGHTS
#define VRCLV_DISABLE_POINT_COOKIES
#define VRCLV_DISABLE_LIGHT_LUTS
#define VRCLV_DISABLE_SHADOWS
#define VRCLV_DISABLE_ADDITIVE_VOLUMES
#include "Packages/red.sim.lightvolumes/Shaders/LightVolumes.cginc"

// Keep RED_SIM's cluster projection, attenuation and overdraw accounting.
float3 KeelLocalL0(float3 p,float3 offset,float3 n,float shading){
#if defined(SHADER_API_D3D11) && VRCLV_LIGHTS_SUPPORTED && SHADER_TARGET >= 45 && VRCLV_VERSION == 3
 [branch] if (_UdonLightVolumeEnabled == 0 || _UdonLightVolumeVersion < VRCLV_MIN_SUPPORTED_VERSION) return 0;
 #if VRCLV_CLUSTERING_SUPPORTED
 #if defined(VRCLV_DISABLE_ADDITIVE_VOLUMES)
 // Skip empty words while preserving ascending light IDs. Positions outside
 // the grid use the same conservative range scan as unclustered cameras.
 uint4 words=0u;
 bool loaded=false;
 LV_LoadClusterMask(p,words,loaded);
 [branch] if(loaded){
  uint left=min((uint)_UdonLightVolumeAdditiveMaxOverdraw,min((uint)_UdonPointLightVolumeCount,(uint)VRCLV_MAX_LIGHTS_COUNT));
  uint occupied=(words.x?1u:0u)|(words.y?2u:0u)|(words.z?4u:0u)|(words.w?8u:0u);
  float3 light=0,red=0,green=0,blue=0;
  float3 scaled=n*(shading*.5);
  float ramp=shading>0?.5+.5*saturate(1-shading):-1;
  // Drain one word at a time, preserving the original light order.
  uint bits=words.x;
  uint first=0u;
  occupied &= 14u;
  [loop] while((bits|occupied)!=0u && left>0u){
   [branch] if(bits==0u){
    uint word=firstbitlow(occupied);
    occupied&=occupied-1u;
    bits=LV_ClusterMaskWord(words,word);
    first=word*32u;
   }
   uint pid=first+firstbitlow(bits);
   bits&=bits-1u;
   if(LV_AccumulatePointLightVolumeSH(pid,p,scaled,ramp,light,red,green,blue))--left;
  }
  return light;
 }
 #else
 [branch] if (_UdonClusteringEnabled >= 0.5) return LightVolumeAdditiveSH_L0(p,offset,n,shading);
 #endif
 #endif
 float3 sum=0,u=0,v=0,w=0;
 LV_LightVolumeAdditiveSH(p+offset,sum,u,v,w);
 uint count=min((uint)_UdonPointLightVolumeCount,(uint)VRCLV_MAX_LIGHTS_COUNT);
 uint limit=min((uint)_UdonLightVolumeAdditiveMaxOverdraw,count);
 float3 normal=n*(shading*.5);
 float bias = shading > 0 ? .5 + .5*saturate(1-shading) : -1;
 [loop] for(uint baseID=0;baseID<count && limit>0;baseID+=8){
  // Slightly widen the comparison to keep borderline lights. The package
  // checks the exact range again when accumulating a candidate.
  uint mask=0;
  [unroll] for(uint j=0;j<8;++j){
   uint id=min(baseID+j,(uint)VRCLV_MAX_LIGHTS_COUNT-1u);
   float3 delta=_UdonPointLightVolumePosition[id].xyz-p;
   float r2=_UdonPointLightVolumeCustomID[id].z;
   mask|=(baseID+j<count && dot(delta,delta)<=r2*1.00001+0.0001)?(1u<<j):0u;
  }
  [loop] while(mask!=0u && limit>0){
   uint index=baseID+firstbitlow(mask);
   mask&=mask-1u;
   if(LV_AccumulatePointLightVolumeSH(index,p,normal,bias,sum,u,v,w))--limit;
  }
 }
 return sum;
#else
 return LightVolumeAdditiveSH_L0(p,offset,n,shading);
#endif
}
#endif
