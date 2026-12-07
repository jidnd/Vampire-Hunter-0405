Shader "VampireHunter/CryptVein"
{
    Properties { [MainColor] _BaseColor("Blood in stone",Color)=(.6,.008,.018,.65) }
    SubShader
    {
        Tags { "Queue"="Transparent+2" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend SrcAlpha One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct A{float4 positionOS:POSITION;float2 uv:TEXCOORD0;};
            struct V{float4 positionCS:SV_POSITION;float2 uv:TEXCOORD0;};
            CBUFFER_START(UnityPerMaterial)
            float4 _BaseColor;
            CBUFFER_END
            V vert(A i){V o;o.positionCS=TransformObjectToHClip(i.positionOS.xyz);o.uv=i.uv;return o;}
            half4 frag(V i):SV_Target
            {
                float edge=pow(saturate(1-abs(i.uv.y-.5)*2),1.4);
                float grain=.7+.3*sin(i.uv.x*51+sin(i.uv.x*13)*2);
                float heartbeat=.78+.22*pow(saturate(sin(i.uv.x*1.7-_Time.y*2.2)),5);
                return half4(_BaseColor.rgb,_BaseColor.a*edge*grain*heartbeat);
            }
            ENDHLSL
        }
    }
}
