Shader "SiddhaVerse/URP_SkinCutaway"
{
    Properties
    {
        _BaseMap ("Base Texture", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (1, 1, 1, 1)
        _BumpMap ("Normal Map", 2D) = "bump" {}
        _Smoothness ("Smoothness", Range(0, 1)) = 0.35

        [Header(Cutaway Inspection Window)]
        _CutoutEnabled ("Cutout Enabled", Float) = 0
        _CutoutCenter ("Cutout World Center", Vector) = (0, 0, 0, 0)
        _CutoutRadius ("Cutout Radius (Meters)", Float) = 0.16
        _RimColor ("Cut Edge Rim Color", Color) = (0.0, 0.85, 1.0, 1.0)
        _RimWidth ("Cut Edge Rim Width", Float) = 0.008
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS  : TEXCOORD0;
                float3 normalWS    : TEXCOORD1;
                float2 uv          : TEXCOORD2;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half _Smoothness;
                float _CutoutEnabled;
                float4 _CutoutCenter;
                float _CutoutRadius;
                half4 _RimColor;
                float _RimWidth;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs posInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(IN.normalOS);

                OUT.positionHCS = posInputs.positionCS;
                OUT.positionWS = posInputs.positionWS;
                OUT.normalWS = normInputs.normalWS;
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float dist = distance(IN.positionWS, _CutoutCenter.xyz);

                if (_CutoutEnabled > 0.5)
                {
                    // Clip away skin inside the spherical window around the Varmam point
                    clip(dist - _CutoutRadius);
                }

                half4 texColor = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _BaseColor;

                Light mainLight = GetMainLight();
                float3 normal = normalize(IN.normalWS);
                float NdotL = saturate(dot(normal, mainLight.direction));
                half3 ambient = SampleSH(normal) * 0.45;
                half3 lighting = ambient + mainLight.color * NdotL;

                half3 finalColor = texColor.rgb * lighting;

                // Subtle cyan ring along the cut edge so the window boundary reads cleanly
                if (_CutoutEnabled > 0.5 && dist < (_CutoutRadius + _RimWidth))
                {
                    finalColor = lerp(_RimColor.rgb, finalColor, (dist - _CutoutRadius) / _RimWidth);
                }

                return half4(finalColor, 1.0);
            }
            ENDHLSL
        }
    }
}