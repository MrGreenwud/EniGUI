Shader "EniGUI/Default"
{
    Properties
    {
    }
    SubShader
    {
        Tags 
        { 
            "Queue" = "Transparent" 
            "RenderType" = "Transparent" 
        }
        
        CGINCLUDE
        
        #include "UnityCG.cginc"
        
        // POSITION LAYOUT
        #define POSITION_X_SHIFT 16
        #define POSITION_Y_SHIFT 0
        
        #define POSITION_X_MASK 0x0000FFFFu
        #define POSITION_Y_MASK 0x0000FFFFu
        
        // SIZE LAYOUT
        #define SIZE_WIDTH_SHIFT 16
        #define SIZE_HEIGHT_SHIFT 0
        
        #define SIZE_WIDTH_MASK 0x0000FFFFu
        #define SIZE_HEIGHT_MASK 0x0000FFFFu
        
        // TRANSFORM LAYOUT (AREA X 10 | AREA Y 10 | ROTATION 12)
        #define AREA_X_SHIFT 22
        #define AREA_Y_SHIFT 12
        #define ROTATION_SHIFT 0
        
        #define AREA_X_MASK 0x000003FFu
        #define AREA_Y_MASK 0x000003FFu
        #define ROTATION_MASK 0x00000FFFu
        
        // META 0 LAYOUT (TYPE 4 | EFFECTS MASK 8 | ID 20)
        #define META0_TYPE_SHIFT 28
        #define META0_EFFECTS_SHIFT 20
        #define META0_ID_SHIFT 0
        
        #define META0_TYPE_MASK 0x0000000Fu
        #define META0_EFFECTS_MASK 0x000000FFu
        #define META0_ID_MASK 0x000FFFFFu
        
        // META 1 LAYOUT (CLIPS 8 | TEXTURE 4 | COLOR 20)
        #define META1_CLIPS_SHIFT 24
        #define META1_TEXTURE_SHIFT 20
        #define META1_COLOR_SHIFT 0
        
        #define META1_CLIPS_MASK 0x000000FFu
        #define META1_TEXTURE_MASK 0x0000000Fu
        #define META1_COLOR_MASK 0x000FFFFFu
        
        // META 2 LAYOUT (TYPE-DEPENDENT PAYLOAD)
    
        //ROUNDED RECT OR NINE SLICE
        #define META2_TOP_LEFT_SHIFT     0
        #define META2_TOP_RIGHT_SHIFT    8
        #define META2_BOTTOM_RIGHT_SHIFT 16
        #define META2_BOTTOM_LEFT_SHIFT  24
    
        #define META2_CORNER_MASK 0xFFu
        
        struct element
        {
            uint pos;
            uint size;
            uint transform;
            
            uint uvMin;
            uint uvMax;
            
            uint meta0;
            uint meta1;
            uint meta2;
            uint meta3;
            uint meta4;
        };
        
        StructuredBuffer<element> ELEMENTS;
        StructuredBuffer<int4> CLIPS;
        
        struct v2f
        {
            float4 pos                          : SV_POSITION;
            float2 uv                           : TEXCOORD0;
            float4 color                        : TEXCOORD1;
            float2 localUV                      : TEXCOORD2;
            nointerpolation uint id             : TEXCOORD3;
        };
        
        struct outFrag
        {
            float4 color : SV_Target0;
            float4 id    : SV_Target1;
        };
        
        sampler2D TEX0;
        sampler2D TEX1;
        sampler2D TEX2;
        sampler2D TEX3;
        sampler2D TEX4;
        sampler2D TEX5;
        sampler2D TEX6;
        sampler2D TEX7;
        
        float4x4 GUI_MATRIX_VP;
        
        static const float2 posNormalized[4] =
        {
            float2(0, 1),
            float2(0, 0),
            float2(1, 0),
            float2(1, 1)
        };
        
        int DecodeCoordinate(uint low, uint high)
        {
            uint bits = (high << 16) | low;
            return ((int)bits << 6) >> 6;
        }
        
        float4 DecodeColor(uint meta1)
        {
            uint color = (meta1 >> META1_COLOR_SHIFT) & META1_COLOR_MASK;
            
            return float4(
                float((color >> 15) & 0x1Fu) / 31.0,
                float((color >> 9)  & 0x3Fu) / 63.0,
                float((color >> 4)  & 0x1Fu) / 31.0,
                float(color & 0xFu) / 15.0
            );
        }
        
        float4 UnpackColor32(uint c)
        {
            return float4(c & 0xFFu, (c >> 8) & 0xFFu, (c >> 16) & 0xFFu, c >> 24) / 255.0;
        }
        
        float4 GetTexture(uint id, float2 uv)
        {
            switch (id)
            {
                case 0: return tex2D(TEX0, uv);
                case 1: return tex2D(TEX1, uv);
                case 2: return tex2D(TEX2, uv);
                case 3: return tex2D(TEX3, uv);
                case 4: return tex2D(TEX4, uv);
                case 5: return tex2D(TEX5, uv);
                case 6: return tex2D(TEX6, uv);
                case 7: return tex2D(TEX7, uv);
                default: return float4(1, 1, 1, 1);
            }
        }
        
        outFrag frag (v2f i) : SV_Target0
        {
            outFrag o;
            element e = ELEMENTS[i.id];
            
            uint clipID = (e.meta1 >> META1_CLIPS_SHIFT) & META1_CLIPS_MASK;
            
            if (clipID != 0u)
            {
                int4 clip = CLIPS[clipID];
                
                if (i.localUV.x < clip.x ||
                    i.localUV.y < clip.y ||
                    i.localUV.x >= clip.z ||
                    i.localUV.y >= clip.w)
                    {
                        discard;
                    }
            }
            
            uint type = (e.meta0 >> META0_TYPE_SHIFT) & META0_TYPE_MASK;
            uint id = (e.meta0 >> META0_ID_SHIFT) & META0_ID_MASK;
            
            float4 tex = GetTexture(((e.meta1 >> META1_TEXTURE_SHIFT) & META1_TEXTURE_MASK), i.uv);
            
            float4 c = float4(1.0, 1.0, 1.0, 1.0);
            
            if (type == 0u)
            {
                c = tex;
            }
            else if (type == 1u)
            {
                c = tex;
                
                float width    = float((e.size >> SIZE_WIDTH_SHIFT)  & SIZE_WIDTH_MASK);
                float height   = float((e.size >> SIZE_HEIGHT_SHIFT) & SIZE_HEIGHT_MASK);
                float2 halfSize = float2(width, height) * 0.5;
                float maxRadius = min(width, height) * 0.5;
                
                float4 radii = float4(
                    (e.meta2 >> META2_TOP_LEFT_SHIFT)     & META2_CORNER_MASK,
                    (e.meta2 >> META2_TOP_RIGHT_SHIFT)    & META2_CORNER_MASK,
                    (e.meta2 >> META2_BOTTOM_RIGHT_SHIFT) & META2_CORNER_MASK,
                    (e.meta2 >> META2_BOTTOM_LEFT_SHIFT)  & META2_CORNER_MASK
                ) * (maxRadius / 255.0);
                
                radii = clamp(radii, 0.0, maxRadius);
                
                float x = DecodeCoordinate(
                    (e.pos >> POSITION_X_SHIFT) & POSITION_X_MASK,
                    (e.transform >> AREA_X_SHIFT) & AREA_X_MASK);
                float y = DecodeCoordinate(
                    (e.pos >> POSITION_Y_SHIFT) & POSITION_Y_MASK,
                    (e.transform >> AREA_Y_SHIFT) & AREA_Y_MASK);
                float2 center = float2(x, y) + halfSize;
                
                float rotation = float((e.transform >> ROTATION_SHIFT) & ROTATION_MASK)
                               * (6.28318530718 / 4096.0);
                float sinR, cosR;
                sincos(rotation, sinR, cosR);
                
                float2 p = i.localUV - center;
                p = float2(
                     p.x * cosR + p.y * sinR,
                    -p.x * sinR + p.y * cosR);
                
                float radius;
                if (p.x < 0.0)
                    radius = p.y < 0.0 ? radii.x : radii.w;
                else
                    radius = p.y < 0.0 ? radii.y : radii.z;
                
                float2 q = abs(p) - halfSize + radius;
                float d  = length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - radius;
                
                float aa = max(fwidth(d), 0.0001);
                float alpha = 1.0 - smoothstep(-aa * 0.5, aa * 0.5, d);
                
                c.a *= alpha;
            }
            else if (type == 2u)
            {
                float sdf = GetTexture(tex, i.uv).a;
                float softness = fwidth(sdf);
                
                float alpha = smoothstep(0.5 - softness,0.5 + softness, sdf);
                
                c = float4(1, 1, 1, alpha);
            }
            
            o.color = c * i.color;
            
            uint r = id & 0xFFFF;
            uint g = id >> 16;
            o.id   = float4(r / 65535.0, g / 65535.0, 0, 1);
            
            return o;
        }
        
        ENDCG
        
        Pass
        {
            Name "EniElement"
            
            ZWrite Off
            ZTest Always
            Cull Off
            Blend 0 SrcAlpha OneMinusSrcAlpha
            Blend 1 Off
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #pragma require 2darray
            
            static const uint indexes[6] = 
            {
                0, 1, 2,
                0, 2, 3
            };
            
            v2f vert (uint id : SV_VertexID)
            {
                uint elementID = id / 6;
                uint corner = id % 6;
                
                element e = ELEMENTS[elementID];
                uint idex = indexes[corner];
                
                float2 posN = posNormalized[idex];
                
                float x = DecodeCoordinate((e.pos >> POSITION_X_SHIFT) & POSITION_X_MASK, (e.transform >> AREA_X_SHIFT) & AREA_X_MASK);
                float y = DecodeCoordinate((e.pos >> POSITION_Y_SHIFT) & POSITION_Y_MASK, (e.transform >> AREA_Y_SHIFT) & AREA_Y_MASK);
                
                float width = float((e.size >> SIZE_WIDTH_SHIFT) & SIZE_WIDTH_MASK);
                float height = float((e.size >> SIZE_HEIGHT_SHIFT) & SIZE_HEIGHT_MASK);
                
                uint rotationBits = (e.transform >> ROTATION_SHIFT) & ROTATION_MASK;
                float rotation = rotationBits * (6.28318530718 / 4096.0);
                
                float uvYMax = float((e.uvMax << 16) >> 16) / 256.0;
                float uvXMax = float(e.uvMax >> 16) / 256.0;

                float uvYMin = float((e.uvMin << 16) >> 16) / 256.0;
                float uvXMin = float(e.uvMin >> 16) / 256.0;

                v2f o;

                float2 center = float2(x, y) + float2(width, height) * 0.5;
                float2 localPos = (posN - 0.5) * float2(width, height);
                
                float sinR;
                float cosR;
                sincos(rotation, sinR, cosR);
                
                float2 rotatedPos = float2(
                    localPos.x * cosR - localPos.y * sinR,
                    localPos.x * sinR + localPos.y * cosR
                );
                
                o.localUV = center + rotatedPos;
                o.pos = mul(GUI_MATRIX_VP, float4(center + rotatedPos, 1.0, 1.0));
                
                o.uv = float2(
                    uvXMin + posN.x * (uvXMax - uvXMin),
                    uvYMin + posN.y * (uvYMax - uvYMin));
                
                o.color = DecodeColor(e.meta1);
                
                o.id = elementID;
                
                return o;
            }

            ENDCG
        }

        Pass
        {
            Name "EniGeometry"
            
            ZWrite Off
            ZTest Always
            Cull Off
            Blend 0 SrcAlpha OneMinusSrcAlpha
            Blend 1 Off
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #pragma require 2darray
            
            struct vertex
            {
                float2 pos;
                uint color;
            };
            
            struct index
            {
                uint index;
                int elementIndex;
            };
            
            StructuredBuffer<vertex> VERTEXES;
            StructuredBuffer<index> INDEXES;
            
            v2f vert (uint id : SV_VertexID)
            {
                index i = INDEXES[id];
                vertex v = VERTEXES[i.index];
                
                v2f o;
                
                o.localUV = v.pos;
                o.pos = mul(GUI_MATRIX_VP, float4(v.pos, 1.0, 1.0));
                o.uv = float2(0, 0);
                o.color = UnpackColor32(v.color);
                o.id = i.elementIndex;
                
                return o;
            }

            ENDCG
        }
    }
}
