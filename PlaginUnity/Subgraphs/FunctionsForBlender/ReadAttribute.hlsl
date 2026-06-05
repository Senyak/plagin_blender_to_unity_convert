#ifndef BLENDER_SELECT_TEXTURE_COORD_INCLUDED
#define BLENDER_SELECT_TEXTURE_COORD_INCLUDED

void ReadAttribute_float(float Type, float Channel, 
                         float4 UV0, float4 UV1, float4 UV2, float4 UV3,
                         float4 Col0, float4 Col1, float4 Col2, float4 Col3,
                         out float Fac, out float3 Vector, out float4 Color, out float Alpha)
{
    int type = clamp((int)Type, 0, 1);
    int chan = clamp((int)Channel, 0, 3);
    
    float4 data = 0;
    if (type == 0) { // UV
        if (chan == 0) data = UV0; else if (chan == 1) data = UV1; 
        else if (chan == 2) data = UV2; else data = UV3;
    } else { // Vertex Color
        if (chan == 0) data = Col0; else if (chan == 1) data = Col1; 
        else if (chan == 2) data = Col2; else data = Col3;
    }
    
    Fac   = data.x;
    Vector = data.xyz;
    Color  = data;
    Alpha  = data.w;
}

#endif // BLENDER_SELECT_TEXTURE_COORD_INCLUDED