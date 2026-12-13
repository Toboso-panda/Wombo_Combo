using Godot;

public partial class Jugador : CharacterBody2D
{
	[Export]
	public float Speed { get; set; } = 250.0f;

	[Export]
	public PackedScene ProyectilScene { get; set; }

	// graus entre bala i bala del ventall
	[Export]
	public float AngleVentall { get; set; } = 15.0f;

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

		int[] efectes = GetNode<ComboDetector>("ComboDetector").Buidar();

		Vector2 mousePos = GetGlobalMousePosition();
		Vector2 aimDir = (mousePos - GlobalPosition).Normalized();
		if (aimDir == Vector2.Zero)
		{
			aimDir = Vector2.Right;
		}

		// Ventall: +2 bales per acumulació
		int numBales = 1 + 2 * efectes[0];

		Node contenedor = GetParent() ?? GetTree().CurrentScene;

		for (int i = 0; i < numBales; i++)
		{
			float angle = (i - (numBales - 1) / 2f) * Mathf.DegToRad(AngleVentall);
			Vector2 dir = aimDir.Rotated(angle);

			Proyectil bala = ProyectilScene.Instantiate<Proyectil>();
			bala.GlobalPosition = GlobalPosition;
			bala.Direction = dir;
			bala.Rotation = dir.Angle();
			bala.Efectes = efectes;
			bala.Mitosis = efectes[5];
			contenedor.AddChild(bala);
		}
	}
}
