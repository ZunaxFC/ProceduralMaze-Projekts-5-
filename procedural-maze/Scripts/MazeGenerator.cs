
using Godot;
using System;
using System.Collections.Generic;
using System.Text;

public class MazeGenerator
{
	public const int Width = 15;
	public const int Height = 15;

	private readonly int[,] grid = new int[Width, Height];

	public Vector2I StartPos { get; } = new(1, 1);

	public Vector2I ExitPos { get; } =
		new(Width - 2, Height - 2);

	public int GetCell(int x, int y)
	{
		return grid[x, y];
	}

	public void GenerateOnce(int seed)
	{
		Random rng = new(seed);

		for (int x = 0; x < Width; x++)
		{
			for (int y = 0; y < Height; y++)
			{
				grid[x, y] = 1;
			}
		}

		int px = StartPos.X;
		int py = StartPos.Y;

		grid[px, py] = 0;

		for (int step = 0; step < 220; step++)
		{
			int dir = rng.Next(0, 4);

			if (dir == 0 && px > 1)
				px--;

			else if (dir == 1 && px < Width - 2)
				px++;

			else if (dir == 2 && py > 1)
				py--;

			else if (dir == 3 && py < Height - 2)
				py++;

			grid[px, py] = 0;
		}

		// Nodrošinām ceļu līdz izejai.
		for (int x = StartPos.X; x <= ExitPos.X; x++)
			grid[x, StartPos.Y] = 0;

		for (int y = StartPos.Y; y <= ExitPos.Y; y++)
			grid[ExitPos.X, y] = 0;

		grid[ExitPos.X, ExitPos.Y] = 0;
	}

	public int GenerateValidMaze(int baseSeed)
	{
		int attempts = 0;

		do
		{
			GenerateOnce(baseSeed + attempts);
			attempts++;
		}
		while (!IsExitReachable() && attempts < 100);

		GD.Print(
			$"Izejams labirints; mēģinājumi: {attempts}"
		);

		return attempts;
	}

	public bool IsExitReachable()
	{
		bool[,] visited = new bool[Width, Height];

		FloodFill(StartPos.X, StartPos.Y, visited);

		return visited[ExitPos.X, ExitPos.Y];
	}

	private void FloodFill(int x, int y, bool[,] visited)
	{
		if (x < 0 || x >= Width || y < 0 || y >= Height)
			return;

		if (grid[x, y] != 0 || visited[x, y])
			return;

		visited[x, y] = true;

		FloodFill(x + 1, y, visited);
		FloodFill(x - 1, y, visited);
		FloodFill(x, y + 1, visited);
		FloodFill(x, y - 1, visited);
	}

	public List<Vector2I> GetFreeFloorCells()
	{
		List<Vector2I> free = new();

		for (int x = 0; x < Width; x++)
		{
			for (int y = 0; y < Height; y++)
			{
				Vector2I pos = new(x, y);

				if (grid[x, y] == 0 &&
					pos != StartPos &&
					pos != ExitPos)
				{
					free.Add(pos);
				}
			}
		}

		return free;
	}

	public void PrintToConsole()
	{
		StringBuilder sb = new();

		sb.AppendLine(
            "# = siena, . = eja, S = starts, E = izeja"
		);

		for (int y = 0; y < Height; y++)
		{
			for (int x = 0; x < Width; x++)
			{
				Vector2I pos = new(x, y);

				if (pos == StartPos)
					sb.Append("S ");

				else if (pos == ExitPos)
					sb.Append("E ");

				else
					sb.Append(grid[x, y] == 1 ? "# " : ". ");
			}

			sb.AppendLine();
		}

		GD.Print(sb.ToString());
	}
}
