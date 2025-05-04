using System;

namespace Server.Shared.Data.Vanilla;

[Serializable]
public class ModColor
{
	public float r;
	public float g;
	public float b;
	public float a;

	public ModColor()
	{
	}

	public ModColor(float r, float g, float b, float a)
	{
		this.r = r;
		this.g = g;
		this.b = b;
		this.a = a;
	}
}