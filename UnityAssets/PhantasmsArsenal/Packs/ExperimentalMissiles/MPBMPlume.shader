Shader "PhantasmsArsenal/MPBMPlume"
{
    Properties { _Power ("Intensity", Float) = 1 }
    SubShader
    {
        Tags { "Queue"="Transparent+5" "RenderType"="Transparent" "DisableBatching"="True" }
        Pass
        {
            Blend One One
            ZWrite Off
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _Power;
            struct V { float4 vertex:POSITION; float3 normal:NORMAL; float2 uv:TEXCOORD0; float4 color:COLOR; };
            struct P { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float gain:TEXCOORD1; };
            P vert(V v)
            {
                P o;
                o.pos=UnityObjectToClipPos(v.vertex);
                o.uv=v.uv;
                float3 view=normalize(WorldSpaceViewDir(v.vertex));
                float facing=dot(view,UnityObjectToWorldNormal(v.normal));
                o.gain=facing*facing*v.color.a*_Power;
                return o;
            }
            float4 frag(P p):SV_Target
            {
                float t=_Time.y;
                if(p.uv.x>1.5)
                {
                    float2 q=(p.uv-float2(2.5,0.5))*2;
                    float r=dot(q,q);
                    return float4(p.gain*(float3(4,3.4,2.4)*exp(-10*r)+float3(1,.25,.055)*exp(-5*r)),0);
                }
                float x=p.uv.x;
                float y=p.uv.y*2-1;
                float flow=sin(36*x-19*t+4*y)+0.5*sin(91*x-39*t-8*y)+0.25*sin(173*x-58*t+14*y);
                float wave=cos(31*x+7*x*x+0.24*sin(t*15));
                float width=(.34+.14*sin(x*3.14)+.065*wave+.038*flow)*(1-.64*x);
                float d=abs(y+.042*x*flow)/width;
                float fade=1-smoothstep(.12,1,x+.035*flow);
                float hot=exp(-5*d*d)*(1.5+.46*wave)*(1-smoothstep(.05,.74,x));
                float3 core=lerp(float3(1.9,2.1,2.7),float3(2.3,1.55,.64),smoothstep(0,.28,x));
                float3 glow=float3(1.45,.36,.065)*exp(-1.65*d*d)+float3(.32,.055,.012)*exp(-5*y*y);
                return float4((hot*core+glow)*fade*p.gain*(.66+.04*flow)*(1-smoothstep(.78,1,abs(y))),0);
            }
            ENDCG
        }
    }
}
