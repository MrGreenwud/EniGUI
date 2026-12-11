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
        
        Pass
        {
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

            #include "UnityCG.cginc"

            sampler2D TEX0;
            sampler2D TEX1;
            sampler2D TEX2;
            sampler2D TEX3;
            sampler2D TEX4;
            sampler2D TEX5;
            sampler2D TEX6;
            sampler2D TEX7;

            float4x4 GUI_MATRIX_VP;
            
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
            
            struct v2f
            {
                float4 pos      : SV_POSITION;
                float2 uv       : TEXCOORD0;
                uint meta0      : TEXCOORD1;
                uint meta1      : TEXCOORD2;
                uint meta2      : TEXCOORD3;
                uint meta3      : TEXCOORD4;
                uint meta4      : TEXCOORD5;
            };

            static const float2 posNormalized[4] =
            {
                float2(0, 1),
                float2(0, 0),
                float2(1, 0),
                float2(1, 1)
            };

            static const uint indexes[6] = 
            {
                0, 1, 2,
                0, 2, 3
            };
            
            int DecodeCoordinate(uint low, uint high)
            {
                uint bits = (high << 16) | low;
                return ((int)bits << 6) >> 6;
            }
            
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
                
                o.pos = mul(GUI_MATRIX_VP, float4(center + rotatedPos, 1.0, 1.0));
                
                o.uv = float2(
                    uvXMin + posN.x * (uvXMax - uvXMin),
                    uvYMin + posN.y * (uvYMax - uvYMin));

                o.meta0 = e.meta0;
                o.meta1 = e.meta1;
                o.meta2 = e.meta2;
                o.meta3 = e.meta3;
                o.meta4 = e.meta4;

                return o;
            }

            struct outFrag
            {
                float4 color : SV_Target0;
                float4 id    : SV_Target1;
            };
            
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
                }

                return float4(0, 0, 0, 0);
            }

            outFrag frag (v2f i) : SV_Target0
            {
                outFrag o;

                uint tex = (i.meta1 >> 20) & 0xF;

                uint type = (i.meta0 >> 28) & 0xFu;
                float4 c = float4(1.0, 1.0, 1.0, 1.0);

                if (type == 2u)
                {
                    float sdf = GetTexture(tex, i.uv).a;
                    float softness = fwidth(sdf);
                    
                    float alpha = smoothstep(0.5 - softness,0.5 + softness, sdf);
                    
                    c = float4(1, 1, 1, alpha);
                }
                else
                {
                    c = GetTexture(tex, i.uv);
                }

                o.color = c;

                uint id = i.meta0 & 0xFFFFF;
                //if (c.a < 0.001f) discard;

                uint r = id & 0xFFFF;
                uint g = id >> 16;
                o.id   = float4(r / 65535.0, g / 65535.0, 0, 1);

                return o;
            }
            ENDCG
        }
    }
}
