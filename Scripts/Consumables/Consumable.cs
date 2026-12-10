using Godot;
using CigMage.Combat;
using CigMage.PlayerCharacter;
using CigMage.Extensions;

namespace CigMage.Consumables;

public partial class Consumable : RigidBody3D
{
	[Export] private Area3D _pickupRange;
	[Export] private CombatHandler _combatHandler;
	
	private MeshInstance3D _meshInstance;

	private Tween _tween;

	// --- GODOT OVERRIDES ---
	public override void _Ready()
	{
		_meshInstance = this.GetChildByType<MeshInstance3D>();
		_pickupRange.BodyEntered += OnPickupRangeBodyEntered;
		StartBobbing();
	}

	public override void _ExitTree()
	{
		_pickupRange.BodyEntered -= OnPickupRangeBodyEntered;
	}
	
	// --- INTERNAL LOGIC ---
	private void StartBobbing()
	{
		float baseY = _meshInstance.Position.Y;

		_tween = CreateTween().SetLoops();
		_tween.TweenProperty(_meshInstance, "position:y", baseY + 0.25f, 0.5)
			.SetTrans(Tween.TransitionType.Sine)
			.SetEase(Tween.EaseType.InOut);
		_tween.TweenProperty(_meshInstance, "position:y", baseY - 0.25f, 0.5)
			.SetTrans(Tween.TransitionType.Sine)
			.SetEase(Tween.EaseType.InOut);
	}

	// --- EVENT HANDLERS ---
	private void OnPickupRangeBodyEntered(Node3D body)
	{
		if (body is Player player)
		{
			_combatHandler.ImpulseAttack();
			QueueFree();
		}
	}
}
