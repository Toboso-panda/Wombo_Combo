using Godot;

public partial class Proyectil : Area2D
{
	[Export]
	public float Speed { get; set; } = 700.0f;

	public Vector2 Direction { get; set; } = Vector2.Right;

	public override void _PhysicsProcess(double delta)
	{
		Position += Direction * Speed * (float)delta;
	}
}
