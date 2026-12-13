texture lightMask;
sampler mainSampler : register(s0);
sampler lightSampler = sampler_state{Texture = <lightMask>;};

float4 PixelShaderFunction(float4 position : SV_Position, float4 color : COLOR0, float2 texCoord : TEXCOORD0) : SV_TARGET0
{
	float4 mainColor = tex2D(mainSampler, texCoord);
	float4 lightColor = tex2D(lightSampler, texCoord);

    return mainColor * lightColor;
}

technique Technique1
{
    pass Pass1
    {
#if SM4
		PixelShader = compile ps_4_0_level_9_1 PixelShaderFunction();
#elif SM3
		PixelShader = compile ps_3_0 PixelShaderFunction();
#else
		PixelShader = compile ps_2_0 PixelShaderFunction();
#endif
    }
}
