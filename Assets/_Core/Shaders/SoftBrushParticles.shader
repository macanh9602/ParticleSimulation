Shader "ParticleSim/SoftBrushParticles"
{
    Properties
    {
        _PointSize ("Point Size", Float) = 12
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }

        Pass
        {
            // Separate blending for RGB and Alpha
            // RGB: Normal blend (SrcAlpha OneMinusSrcAlpha)
            // Alpha: Additive (One One) - for density accumulation
            Blend SrcAlpha OneMinusSrcAlpha, One One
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
                // Generate quad: 6 vertices (2 triangles)
                if (cornerID == 0) return float2(-1, -1);
                if (cornerID == 1) return float2( 1, -1);
                if (cornerID == 2) return float2( 1,  1);
                if (cornerID == 3) return float2(-1, -1);
                if (cornerID == 4) return float2( 1,  1);
                return float2(-1,  1);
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

                // Convert screen-space offset to clip space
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
                // Compute radial distance from center of quad
                float distanceSq = dot(input.localCorner, input.localCorner);
                
                // Radial gradient: smooth falloff from center (1.0) to edge (0.0)
                // Using a soft circle with smooth step
                float alpha = smoothstep(1.2, 0.0, distanceSq);
                
                // Apply color and alpha gradient
                float4 output = input.color;
                output.a *= alpha;
                
                return output;
            }
            ENDHLSL
        }
    }
}
