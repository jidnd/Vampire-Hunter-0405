Shader "VampireHunter/CryptMist"
{
    Properties { _Color("Mist", Color)=(.22,.28,.34,.13) }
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
            struct A { float4 positionOS:POSITION; float2 uv:TEXCOORD0; };
            struct V { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; float3 world:TEXCOORD1; };
            CBUFFER_START(UnityPerMaterial)
            float4 _Color;
            CBUFFER_END
            V vert(A i){V o;o.world=TransformObjectToWorld(i.positionOS.xyz);o.positionCS=TransformWorldToHClip(o.world);o.uv=i.uv;return o;}
            half4 frag(V i):SV_Target
            {
                float edge=saturate((.5-abs(i.uv.x-.5))*5)*saturate((.5-abs(i.uv.y-.5))*5);
                float wave=.5+.5*sin(i.world.x*.7+sin(i.world.z*.5+_Time.y*.07)*2+_Time.y*.12);
                return half4(_Color.rgb,_Color.a*edge*(.35+.65*wave));
            }
            ENDHLSL
        }
    }
}
