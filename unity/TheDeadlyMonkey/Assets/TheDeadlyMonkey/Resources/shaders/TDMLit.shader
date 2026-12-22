// Vật liệu chung của game: ánh sáng bán cầu + môi trường như bản web (không dùng đèn của Unity),
// màu đỉnh, ảnh, phát sáng, sương tuyến tính, nén màu Neutral. Chạy được ở Built-in và cả URP (không cần LightMode).
Shader "TDM/Lit"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Texture", 2D) = "white" {}
        _EmissionColor ("Emission", Color) = (0,0,0,0)
        _Metallic ("Metallic", Range(0,1)) = 0
        _Lit ("Lit", Float) = 1
        _VCol ("Vertex color", Float) = 0
        _ToneMap ("Tone map", Float) = 1
        _Fog ("Fog", Float) = 1
        _Cutoff ("Alpha cutoff", Float) = -1
        _BaseBand ("Baseboard band (wallpaper)", Float) = 0
        _Rim ("Rim light (characters)", Float) = 0
        _Cull ("Cull", Float) = 2
        _SrcBlend ("Src", Float) = 1
        _DstBlend ("Dst", Float) = 0
        _ZWrite ("ZWrite", Float) = 1
        _ZTest ("ZTest", Float) = 4
        _OffsetF ("Offset factor", Float) = 0
        _OffsetU ("Offset units", Float) = 0
        _Pools ("Light pools", Float) = 1
        _Baked ("Baked map light (vertex color)", Float) = 0
        _FpClip ("First-person self clip radius", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Cull [_Cull]
            ZWrite [_ZWrite]
            ZTest [_ZTest]
            Blend [_SrcBlend] [_DstBlend]
            Offset [_OffsetF], [_OffsetU]
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma target 3.0
            #include "UnityCG.cginc"
            sampler2D _MainTex; float4 _MainTex_ST;
            float4 _Color, _EmissionColor;
            float _Metallic, _Lit, _VCol, _ToneMap, _Fog, _Cutoff, _BaseBand, _Rim, _FpClip, _Baked, _TDM_BakeDim; // bản 49: _TDM_BakeDim 0..1 làm tối ánh sáng nướng sẵn khi có sự kiện mất điện
            // bản 34: góc nhìn thứ nhất bỏ phần thân mình sát máy quay
            float4 _TDM_Sky, _TDM_Ground, _TDM_FogColor, _TDM_FogParams; // fog: near, far, bật(1/0)
            // bản 14: vũng sáng dưới các đèn trần gần máy quay (xyz vị trí, w cường độ; số đèn theo mức hình)
            float4 _TDM_Lights[16]; float _TDM_LightN, _Pools; float4 _TDM_Pool; float4 _TDM_Lamp; // bản 16: ánh sáng nhẹ quanh máy quay (mất điện vẫn thấy nhân vật) // x nền tối, y độ sáng thêm, z 1/R²
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; float4 color : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 wn : TEXCOORD1; float3 wp : TEXCOORD2; float4 col : COLOR; };
            v2f vert (appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.wn = UnityObjectToWorldNormal(v.normal); o.wp = mul(unity_ObjectToWorld, v.vertex).xyz; o.col = v.color; return o;
            }
            float3 neutral(float3 c)
            {
                const float sc = 0.8 - 0.04; const float desat = 0.15;
                float x = min(c.r, min(c.g, c.b)); float off = x < 0.08 ? x - 6.25 * x * x : 0.04; c -= off;
                float peak = max(c.r, max(c.g, c.b)); if (peak < sc) return c;
                float d = 1.0 - sc; float np = 1.0 - d * d / (peak + d - sc); c *= np / peak;
                float g = 1.0 - 1.0 / (desat * (peak - np) + 1.0); return lerp(c, np.xxx, g);
            }
            float4 frag (v2f i, fixed facing : VFACE) : SV_Target
            {
                // bản 35: chỉ bỏ phần thân mình sát máy quay ở hai bên / phía sau (cổ, lưng, bướu). Phần nằm trước mặt (tay đang vung, đang chống)
                // vẫn vẽ, trừ khi sát mắt dưới 12 cm. Trước đây bỏ cả khối cầu nên tay vung qua gần máy quay bị khuyết một đoạn.
                if (_FpClip > 0)
                {
                    float3 dv = i.wp - _WorldSpaceCameraPos; float dl = length(dv);
                    float3 fw = -UNITY_MATRIX_V[2].xyz; float inFront = dot(dv / max(dl, 1e-4), fw);
                    if (dl < _FpClip && (inFront < 0.35 || dl < 0.12)) discard;
                }
                float4 tex = tex2D(_MainTex, i.uv);
                float4 base = tex * _Color; if (_VCol > 0.5) base *= float4(i.col.rgb, 1);
                if (_BaseBand > 0.5 && i.wp.y < 0.13) base.rgb = float3(0.36, 0.28, 0.16) * (0.85 + 0.15 * step(0.11, i.wp.y));
                clip(base.a - _Cutoff);
                float3 c = base.rgb;
                if (_Lit > 0.5)
                {
                    float3 n = normalize(i.wn) * (facing > 0 ? 1 : -1);
                    float3 irr = lerp(_TDM_Ground.rgb, _TDM_Sky.rgb, 0.5 * n.y + 0.5);
                    c = c * (1 - _Metallic) * irr + c * _Metallic * irr * 0.3;
                }
                // bản 49: mặt map đã nướng sáng không cần cộng vũng sáng từng điểm ảnh (phần nặng nhất của GPU vì phủ kín màn hình)
                if (_Baked > 0.5) c *= 1.76 * (1 - _TDM_BakeDim); // màu đỉnh lưu chia đôi (BAKE_SCALE) x 0,88
                else if (_TDM_LightN > 0.5 && _Pools > 0.5)
                {
                    float3 pn = normalize(i.wn) * (facing > 0 ? 1 : -1); float acc = 0;
                    for (int k = 0; k < 16; k++)
                    {
                        if (k >= (int)_TDM_LightN) break;
                        float3 L = _TDM_Lights[k].xyz - i.wp; float d2 = max(dot(L, L), 0.01);
                        float ndl = saturate(dot(pn, L * rsqrt(d2)) * 0.6 + 0.4);
                        acc += _TDM_Lights[k].w * ndl / (1 + d2 * _TDM_Pool.z);
                    }
                    c *= _TDM_Pool.x + _TDM_Pool.y * acc * float3(1, 0.95, 0.82);
                }
                if (_Lit > 0.5 && _TDM_Lamp.w > 0.001)
                {
                    float3 ln = normalize(i.wn) * (facing > 0 ? 1 : -1);
                    float3 LL = _TDM_Lamp.xyz - i.wp; float ld2 = max(dot(LL, LL), 0.01);
                    float lw = saturate(dot(ln, LL * rsqrt(ld2)) * 0.5 + 0.5);
                    c += base.rgb * _TDM_Lamp.w * lw / (1 + ld2 * 0.07) * float3(0.85, 0.9, 1.0);
                }
                // bản 20: viền sáng nhẹ cho nhân vật (quái lông sẫm không còn thành bóng đen thui khi ngược sáng)
                if (_Rim > 0.001)
                {
                    float3 rn = normalize(i.wn) * (facing > 0 ? 1 : -1); float3 vd = normalize(_WorldSpaceCameraPos - i.wp);
                    float rim = pow(1 - saturate(dot(rn, vd)), 2.2); // ×1,14 ở dưới ≈ mũ 2,5
                    c += _Rim * (0.04 + 0.5 * pow(rim, 1.14)) * float3(1.0, 0.92, 0.78); // bản 21: viền sáng không phụ thuộc màu lông (lông gần đen thì viền vẫn thấy)
                }
                c += _EmissionColor.rgb;
                if (_ToneMap > 0.5) c = neutral(c);
                if (_Fog > 0.5 && _TDM_FogParams.z > 0.5)
                {
                    float d = distance(i.wp, _WorldSpaceCameraPos);
                    float f = saturate((d - _TDM_FogParams.x) / max(0.001, _TDM_FogParams.y - _TDM_FogParams.x));
                    c = lerp(c, _TDM_FogColor.rgb, f);
                }
                return float4(c, base.a);
            }
            ENDCG
        }
    }
}
