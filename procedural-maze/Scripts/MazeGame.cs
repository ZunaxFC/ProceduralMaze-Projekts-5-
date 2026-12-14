
using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;

public partial class MazeGame : Node2D, ISaveable
{
	public const int CellSize = 40;
	public string SaveKey => "meta_progress";

	private int currentLevel = 1;
	private int lives = 3;
	private int runXp = 0;

	private int totalXp = 0;
	private int bestLevel = 1;
	private int runsCount = 0;

	private bool runActive = true;
	private bool levelTransitioning = false;
	private bool previousR = false;

	private readonly MazeGenerator generator = new();

	private Node2D mazeContainer;
	private Player player;
	private SaveManager saveManager;
	private Label statusLabel;
	private Label messageLabel;

	public override void _Ready()
	{
		mazeContainer = GetNodeOrNull<Node2D>("MazeContainer");
		if (mazeContainer == null)
		{
			mazeContainer = new Node2D { Name = "MazeContainer" };
			AddChild(mazeContainer);
		}

		player = GetNodeOrNull<Player>("Player");
		if (player == null)
		{
			player = new Player { Name = "Player" };
			AddChild(player);
		}

		saveManager = GetNodeOrNull<SaveManager>("SaveManager");
		if (saveManager == null)
		{
			saveManager = new SaveManager { Name = "SaveManager" };
			AddChild(saveManager);
		}

		CanvasLayer hud = GetNodeOrNull<CanvasLayer>("HUD");
		if (hud == null)
		{
			hud = new CanvasLayer { Name = "HUD" };
			AddChild(hud);
		}

		statusLabel = hud.GetNodeOrNull<Label>("StatusLabel");
		if (statusLabel == null)
		{
			statusLabel = new Label
			{
				Name = "StatusLabel",
				Position = new Vector2(620, 24)
			};
			hud.AddChild(statusLabel);
		}

		messageLabel = hud.GetNodeOrNull<Label>("MessageLabel");
		if (messageLabel == null)
		{
			messageLabel = new Label
			{
				Name = "MessageLabel",
				Position = new Vector2(620, 260)
			};
			hud.AddChild(messageLabel);
		}

		saveManager.RegisterSaveable(this);
		saveManager.Load(1);

		StartNewRun();
	}

	public override void _Process(double delta)
	{
		bool rNow = Input.IsKeyPressed(Key.R);

		if (rNow && !previousR && !runActive)
		{
			StartNewRun();
		}

		previousR = rNow;
	}

	public void StartNewRun()
	{
		currentLevel = 1;
		lives = 3;
		runXp = 0;

		runActive = true;
		levelTransitioning = false;

		player.SetPhysicsProcess(true);
		player.Modulate = Colors.White;

		StartLevel();

		SetMessage("Jauns meginajums! Sasniedz zalо izeju.");
	}

	private void StartLevel()
	{
		// Apturam speletaju, kamer tiek veidots limenis.
		player.SetPhysicsProcess(false);

		// Izveidojam jaunu labirintu.
		int seed = (int)Time.GetTicksMsec() + currentLevel * 97;

		int attempts = generator.GenerateValidMaze(seed);

		// Uzbuvеjam jauno limeni.
		BuildMazeVisuals();
		SpawnExit();
		SpawnItemsAndHazards(seed);

		// Novietojam speletaju sakuma.
		player.GlobalPosition = GridToWorld(generator.StartPos);

		bestLevel = Math.Max(bestLevel, currentLevel);

		UpdateHud();

		// Atjaunojam speletaja kustibu.
		levelTransitioning = false;
		player.SetPhysicsProcess(true);

		GD.Print($"Limenis {currentLevel}; meginajumi: {attempts}");
	}

	private void BuildMazeVisuals()
	{
		// Pilniba nonemam iepriekseja limena objektus.
		foreach (Node child in mazeContainer.GetChildren())
		{
			child.Free();
		}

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
	}

	private void SpawnExit()
	{
		Area2D exitArea = new()
		{
			Name = "ExitZone",
			Position = GridToWorld(generator.ExitPos)
		};

		exitArea.AddChild(new CollisionShape2D
		{
			Shape = new RectangleShape2D
			{
				Size = new Vector2(CellSize - 8, CellSize - 8)
			}
		});

		exitArea.AddChild(new ColorRect
		{
			Size = new Vector2(CellSize - 6, CellSize - 6),
			Position = new Vector2(
				-(CellSize - 6) / 2f,
				-(CellSize - 6) / 2f
			),
			Color = new Color(0.2f, 0.85f, 0.38f)
		});

		exitArea.BodyEntered += OnExitReached;

		mazeContainer.AddChild(exitArea);
	}

	private void SpawnItemsAndHazards(int seed)
	{
		List<Vector2I> freeCells = generator.GetFreeFloorCells();

		Random rng = new(seed);

		// Sajaucam brivas vietas.
		for (int i = freeCells.Count - 1; i > 0; i--)
		{
			int j = rng.Next(0, i + 1);
			(freeCells[i], freeCells[j]) =
				(freeCells[j], freeCells[i]);
		}

		// Kristali.
		int collectibleCount = Math.Min(5, freeCells.Count);

		for (int i = 0; i < collectibleCount; i++)
		{
			CreateCollectible(GridToWorld(freeCells[i]));
		}

		// Slazdi.
		List<Vector2I> placedHazards = new();

		int hazardCount = Math.Min(2 + currentLevel / 2, 5);

		for (
			int i = collectibleCount;
			i < freeCells.Count && placedHazards.Count < hazardCount;
			i++
		)
		{
			Vector2I cell = freeCells[i];

			if (IsNearSafePath(cell))
				continue;

			bool tooClose = false;

			foreach (Vector2I existing in placedHazards)
			{
				int dx = Mathf.Abs(cell.X - existing.X);
				int dy = Mathf.Abs(cell.Y - existing.Y);

				if (dx <= 1 && dy <= 1)
				{
					tooClose = true;
					break;
				}
			}

			if (tooClose)
				continue;

			placedHazards.Add(cell);
			CreateHazard(GridToWorld(cell));
		}
	}

	private bool IsNearSafePath(Vector2I cell)
	{
		int horizontalDistance =
			Mathf.Abs(cell.Y - generator.StartPos.Y);

		if (
			cell.X >= generator.StartPos.X &&
			cell.X <= generator.ExitPos.X &&
			horizontalDistance <= 1
		)
		{
			return true;
		}

		int verticalDistance =
			Mathf.Abs(cell.X - generator.ExitPos.X);

		if (
			cell.Y >= generator.StartPos.Y &&
			cell.Y <= generator.ExitPos.Y &&
			verticalDistance <= 1
		)
		{
			return true;
		}

		return false;
	}

	private void CreateCollectible(Vector2 pos)
	{
		Area2D item = new()
		{
			Position = pos
		};

		item.AddChild(new CollisionShape2D
		{
			Shape = new CircleShape2D
			{
				Radius = 10f
			}
		});

		item.AddChild(new ColorRect
		{
			Size = new Vector2(16, 16),
			Position = new Vector2(-8, -8),
			Color = new Color(0.98f, 0.82f, 0.18f)
		});

		item.BodyEntered += body =>
		{
			if (!runActive || body != player)
				return;

			runXp += 15;

			SetMessage("Savakts kristals (+15 XP)!");

			UpdateHud();

			item.QueueFree();
		};

		mazeContainer.AddChild(item);
	}

	private void CreateHazard(Vector2 pos)
	{
		Area2D hazard = new()
		{
			Position = pos
		};

		hazard.AddChild(new CollisionShape2D
		{
			Shape = new CircleShape2D
			{
				Radius = 11f
			}
		});

		hazard.AddChild(new ColorRect
		{
			Size = new Vector2(20, 20),
			Position = new Vector2(-10, -10),
			Color = new Color(0.92f, 0.22f, 0.25f)
		});

		hazard.BodyEntered += body =>
		{
			if (!runActive || body != player)
				return;

			lives--;

			hazard.QueueFree();

			if (lives <= 0)
			{
				OnRunFailed();
			}
			else
			{
				SetMessage(
					$"Slazds! Atlikusas dzivibas: {lives}"
				);

				UpdateHud();
			}
		};

		mazeContainer.AddChild(hazard);
	}

	private void OnExitReached(Node2D body)
	{
		// Galvenais aizsardzibas nosacijums.
		if (
			!runActive ||
			levelTransitioning ||
			body != player
		)
		{
			return;
		}

		// Nekavejoties noblokējam nakamo izsaukumu.
		levelTransitioning = true;

		// Apturam speletaju.
		player.SetPhysicsProcess(false);

		// Pieskiram XP tikai vienu reizi.
		runXp += 25;
		totalXp += 25;

		// Palielinam limeni tikai par vienu.
		currentLevel++;

		bestLevel = Math.Max(bestLevel, currentLevel);

		saveManager.Save(1);

		SetMessage(
			$"Limenis pabeigts! Nakosais: {currentLevel}"
		);

		// Jauno limeni izveidojam pec notikuma.
		CallDeferred(nameof(StartLevel));
	}

	private void OnRunFailed()
	{
		if (!runActive)
			return;

		runActive = false;
		levelTransitioning = false;

		player.SetPhysicsProcess(false);

		player.Modulate = new Color(
			0.5f, 0.5f, 0.5f, 0.7f
		);

		totalXp += runXp;

		bestLevel = Math.Max(bestLevel, currentLevel);

		runsCount++;

		saveManager.Save(1);

		UpdateHud();

		SetMessage(
			"MEGINAJUMS BEIDZIES!\n" +
			$"Kopejais XP: {totalXp}.\n" +
            "Nospied R jaunam meginajumam."
		);
	}

	public Dictionary SaveState()
	{
		return new Dictionary
		{
			["total_xp"] = totalXp,
			["best_level"] = bestLevel,
			["runs_count"] = runsCount
		};
	}

	public void LoadState(Dictionary state)
	{
		if (state.ContainsKey("total_xp"))
			totalXp = state["total_xp"].AsInt32();

		if (state.ContainsKey("best_level"))
			bestLevel = state["best_level"].AsInt32();

		if (state.ContainsKey("runs_count"))
			runsCount = state["runs_count"].AsInt32();
	}

	private void UpdateHud()
	{
		if (statusLabel == null)
			return;

		statusLabel.Text =
			$"=== MEGINAJUMS ===\n" +
			$"Limenis: {currentLevel}\n" +
			$"Dzivibas: {lives}/3\n" +
			$"Meginajuma XP: {runXp}\n\n" +
			$"=== PASTAVIGAIS PROGRESS ===\n" +
			$"Kopejais XP: {totalXp}\n" +
			$"Rekorda limenis: {bestLevel}\n" +
			$"Meginajumi: {runsCount}\n\n" +
			"WASD: kustiba | R: restartet";
	}

	private void SetMessage(string text)
	{
		if (messageLabel != null)
			messageLabel.Text = text;

		GD.Print("[MazeGame] " + text);
	}

	private Vector2 GridToWorld(Vector2I cell)
	{
		return new Vector2(
			cell.X * CellSize + CellSize / 2f,
			cell.Y * CellSize + CellSize / 2f
		);
	}
}
