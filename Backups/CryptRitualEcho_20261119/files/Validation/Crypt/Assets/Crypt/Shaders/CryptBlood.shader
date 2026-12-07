Shader "VampireHunter/CryptBlood"
{
    Properties { [MainColor] _BaseColor("Blood",Color)=(.16,.004,.008,.8) }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct A{float4 positionOS:POSITION;float4 color:COLOR;};
            struct V{float4 positionCS:SV_POSITION;float4 color:COLOR;};
            CBUFFER_START(UnityPerMaterial)
            float4 _BaseColor;
            CBUFFER_END
            V vert(A i){V o;o.positionCS=TransformObjectToHClip(i.positionOS.xyz);o.color=i.color;return o;}
            half4 frag(V i):SV_Target{return _BaseColor*i.color;}
            ENDHLSL
        }
    }
}
