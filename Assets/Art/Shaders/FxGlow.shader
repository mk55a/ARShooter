// Flashes, bullet streaks, sparks and the enemy's trail: a soft glow added onto the picture. The round shape is
// calculated, so it needs no texture, and it leaves the camera picture's transparency alone.
Shader "ARShooter/Fx Glow"
{
    Properties
    {
        _Brightness ("Brightness", Range(0, 8)) = 2.2
        _Core ("White Core", Range(0, 1)) = 0.55
        [Toggle] _Trail ("Trail (soft across the width only)", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }
        Pass
        {
            Blend One One
            ColorMask RGB
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Brightness;
                float _Core;
                float _Trail;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.color = v.color;
                o.uv = v.uv * 2 - 1;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 from = _Trail > 0.5 ? float2(0, i.uv.y) : i.uv;
                half edge = saturate(1 - dot(from, from));
                half glow = edge * edge;
                half3 color = lerp(i.color.rgb, 1, glow * glow * _Core);
                return half4(color * (glow * i.color.a * _Brightness), 0);
            }
            ENDHLSL
        }
    }
}
