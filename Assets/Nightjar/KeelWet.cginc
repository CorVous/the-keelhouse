#ifndef NIGHTJAR_WET
#define NIGHTJAR_WET
// Daywatch sends a single linear reflection and window multiplier for
// the neutral materials. A zero global restores the authored edit view.
float4 _Udon_KeelWaterPalette;
float _KeelPalette;
float4 KeelReflectionTint(){
 return (_KeelPalette>0.5 && _Udon_KeelWaterPalette.w>0)
     ? float4(_Udon_KeelWaterPalette.rgb,_ReflTint.a) : _ReflTint;
}
float KeelWindowBrightness(){
 return _SnellsWindowBrightness*((_KeelPalette>0.5 && _Udon_KeelWaterPalette.w>0)
     ? _Udon_KeelWaterPalette.w : 1.0);
}
#define _ReflTint KeelReflectionTint()
#define _SnellsWindowBrightness KeelWindowBrightness()

#if defined(_KEEL_REST)
// Keelhouse water has scrolling normals but no vertex displacement.
// Keep Mochie's full desktop shading, depth, reflections and light volumes.
WaterSurface KeelRestSurface(){
 WaterSurface s=(WaterSurface)0;
 s.tangent=float3(1,0,0);
 s.binormal=float3(0,0,1);
 return s;
}
#define GetWaterSurface(waves,rest,lod,slopes) KeelRestSurface()
#define FilterPixelWaves(waves,dx,dy) 0.0
#define IsFlowOn() false
#define IsRainOn() false
#define IsEmissionOn() false
#define _VertOffsetToggle 0
#define _EmissionToggle 0
#define _SubsurfaceToggle 0
#define _SpecularOcclusionToggle 0
#define _EdgeFadeToggle 0
#define _BaseColorStochasticToggle 0
#if defined(KEEL_SEA)
 #define IsFoamOn() false
#elif defined(KEEL_RUNOFF)
 #define _DepthEffectsToggle 0
#endif
#endif

#if defined(_LIGHTVOLUMES_ON)

// Keelhouse desktop water only. Keep RED_SIM's clustered path and contribution function.
// In the unclustered fallback test eight actual lamp ranges before entering the light loop.
void KeelWetSH(float3 p, out float3 sum,out float3 u,out float3 v,out float3 w,float3 offset){
 sum=0;u=0;v=0;w=0;
#if defined(SHADER_API_D3D11) && VRCLV_LIGHTS_SUPPORTED && SHADER_TARGET >= 45 && VRCLV_VERSION == 3
 [branch] if (_UdonLightVolumeEnabled == 0 || _UdonLightVolumeVersion < VRCLV_MIN_SUPPORTED_VERSION) return;
 #if VRCLV_CLUSTERING_SUPPORTED
 [branch] if (_UdonClusteringEnabled >= 0.5) { LightVolumeAdditiveSH(p,sum,u,v,w,offset); return; }
 #endif

 LV_LightVolumeAdditiveSH(p+offset,sum,u,v,w);
 uint count=min((uint)_UdonPointLightVolumeCount,(uint)VRCLV_MAX_LIGHTS_COUNT);
 uint limit=min((uint)_UdonLightVolumeAdditiveMaxOverdraw,count);
 float3 normal=0;float bias=-1;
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

#else
 LightVolumeAdditiveSH(p,sum,u,v,w,offset);
#endif
}
#define LightVolumeAdditiveSH KeelWetSH
#endif
#endif
