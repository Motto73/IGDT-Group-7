Shader "Unlit/BakeWorldPos"
{
    Properties
    {
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            ZWrite Off
            ZTest Always
            Cull Off
            Blend Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile _ DOTS_INSTANCING_ON

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv     : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos      : SV_POSITION;
                float3 worldPos : TEXCOORD0;
                float2 uv       : TEXCOORD1;
            };


            v2f vert(appdata v)
            {
                v2f o;

                //UV -> clip space
                o.pos = float4(v.uv * 2 - 1, 0, 1);
                float4 world = mul(unity_ObjectToWorld, v.vertex);
                o.worldPos = world.xyz;

                o.uv = v.uv;

                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                return float4(i.worldPos, 1);
            }
            ENDHLSL
        }
    }
}
