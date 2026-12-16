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
// Segment of the sightline below the tide plane, excluding dry wells and tube.
float BasinWetPath(float metres, float elevation)
{
    float3 camera = _WorldSpaceCameraPos;
    float wet = -.608 - camera.y;
    if (wet <= 0.) return 0.;
    float2 xz=camera.xz;
    if (all(abs(xz-float2(530,3230))<float2(82,72)) ||
        all(abs(xz-float2(1556.587,2846))<float2(63,83)) ||
        (all(abs(xz-float2(222,373))<=float2(3.28,148)) &&
         abs(camera.y+10.08-max(0.,max((274.-camera.z)*(11.5/44.),(camera.z-470.)*(14./58.))))<2.47) ||
        all(abs(xz-float2(-194,-304))<float2(69,74)))
        return 0.;
    float below = -.608-elevation;
    return metres*smoothstep(0.,.12,wet)*wet/max(wet,wet-below);
}
float3 BasinWaterLight(float3 radiance, float path, float elevation)
{
    if (path <= 0.) return radiance;
    float below = -.608-elevation;
    float sun = exp2(-.071*max(0,below));
    float3 veil = lerp(float3(.008,.046,.054),float3(.022,.147,.16),sun);
    float3 transmission = exp2(-path*float3(.048,.025,.021));
    return lerp(veil,radiance,transmission);
}
float3 BasinColumn(float3 radiance, float metres, float elevation)
{
    float path = BasinWetPath(metres,elevation);
    return BasinWaterLight(BasinAir(radiance,metres-path),path,elevation);
}
#endif
