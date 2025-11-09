Shader "Custom/Matcap"
{
    Properties
    {
        _Matcap("Matcap", 2D) = "white" {}
        _MainTex("MainTex", 2D) = "white" {}
        _Color("Color", Color) = (1, 1, 1, 1)
        [Toggle]_Blink("Blink", Float) = 0
    }
        SubShader
        {
            Tags { "RenderType" = "Opaque"}
            LOD 200

            CGPROGRAM
            #pragma surface surf nolight noambient
            #pragma target 3.0

            sampler2D _Matcap;
            sampler2D _MainTex;
            fixed4 _Color;
            float _Blink;

            struct Input
            {
                float2 uv_MainTex;
                float3 worldNormal;
            };

            UNITY_INSTANCING_BUFFER_START(Props)
            UNITY_INSTANCING_BUFFER_END(Props)

            void surf(Input IN, inout SurfaceOutput o)
            {
                float3 viewNormal = mul((float3x3)UNITY_MATRIX_V, IN.worldNormal);
                float2 MatcapUV = viewNormal.xy * 0.5 + 0.5;
                o.Emission = tex2D(_Matcap, MatcapUV) * tex2D(_MainTex, IN.uv_MainTex) * _Color + (_Blink ? abs(sin(_Time.w * 2)) * 0.5 : 0);
                o.Alpha = 1;
            }

            float4 Lightingnolight(SurfaceOutput s, float3 lightDir, float atten) {
                return float4(0, 0, 0, s.Alpha);
            }
            ENDCG
        }
            FallBack "Diffuse"
}
