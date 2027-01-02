// The ground and the path of the island. It blends the asleep and the awake texture by the place in the world,
// so one large object can wake up in a wave. IslandAwakening sets the numbers. The light is the same as in URP/Lit.
Shader "LostExplorer/Awakening Ground"
{
    Properties
    {
        [MainTexture] _BaseMap("Awake Texture", 2D) = "white" {}
        [MainColor] _BaseColor("Awake Color", Color) = (1, 1, 1, 1)
        _AsleepMap("Asleep Texture", 2D) = "gray" {}
        _AsleepColor("Asleep Color", Color) = (1, 1, 1, 1)
        _Smoothness("Smoothness", Range(0, 1)) = 0.25
        // Each circle is x, z and the size in metres.
        _Cage("Circle of level 1", Vector) = (0, 0, 0, 0)
        _Middle("Circle of level 2", Vector) = (0, 0, 0, 0)
        _Ring1("Wave from the cage", Vector) = (0, 0, 0, 0)
        _Ring2("Wave from the stones", Vector) = (0, 0, 0, 0)
        _Ring3("Wave from the gate", Vector) = (0, 0, 0, 0)
        _Soft("Soft edge in metres", Float) = 4
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
        float4 _BaseMap_ST;
        float4 _AsleepMap_ST;
        half4 _BaseColor;
        half4 _AsleepColor;
        float4 _Cage;
        float4 _Middle;
        float4 _Ring1;
        float4 _Ring2;
        float4 _Ring3;
        float _Soft;
        half _Smoothness;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex GroundVertex
            #pragma fragment GroundFragment

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            // The same fog variants as URP/Lit, so the build keeps the same ones.
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            TEXTURE2D(_AsleepMap);
            SAMPLER(sampler_AsleepMap);

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 normalWS : TEXCOORD2;
            };

            Varyings GroundVertex(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv;
                return output;
            }

            // 1 inside the circle, with a soft edge of 3 metres.
            float InCircle(float2 place, float4 circle)
            {
                return smoothstep(-1.5, 1.5, circle.z - distance(place, circle.xy));
            }

            // 1 where the wave has passed.
            float BehindRing(float2 place, float4 ring)
            {
                return smoothstep(0.0, _Soft, ring.z - distance(place, ring.xy));
            }

            // The same rules as AwakeningRules, with soft edges. 0 is asleep, 1 is awake.
            float Awake(float2 place)
            {
                float one = InCircle(place, _Cage);
                float two = max(one, InCircle(place, _Middle));
                float awake = max(one * BehindRing(place, _Ring1), two * BehindRing(place, _Ring2));
                return max(awake, BehindRing(place, _Ring3));
            }

            half4 GroundFragment(Varyings input) : SV_Target
            {
                half3 awake = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, TRANSFORM_TEX(input.uv, _BaseMap)).rgb
                    * _BaseColor.rgb;
                half3 asleep = SAMPLE_TEXTURE2D(_AsleepMap, sampler_AsleepMap, TRANSFORM_TEX(input.uv, _AsleepMap)).rgb
                    * _AsleepColor.rgb;

                SurfaceData surface = (SurfaceData)0;
                surface.albedo = lerp(asleep, awake, (half)Awake(input.positionWS.xz));
                surface.smoothness = _Smoothness;
                surface.occlusion = 1;
                surface.alpha = 1;

                InputData lighting = (InputData)0;
                lighting.positionWS = input.positionWS;
                lighting.positionCS = input.positionCS;
                lighting.normalWS = NormalizeNormalPerPixel(input.normalWS);
                lighting.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                lighting.shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                lighting.fogCoord = InitializeInputDataFog(float4(input.positionWS, 1.0), 0);
                lighting.bakedGI = SampleSH(lighting.normalWS);
                lighting.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                lighting.shadowMask = half4(1, 1, 1, 1);

                half4 color = UniversalFragmentPBR(lighting, surface);
                color.rgb = MixFog(color.rgb, lighting.fogCoord);
                return half4(color.rgb, 1);
            }
            ENDHLSL
        }

        // For the PC quality level in the editor, which needs the depth of the scene.
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex DepthVertex
            #pragma fragment DepthFragment

            float4 DepthVertex(float4 positionOS : POSITION) : SV_POSITION
            {
                return TransformObjectToHClip(positionOS.xyz);
            }

            half DepthFragment(float4 positionCS : SV_POSITION) : SV_Target
            {
                return positionCS.z;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex DepthNormalsVertex
            #pragma fragment DepthNormalsFragment

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
            };

            Varyings DepthNormalsVertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 DepthNormalsFragment(Varyings input) : SV_Target
            {
                return half4(NormalizeNormalPerPixel(input.normalWS), 0);
            }
            ENDHLSL
        }
    }
}
