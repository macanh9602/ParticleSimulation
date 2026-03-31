Shader "ParticleSim/MetaballPostProcess"
{
    Properties
    {
        _MainTex ("Metaball Texture", 2D) = "black" {}
        _Threshold ("Threshold", Range(0.0, 1.0)) = 0.5
        _OutlineWidth ("Outline Width", Range(0.0, 1.0)) = 0.1
        _OutlineColor ("Outline Color", Color) = (1, 1, 1, 1)
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" }

        Pass
        {
            ZTest Always
            ZWrite Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _Threshold;
            float _OutlineWidth;
            float4 _OutlineColor;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = UnityObjectToClipPos(input.positionOS);
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                // Sample the metaball texture
                float4 texColor = tex2D(_MainTex, input.uv);
                float alpha = texColor.a;
                float3 baseColor = texColor.rgb;

                // Define threshold boundaries
                float thresholdLow = _Threshold - _OutlineWidth;
                float thresholdHigh = _Threshold;

                // Anti-aliasing fade width (smooth transitions)
                float fade = 0.02;

                // Smooth transitions between zones
                // bgToOutlineTransition: 0 when alpha << thresholdLow, 1 when alpha >> thresholdLow
                float bgToOutlineTransition = smoothstep(thresholdLow - fade, thresholdLow + fade, alpha);

                // outlineToCoreTransition: 0 when alpha << thresholdHigh, 1 when alpha >> thresholdHigh
                float outlineToCoreTransition = smoothstep(thresholdHigh - fade, thresholdHigh + fade, alpha);

                // Zone blends
                // outlineBlend: 1.0 in outline zone, smooth edges
                float outlineBlend = bgToOutlineTransition * (1.0 - outlineToCoreTransition);

                // coreBlend: 1.0 in core zone (alpha >= _Threshold)
                float coreBlend = outlineToCoreTransition;

                // bgBlend: 1.0 in background zone (alpha < thresholdLow)
                float bgBlend = 1.0 - bgToOutlineTransition;

                // Blend output color using zone priorities
                // Core color takes priority, then outline, then background (transparent)
                float3 outputColor = baseColor;
                outputColor = mix(outputColor, _OutlineColor.rgb, outlineBlend);
                outputColor = mix(outputColor, float3(0, 0, 0), bgBlend);

                // Calculate final alpha
                // Fully opaque in core and outline, transparent in background
                float outputAlpha = (outlineBlend + coreBlend) * (1.0 - bgBlend);

                return float4(outputColor, outputAlpha);
            }
            ENDHLSL
        }
    }
}
