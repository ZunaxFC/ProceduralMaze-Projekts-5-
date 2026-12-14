
using Godot;
using Godot.Collections;

public partial class FileDemo : Node
{
	public override void _Ready()
	{
		SaveManager manager = GetNodeOrNull<SaveManager>("SaveManager");

		if (manager == null)
		{
			manager = new SaveManager { Name = "SaveManager" };
			AddChild(manager);
		}

		PlayerProfile profile = GetNodeOrNull<PlayerProfile>("PlayerProfile");

		if (profile == null)
		{
			profile = new PlayerProfile { Name = "PlayerProfile" };
			AddChild(profile);
		}

		// 5.1 Teksta faila saglabāšana
		const string textPath = "user://save.txt";

		using (FileAccess writeFile = FileAccess.Open(
			textPath, FileAccess.ModeFlags.Write))
		{
			if (writeFile != null)
				writeFile.StoreString("Sveiks, fails!");
		}

		// Teksta faila nolasīšana
		if (FileAccess.FileExists(textPath))
		{
			using FileAccess readFile = FileAccess.Open(
				textPath, FileAccess.ModeFlags.Read);

			if (readFile != null)
				GD.Print(readFile.GetAsText());
		}

		// 5.1 Bināro datu saglabāšana
		manager.SaveScore(150);

		int score = manager.LoadScore();
		GD.Print("Rezultāts: ", score);

		// 5.2 JSON saglabāšana un ielāde
		manager.SaveJson("Anna", 5, 150);

		Dictionary data = manager.LoadJson();

		GD.Print("Spēlētājs: ", data["player_name"]);
		GD.Print("Līmenis: ", data["level"]);
		GD.Print("Punkti: ", data["score"]);

		// 5.3 Saglabāšanas vietas
		manager.RegisterSaveable(profile);

		profile.PlayerName = "Anna";
		profile.BestLevel = 5;
		profile.TotalXp = 320;

		manager.Save(1);

		profile.PlayerName = "Jānis";
		profile.BestLevel = 9;
		profile.TotalXp = 850;

		manager.Save(2);

		manager.Load(1);

		GD.Print("Ielādēts spēlētājs: ", profile.PlayerName);
		GD.Print("XP: ", profile.TotalXp);
	}
}
