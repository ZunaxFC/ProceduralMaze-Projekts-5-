
using Godot;
using Godot.Collections;

public partial class PlayerProfile : Node, ISaveable
{
	public string SaveKey => "player_profile";

	public string PlayerName { get; set; } = "Anna";

	public int BestLevel { get; set; } = 1;

	public int TotalXp { get; set; } = 0;

	public Dictionary SaveState()
	{
		return new Dictionary
		{
			["name"] = PlayerName,
			["best_level"] = BestLevel,
			["total_xp"] = TotalXp
		};
	}

	public void LoadState(Dictionary state)
	{
		if (state.ContainsKey("name"))
			PlayerName = state["name"].AsString();

		if (state.ContainsKey("best_level"))
			BestLevel = state["best_level"].AsInt32();

		if (state.ContainsKey("total_xp"))
			TotalXp = state["total_xp"].AsInt32();
	}
}
