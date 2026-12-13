using Godot;

public partial class Hud : CanvasLayer
{
	[Export]
	public Jugador Jugador { get; set; }

	string[] nomsEfectes = { "Ventall", "Mal", "Ralentitza", "Perfora", "Rebota", "Duplica", "Teledirigida", "Explota", "Agrupa" };
	string[] nomsTecles = { "Q", "E", "R", "F" };

	Label etiquetaEstat;
	Label etiquetaEfectes;
	Label etiquetaCombo;
	Control gameOver;
	Label etiquetaGameOver;

	public override void _Ready()
	{
		// la interfície ha de funcionar amb el joc en pausa (game over)
		ProcessMode = ProcessModeEnum.Always;

		etiquetaEstat = GetNode<Label>("Estat");
		etiquetaEfectes = GetNode<Label>("Efectes");
		etiquetaCombo = GetNode<Label>("Combo");
		gameOver = GetNode<Control>("GameOver");
		etiquetaGameOver = GetNode<Label>("GameOver/Label");
		gameOver.Visible = false;
	}

	public override void _Process(double delta)
	{
		if (Jugador == null)
		{
			return;
		}

		etiquetaEstat.Text = $"Vida: {Mathf.Max(0, Mathf.Ceil(Jugador.Vida))}   Punts: {Jugador.Punts}";

		ComboDetector combo = Jugador.GetNode<ComboDetector>("ComboDetector");

		string efectes = "";
		for (int i = 0; i < combo.Acumulacions.Length; i++)
		{
			if (combo.Acumulacions[i] > 0)
			{
				efectes += $"{nomsEfectes[i]} {combo.Acumulacions[i]}/{combo.MaxAcumulacions}\n";
			}
		}
		etiquetaEfectes.Text = efectes;

		string tecles = "";
		foreach (int slot in combo.TeclesPremudes())
		{
			tecles += nomsTecles[slot - 1] + " ";
		}
		etiquetaCombo.Text = tecles;

		if (Jugador.Vida <= 0)
		{
			gameOver.Visible = true;
			etiquetaGameOver.Text = $"GAME OVER\nPunts: {Jugador.Punts}\n\nEnter per tornar a jugar";

			if (Input.IsActionJustPressed("reiniciar"))
			{
				GetTree().Paused = false;
				GetTree().ReloadCurrentScene();
			}
		}
	}
}
