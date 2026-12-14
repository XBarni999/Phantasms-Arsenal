Shader "PhantasmsArsenal/PoseidonJet"
{
 Properties {
    _Launch ("Launch", Float) = 0
    _Flow ("Motion", Vector) = (0,0,0,0)
 }
 SubShader
 {
  Tags { "Queue"="Transparent+4" "RenderType"="Transparent" "DisableBatching"="True" }
  Pass
  {
   Blend One OneMinusSrcAlpha
   Cull Off
   ZWrite Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _CameraOpaqueTexture;
   float4 _CameraOpaqueTexture_TexelSize;
   float _Launch;
   float4 _Flow;
   struct V { float4 vertex:POSITION; float3 normal:NORMAL; float2 uv:TEXCOORD0; };
   struct P { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float4 screen:TEXCOORD1; float gain:TEXCOORD2; };
   P vert(V v)
   {
       P o;
       o.pos=UnityObjectToClipPos(v.vertex);
       o.screen=ComputeScreenPos(o.pos);
       o.uv=v.uv;
       float face=dot(normalize(WorldSpaceViewDir(v.vertex)),UnityObjectToWorldNormal(v.normal));
       o.gain=face*face;
       return o;
   }
   float4 frag(P p):SV_Target
   {
       float x=p.uv.x, y=p.uv.y*2-1, t=_Flow.y+.25*_Time.y;
       if(x>1.5)
       {
           float2 q=(p.uv-float2(2.5,.5))*2;
           return float4(float3(1,.38,.11)*exp(-10*dot(q,q))*p.gain*lerp(.48,6,_Launch),0);
       }
       x/=lerp(.56,.96,_Flow.x)+.047*sin(14*t)+.027*cos(27*t);
       y*=lerp(.84,1.16,_Flow.x);
       y+=x*(.11*sin(16*x-12*t)+.065*sin(29*x-18*t));
       float a=sin(31*x-23*t+5*y)+.48*sin(58*x-41*t+8*y);
       float b=cos(42*x-33*t-8*y+.9*a)+.32*sin(141*x-62*t);
       float d=abs(y+.083*x*b)/(.31+.15*x+.055*a);
       float fade=(1-smoothstep(.16,1,x+.045*b))*(1-smoothstep(.68,.99,abs(y)))*p.gain;
       float core=exp(-6*d*d)*(1-smoothstep(.03,.67,x));
       float3 flame=float3(3,2.6,1.94)*core+float3(1.35,.39,.075)*exp(-1.9*d*d);
       float3 warm=float3(.49,.155,.041)*exp(-13*x-3*d*d);
       float veil=fade*exp(-1.8*d*d);
       float2 uv=p.screen.xy/p.screen.w;
       float2 pixel=_CameraOpaqueTexture_TexelSize.xy;
       float strength=saturate(26/max(1,p.screen.w));
       float refraction=step(16,_CameraOpaqueTexture_TexelSize.z)*veil*strength*(1-_Launch);
       float3 scene=tex2D(_CameraOpaqueTexture,uv+float2(a,b)*pixel*(2+3*_Flow.x)*strength).rgb;
       float3 glint=veil*(.021+.012*b)*float3(.83,.91,1);
       return float4(scene*refraction+lerp(warm*fade+glint,flame*fade*(.9+.11*a),_Launch),refraction);
   }
   ENDCG
  }
 }
}
