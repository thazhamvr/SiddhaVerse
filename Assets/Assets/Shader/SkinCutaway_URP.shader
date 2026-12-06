Shader "Custom/SkinCutaway_URP"
{
    Properties
    {
        [MainTexture] _BaseMap ("Base Map", 2D) = "white" {}
        [MainColor] _BaseColor ("Base Color", Color) = (1, 0.86, 0.78, 1)
        _Smoothness ("Smoothness", Range(0.0, 1.0)) = 0.35
        _AmbientBoost ("Ambient Brightness", Range(0.1, 1.5)) = 0.55

        [Header(Cutaway Window)]
        _CutoutCenter ("Cutout World Center", Vector) = (0, 0, 0, 0)
        _CutoutRadius ("Cutout Radius", Float) = 0.08
        _CutoutFeather ("Cutout Edge Softness", Float) = 0.015
        _CutoutEnabled ("Cutout Enabled (0 or 1)", Float) = 0
        _RimColor ("Cutout Edge Glow Color", Color) = (0.15, 0.85, 1.0, 1.0)
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Back
            ZWrite On

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS  : SV_POSITION;
                float2 uv          : TEXCOORD0;
                float3 positionWS  : TEXCOORD1;
                float3 normalWS    : TEXCOORD2;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half _Smoothness;
                half _AmbientBoost;
                float4 _CutoutCenter;
                float _CutoutRadius;
                float _CutoutFeather;
                float _CutoutEnabled;
                half4 _RimColor;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(input.normalOS);

                output.positionCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.normalWS = normInputs.normalWS;
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                half rimFactor = 0.0h;

                // Circular Cutaway Window around active Varmam point
                if (_CutoutEnabled > 0.5)
                {
                    float dist = distance(input.positionWS, _CutoutCenter.xyz);
                    clip(dist - _CutoutRadius);

                    float edgeDist = dist - _CutoutRadius;
                    rimFactor = 1.0h - saturate(edgeDist / max(_CutoutFeather, 0.0001));
                }

                half4 texColor = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
                half3 albedo = texColor.rgb * _BaseColor.rgb;

                float3 normalWS = normalize(input.normalWS);
                float3 viewDirWS = GetWorldSpaceNormalizeViewDir(input.positionWS);

                // Main directional light + soft wrap diffuse so skin never goes pitch-black
                Light mainLight = GetMainLight();
                float NdotL = dot(normalWS, mainLight.direction);
                float halfLambert = saturate(NdotL * 0.5 + 0.5);
                half3 diffuse = mainLight.color * (halfLambert * 0.85h);

                // Ambient Spherical Harmonics + minimum hemisphere fill
                half3 shAmbient = SampleSH(normalWS);
                half3 ambient = max(shAmbient, half3(0.35, 0.32, 0.30)) * _AmbientBoost;

                // Subtle skin specular highlight
                float3 halfVec = normalize(mainLight.direction + viewDirWS);
                float NdotH = saturate(dot(normalWS, halfVec));
                half specPower = lerp(8.0h, 64.0h, _Smoothness);
                half3 specular = mainLight.color * pow(NdotH, specPower) * (_Smoothness * 0.35h);

                half3 finalColor = albedo * (diffuse + ambient) + specular;
                finalColor = lerp(finalColor, _RimColor.rgb, rimFactor * 0.75h);

                return half4(finalColor, 1.0h);
            }
            ENDHLSL
        }
    }
    FallBack "Universal Render Pipeline/Lit"
}