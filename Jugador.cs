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

	[Export]
	public float Vida { get; set; } = 100.0f;

	public int Punts { get; private set; } = 0;

	public override void _Ready()
	{
		AddToGroup("jugador");
	}

	public override void _PhysicsProcess(double delta)
	{
		// mal de contacte: cada enemic que toca el jugador fa mal per segon
		foreach (Node2D body in GetNode<Area2D>("Hurtbox").GetOverlappingBodies())
		{
			if (body is Enemic enemic)
			{
				RebreMal(enemic.MalPerSegon * (float)delta);
			}
		}

		Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
		Velocity = direction * Speed;
		MoveAndSlide();

		if (Input.IsActionJustPressed("disparar"))
		{
			Disparar();
		}
	}

	public void RebreMal(float mal)
	{
		if (Vida <= 0)
		{
			return;
		}

		Vida -= mal;
		if (Vida <= 0)
		{
			GD.Print($"Game over, punts: {Punts}");
			GetTree().Paused = true;
		}
	}

	public void SumarPunts(int punts)
	{
		Punts += punts;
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
