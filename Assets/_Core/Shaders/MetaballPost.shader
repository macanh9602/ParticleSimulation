Shader "ParticleSim/MetaballPost"
{
    Properties
    {
        _SourceTex ("Source", 2D) = "white" {}
        _BlobTex ("Blob", 2D) = "black" {}
        _Threshold ("Threshold", Float) = 0.45
        _SmoothWidth ("Smooth Width", Float) = 0.08
        _OutlineWidth ("Outline Width", Float) = 0.12
        _OutlineColor ("Outline Color", Color) = (1,1,1,1)
    }

    SubShader
    {
        Tags { "Queue" = "Overlay" "RenderType" = "Transparent" }

        Pass
        {
            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert_img
            #pragma fragment frag

            #include "UnityCG.cginc"

            sampler2D _SourceTex;
            sampler2D _BlobTex;
            float _Threshold;
            float _SmoothWidth;
            float _OutlineWidth;
            float4 _OutlineColor;

            fixed4 frag(v2f_img i) : SV_Target
            {
                float4 sceneCol = tex2D(_SourceTex, i.uv);
                float4 blob = tex2D(_BlobTex, i.uv);

                float density = blob.a;
                float3 mergedColor = blob.rgb / max(density, 1e-4);

                float inside = smoothstep(_Threshold - _SmoothWidth, _Threshold + _SmoothWidth, density);
                float outer = smoothstep(_Threshold + _OutlineWidth - _SmoothWidth, _Threshold + _OutlineWidth + _SmoothWidth, density);
                float outlineMask = saturate(inside - outer);
                float fillMask = inside;

                float3 metaballColor = lerp(_OutlineColor.rgb, mergedColor, fillMask);
                float metaballAlpha = max(fillMask, outlineMask * _OutlineColor.a);

                float3 finalRgb = lerp(sceneCol.rgb, metaballColor, metaballAlpha);
                return float4(finalRgb, 1.0);
            }
            ENDHLSL
        }
    }
}
