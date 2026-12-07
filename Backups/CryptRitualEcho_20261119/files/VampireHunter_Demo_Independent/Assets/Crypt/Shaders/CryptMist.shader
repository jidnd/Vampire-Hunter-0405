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
                // Wide, low-contrast bands read as still floor mist; the earlier tight radial edge made every quad a round puff.
                float bx=saturate((.5-abs(i.uv.x-.5))*2.6);
                float by=saturate((.5-abs(i.uv.y-.5))*3.2);
                float edge=pow(bx*by,.7);
                float wave=.5+.5*sin(i.world.x*.7+sin(i.world.z*.5+_Time.y*.07)*2+_Time.y*.12);
                float grain=.82+.18*sin(i.world.x*1.7+i.world.z*2.3+sin(i.world.z*.9+_Time.y*.1)*2);
                return half4(_Color.rgb,_Color.a*edge*grain*(.4+.6*wave));
            }
            ENDHLSL
        }
    }
}
