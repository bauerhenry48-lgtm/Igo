Shader "Custom/ColorAdd"
{
	Properties{
		_Color("Main Color", Color) = (1,1,1,0.5)
		[PerRendererData] _MainTex("Texture", 2D) = "white" { }
	}
		SubShader{
		Tags{
		"Queue" = "AlphaTest" 
		"PreviewType" = "Plane"
		"CanUseSpriteAtlas" = "True"
		"RenderType" = "TransparentCutout"
		}

		Pass{
		Cull Off
		Lighting Off
		ZWrite On
		Blend SrcAlpha OneMinusSrcAlpha

		CGPROGRAM
#pragma vertex Light_VS
#pragma fragment LightPS

#include "UnityCG.cginc"

		fixed4 _Color;
	sampler2D _MainTex;

	struct appdata_base2 {
		float4 vertex : POSITION;
		float3 normal : NORMAL;
		float4 texcoord : TEXCOORD0;
		fixed4 color : COLOR;
	};

	struct v2f {
		float4 pos : SV_POSITION;
		float2 uv : TEXCOORD0;
		float2 len : TEXCOORD1;
		float4 color : COLOR0;
	};

	float4 _MainTex_ST;

	v2f Light_VS(appdata_base2 v)
	{
		v2f o;
		o.pos = UnityObjectToClipPos(v.vertex);
		o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
		o.len.x = o.pos.z;
		o.len.y = 0.0f;
		o.color = v.color;
		return o;
	}

	fixed4 LightPS(v2f i) : SV_Target
	{
		fixed4 texcol = tex2D(_MainTex, i.uv);
		float a = texcol.a;
		texcol += i.color;
		texcol.a = a*i.color.a;
		return texcol;
	}
		ENDCG

	}
	}
}
