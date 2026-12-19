// Nhìn xuyên tường. Mode 0: bóng (chỉ vẽ phần bị che), 1: đánh dấu stencil, 2: viền phồng ngoài vùng đánh dấu.
Shader "TDM/XRay"
{
    Properties
    {
        _Color ("Color", Color) = (1,0.14,0.08,0.3)
        _Inflate ("Inflate (m)", Float) = 0
        _ZTest ("ZTest", Float) = 5
        _ColorMask ("Color mask", Float) = 15
        _StencilComp ("Stencil comp", Float) = 8
        _StencilPass ("Stencil pass", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent+10" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Pass
        {
            ZWrite Off ZTest [_ZTest] Cull Back ColorMask [_ColorMask]
            Blend SrcAlpha OneMinusSrcAlpha
            Stencil { Ref 1 Comp [_StencilComp] Pass [_StencilPass] }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _Color; float _Inflate;
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; };
            float4 vert (appdata v) : SV_POSITION
            {
                float3 wp = mul(unity_ObjectToWorld, v.vertex).xyz + normalize(UnityObjectToWorldNormal(v.normal)) * _Inflate;
                return mul(UNITY_MATRIX_VP, float4(wp, 1));
            }
            float4 frag () : SV_Target { return _Color; }
            ENDCG
        }
    }
}
