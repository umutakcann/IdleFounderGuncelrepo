// Garden seen through the window: drawn only where GardenPortalMask marked the stencil.
// Alpha-clipped albedo, soft wrapped sun light with shadows, ambient from the scene, and a light haze with distance for depth.
Shader "IndieFounder/GardenPortalLit" {
 Properties {
  _BaseMap ("Albedo", 2D) = "white" {}
  _BaseColor ("Tint", Color) = (1,1,1,1)
  _Cutoff ("Alpha Cutoff", Range(0,1)) = 0.45
  _Wrap ("Light Wrap", Range(0,1)) = 0.35
  _HazeColor ("Haze Color", Color) = (0.72, 0.82, 0.92, 1)
  _HazeStart ("Haze Start (m from window)", Float) = 2.5
  _HazeEnd ("Haze End", Float) = 9
  _HazeMax ("Haze Max", Range(0,1)) = 0.45
  _StencilRef ("Stencil Ref", Int) = 37
  [Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Comp (Equal = only in the window, Always = edit mode)", Float) = 3
 }
 SubShader {
  Tags { "RenderType" = "TransparentCutout" "Queue" = "AlphaTest+10" "RenderPipeline" = "UniversalPipeline" }
  Pass {
   Name "GardenForward" Tags { "LightMode" = "UniversalForward" }
   Cull Off ZWrite On ZTest LEqual
   Stencil { Ref [_StencilRef] Comp [_StencilComp] }
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
   #pragma multi_compile_fragment _ _SHADOWS_SOFT
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
   CBUFFER_START(UnityPerMaterial)
    float4 _BaseMap_ST; half4 _BaseColor; half _Cutoff, _Wrap; half4 _HazeColor; float _HazeStart, _HazeEnd; half _HazeMax;
   CBUFFER_END
   struct A { float4 pos : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
   struct V { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 wp : TEXCOORD1; float3 n : TEXCOORD2; };
   V vert (A i) { V o; o.wp = TransformObjectToWorld(i.pos.xyz); o.pos = TransformWorldToHClip(o.wp); o.n = TransformObjectToWorldNormal(i.n); o.uv = TRANSFORM_TEX(i.uv, _BaseMap); return o; }
   half4 frag (V i) : SV_Target {
    half4 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv) * _BaseColor;
    clip(c.a - _Cutoff);
    float3 n = normalize(i.n);
    Light l = GetMainLight(TransformWorldToShadowCoord(i.wp));
    half ndl = saturate((dot(n, l.direction) + _Wrap) / (1 + _Wrap));
    half3 col = c.rgb * (l.color * ndl * l.shadowAttenuation + SampleSH(n));
    half haze = saturate((i.wp.z - 3.0 - _HazeStart) / max(0.01, _HazeEnd - _HazeStart)) * _HazeMax;
    return half4(lerp(col, _HazeColor.rgb, haze), 1);
   }
   ENDHLSL
  }
 }
}
