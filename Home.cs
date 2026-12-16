
using Godot;

public partial class Home : Control
{
	private Button _newGameButton;
	private Button _quitButton;

	[Export]
	public string MainScenePath { get; set; } = "res://main.tscn";
	
	[Export]
	public Button NewGameButton { get; set; }

	[Export]
	public Button QuitButton { get; set; }

	public override void _Ready()
	{
		NewGameButton.Pressed += _IniciarPartida;
		QuitButton.Pressed += _SortirDelJoc;
	}

	private void _IniciarPartida()
	{
		GetTree().Paused = false;
		GetTree().ChangeSceneToFile(MainScenePath);
	}

	private void _SortirDelJoc()
	{
		GetTree().Quit();
	}
}
