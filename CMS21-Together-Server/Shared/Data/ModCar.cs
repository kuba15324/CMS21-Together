using System;

namespace Server.Shared.Data;

[Serializable]
public class ModCar
{
	public int carLoaderID;
	public string carID;
	public int configVersion;
	public int carPosition;
	public bool customerCar;

	public bool isReady;
	public bool needResync;
	public bool isFromServer;

	public ModCar(int _carLoaderID, string _carID, int _configVersion, int _carPosition = -1, bool _customerCar = false)
	{
		carLoaderID = _carLoaderID;
		carID = _carID;
		carPosition = _carPosition;
		configVersion = _configVersion;
		customerCar = _customerCar;

		isFromServer = false;
		isReady = false;
	}
}