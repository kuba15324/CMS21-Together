using System;
using System.Threading;
using Server;
using Server.Shared.Data;

public static class Program
{
	private static Server.Server server;
	private static bool isRunning = true;

	public static void Main(string[] args)
	{
		Console.Title = "CMS21 Dedicated Server";

		// Gestion de la fermeture (Ctrl+C)
		Console.CancelKeyPress += (sender, e) =>
		{
			Console.WriteLine("Arrêt du serveur...");
			isRunning = false;
			 server.CloseServer();
			e.Cancel = true; // Empêche la fermeture brutale
		};

		server = new Server.Server();
		server.StartServer(NetworkType.TCP);

		Console.WriteLine("Serveur démarré. Appuyez sur Ctrl+C pour arrêter.");

		// Boucle principale
		while (isRunning)
		{
			ThreadManager.UpdateThread();

			// Dors pour éviter de surcharger le CPU (ex: 1000 FPS → 1ms de pause)
			Thread.Sleep(1);
		}

		Console.WriteLine("Serveur arrêté proprement.");
	}
}