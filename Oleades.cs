using Godot;
using System;
using System.Collections.Generic;

public record Phase(string Name, double Duration, bool isWave, int NumOleada = 0);

public partial class Oleades : Node
{
	private readonly Queue<Phase> _phases = new();
	private Timer _timer;

	public override void _Ready()
	{
		_timer = GetNodeOrNull<Timer>("..");
		BuildPhases();

		if (_timer != null)
		{
			_timer.OnTimerFinished += NextFase;
			NextFase();
		}
		else
		{
			GD.PushError("Oleades: No se encontró '../CanvasLayer/Timer'.");
		}
	}

	private void NextFase()
	{
		if (_phases.Count == 0)
		{
			GD.Print("Todas las fases completadas!!");
			return;
		}

		Phase faseActual = _phases.Dequeue();
		GD.Print($"{faseActual.Name}: {faseActual.Duration}s");
		_timer?.SetCrono(faseActual.Duration, faseActual.Name);
	}

	public override void _ExitTree()
	{
		if (_timer != null)
		{
			_timer.OnTimerFinished -= NextFase;
		}
	}

	private void BuildPhases(int TotalOleades = 50)
	{
		for (int i = 1; i <= TotalOleades; ++i)
		{
			_phases.Enqueue(new Phase($"Oleada {i}", 15.00 + i * 5.00, true, i));
			_phases.Enqueue(new Phase($"Descanso {i}", 5.0 + i, false));
		}
	}
}
