
using Godot;

[GlobalClass]
public partial class ModuleInfo : Resource
{
	[Export]
	public string ModuleName { get; set; } = "Algoritmi";

	[Export]
	public int LessonCount { get; set; } = 6;

	[Export(PropertyHint.MultilineText)]
	public string Description { get; set; } =
		"Datu saglabāšana, procedurālā ģenerēšana un algoritmu efektivitāte.";
}
