using Godot;
using System;
using System.Collections.Generic;

public partial class ComboDetector : Node
{
	// Primera tecla = llargada del combo (així no hi ha mai solapaments):
	//   1 -> 3 tecles | 2 -> 4 tecles | 3 o 4 -> 5 tecles
	// La resta de combinacions de cada grup queden reservades.
	int[][] combos =
	{
		// 3 tecles
		new int[] { 1, 2, 3 },
		new int[] { 1, 2, 4 },
		new int[] { 1, 3, 2 },
		new int[] { 1, 3, 4 },

		// 4 tecles
		new int[] { 2, 1, 3, 4 },
		new int[] { 2, 3, 1, 4 },
		new int[] { 2, 4, 1, 3 },

		// 5 tecles
		new int[] { 3, 1, 2, 4, 1 },
		new int[] { 3, 4, 2, 1, 3 },
	};
	int posicio = 0;      // quantes tecles bones portes
	bool[] candidats;     // quins combos encara poden coincidir
	[Export] float tempsMaxim = 0.5f;  // segons màxims entre tecla i tecla
	float temps = 0;

	// Pila d'efectes: quantes vegades s'ha fet cada combo (mateix ordre que 'combos')
	//   0 ventall | 1 mal | 2 ralentitza | 3 perfora | 4 rebota
	//   5 duplica | 6 teledirigida | 7 explota | 8 agrupa
	[Export] int maxAcumulacions = 3;
	int[] acumulacions;

	// per a la interfície
	public int[] Acumulacions => acumulacions;
	public int MaxAcumulacions => maxAcumulacions;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
			candidats = new bool[combos.Length];
			acumulacions = new int[combos.Length];
			Reiniciar();
	}

	private void Reiniciar()
	{
			posicio = 0;
			temps = 0;
			for (int c = 0; c < candidats.Length; c++)
					candidats[c] = true;
	}
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
			// disparar a mig combo el trenca
			if (Input.IsActionJustPressed("disparar") && posicio > 0)
			{
					GD.Print("Combo trencat (dispar)");
					So.Toca("fallat", 0.6f);
					Reiniciar();
			}

			if (posicio > 0)
			{
					temps += (float)delta;
					if (temps > tempsMaxim)
					{
							GD.Print("Combo fallat (temps)");
							So.Toca("fallat", 0.6f);
							Reiniciar();
					}
			}

			for (int i = 1; i <= 4; i++)
			{
					if (Input.IsActionJustPressed($"slot_{i}"))
					{
							So.TocaTecla(i);
							DetectarCombo(i);
					}
			}
	}

	
	private void DetectarCombo(int slot)
	{
			bool algunViu = false;

			for (int c = 0; c < combos.Length; c++)
			{
					if (!candidats[c])
							continue;

					// només mirem la tecla nova: les d'abans ja estaven comprovades
					if (combos[c][posicio] != slot)
					{
							candidats[c] = false;
							continue;
					}

					// era l'última tecla del combo
					if (posicio == combos[c].Length - 1)
					{
							if (acumulacions[c] < maxAcumulacions)
									acumulacions[c]++;
							GD.Print($"Combo {c} completat ({acumulacions[c]}/{maxAcumulacions})");
							So.Toca("combo", 1.25f);
							Reiniciar();
							return;
					}

					algunViu = true;
			}

			if (algunViu)
			{
					posicio++;
					temps = 0;
			}
			else
			{
					GD.Print("Combo fallat");
					So.Toca("fallat", 0.6f);
					Reiniciar();
			}
	}

	// Tecles premudes del combo actual (per a la interfície).
	// Tots els candidats vius comparteixen les primeres 'posicio' tecles.
	public int[] TeclesPremudes()
	{
			for (int c = 0; c < combos.Length; c++)
			{
					if (candidats[c])
							return combos[c][..posicio];
			}
			return new int[0];
	}

	// La bala s'emporta els efectes i la pila es buida
	public int[] Buidar()
	{
			int[] efectes = acumulacions;
			acumulacions = new int[combos.Length];
			return efectes;
	}
}
