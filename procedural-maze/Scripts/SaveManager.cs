
using Godot;
using Godot.Collections;
using System.Collections.Generic;

public partial class SaveManager : Node
{
	private const int CurrentVersion = 1;

	private const string ScorePath = "user://score.bin";
	private const string JsonPath = "user://save.json";

	[Export]
	public float AutosaveInterval { get; set; } = 10.0f;

	private readonly List<ISaveable> saveables = new();

	private double autosaveTimer = 0.0;

	public void SaveScore(int score)
	{
		using FileAccess file = FileAccess.Open(
			ScorePath,
			FileAccess.ModeFlags.Write
		);

		if (file == null)
		{
			GD.PrintErr("Neizdevās saglabāt score.bin");
			return;
		}

		file.Store32((uint)score);

		GD.Print($"Rezultāts {score} saglabāts.");
	}

	public int LoadScore()
	{
		if (!FileAccess.FileExists(ScorePath))
			return 0;

		using FileAccess file = FileAccess.Open(
			ScorePath,
			FileAccess.ModeFlags.Read
		);

		return file != null ? (int)file.Get32() : 0;
	}

	public void SaveJson(string playerName, int level, int score)
	{
		Dictionary data = new()
		{
			["player_name"] = playerName,
			["level"] = level,
			["score"] = score,
			["highscores"] =
				new Godot.Collections.Array { 250, 180, 150 }
		};

		using FileAccess file = FileAccess.Open(
			JsonPath,
			FileAccess.ModeFlags.Write
		);

		if (file != null)
			file.StoreString(Json.Stringify(data, "    "));
	}

	public Dictionary LoadJson()
	{
		if (!FileAccess.FileExists(JsonPath))
			return CreateDefaultData();

		using FileAccess file = FileAccess.Open(
			JsonPath,
			FileAccess.ModeFlags.Read
		);

		if (file == null)
			return CreateDefaultData();

		Json json = new();

		if (json.Parse(file.GetAsText()) != Error.Ok)
		{
			GD.PrintErr(
				$"Bojāts JSON: {json.GetErrorMessage()}"
			);

			return CreateDefaultData();
		}

		if (json.Data.VariantType != Variant.Type.Dictionary)
			return CreateDefaultData();

		return json.Data.AsGodotDictionary();
	}

	private Dictionary CreateDefaultData()
	{
		return new Dictionary
		{
			["player_name"] = "Viesis",
			["level"] = 1,
			["score"] = 0
		};
	}

	public string SlotPath(int slot)
	{
		return $"user://slot{slot}.json";
	}

	public bool SlotExists(int slot)
	{
		return FileAccess.FileExists(SlotPath(slot));
	}

	public void SaveSlotData(int slot, Dictionary data)
	{
		using FileAccess file = FileAccess.Open(
			SlotPath(slot),
			FileAccess.ModeFlags.Write
		);

		if (file == null)
		{
			GD.PrintErr($"Nevar saglabāt {slot}. vietu.");
			return;
		}

		file.StoreString(Json.Stringify(data, "    "));

		GD.Print($"Saglabāta {slot}. vieta.");
	}

	public Dictionary LoadSlotData(int slot)
	{
		if (!SlotExists(slot))
			return new Dictionary();

		using FileAccess file = FileAccess.Open(
			SlotPath(slot),
			FileAccess.ModeFlags.Read
		);

		if (file == null)
			return new Dictionary();

		Json json = new();

		if (json.Parse(file.GetAsText()) != Error.Ok ||
			json.Data.VariantType != Variant.Type.Dictionary)
		{
			return new Dictionary();
		}

		return json.Data.AsGodotDictionary();
	}

	public void DeleteSlot(int slot)
	{
		if (SlotExists(slot))
		{
			DirAccess.RemoveAbsolute(
				ProjectSettings.GlobalizePath(SlotPath(slot))
			);
		}
	}

	public void RegisterSaveable(ISaveable item)
	{
		if (item != null && !saveables.Contains(item))
			saveables.Add(item);
	}

	public void Save(int slot)
	{
		Dictionary allData = new()
		{
			["version"] = CurrentVersion,
			["timestamp"] = Time.GetUnixTimeFromSystem()
		};

		foreach (ISaveable item in saveables)
			allData[item.SaveKey] = item.SaveState();

		SaveSlotData(slot, allData);
	}

	public bool Load(int slot)
	{
		Dictionary allData = LoadSlotData(slot);

		if (allData.Count == 0)
			return false;

		if (!allData.ContainsKey("version") ||
			allData["version"].AsInt32() != CurrentVersion)
		{
			GD.PrintErr("Nesaderīga saglabājuma faila versija.");
			return false;
		}

		foreach (ISaveable item in saveables)
		{
			if (allData.ContainsKey(item.SaveKey) &&
				allData[item.SaveKey].VariantType ==
				Variant.Type.Dictionary)
			{
				item.LoadState(
					allData[item.SaveKey].AsGodotDictionary()
				);
			}
		}

		return true;
	}

	public override void _Process(double delta)
	{
		if (saveables.Count == 0 || AutosaveInterval <= 0)
			return;

		autosaveTimer += delta;

		if (autosaveTimer >= AutosaveInterval)
		{
			autosaveTimer = 0;

			Save(0);

			GD.Print("Autosave pabeigts.");
		}
	}
}
