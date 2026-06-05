#ifndef BLENDER_FRESNEL_INCLUDED
#define BLENDER_FRESNEL_INCLUDED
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
        return 1.0; // TIR
    }
}

void Blender_Fresnel_float(
    float3 Normal,     // пользовательский Normal (может быть (0,0,0), если “пустой”)
    float  IOR,
    float3 NormalDef,  // Normal по умолчанию (Normal Vector)
    float3 ViewDir,
    out float Fac)
{
    // Нормализуем V и N_def
    float3 V = normalize(ViewDir);
    float3 N_def = normalize(NormalDef);

    // Проверка, задан ли Normal
    float lenSq = dot(Normal, Normal);
    float isDefault = (lenSq < 0.0001) ? 1.0 : 0.0;

    // Выбор нормали: если Normal ~ 0, берём N_def
    float3 N = lerp(Normal, N_def, isDefault);
    N = normalize(N);

    // Защита от некорректного IOR
    float safeIOR = max(IOR, 0.001);

    // cos(theta) между N и V
    float cosTheta = saturate(dot(N, V));

    // Та же формула, что в OSL fresnel_dielectric_cos
    Fac = FresnelDielectricCos(cosTheta, safeIOR);
}
#endif // BLENDER_FRESNEL_INCLUDED