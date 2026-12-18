// Bản 14: hậu kỳ nhẹ cho Built-in RP (không cần gói Post Processing): bloom, chỉnh màu, viền tối, hạt phim, căng thẳng cuối ván.
// Pass 0: lọc vùng sáng + thu nhỏ; 1: thu nhỏ làm mờ; 2: phóng to cộng dồn; 3: ghép cuối.
Shader "Hidden/TDM/Post"
{
    Properties { _MainTex ("Tex", 2D) = "white" {} }
    CGINCLUDE
    #include "UnityCG.cginc"
    sampler2D _MainTex; float4 _MainTex_TexelSize;
    sampler2D _BloomTex;
    float4 _Threshold;   // x ngưỡng, y độ mềm, z cường độ bloom
    float4 _Grade;       // x phơi sáng, y tương phản, z bão hoà, w hạt phim
    float4 _Tint;        // màu phủ vùng tối (lift)
    float4 _Gain;        // màu phủ vùng sáng (gain)
    float4 _Vig;         // x độ mạnh viền tối, y độ mềm, z căng thẳng 0..1, w thời gian
    struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
    v2f vert (appdata_img v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord; return o; }
    half3 Box4 (float2 uv, float d)
    {
        float4 o = _MainTex_TexelSize.xyxy * float4(-d, -d, d, d);
        return (tex2D(_MainTex, uv + o.xy).rgb + tex2D(_MainTex, uv + o.zy).rgb + tex2D(_MainTex, uv + o.xw).rgb + tex2D(_MainTex, uv + o.zw).rgb) * 0.25;
    }
    half3 Prefilter (half3 c)
    {
        half br = max(c.r, max(c.g, c.b));
        half knee = _Threshold.x * _Threshold.y;
        half soft = clamp(br - _Threshold.x + knee, 0, 2 * knee); soft = soft * soft / (4 * knee + 1e-4);
        half k = max(soft, br - _Threshold.x) / max(br, 1e-4);
        return c * k;
    }
    float Hash (float2 p) { return frac(sin(dot(p, float2(12.9898, 78.233))) * 43758.5453); }
    ENDCG
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            half4 frag (v2f i) : SV_Target { return half4(Prefilter(Box4(i.uv, 1)), 1); }
        ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            half4 frag (v2f i) : SV_Target { return half4(Box4(i.uv, 1), 1); }
        ENDCG }
        Pass { Blend One One
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            half4 frag (v2f i) : SV_Target { return half4(Box4(i.uv, 0.5), 1); }
        ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            half4 frag (v2f i) : SV_Target
            {
                half3 c = tex2D(_MainTex, i.uv).rgb;
                c += tex2D(_BloomTex, i.uv).rgb * _Threshold.z;
                c *= _Grade.x;
                // tương phản quanh màu xám giữa, phủ màu vùng tối / sáng, bão hoà
                c = saturate((c - 0.45) * _Grade.y + 0.45);
                half l = dot(c, half3(0.299, 0.587, 0.114));
                c = lerp(c * _Tint.rgb, c * _Gain.rgb, smoothstep(0.0, 0.75, l));
                l = dot(c, half3(0.299, 0.587, 0.114));
                half sat = _Grade.z * (1 - 0.55 * _Vig.z);
                c = lerp(l.xxx, c, sat);
                // viền tối; cuối ván viền đỏ đậm dần
                float2 d = (i.uv - 0.5) * float2(_MainTex_TexelSize.y * _MainTex_TexelSize.z, 1);
                half r = dot(d, d);
                half vg = smoothstep(_Vig.y, _Vig.y - 0.45, r * (_Vig.x + 0.6 * _Vig.z));
                c *= lerp(1, vg, saturate(_Vig.x + 0.5 * _Vig.z));
                c = lerp(c, c * half3(1.15, 0.55, 0.5), _Vig.z * smoothstep(0.08, 0.5, r));
                // hạt phim
                half n = Hash(i.uv * _MainTex_TexelSize.zw + frac(_Vig.w * 7.13) * 91.7) - 0.5;
                c += n * _Grade.w * (1 - l * 0.6);
                return half4(saturate(c), 1);
            }
        ENDCG }
    }
    Fallback Off
}
