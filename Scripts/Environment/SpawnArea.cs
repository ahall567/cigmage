using Godot;

namespace CigMage.Environment;

public partial class SpawnArea : Node3D
{
	[Export] private Node3D _point1;
	[Export] private Node3D _point2;
	
	// --- PUBLIC API ---
	public Vector3 GetRandomPoint()
	{
		float xValue = (float)GD.RandRange(_point1.Position.X, _point2.Position.X);
		float zValue = (float)GD.RandRange(_point1.Position.Z, _point2.Position.Z);

		return new Vector3(xValue, 1f, zValue);
	}
}
