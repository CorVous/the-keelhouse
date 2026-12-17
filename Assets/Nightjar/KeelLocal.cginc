#ifndef NIGHTJAR_KEEL_LOCAL
#define NIGHTJAR_KEEL_LOCAL
#include "Packages/red.sim.lightvolumes/Shaders/LightVolumes.cginc"

// Nightjar custom surfaces only. Keep RED_SIM's clustered path and contribution function.
// In the unclustered fallback test eight actual lamp ranges before entering the light loop.
float3 KeelLocalL0(float3 p,float3 offset,float3 n,float shading){
#if defined(SHADER_API_D3D11) && VRCLV_LIGHTS_SUPPORTED && SHADER_TARGET >= 45 && VRCLV_VERSION == 3
 [branch] if (_UdonLightVolumeEnabled == 0 || _UdonLightVolumeVersion < VRCLV_MIN_SUPPORTED_VERSION) return 0;
 #if VRCLV_CLUSTERING_SUPPORTED
 [branch] if (_UdonClusteringEnabled >= 0.5) return LightVolumeAdditiveSH_L0(p,offset,n,shading);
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
