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

	[Export]
	public float DuradaStun { get; set; } = 0.15f;

	[Export]
	public float IntervalEntreImpactes { get; set; } = 0.75f;

	[Export]
	public float DuradaFeedback { get; set; } = 0.25f;

	[Export]
	public float IntervalParpelleig { get; set; } = 0.05f;

	private Sprite2D _sprite;
	private Color _colorOriginal;

	private float _tempsStunRestant = 0.0f;
	private float _tempsEntreImpactesRestant = 0.0f;
	private float _tempsFeedbackRestant = 0.0f;
	private float _tempsParpelleigRestant = 0.0f;

	private bool _spriteVisible = true;
	private Vector2 _ultimaDireccio = Vector2.Right;
	public int Punts { get; private set; } = 0;

	public override void _Ready()
	{
		AddToGroup("jugador");
		_sprite = GetNode<Sprite2D>("Sprite2D");
		_colorOriginal = _sprite.Modulate;
	}

	public override void _PhysicsProcess(double delta)
	{
		_tempsStunRestant = Mathf.Max(0.0f, _tempsStunRestant - (float)delta);
		_tempsEntreImpactesRestant = Mathf.Max(0.0f, _tempsEntreImpactesRestant - (float)delta);
		
		// mal de contacte: cada enemic que toca el jugador fa mal per segon
		foreach (Node2D body in GetNode<Area2D>("Hurtbox").GetOverlappingBodies())
		{
			if (body is Enemic enemic)
			{
				RebreMal(enemic.MalPerSegon * (float)delta);
			}
		}

		Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
		
		if (direction != Vector2.Zero) _ultimaDireccio = direction.Normalized();
		
		if (Vida > 0 && _tempsStunRestant <= 0) Velocity = direction * Speed;
		else Velocity = direction * Speed;
		MoveAndSlide();

		if (Input.IsActionJustPressed("disparar"))
		{
			Disparar();
		}
		
		_ActualitzarFeedback((float)delta);
	}

	public void RebreMal(float mal)
	{
		if (Vida > 0)
		{
			Vida -= mal;

			if (Vida <= 0)
			{
				GD.Print($"Game over, punts: {Punts}");
				GetTree().Paused = true;
			}
			else if (_tempsEntreImpactesRestant <= 0)
			{
				_ActivarImpacte();
			}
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

		So.TocaVariat("disparar");

		int[] efectes = GetNode<ComboDetector>("ComboDetector").Buidar();

		Vector2 aimDir = -_ultimaDireccio;
		if (aimDir == Vector2.Zero) aimDir = Vector2.Right;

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
	
	private void _ActivarImpacte(){
		So.Toca("mal");
		
		_tempsStunRestant = DuradaStun;
		_tempsEntreImpactesRestant = IntervalEntreImpactes;

		_tempsFeedbackRestant = DuradaFeedback;
		_tempsParpelleigRestant = 0.0f;

		_spriteVisible = true;
	}
	
	private void _ActualitzarFeedback(float delta){
		if (_tempsFeedbackRestant > 0)
		{
			_tempsFeedbackRestant -= delta;
			_tempsParpelleigRestant -= delta;

			if (_tempsParpelleigRestant <= 0)
			{
				_spriteVisible = !_spriteVisible;
				_tempsParpelleigRestant = IntervalParpelleig;
			}

			float alpha = _spriteVisible ? 1.0f : 0.2f;

			_sprite.Modulate = new Color(1.0f, 0.2f, 0.2f, alpha);
		}
		else
		{
			_sprite.Modulate = _colorOriginal;
			_spriteVisible = true;
		}
	}
}
