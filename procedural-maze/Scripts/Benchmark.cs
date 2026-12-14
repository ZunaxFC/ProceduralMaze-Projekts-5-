
using Godot;
using System.Collections.Generic;

public partial class Benchmark : Node
{
	[Export] public bool UseDictionaryLookup { get; set; } = false;
	[Export] public int ObjectCount { get; set; } = 800;

	private readonly List<Vector2I> activeCells = new();
	private readonly Dictionary<Vector2I, int> cellLookup = new();
	private double logTimer;
	private int lastCount = -1;
	private bool previousSpace = false;

	public override void _Ready()
	{
		RunComplexityTest(200);
		RunComplexityTest(2000);
		CompareSearchStructures();
		RebuildCollections();
	}

	private void RebuildCollections()
	{
		activeCells.Clear();
		cellLookup.Clear();

		for (int i = 0; i < ObjectCount; i++)
		{
			Vector2I pos = new(i % 40, i / 40);
			activeCells.Add(pos);
			cellLookup[pos] = i;
		}
		lastCount = ObjectCount;
	}

	public override void _Process(double delta)
	{
		if (lastCount != ObjectCount)
			RebuildCollections();

		bool spaceNow = Input.IsKeyPressed(Key.Space);
		if (spaceNow && !previousSpace)
		{
			UseDictionaryLookup = !UseDictionaryLookup;
			GD.Print($"Dictionary režīms: {UseDictionaryLookup}");
		}
		previousSpace = spaceNow;

		ulong start = Time.GetTicksUsec();
		int found = 0;

		if (!UseDictionaryLookup)
		{
			for (int i = 0; i < activeCells.Count; i++)
			{
				Vector2I target = activeCells[i];

				for (int j = 0; j < activeCells.Count; j++)
				{
					if (activeCells[j] == target)
					{
						found++;
						break;
					}
				}
			}
		}
		else
		{
			for (int i = 0; i < activeCells.Count; i++)
			{
				if (cellLookup.ContainsKey(activeCells[i]))
					found++;
			}
		}

		ulong elapsed = Time.GetTicksUsec() - start;
		logTimer += delta;

		if (logTimer >= 1.0)
		{
			logTimer = 0;
			string mode = UseDictionaryLookup
				? "Dictionary O(n)"
				: "List ligzdotais O(n²)";

			GD.Print($"N={ObjectCount} | {mode}: {elapsed} μs | FPS={Engine.GetFramesPerSecond()} | found={found}");
		}
	}

	private void RunComplexityTest(int n)
	{
		List<int> data = new(n);

		for (int i = 0; i < n; i++)
			data.Add(i % 50);

		ulong t0 = Time.GetTicksUsec();
		long linear = LinearPass(data);
		ulong linearTime = Time.GetTicksUsec() - t0;

		ulong t1 = Time.GetTicksUsec();
		long quadratic = QuadraticPass(data);
		ulong quadraticTime = Time.GetTicksUsec() - t1;

		GD.Print($"n={n} | O(n): {linearTime} μs | O(n²): {quadraticTime} μs");
	}

	private long LinearPass(List<int> data)
	{
		long sum = 0;

		for (int i = 0; i < data.Count; i++)
			sum += data[i];

		return sum;
	}

	private long QuadraticPass(List<int> data)
	{
		long matches = 0;

		for (int i = 0; i < data.Count; i++)
		{
			for (int j = 0; j < data.Count; j++)
			{
				if (data[i] == data[j])
					matches++;
			}
		}

		return matches;
	}

	private void CompareSearchStructures()
	{
		List<int> list = new();
		Dictionary<int, int> dictionary = new();

		for (int i = 0; i < 10000; i++)
		{
			list.Add(i);
			dictionary[i] = i;
		}

		const int target = 9999;
		const int repeats = 1000;

		ulong t0 = Time.GetTicksUsec();

		for (int i = 0; i < repeats; i++)
			_ = list.Contains(target);

		ulong listTime = Time.GetTicksUsec() - t0;

		ulong t1 = Time.GetTicksUsec();

		for (int i = 0; i < repeats; i++)
			_ = list.BinarySearch(target);

		ulong binaryTime = Time.GetTicksUsec() - t1;

		ulong t2 = Time.GetTicksUsec();

		for (int i = 0; i < repeats; i++)
			_ = dictionary.ContainsKey(target);

		ulong dictionaryTime = Time.GetTicksUsec() - t2;

		GD.Print($"List: {listTime} μs | BinarySearch: {binaryTime} μs | Dictionary: {dictionaryTime} μs");
	}
}
