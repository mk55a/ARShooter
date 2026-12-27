// The grid drawn on real surfaces the phone has found. Global values from CoverGrid.cs decide when it shows:
// _CoverGridStrength (0..1, while scanning) and _CoverGridRipple (xyz = where a shot was stopped, w = strength).
Shader "ARShooter/Cover Grid"
{
    Properties
    {
        [HDR] _LineColor ("Line Colour", Color) = (0.21, 0.72, 1, 0.85)
        _FillAlpha ("Fill Alpha", Range(0, 1)) = 0.14
        _CellSize ("Cell Size (m)", Float) = 0.12
        _LineWidth ("Line Width (m)", Float) = 0.004
        _RippleRadius ("Ripple Radius (m)", Float) = 0.4
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent-10" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            // Pulled toward the camera: the surface lies exactly on the depth the phone measured for it.
            Offset -4, -400

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _LineColor;
                float _FillAlpha;
                float _CellSize;
                float _LineWidth;
                float _RippleRadius;
            CBUFFER_END
            float _CoverGridStrength;
            float4 _CoverGridRipple;

            struct Attributes { float4 positionOS : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 plane : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes v)
            {
                Varyings o = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                // Nothing to show: collapse the mesh, so a hidden grid costs no pixels during a fight.
                if (_CoverGridStrength + _CoverGridRipple.w < 0.01) return o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.plane = v.positionOS.xz;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 cell = i.plane / _CellSize;
                float2 width = max(fwidth(cell), 1e-5);
                float2 toLine = abs(frac(cell - 0.5) - 0.5);
                float2 onLine = 1 - smoothstep(0, width, toLine - _LineWidth / _CellSize * 0.5);
                // Far away the lines are thinner than a pixel: fade them to an even tone instead of flickering.
                float grid = max(onLine.x, onLine.y) * saturate(1.4 - max(width.x, width.y) * 1.6);

                float distance = length(i.positionWS - _CoverGridRipple.xyz);
                float reach = _RippleRadius * (1.25 - 0.75 * _CoverGridRipple.w);
                float ripple = _CoverGridRipple.w * saturate(1 - distance / reach);

                float show = saturate(_CoverGridStrength + ripple * 1.5);
                return half4(_LineColor.rgb, saturate(grid * _LineColor.a + _FillAlpha) * show);
            }
            ENDHLSL
        }
    }
}
