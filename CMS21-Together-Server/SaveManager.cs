using System;
using System.IO;
using System.Timers;
using Newtonsoft.Json;
using Server.Data;

namespace Server;

public class SaveManager
{
	private static readonly string savePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "save.cms21t");
	private static Timer autosaveTimer;
	private static ServerData serverDataRef;

	public static void InitAutoSave(ServerData data, double intervalMinutes = 5)
	{
		serverDataRef = data;
		autosaveTimer = new Timer(intervalMinutes * 60_000); // minutes -> ms
		autosaveTimer.Elapsed += (s, e) => Save(serverDataRef);
		autosaveTimer.AutoReset = true;
		autosaveTimer.Enabled = true;

		Console.WriteLine($"[AutoSave] Initialisé, sauvegarde toutes les {intervalMinutes} minutes.");
	}
	
	public static void Save(ServerData data)
	{
		try
		{
			var json = JsonConvert.SerializeObject(data, Formatting.Indented);
			File.WriteAllText(savePath, json);
			Console.WriteLine("[ServerSaveManager] Données sauvegardées !");
		}
		catch (Exception ex)
		{
			Console.WriteLine($"[ServerSaveManager] Erreur de sauvegarde : {ex}");
		}
	}

	public static ServerData Load()
	{
		try
		{
			if (!File.Exists(savePath))
			{
				Console.WriteLine("[ServerSaveManager] Aucune sauvegarde trouvée, création d'une nouvelle instance.");
				return new ServerData();
			}

			var json = File.ReadAllText(savePath);
			var data = JsonConvert.DeserializeObject<ServerData>(json);
			Console.WriteLine("[ServerSaveManager] Données chargées !");
			return data ?? new ServerData(); // fallback
		}
		catch (Exception ex)
		{
			Console.WriteLine($"[ServerSaveManager] Erreur de chargement : {ex}");
			return new ServerData();
		}
	}
}