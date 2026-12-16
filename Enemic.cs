using Godot;

public partial class Enemic : CharacterBody2D
{
	[Export]
	public float Vida { get; set; } = 2.0f;

	// mal que fa al jugador per segon mentre el toca
	[Export]
	public float MalPerSegon { get; set; } = 20.0f;

	// punts que dona en morir
	[Export]
	public int Punts { get; set; } = 10;
	
	// velocitat base del enemic
	[Export]
	public float Velocitat { get; set; } = 100.0f;

	// NOMÉS PER PROVES: en morir reapareix al mateix lloc al cap d'1 s
	[Export]
	public bool Reapareix { get; set; } = false;
	
	[Signal]
	public delegate void EnemyDiedEventHandler();

	// Ralentitza: multiplica la velocitat de l'enemic (1 = normal)
	public float MultVelocitat { get; private set; } = 1.0f;
	float tempsLentitud = 0;

	// Agrupa: l'enemic és xuclat cap a un punt
	[Export]
	public float VelocitatAtraccio { get; set; } = 400.0f;
	[Export]
	public float DuradaAtraccio { get; set; } = 0.5f;
	Vector2 puntAtraccio;
	float tempsAtraccio = 0;
	
	// Variables pel moviment
	private Pathfinder _pathfinder;
	private Godot.Collections.Array<Vector2> _path;
	private int _pathIndex = 0;
	private float _tempsRecalcular = 0;

	public override void _Ready()
	{
		AddToGroup("enemics");
		_pathfinder = GetTree().GetFirstNodeInGroup("pathfinder") as Pathfinder;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (tempsLentitud > 0)
		{
			tempsLentitud -= (float)delta;
			if (tempsLentitud <= 0)
			{
				MultVelocitat = 1.0f;
			}
		}

		if (tempsAtraccio > 0)
		{
			tempsAtraccio -= (float)delta;
			GlobalPosition = GlobalPosition.MoveToward(puntAtraccio, VelocitatAtraccio * (float)delta);
		} else {
			_PerseguirJugador(delta);
		}
		
		MoveAndSlide();
	}
	
	private void _PerseguirJugador(double delta){
		Jugador jugador = GetTree().GetFirstNodeInGroup("jugador") as Jugador;
		
		if(jugador == null || _pathfinder == null){
			Velocity = Vector2.Zero;
		}else{
			_tempsRecalcular -= (float)delta;
			if(_tempsRecalcular <= 0){
				_path = _pathfinder.GetPath(GlobalPosition, jugador.GlobalPosition);
				if(_path.Count > 1) _pathIndex = 1;
				else _pathIndex = 0;
				_tempsRecalcular = 0.25f;
			}
			
			Vector2 objectiu = _path[_pathIndex];
			
			if(GlobalPosition.DistanceTo(objectiu) < 16.0f){
				_pathIndex++;
				if (_pathIndex >= _path.Count){
					Velocity = Vector2.Zero;
					return;
				}
				objectiu = _path[_pathIndex];
				
			}
			Vector2 dir = GlobalPosition.DirectionTo(objectiu);
			Velocity = dir * Velocitat * MultVelocitat;
		}
	}

	public void Atraure(Vector2 punt)
	{
		puntAtraccio = punt;
		tempsAtraccio = DuradaAtraccio;
	}

	public void Ralentitzar(float mult, float durada)
	{
		MultVelocitat = Mathf.Min(MultVelocitat, mult);
		tempsLentitud = Mathf.Max(tempsLentitud, durada);
		GD.Print($"Enemic ralentitzat x{MultVelocitat} durant {tempsLentitud}s");
	}

	public void RebreMal(float mal)
	{
		// ja és mort (p. ex. explosió + toc al mateix frame)
		if (Vida <= 0)
		{
			return;
		}

		Vida -= mal;
		GD.Print($"Enemic rep {mal} de mal, vida: {Vida}");
		if (Vida <= 0)
		{
			Jugador jugador = GetTree().GetFirstNodeInGroup("jugador") as Jugador;
			jugador?.SumarPunts(Punts);

			if (Reapareix)
			{
				PackedScene escena = GD.Load<PackedScene>(SceneFilePath);
				Node pare = GetParent();
				Vector2 pos = GlobalPosition;
				GetTree().CreateTimer(1.0).Timeout += () =>
				{
					Enemic nou = escena.Instantiate<Enemic>();
					nou.GlobalPosition = pos;
					nou.Reapareix = true;
					pare.AddChild(nou);
				};
			}
			So.TocaVariat("mort");
			EmitSignal(SignalName.EnemyDied);
			QueueFree();
		}
	}
}
