#ifndef NIGHTJAR_BASIN_AIR_INCLUDED
#define NIGHTJAR_BASIN_AIR_INCLUDED
// The shell, its living growth, suspension and distant structure share one
// optical depth. Keep local lighting and enclosed mist upstream of this pass.
float3 BasinAir(float3 radiance, float metres)
{
    float high = smoothstep(210.0, 2000.0, _WorldSpaceCameraPos.y);
    float density = lerp(0.000115, 0.000029, high);
    return lerp(radiance, float3(.40, .57, .67), 1.0 - exp(-metres * density));
}
#endif
