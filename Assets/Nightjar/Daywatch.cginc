#ifndef NIGHTJAR_DAYWATCH_INCLUDED
#define NIGHTJAR_DAYWATCH_INCLUDED
// The Udon globals default to zero in the editor, Trials and other scenes.
float4 _Udon_KeelSun, _Udon_KeelMoon, _Udon_KeelKey;
float4 _Udon_KeelIrradiance, _Udon_KeelWatch;

inline float3 YardBeam(float3 authored)
{
    return lerp(authored, _Udon_KeelKey.xyz, _Udon_KeelKey.w);
}
inline float3 YardAmbient()
{
    return lerp(float3(1,1,1), _Udon_KeelIrradiance.rgb, _Udon_KeelIrradiance.a);
}
inline float3 YardLit(float3 rgb)
{
    return rgb * YardAmbient();
}
// Terms from local lamps stay at their own power through the daylight cycle.
inline float3 YardLocal(float3 rgb)
{
    return rgb / max(YardAmbient(), .035);
}
#endif
