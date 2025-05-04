using System;
using System.Threading;
using Server.Data;
using Server.Shared.Data;

namespace Server;

public static class Program
{
	private static bool isRunning = true;
	public const string GAME_VERSION = "1.0.37.hf2";
	public const string MOD_VERSION = "0.5.0";

	public static void Main(string[] args)
	{
		Console.Title = "CMS21 Dedicated Server";
		
		Console.CancelKeyPress += (sender, e) =>
		{
			isRunning = false;
			 Server.Instance.CloseServer();
			e.Cancel = true;
		};

		ConfigManager.LoadConfig();
		Server.Instance = new Server();
		Server.Instance.StartServer(NetworkType.TCP);

		Console.WriteLine("Serveur started. Press Ctrl+C to shutdown.");

		// Boucle principale
		while (isRunning)
		{
			ThreadManager.UpdateThread();
			Thread.Sleep(2);
		}
		
		SaveManager.Save(ServerData.Instance);
	}
}