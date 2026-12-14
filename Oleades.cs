using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public record Phase(string Name, double Duration, bool isWave, int NumOleada = 0);



public partial class Oleades : Node
{
	[ExportGroup("Escenas")]
	[Export] public PackedScene EnemicNormal { get; set; }
	[Export] public PackedScene EnemicRapid { get; set; }
	[Export] public PackedScene EnemicTanc { get; set; }

	[ExportGroup("Dificultat")]
	[Export] public int EnemicsInicials { get; set; } = 5;
	[Export] public int IncrementEnemics { get; set; } = 2;

	[ExportGroup("Generació")]
	[Export] public float MargePantalla { get; set; } = 40.0f;
	
	[ExportGroup("Interval d'aparició")]
	[Export] public float IntervalMinim { get; set; } = 0.5f;
	[Export] public float IntervalMaxim { get; set; } = 1.5f;
	
	private Timer _timer;
	private int _oleadaActual = 0;
	private bool _esDescanso = false;
	
	private Pathfinder _pathfinder;
	private int _enemicsVius = 0;
	private bool _generacioEnCurs = false;
	private bool _oleadaActiva = false;

	public override void _Ready()
	{
		_pathfinder = GetTree().GetFirstNodeInGroup("pathfinder") as Pathfinder;
		_timer = GetNodeOrNull<Timer>("..");

		if (_timer != null)
		{
			_timer.OnTimerFinished += _NextFase;
			_NextFase();
		}
		else
		{
			GD.PushError("Oleades: No se encontró '../CanvasLayer/Timer'.");
		}
	}
	
	private PackedScene _SeleccionarEnemic(int oleada){
		// PROVA: augmentem la probabilitat de que aparegui un tanc amb el pas d'oleades
		float probTanc = Mathf.Min(0.05f + (oleada - 1) * 0.02f, 0.40f);
		
		float probRapid = 0.25f;
		float random = GD.Randf();
		PackedScene resultat;
		
		if (random < probTanc) resultat = EnemicTanc;
		else if (random < probTanc + probRapid) resultat = EnemicRapid;
		else resultat = EnemicNormal;
		
		return resultat;
	}
	
	private bool _PosicioAleatoria(out Vector2 posicioGlobal){
		posicioGlobal = Vector2.Zero;
		bool isValid = false;
		
		Viewport viewport = GetViewport();
		Rect2 pantalla = viewport.GetVisibleRect();
		
		float esquerra = pantalla.Position.X;
		float dreta = pantalla.End.X;
		float superior = pantalla.Position.Y;
		float inferior = pantalla.End.Y;
		
		float amplada = pantalla.Size.X;
		float alcada = pantalla.Size.Y;
		
		for(int i = 0; i < 50; i++){
			int costat = GD.RandRange(0,3);
			Vector2 posicioPantalla = Vector2.Zero;
			
			switch(costat){
				case 0: //Sup
					posicioPantalla = new Vector2(esquerra + GD.Randf() * amplada, superior - MargePantalla);
					break;
				case 1: //Inf
					posicioPantalla = new Vector2(esquerra + GD.Randf() * amplada, inferior + MargePantalla);
					break;
				case 2: //Esq
					posicioPantalla = new Vector2(esquerra - MargePantalla,superior + GD.Randf() * alcada);
					break;
				case 3: //Drt
					posicioPantalla = new Vector2(dreta + MargePantalla,superior + GD.Randf() * alcada);
					break;
			}
			Transform2D inversa = viewport.GetCanvasTransform().AffineInverse();
			Vector2 candidata = inversa * posicioPantalla;
			
			 if (_pathfinder != null && _pathfinder.EsPosicioValida(candidata)){
				posicioGlobal = candidata;
				isValid = true;
			}
		}
		
		GD.PushWarning("Oleades: No s'ha trobat una posició vàlida.");
		
		return isValid;
	}
	
	private void _GenerarEnemic(int oleada){
		PackedScene escena = _SeleccionarEnemic(oleada);
		
		if(escena != null){
			Vector2 posicio;
			
			if (_PosicioAleatoria(out posicio)){
				Enemic enemic = escena.Instantiate<Enemic>();
				enemic.EnemyDied += _OnEnemicMort;
				GetTree().CurrentScene.AddChild(enemic);
				enemic.GlobalPosition = posicio;
				_enemicsVius++;
			}
		}else{
			GD.PushError("Oleades: No s'ha assignat escena d'enemic. \n");
		}
	}
	
	private void _OnEnemicMort(){
		_enemicsVius--;
		GD.Print($"Enemics vius: {_enemicsVius}");
		_ComprovarFinalOleada();
	}
	
	private void _ComprovarFinalOleada(){
		if (_oleadaActiva && !_generacioEnCurs && _enemicsVius == 0){
			GD.Print($"Oleada {_oleadaActual} completada!");
			_IniciarDescans();
		}
	}

	private void _IniciarDescans(){
		_oleadaActiva = false;
		_esDescanso = true;
		double duracion = 5.0 + _oleadaActual;
		GD.Print($"Descanso {_oleadaActual}: {duracion}s");
		_timer?.SetCrono(duracion, $"Descanso {_oleadaActual}");
	}
	
	private async Task _GenerarOleada(int oleada){
		int quantitat = EnemicsInicials + (oleada - 1) * IncrementEnemics;
		
		GD.Print($"Oleada {oleada}: {quantitat} enemics");
		
		for (int i = 0; i < quantitat && _oleadaActiva; i++){
			_GenerarEnemic(oleada);
			
			if (i < quantitat - 1 && _oleadaActiva){
				float interval = (float)GD.RandRange(IntervalMinim, IntervalMaxim);
				await ToSignal(GetTree().CreateTimer(interval), SceneTreeTimer.SignalName.Timeout);
			}
		}
	}
	
	private async void _NextFase()
	{
		if (_esDescanso){
			 _esDescanso = false;
			_oleadaActiva = true;
			_oleadaActual++;
			
			double duracion = 15.0 + _oleadaActual * 5.0;
			GD.Print($"Oleada {_oleadaActual}: {duracion}s");
			
			_enemicsVius = 0;
			_generacioEnCurs = true;
			
			_timer?.SetCrono(duracion, $"Oleada {_oleadaActual}");
			await _GenerarOleada(_oleadaActual);
			
			_generacioEnCurs = false;
			_ComprovarFinalOleada();
		} else {
			_IniciarDescans();
		}
	}

	public override void _ExitTree()
	{
		if (_timer != null)
		{
			_timer.OnTimerFinished -= _NextFase;
		}
	}
}
