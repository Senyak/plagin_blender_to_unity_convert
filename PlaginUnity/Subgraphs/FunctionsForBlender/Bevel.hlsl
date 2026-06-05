#ifndef BLENDER_BEVEL_INCLUDED
#define BLENDER_BEVEL_INCLUDED

void Blender_Bevel_float(float Radius, float3 Normal, float3 NormalDef, float3 PositionWS, out float3 OutNormal)
{
    OutNormal = Normal;
    if (Radius <= 0.001) return;

    float lenSq = dot(Normal, Normal);
    float useDef = lenSq < 0.0001 ? 1.0 : 0.0;
    float3 N = lerp(Normal, NormalDef, useDef);
    N = normalize(N);

    float3 dx = ddx(PositionWS);
    float3 dy = ddy(PositionWS);
    float3 geoNormal = normalize(cross(dx, dy));

    float diff = 1.0 - saturate(dot(N, geoNormal));
    
    float edgeMask = smoothstep(0.0, 0.4, diff);
    float strength = saturate(edgeMask * Radius * 15.0); 

    OutNormal = normalize(lerp(N, geoNormal, strength));
}

#endif // BLENDER_BEVEL_INCLUDED