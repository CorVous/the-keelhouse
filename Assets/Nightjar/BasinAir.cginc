#ifndef NIGHTJAR_BASIN_AIR_INCLUDED
#define NIGHTJAR_BASIN_AIR_INCLUDED
#include "Assets/Nightjar/Daywatch.cginc"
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
    [branch] if (wet <= 0.) return 0.;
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
// Use the same sky and moving key as Daywatch, including the moon handover.
// Light is reduced by the projected surface area and grazing Fresnel reflection.
// The fallback is the daylight reference when the clock has not run yet.
float4 _UdonMochieSkyLight;
float3 BasinSurfaceLight()
{
    float altitude = _Udon_KeelSun.y;
    float moon = 1. - smoothstep(-.115, .006, altitude);
    float3 key = lerp(float3(1.,.86,.69), float3(1.,.52,.27), _Udon_KeelWatch.z);
    key = lerp(key, float3(.56,.748,1.), moon);
    float power = 1.26 * lerp(.028, 1., smoothstep(-.042,.402,altitude)) + .165 * moon;
    float cosine = saturate(_Udon_KeelKey.y);
    float grazing = 1. - cosine;
    float square = grazing * grazing;
    float projected = .98 * cosine * (1. - square * square * grazing);
    float3 light = _UdonMochieSkyLight.rgb + GammaToLinearSpace(key) * (power * projected);
    float3 tint = float3(.01165,.14345,.18448); // Open roadstead depth tint, linear.
    return lerp(float3(.0121,.144,.175), light*tint, _Udon_KeelSun.w);
}
float3 BasinWaterLight(float3 radiance, float path, float elevation)
{
    [branch] if (path <= 0.) return radiance;
    // Scattered light is weighted towards the eye as the ray gets longer.
    // Limit the sampled depth to the first optical length along the wet segment.
    float eyeDepth = max(0., -.608 - _WorldSpaceCameraPos.y);
    float endDepth = max(0., -.608 - elevation);
    float meanDepth = lerp(eyeDepth, endDepth, min(.5, 29. / max(path, .001)));
    float sun = exp2(-.071*meanDepth);
    float3 veil = lerp(float3(.008,.046,.054),float3(.022,.147,.16),sun);
    // A long, grazing path sees the same diffuse light as the water's underside.
    float rise = (eyeDepth - endDepth) / max(.001, path);
    float surface = smoothstep(-.38, 0., rise) * smoothstep(45., 310., path);
    float3 mirror = BasinSurfaceLight();
    veil = lerp(veil, YardLocal(mirror), surface);
    float3 transmission = exp2(-path*float3(.048,.025,.021));
    return lerp(veil,radiance,transmission);
}
// The seabed already has a depth treatment when seen through the surface.
// Preserve that look in air, including the dry section of the pressure gallery.
float3 BasinBedLight(float3 rgb, float range, float elevation, float glow, float3 extinction)
{
    float wet = BasinWetPath(range,elevation);
    float3 tint = lerp(float3(.008,.046,.054),float3(.022,.147,.16),glow);
    float3 bed = lerp(tint, rgb, exp2(-range*extinction));
    if (wet > 0.)
        bed = lerp(bed, BasinWaterLight(rgb, range, elevation), saturate(wet/max(range,.001)));
    return bed;
}
// Docks, reef and stone already supply their own air lighting. Apply the
// water segment last, in linear space and before the shared day/night scale.
float3 BasinSightline(float3 radiance, float3 world)
{
    [branch] if (_WorldSpaceCameraPos.y >= -.608) return radiance;
    float path = BasinWetPath(length(world - _WorldSpaceCameraPos), world.y);
    return BasinWaterLight(radiance, path, world.y);
}
float3 BasinColumn(float3 radiance, float metres, float elevation)
{
    float path = BasinWetPath(metres,elevation);
    return BasinWaterLight(BasinAir(radiance,metres-path),path,elevation);
}
#endif
