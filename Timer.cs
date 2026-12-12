using Godot;
using System;
using System.IO.Compression;

public partial class Timer : Node2D
{
	public event Action OnTimerFinished;
	private double _crono = 0.0;
	private bool _actiu = true;
	
	private Label _etiquetaTimer;
	public override void _Ready()
	{
		GD.Print("Inici");
		_etiquetaTimer = GetNode<Label>("CanvasLayer/Label");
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
	
	private void ActualitzaPantalla(){
		if(_etiquetaTimer == null) return;
		string format = _crono < 10.0 ? "0.00" : "0";
		_etiquetaTimer.Text = _crono.ToString(format);	
	}

	public void SetCrono(double time) {
		_crono = Math.Max(0.0, time);;
		_actiu = _crono > 0.0;
		ActualitzaPantalla();
		if (!_actiu)
		{
			OnTimerFinished?.Invoke();
		}
	}
}
