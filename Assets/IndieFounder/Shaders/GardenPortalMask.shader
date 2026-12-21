// Invisible quad in the window opening. It marks the stencil where the window is visible (things in front of it still hide it),
// so the garden behind the wall is drawn only inside the window, never over or beside the diorama room.
Shader "IndieFounder/GardenPortalMask" {
 Properties { _StencilRef ("Stencil Ref", Int) = 37 }
 SubShader {
  Tags { "RenderType" = "Opaque" "Queue" = "Geometry+10" "RenderPipeline" = "UniversalPipeline" }
  Pass {
   Name "PortalMask" Tags { "LightMode" = "UniversalForward" }
   ColorMask 0 ZWrite Off ZTest LEqual Cull Off
   Stencil { Ref [_StencilRef] Comp Always Pass Replace }
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   float4 vert (float4 p : POSITION) : SV_POSITION { return TransformObjectToHClip(p.xyz); }
   half4 frag () : SV_Target { return 0; }
   ENDHLSL
  }
 }
}
