using System;
using System.IO;
using Server.Shared.Data;

namespace Server;

public class ConfigManager
{
	private static readonly string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "gamemode.ini");
	public static string CurrentGamemode { get; private set; } = "sandbox";

	public static void LoadConfig()
	{
		if (!File.Exists(configPath))
		{
			Console.WriteLine("gamemode.ini not found. Using default gamemode.");
			return;
		}

		var lines = File.ReadAllLines(configPath);
		foreach (var line in lines)
		{
			if (line.StartsWith("gamemode=", StringComparison.OrdinalIgnoreCase))
			{
				CurrentGamemode = line.Split('=')[1].Trim();
				Console.WriteLine($"Gamemode loaded from config: {CurrentGamemode}");
				return;
			}
		}

		Console.WriteLine("No gamemode entry found. Using default.");
	}

	public static Gamemode GetGamemode()
	{
		switch (CurrentGamemode)
		{
			case "sandbox":
				return Gamemode.Sandbox;
			case "expert":
				return Gamemode.Expert;
			case "normal":
				return Gamemode.Normal;
			case "easy":
				return Gamemode.Easy;
			default:
				return Gamemode.Sandbox;
		}
	}
}