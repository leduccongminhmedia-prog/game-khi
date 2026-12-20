// Bản 42: mặt nước hồ Undertow. Gợn sóng tính theo vị trí + thời gian (không cần ảnh), phản chiếu màu sương và
// các vệt sáng từ đèn trần (dùng chung _TDM_Lights với vật liệu TDM/Lit), sương tuyến tính như các vật khác.
Shader "TDM/Water"
{
    Properties
    {
        _Deep ("Deep color", Color) = (0.010, 0.045, 0.050, 1)
        _Shallow ("Reflect tint", Color) = (0.16, 0.34, 0.36, 1)
        _Glint ("Glint", Float) = 1.6
        _Wave ("Wave scale", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            float4 _Deep, _Shallow; float _Glint, _Wave;
            float4 _TDM_FogColor, _TDM_FogParams, _TDM_Sky;
            float4 _TDM_Lights[16]; float _TDM_LightN; float4 _TDM_Lamp;
            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float3 wp : TEXCOORD0; };
            v2f vert (appdata v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.wp = mul(unity_ObjectToWorld, v.vertex).xyz; return o; }
            float2 grad(float2 p, float t)
            {
                // tổng vài sóng sin lệch hướng: trả về độ dốc (dh/dx, dh/dz)
                float2 g = 0;
                float2 d1 = float2(0.8, 0.6), d2 = float2(-0.5, 0.86), d3 = float2(0.15, -0.99), d4 = float2(-0.93, -0.35);
                g += d1 * cos(dot(p, d1) * 1.7 + t * 1.3) * 0.11;
                g += d2 * cos(dot(p, d2) * 2.9 + t * 1.9) * 0.08;
                g += d3 * cos(dot(p, d3) * 5.3 + t * 2.7) * 0.05;
                g += d4 * cos(dot(p, d4) * 9.1 + t * 3.4) * 0.035;
                return g * _Wave;
            }
            float4 frag (v2f i) : SV_Target
            {
                float t = _Time.y;
                float2 g = grad(i.wp.xz, t);
                float3 n = normalize(float3(-g.x, 1, -g.y));
                float3 v = normalize(_WorldSpaceCameraPos - i.wp);
                float fres = pow(1 - saturate(dot(n, v)), 4) * 0.6 + 0.08;
                float3 refl = lerp(_Shallow.rgb, _TDM_FogColor.rgb * 1.6 + _Shallow.rgb * 0.4, 0.5);
                float3 c = lerp(_Deep.rgb, refl, fres);
                float3 r = reflect(-v, n);
                float acc = 0;
                for (int k = 0; k < 16; k++)
                {
                    if (k >= (int)_TDM_LightN) break;
                    float3 L = _TDM_Lights[k].xyz - i.wp; float d2 = max(dot(L, L), 0.01);
                    float s = saturate(dot(r, L * rsqrt(d2)));
                    acc += _TDM_Lights[k].w * pow(s, 700) * 2.2 / (1 + d2 * 0.02);
                }
                // vệt sáng lấp lánh nhỏ theo gợn (giống ảnh mẫu): đèn trần xa phía trên
                float sp = pow(saturate(dot(r, normalize(float3(0.15, 1, -0.4)))), 160);
                float spark = sp * (0.5 + 0.5 * sin(i.wp.x * 13 + t * 2) * sin(i.wp.z * 11 - t * 1.7));
                c += float3(0.75, 0.9, 1.0) * min(acc + spark * _Glint * 0.35, 0.9); // vệt sáng nhỏ, không cháy trắng cả mảng
                if (_TDM_FogParams.z > 0.5)
                {
                    float d = distance(i.wp, _WorldSpaceCameraPos);
                    float f = saturate((d - _TDM_FogParams.x) / max(0.001, _TDM_FogParams.y - _TDM_FogParams.x));
                    c = lerp(c, _TDM_FogColor.rgb, f);
                }
                return float4(c, 1);
            }
            ENDCG
        }
    }
}
