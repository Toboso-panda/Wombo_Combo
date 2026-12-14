using Godot;
using System;

public partial class Timer : Node2D
{
	public event Action OnTimerFinished;
	private double _crono = 0.0;
	private bool _actiu = false;
	private string _nomFase = "";
	
	private Label _etiquetaTimer;

	public override void _Ready()
	{
		GD.Print("Inici");
		// Si Label y Timer son hermanos dentro de CanvasLayer:
		_etiquetaTimer = GetNodeOrNull<Label>("CanvasLayer/Label");
		if (_etiquetaTimer == null)
		{
			GD.PushError("Timer: No se encontró '../Label'. Revisa dónde está el Label.");
		}
		ActualitzaPantalla();
	}

	public override void _Process(double delta)
	{
		if (!_actiu) return;
		_crono -= delta;
		if (_crono <= 0.00)
		{
			_crono = 0.00;
			_actiu = false;
			ActualitzaPantalla();
			GD.Print("Finish");
			OnTimerFinished?.Invoke();
			return;
		}
		ActualitzaPantalla();
	}
	
	private void ActualitzaPantalla()
	{
		if (_etiquetaTimer == null) return;
		string format = _crono < 10.0 ? "0.00" : "0";
		_etiquetaTimer.Text = string.IsNullOrEmpty(_nomFase)
			? _crono.ToString(format)
			: $"{_nomFase}: {_crono.ToString(format)}";
	}

	public void SetCrono(double time, string nomFase = "")
	{
		_crono = time;
		_nomFase = nomFase;
		_actiu = _crono > 0.0;
		ActualitzaPantalla();
		if (!_actiu)
		{
			OnTimerFinished?.Invoke();
		}
	}
}
