using System;
using System.Collections.Generic;
using Server.Shared.Data.Vanilla.GarageTool;

namespace Server.Shared.Data.Vanilla.Cars;

[Serializable]
public class ModNewCarData
{
	public float AdditionalCarRot;
	public List<ModBodyPartData> BodyPartsData;
	public ModBonusPartsData BonusPartsData;
	public ModCarInfoData CarInfoData;
	public string carToLoad;
	public ModColor color;
	public int configVersion;
	public bool customerCar;
	public int jobID;
	public ModTuningData ecuData;
	public ModEngineData EngineData;
	public string engineSwap;
	public ModColor factoryColor;
	public ModPaintType factoryPaintType;
	public float finalDriveRatio;
	public ModFluidsData FluidsData;
	public List<float> gearRatio;
	public bool HasCustomPaintType;
	public ModHeadLampAlignmentData HeadLampLeftAlignmentData;
	public ModHeadLampAlignmentData HeadlampRightAlignmentData;
	public int index;
	public ModLicencePlatesData LicencePlatesData;
	public bool LightsOn;
	public int measuredDragIndex;
	public int orderConnection;
	public ModPaintData PaintData;
	public List<ModPartData> PartData;
	public List<int> rimsSize;
	public List<int> tiresET;
	public List<int> tiresSize;
	public ModToolsData ToolsData;
	public string UId;
	public ModWheelsAlignmentData wheelsAlignmentData;
	public List<int> wheelsWidth;

	public int carPosition;
}