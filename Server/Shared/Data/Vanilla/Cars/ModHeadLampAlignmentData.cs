using System;

namespace Server.Shared.Data.Vanilla.Cars;

[Serializable]
public struct ModHeadLampAlignmentData
{
	public float Horizontal;
	public float Vertical;

	public ModHeadLampAlignmentData(HeadlampAlignmentData data)
	{
		Horizontal = data.Horizontal;
		Vertical = data.Vertical;
	}

	public HeadlampAlignmentData ToGame()
	{
		var data = new HeadlampAlignmentData();
		data.Horizontal = Horizontal;
		data.Vertical = Vertical;

		return data;
	}
}