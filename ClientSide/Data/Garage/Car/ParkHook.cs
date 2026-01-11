using System.Collections;
using System.Text;
using CMS.Managers;
using CMS21Together.ClientSide.Data.Handle;
using CMS21Together.Shared.Data.Vanilla.Cars;
using HarmonyLib;
using MelonLoader;
using UnityEngine;

namespace CMS21Together.ClientSide.Data.Garage.Car;

[HarmonyPatch]
public static class ParkHook
{
	public static bool listen = true;

	[HarmonyPatch(typeof(NotificationCenter._MoveCarToParking_d__19), nameof(NotificationCenter._MoveCarToParking_d__19.MoveNext))]
	[HarmonyPostfix]
	public static void MoveCarToParkingHook(NotificationCenter._MoveCarToParking_d__19 __instance, bool __result)
	{
		if (__result) return; // handle only last call
		if (!Client.Instance.isConnected || !listen) { listen = true; return;}
		
		StringBuilder sb = new StringBuilder();
		sb.AppendLine("--------------------");
		sb.AppendLine("bool ParkingManager+_MoveCarToGarage_d__21::MoveNext()");
		sb.Append("- __instance: ")
			.AppendLine($"  {__instance.ToString()}: ")
			.AppendLine("  - carLoader: " + __instance.carLoader.ToString())
			.AppendLine("  - _garageLoader_5__2: " + __instance._garageLoader_5__2)
			.AppendLine("  - __1__state: " + __instance.__1__state)
			.AppendLine("  - __2__current: " + __instance.__2__current)
			.AppendLine("  - __4__this: " + __instance.__4__this);
		MelonLogger.Msg($"[ParkHook] SaveCarInParking car: {__instance.carLoader.carToLoad}");
		
		MelonCoroutines.Start(AddCarToParkHook(__instance.carLoader.placeNo));
	}

	private static IEnumerator AddCarToParkHook(int placeNo)
	{
		yield return new WaitForEndOfFrame();
		int i = 0;
		while (i < 10)
		{
			yield return new WaitForSeconds(0.10f);
			i++;
		}
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		
		ClientSend.AddCarToParkPacket(placeNo);
	}

	// [HarmonyPatch(typeof(NotificationCenter._MoveCarToGarage_d__18), nameof(NotificationCenter._MoveCarToGarage_d__18.MoveNext))]
	// [HarmonyPostfix]
	// public static void MoveCarToGarageHook2(NotificationCenter._MoveCarToGarage_d__18 __instance, bool __result)
	// {
	// 	if (!Client.Instance.isConnected) return;
	// 	StringBuilder sb = new StringBuilder();
	// 	sb.AppendLine("--------------------");
	// 	sb.AppendLine("bool ParkingManager+_MoveCarToGarage_d__21::MoveNext()");
	// 	sb.Append("- __instance: ")
	// 		.AppendLine($"  {__instance.ToString()}: ")
	// 		.AppendLine("  - _carLoader_5__3: " + __instance._carLoader_5__3.ToString())
	// 		.AppendLine("  - _freePlaceIndex_5__2: " + __instance._freePlaceIndex_5__2)
	// 		.AppendLine("  - __1__state: " + __instance.__1__state)
	// 		.AppendLine("  - __2__current: " + __instance.__2__current);
	// 	sb.Append("- Return value: ").AppendLine(__result.ToString());

	// 	MelonLogger.Msg($"[ParkHook] Remove car detected. index: {__instance._freePlaceIndex_5__2}");
	// 	//ClientSend.RemoveCarFromParkPacket(index);
	// }

	[HarmonyPatch(typeof(ParkingManager._MoveCarToGarage_d__21), nameof(ParkingManager._MoveCarToGarage_d__21.MoveNext))]
	[HarmonyPostfix]
	public static void MoveCarToGarageHook(ParkingManager._MoveCarToGarage_d__21 __instance, bool __result)
	{
		if (!Client.Instance.isConnected) return;
		StringBuilder sb = new StringBuilder();
		sb.AppendLine("--------------------");
		sb.AppendLine("bool ParkingManager+_MoveCarToGarage_d__21::MoveNext()");
		sb.Append("- __instance: ")
			.AppendLine($"  {__instance.ToString()}: ")
			.AppendLine("  - placeNo: " + __instance.placeNo)
			.AppendLine("  - saveIndex: " + __instance.saveIndex)
			.AppendLine("  - __1__state: " + __instance.__1__state)
			.AppendLine("  - __2__current: " + __instance.__2__current)
			.AppendLine("  - __4__this: " + __instance.__4__this)
			.AppendLine("  - _isCarLoaded_5__3: " + __instance._isCarLoaded_5__3)
			.AppendLine("  - _parkingSpace_5__2: " + __instance._parkingSpace_5__2);
		sb.Append("- Return value: ").AppendLine(__result.ToString());

		MelonLogger.Msg($"[ParkHook] Remove car detected. index: {__instance.placeNo}");
		//ClientSend.RemoveCarFromParkPacket(index);
	}

	public static IEnumerator AddCarToPark(int placeNo)
	{
		while (!ClientData.GameReady)
			yield return new WaitForSeconds(0.25f);
		yield return new WaitForEndOfFrame();

		MelonLogger.Msg($"[ParkHook] Received add car packet from server. placeNo: {placeNo}");
		listen = false;
		GameManager.Instance.GameDataManager.SaveCarInParking(car.ToGame(), index);
	}

	public static IEnumerator RemoveCarFromPark(int index)
	{
		while (!ClientData.GameReady)
			yield return new WaitForSeconds(0.25f);
		yield return new WaitForEndOfFrame();

		listen = false;
		
		MelonLogger.Msg($"[ParkHook] Received remove car packet. index: {index}");
		ParkingCarPlaceManager.RemoveCar(index);
	}
}