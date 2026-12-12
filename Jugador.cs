using Godot;

public partial class Jugador : CharacterBody2D
{
	[Export]
	public float Speed { get; set; } = 250.0f;

	[Export]
	public PackedScene ProyectilScene { get; set; }

	public override void _PhysicsProcess(double delta)
	{
		Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
		Velocity = direction * Speed;
		MoveAndSlide();

		if (Input.IsActionJustPressed("disparar"))
		{
			Disparar();
		}
	}

	private void Disparar()
	{
		if (ProyectilScene == null)
		{
			return;
		}

		Proyectil bala = ProyectilScene.Instantiate<Proyectil>();
		bala.GlobalPosition = GlobalPosition;

		Vector2 mousePos = GetGlobalMousePosition();
		Vector2 aimDir = (mousePos - GlobalPosition).Normalized();

		if (aimDir != Vector2.Zero)
		{
			bala.Direction = aimDir;
			bala.Rotation = aimDir.Angle();
		}

		Node contenedor = GetParent() ?? GetTree().CurrentScene;
		contenedor.AddChild(bala);
	}
}
