
using Godot;

public partial class MazeDemo : Node2D
{
	private const int CellSize = 40;

	[Export]
	public int FixedSeed { get; set; } = 0;

	private readonly MazeGenerator generator = new();

	private Node2D mazeContainer;
	private Player player;
	private bool previousR = false;

	public override void _Ready()
	{
		mazeContainer = GetNodeOrNull<Node2D>("MazeContainer");

		if (mazeContainer == null)
		{
			mazeContainer = new Node2D
			{
				Name = "MazeContainer"
			};

			AddChild(mazeContainer);
		}

		player = GetNodeOrNull<Player>("Player");

		if (player == null)
		{
			player = new Player
			{
				Name = "Player"
			};

			AddChild(player);
		}

		GenerateMaze();
	}

	public override void _Process(double delta)
	{
		bool rNow = Input.IsKeyPressed(Key.R);

		if (rNow && !previousR)
			GenerateMaze();

		previousR = rNow;
	}

	private void GenerateMaze()
	{
		int seed = FixedSeed != 0
			? FixedSeed
			: (int)Time.GetTicksMsec();

		generator.GenerateValidMaze(seed);
		generator.PrintToConsole();

		foreach (Node child in mazeContainer.GetChildren())
			child.QueueFree();

		for (int x = 0; x < MazeGenerator.Width; x++)
		{
			for (int y = 0; y < MazeGenerator.Height; y++)
			{
				Vector2 topLeft = new(
					x * CellSize,
					y * CellSize
				);

				if (generator.GetCell(x, y) == 1)
				{
					StaticBody2D wall = new()
					{
						Position = topLeft +
							new Vector2(CellSize / 2f, CellSize / 2f)
					};

					wall.AddChild(new CollisionShape2D
					{
						Shape = new RectangleShape2D
						{
							Size = new Vector2(CellSize, CellSize)
						}
					});

					wall.AddChild(new ColorRect
					{
						Size = new Vector2(CellSize - 2, CellSize - 2),
						Position = new Vector2(
							-CellSize / 2f + 1,
							-CellSize / 2f + 1
						),
						Color = new Color(0.18f, 0.2f, 0.25f)
					});

					mazeContainer.AddChild(wall);
				}
				else
				{
					mazeContainer.AddChild(new ColorRect
					{
						Position = topLeft,
						Size = new Vector2(CellSize - 2, CellSize - 2),
						Color = new Color(0.28f, 0.31f, 0.36f)
					});
				}
			}
		}

		Vector2 exitPos = new(
			generator.ExitPos.X * CellSize,
			generator.ExitPos.Y * CellSize
		);

		mazeContainer.AddChild(new ColorRect
		{
			Position = exitPos + new Vector2(3, 3),
			Size = new Vector2(CellSize - 6, CellSize - 6),
			Color = new Color(0.2f, 0.85f, 0.38f)
		});

		player.GlobalPosition = new Vector2(
			generator.StartPos.X * CellSize + CellSize / 2f,
			generator.StartPos.Y * CellSize + CellSize / 2f
		);
	}
}
