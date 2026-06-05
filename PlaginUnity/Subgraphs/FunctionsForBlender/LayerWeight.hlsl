#ifndef BLENDER_LAYERWEIGHT_INCLUDED
#define BLENDER_LAYERWEIGHT_INCLUDED
float FresnelDielectricCos(float cosi, float eta)
{
    float c = abs(cosi);
    float g = eta * eta - 1.0 + c * c;
    if (g > 0.0)
    {
        g = sqrt(g);
        float A = (g - c) / (g + c);
        float B = (c * (g + c) - 1.0) / (c * (g - c) + 1.0);
        return 0.5 * A * A * (1.0 + B * B);
    }
    else
    {
        return 1.0; // Total internal reflection
    }
}

void Blender_LayerWeight_float(
    float  Blend,        // как в Blender
    float3 Normal,       // пользовательский Normal (может быть (0,0,0), если “пустой”)
    float3 NormalDef,    // нормаль по умолчанию (из Normal Vector)
    float3 ViewDir,      // направление от поверхности к камере
    out float Fresnel,
    out float Facing)
{
    // 1) Выбор нормали: если Normal ~ 0, используем NormalDef
    float lenSq = dot(Normal, Normal);
    float isDefault = (lenSq < 0.0001) ? 1.0 : 0.0;
    float3 N = lerp(Normal, NormalDef, isDefault);
    N = normalize(N);

    float3 V = normalize(ViewDir);

    // 2) cosi — скалярное произведение I и N.
    // В Unity ViewDir обычно от поверхности к камере, а I — от камеры к поверхности.
    // cos(theta) тот же, поэтому можно взять cosi = dot(-V, N) или dot(V, N) по договорённости.
    float cosi = dot(-V, N);

    // 3) Backfacing: аналог backfacing() в OSL
    // backfacing() возвращает true, если луч входит со стороны обратной нормали.
    // В нашем приближении: если cosi < 0, то backface.
    float isBackfacing = (cosi < 0.0) ? 1.0 : 0.0;

    // 4) Fresnel
    float eta = max(1.0 - Blend, 1e-5); // как в OSL
    // В OSL: eta = backfacing() ? eta : 1.0 / eta;
    eta = (isBackfacing > 0.5) ? eta : (1.0 / eta);

    Fresnel = FresnelDielectricCos(cosi, eta);

    // 5) Facing
    float facing = abs(cosi);

    float blend = Blend;
    if (blend != 0.5)
    {
        blend = clamp(blend, 0.0, 1.0 - 1e-5);
        blend = (blend < 0.5) ? (2.0 * blend) : (0.5 / (1.0 - blend));
        facing = pow(facing, blend);
    }

    Facing = 1.0 - facing;
}
#endif // BLENDER_LAYERWEIGHT_INCLUDED