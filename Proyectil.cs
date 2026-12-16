using Godot;
using System.Collections.Generic;

public partial class Proyectil : Area2D
{
	[Export]
	public float Speed { get; set; } = 700.0f;

	public Vector2 Direction { get; set; } = Vector2.Right;

	[Export]
	public float MalBase { get; set; } = 1.0f;

	// efectes que porta la bala (ordre a ComboDetector)
	public int[] Efectes { get; set; } = new int[9];

	// Més mal: +50% per acumulació
	public float Mal => MalBase * (1 + 0.5f * Efectes[1]);

	// Duplica: quantes mitosis li queden a aquesta bala
	public int Mitosis { get; set; } = 0;

	[Export]
	public float TempsMitosi { get; set; } = 0.5f;

	// graus que es separa cada meitat
	[Export]
	public float AngleMitosi { get; set; } = 10.0f;

	// Ralentitza: -25% de velocitat per acumulació, durant DuradaLentitud segons
	[Export]
	public float DuradaLentitud { get; set; } = 2.0f;

	// Teledirigida: radians per segon que gira cap a l'enemic, per acumulació
	[Export]
	public float GirTeledirigida { get; set; } = 3.0f;

	// Explota: radi de l'explosió per acumulació
	[Export]
	public float RadiExplosio { get; set; } = 60.0f;

	// Agrupa: en tocar, xucla els enemics dins d'aquest radi (per acumulació) cap al punt d'impacte
	[Export]
	public float RadiAgrupa { get; set; } = 100.0f;

	// segons que dura la bala
	[Export]
	public float TempsVida { get; set; } = 3.0f;

	// capa de col·lisió de les parets
	const uint CapaParets = 2;

	float temps = 0;
	float tempsVida = 0;
	int rebotsFets = 0;
	List<Enemic> tocats = new List<Enemic>();

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (Efectes[6] > 0)
		{
			Teledirigir((float)delta);
		}

		Moure((float)delta);

		tempsVida += (float)delta;
		if (tempsVida >= TempsVida)
		{
			QueueFree();
		}

		temps += (float)delta;
		if (Mitosis > 0 && temps >= TempsMitosi)
		{
			FerMitosi();
		}
	}

	private void FerMitosi()
	{
		Mitosis--;
		temps = 0;

		float angle = Mathf.DegToRad(AngleMitosi);

		Proyectil copia = GD.Load<PackedScene>(SceneFilePath).Instantiate<Proyectil>();
		copia.GlobalPosition = GlobalPosition;
		copia.Direction = Direction.Rotated(-angle);
		copia.Rotation = copia.Direction.Angle();
		copia.Efectes = Efectes;
		copia.Mitosis = Mitosis;
		// diferit: no es poden afegir àrees de col·lisió durant un senyal de col·lisió
		GetParent().CallDeferred(Node.MethodName.AddChild, copia);

		Direction = Direction.Rotated(angle);
		Rotation = Direction.Angle();
	}

	// Es mou fins a la paret: si en toca una rebota (si li queden rebots) o s'esborra
	private void Moure(float delta)
	{
		Vector2 desti = GlobalPosition + Direction * Speed * delta;
		var raig = PhysicsRayQueryParameters2D.Create(GlobalPosition, desti, CapaParets);
		var xoc = GetWorld2D().DirectSpaceState.IntersectRay(raig);

		if (xoc.Count == 0)
		{
			GlobalPosition = desti;
			return;
		}

		if (rebotsFets >= Efectes[4])
		{
			QueueFree();
			return;
		}

		rebotsFets++;
		Vector2 normal = (Vector2)xoc["normal"];
		GlobalPosition = (Vector2)xoc["position"] + normal;
		Direction = Direction.Bounce(normal);
		Rotation = Direction.Angle();
	}

	private void Teledirigir(float delta)
	{
		Enemic mesProper = null;
		float distMin = float.MaxValue;
		foreach (Node node in GetTree().GetNodesInGroup("enemics"))
		{
			Enemic e = (Enemic)node;
			if (tocats.Contains(e))
			{
				continue;
			}
			float dist = GlobalPosition.DistanceSquaredTo(e.GlobalPosition);
			if (dist < distMin)
			{
				distMin = dist;
				mesProper = e;
			}
		}
		if (mesProper == null)
		{
			return;
		}

		float angle = Direction.AngleTo(mesProper.GlobalPosition - GlobalPosition);
		float maxGir = GirTeledirigida * Efectes[6] * delta;
		Direction = Direction.Rotated(Mathf.Clamp(angle, -maxGir, maxGir));
		Rotation = Direction.Angle();
	}

	private void Explotar()
	{
		float radi = RadiExplosio * Efectes[7];
		GD.Print($"Explosió de radi {radi}");
		foreach (Node node in GetTree().GetNodesInGroup("enemics"))
		{
			Enemic e = (Enemic)node;
			if (GlobalPosition.DistanceTo(e.GlobalPosition) <= radi)
			{
				e.RebreMal(Mal);
			}
		}
	}

	private void Agrupar()
	{
		float radi = RadiAgrupa * Efectes[8];
		foreach (Node node in GetTree().GetNodesInGroup("enemics"))
		{
			Enemic e = (Enemic)node;
			if (GlobalPosition.DistanceTo(e.GlobalPosition) <= radi)
			{
				e.Atraure(GlobalPosition);
			}
		}
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is Enemic enemic)
		{
			// les mitosis que falten es fan al contacte: les còpies neixen a sobre
			// de l'enemic, el toquen ells mateixos i fan les seves mitosis
			while (Mitosis > 0)
			{
				FerMitosi();
			}
			if (Efectes[2] > 0)
			{
				enemic.Ralentitzar(1 - 0.25f * Efectes[2], DuradaLentitud);
			}

			enemic.RebreMal(Mal);
			So.TocaVariat("impacte");

			if (Efectes[8] > 0)
			{
				Agrupar();
			}

			if (Efectes[7] > 0)
			{
				Explotar();
			}

			// Perfora: travessa un enemic més per acumulació
			tocats.Add(enemic);
			if (tocats.Count > Efectes[3])
			{
				QueueFree();
			}
		}
	}
}
