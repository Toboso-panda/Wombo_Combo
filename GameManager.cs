using Godot;

public partial class GameManager : Node2D
{
	private Control _pauseMenu;
	private Button _resumeButton;
	private Button _mainMenuButton;
	private Jugador _jugador;
	
	private bool _isPausa = false;
	
	[Export]
	public string HomeScenePath { get; set; } = "res://home.tscn";
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;

		_pauseMenu = GetNode<Control>("../Hud/PauseMenu");
		_resumeButton = GetNode<Button>("../Hud/PauseMenu/Contingut/Tornar");
		_mainMenuButton = GetNode<Button>("../Hud/PauseMenu/Contingut/MainMenu");
		_jugador = GetNode<Jugador>("../Jugador");
		
		_pauseMenu.Visible = false;
		
		_resumeButton.Pressed += _ReprendrePartida;
		_mainMenuButton.Pressed += _TornarAlMenuPrincipal;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("pausa") && _jugador.Vida > 0)
		{
			if (_isPausa) _ReprendrePartida();
			else _PausarPartida();
		}
	}
	
	private void _PausarPartida()
	{
		_isPausa = true;
		_pauseMenu.Visible = true;

		GetTree().Paused = true;
	}

	private void _ReprendrePartida()
	{
		_isPausa = false;
		_pauseMenu.Visible = false;

		GetTree().Paused = false;
	}
	
	private void _TornarAlMenuPrincipal()
	{
		_isPausa = false;
		GetTree().Paused = false;

		GetTree().ChangeSceneToFile(HomeScenePath);
	}
}
