using Godot;
using System.Collections.Generic;

// Autoload: So.Toca("nom") des de qualsevol lloc
public partial class So : Node
{
	static So instancia;

	Dictionary<string, AudioStream> sons = new Dictionary<string, AudioStream>
	{
		{ "tecla", GD.Load<AudioStream>("res://sons/pickupCoin.wav") },
		{ "combo", GD.Load<AudioStream>("res://sons/combo_completed.wav") },
		{ "disparar", GD.Load<AudioStream>("res://sons/laserShoot.wav") },
		{ "impacte", GD.Load<AudioStream>("res://sons/hitHurt_short.wav") },
		{ "mal", GD.Load<AudioStream>("res://sons/hitHurt.wav") },
		{ "mort", GD.Load<AudioStream>("res://sons/explosion.wav") },
		{ "fallat", GD.Load<AudioStream>("res://sons/combo_failed.wav") },
	};

	// volum general (dB): més negatiu = més fluix
	static float volum = -10.0f;

	// to de cada tecla: Do, Mi, Sol, Do agut
	static float[] tons = { 1.0f, 1.26f, 1.5f, 2.0f };

	public override void _Ready()
	{
		instancia = this;
		// que soni també amb el joc en pausa (game over)
		ProcessMode = ProcessModeEnum.Always;
	}

	public static void Toca(string nom, float to = 1.0f)
	{
		AudioStreamPlayer p = new AudioStreamPlayer();
		p.Stream = instancia.sons[nom];
		p.PitchScale = to;
		p.VolumeDb = volum;
		p.Finished += p.QueueFree;
		instancia.AddChild(p);
		p.Play();
	}

	public static void TocaTecla(int slot)
	{
		Toca("tecla", tons[slot - 1]);
	}

	// petita variació de to perquè no sigui repetitiu
	public static void TocaVariat(string nom)
	{
		Toca(nom, (float)GD.RandRange(0.9, 1.1));
	}
}
