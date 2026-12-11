using Godot;
using CigMage.PlayerCharacter;

namespace CigMage.Environment;

/// <summary>
/// Used to kill anything that leaves the intended environment
/// </summary>
public partial class Killzone : Area3D
{
	// --- GODOT OVERRIDES ---
	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	public override void _ExitTree()
	{
		BodyEntered -= OnBodyEntered;
	}

	private void OnBodyEntered(Node3D node)
	{
		if (node is Player player)
		{
			player.Kill();
		}
		else
		{
			node.QueueFree();
		}
	}
}
