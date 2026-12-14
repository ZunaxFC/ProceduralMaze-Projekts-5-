
using Godot;

public partial class Player : CharacterBody2D
{
	[Export]
	public float Speed { get; set; } = 210.0f;

	public override void _Ready()
	{
		if (GetNodeOrNull<CollisionShape2D>("CollisionShape2D") == null)
		{
			CollisionShape2D col = new()
			{
				Name = "CollisionShape2D"
			};

			col.Shape = new CircleShape2D
			{
				Radius = 13.0f
			};

			AddChild(col);
		}

		if (GetNodeOrNull<ColorRect>("Visual") == null)
		{
			ColorRect rect = new()
			{
				Name = "Visual",
				Size = new Vector2(26, 26),
				Position = new Vector2(-13, -13),
				Color = new Color(0.2f, 0.65f, 1.0f)
			};

			AddChild(rect);
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 direction = Vector2.Zero;

		if (Input.IsKeyPressed(Key.A) ||
			Input.IsKeyPressed(Key.Left))
			direction.X -= 1;

		if (Input.IsKeyPressed(Key.D) ||
			Input.IsKeyPressed(Key.Right))
			direction.X += 1;

		if (Input.IsKeyPressed(Key.W) ||
			Input.IsKeyPressed(Key.Up))
			direction.Y -= 1;

		if (Input.IsKeyPressed(Key.S) ||
			Input.IsKeyPressed(Key.Down))
			direction.Y += 1;

		if (direction != Vector2.Zero)
			direction = direction.Normalized();

		Velocity = direction * Speed;

		MoveAndSlide();
	}
}
