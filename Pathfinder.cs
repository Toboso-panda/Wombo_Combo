using Godot;

public partial class Pathfinder : Node2D
{
	[Export]
	public TileMapLayer Parets { get; set; }
	private AStarGrid2D grid = new();
	
	public override void _Ready(){
		AddToGroup("pathfinder");
		
		// Obtenir els límits del mapa
		Rect2I region =  Parets.GetUsedRect();
		grid.Region = region;
		grid.CellSize = Parets.TileSet.TileSize;
		
		grid.DiagonalMode = AStarGrid2D.DiagonalModeEnum.OnlyIfNoObstacles;
		grid.Update();
		
		// Set parets com a obstacles
		foreach (Vector2I cell in Parets.GetUsedCells()){
			grid.SetPointSolid(cell);
		}
	}
	
	public Godot.Collections.Array<Vector2> GetPath(Vector2 origen, Vector2 desti){
		
		//Convertir coordenades al sistema del mon
		Vector2I start = Parets.LocalToMap(Parets.ToLocal(origen));
		Vector2I end = Parets.LocalToMap(Parets.ToLocal(desti));
		
		if(!grid.IsInBoundsv(start) || !grid.IsInBoundsv(end)){
			return new Godot.Collections.Array<Vector2>();
		}
		
		// Càlcul del camí
		var cells = grid.GetIdPath(start,end);
		var path = new Godot.Collections.Array<Vector2>();
		
		foreach(Vector2I cell in cells){
			Vector2 localPosition = Parets.MapToLocal(cell);
			path.Add(Parets.ToGlobal(localPosition));
		}
		
		return path;
	}
	
	public bool EsPosicioValida(Vector2 posicioGlobal){
		Vector2I cell = Parets.LocalToMap(Parets.ToLocal(posicioGlobal));
		bool valida = false;
		
		if (grid.IsInBoundsv(cell)) valida = !grid.IsPointSolid(cell);
		return valida;
	}
}
