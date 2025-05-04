using System;
using System.Threading;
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

		// Gestion de la fermeture (Ctrl+C)
		Console.CancelKeyPress += (sender, e) =>
		{
			Console.WriteLine("Arrêt du serveur...");
			isRunning = false;
			 Server.Instance.CloseServer();
			e.Cancel = true; // Empêche la fermeture brutale
		};

		Server.Instance = new Server();
		Server.Instance.StartServer(NetworkType.TCP);

		Console.WriteLine("Serveur démarré. Appuyez sur Ctrl+C pour arrêter.");

		// Boucle principale
		while (isRunning)
		{
			ThreadManager.UpdateThread();
			Thread.Sleep(2);
		}
	}
}