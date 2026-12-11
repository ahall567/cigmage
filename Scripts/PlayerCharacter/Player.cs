using Godot;
using CigMage.Extensions;

namespace CigMage.PlayerCharacter;

public partial class Player : CharacterBody3D
{
	private float _speed = 5.0f;
	private float _jumpVelocity = 4.5f;
	private float _acceleration = 0.5f;

	private PlayerHead _head;
	private MobTargets _targets;
	
	// --- GODOT OVERRIDES ---
	public override void _Ready()
	{
		_head = this.GetChildByType<PlayerHead>();
		_targets = this.GetChildByType<MobTargets>();
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector3 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("jump") && IsOnFloor())
		{
			velocity.Y = _jumpVelocity;
		}

		// Get the input direction and handle the movement/deceleration.
		Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_forward", "move_backwards");
		// Re-project the direction to the head's transform. This makes "forward" wherever the camera is looking.
		Vector3 direction = (_head.GlobalTransform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		if (direction != Vector3.Zero)
		{
			velocity.X = Mathf.MoveToward(Velocity.X, direction.X * _speed, _acceleration);
			velocity.Z = Mathf.MoveToward(Velocity.Z, direction.Z * _speed, _acceleration);
		}
		else
		{
			// Use MoveToward to slow down instead of immediately stopping
			velocity.X = Mathf.MoveToward(Velocity.X, 0, _acceleration);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, _acceleration);
		}

		Velocity = velocity;
		MoveAndSlide();
	}
	
	// --- PUBLIC API ---
	public Node3D GetNextTarget()
	{
		return _targets.GetNextTarget();
	}

	public void Kill()
	{
		EventBus.Instance.PublishPlayerDied();
	}
}
