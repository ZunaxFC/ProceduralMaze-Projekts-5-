
using Godot.Collections;

public interface ISaveable
{
	string SaveKey { get; }

	Dictionary SaveState();

	void LoadState(Dictionary state);
}
