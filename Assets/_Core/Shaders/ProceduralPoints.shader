Shader "ParticleSim/ProceduralPoints"
{
    Properties
    {
        _PointSize ("Point Size", Float) = 2
        _CornerRadius ("Rounded Box Radius", Range(0, 1)) = 0.35
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            StructuredBuffer<float2> _Positions;
            StructuredBuffer<float4> _Colors;
            float _PointSize;
            float _CornerRadius;

            struct Attributes
            {
                uint vertexID : SV_VertexID;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 color : COLOR0;
                float2 localCorner : TEXCOORD0;
            };

            float2 GetCorner(uint cornerID)
            {
                if (cornerID == 0) return float2(-1, -1);
                if (cornerID == 1) return float2( 1, -1);
                if (cornerID == 2) return float2( 1,  1);
                if (cornerID == 3) return float2(-1, -1);
                if (cornerID == 4) return float2( 1,  1);
                return float2(-1,  1);
            }

            float SdRoundedBox(float2 p, float2 b, float r)
            {
                float2 q = abs(p) - b + r;
                return length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - r;
            }

            Varyings vert(Attributes input)
            {
                Varyings output;

                uint particleIndex = input.vertexID / 6;
                uint cornerIndex = input.vertexID % 6;

                float2 posXY = _Positions[particleIndex];
                float4 positionWS = float4(posXY.x, posXY.y, 0, 1);

                float4 centerCS = mul(UNITY_MATRIX_VP, positionWS);

                float2 corner = GetCorner(cornerIndex);
                float halfSize = max(1.0, _PointSize) * 0.5;

                float2 clipOffset;
                clipOffset.x = corner.x * (2.0 * halfSize / _ScreenParams.x) * centerCS.w;
                clipOffset.y = corner.y * (2.0 * halfSize / _ScreenParams.y) * centerCS.w;

                output.positionCS = centerCS + float4(clipOffset, 0, 0);
                output.color = _Colors[particleIndex];
                output.localCorner = corner;
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float radius = saturate(_CornerRadius);
                float2 halfExtents = max(float2(1.0 - radius, 1.0 - radius), 0.0);
                float sdf = SdRoundedBox(input.localCorner, halfExtents, radius);
                clip(-sdf);

                return input.color;
            }
            ENDHLSL
        }
    }
}
