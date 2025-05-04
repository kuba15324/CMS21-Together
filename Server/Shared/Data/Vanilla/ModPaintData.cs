using System;

namespace Server.Shared.Data.Vanilla;

[Serializable]
public struct ModPaintData
{
	public float metal;
	public float roughness;
	public float clearCoat;
	public float normalStrenght;
	public float fresnel;
	public float p_metal;
	public float p_roughness;
	public float p_clearCoat;
	public float p_normalStrenght;
	public float p_fresnel;
}