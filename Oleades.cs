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

	public override void _Ready()
	{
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
	
	private Vector2 _PosicioAleatoria(){
		Viewport viewport = GetViewport();
		Rect2 pantalla = viewport.GetVisibleRect();
		
		float esquerra = pantalla.Position.X;
		float dreta = pantalla.End.X;
		float superior = pantalla.Position.Y;
		float inferior = pantalla.End.Y;
		
		float amplada = pantalla.Size.X;
		float alcada = pantalla.Size.Y;
		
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
		
		Transform2D transformacioInversa = viewport.GetCanvasTransform().AffineInverse();
		Vector2 posicioGlobal = transformacioInversa * posicioPantalla;
		
		return posicioGlobal;
	}
	
	private void _GenerarEnemic(int oleada){
		PackedScene escena = _SeleccionarEnemic(oleada);
		
		if(escena != null){
			Enemic enemic = escena.Instantiate<Enemic>();
			GetTree().CurrentScene.AddChild(enemic);
			enemic.GlobalPosition = _PosicioAleatoria();
		}else{
			GD.PushError("Oleades: No s'ha assignat escena d'enemic. \n");
		}
	}
	
	private async Task _GenerarOleada(int oleada){
		int quantitat = EnemicsInicials + (oleada - 1) * IncrementEnemics;
		
		GD.Print($"Oleada {oleada}: {quantitat} enemics");
		
		for (int i = 0; i < quantitat; i++){
			_GenerarEnemic(oleada);
			
			if (i < quantitat - 1){
				float interval = (float)GD.RandRange(IntervalMinim, IntervalMaxim);
				
				await ToSignal(GetTree().CreateTimer(interval), SceneTreeTimer.SignalName.Timeout);
			}
		}
	}
	
	private void _NextFase()
	{
		if (_esDescanso){
			_oleadaActual++;
			
			double duracion = 15.0 + _oleadaActual * 5.0;
			GD.Print($"Oleada {_oleadaActual}: {duracion}s");
			_GenerarOleada(_oleadaActual);
			_timer?.SetCrono(duracion, $"Oleada {_oleadaActual}");
		} else {
			double duracion = 5.0 + _oleadaActual;
			GD.Print($"Descandso {_oleadaActual}: {duracion}s");
			_timer?.SetCrono(duracion, $"Descanso {_oleadaActual}");
		}
		_esDescanso = !_esDescanso;
	}

	public override void _ExitTree()
	{
		if (_timer != null)
		{
			_timer.OnTimerFinished -= _NextFase;
		}
	}
}
