using Godot;
using System;

namespace CigMage.Combat.PlayerCombat.StateMachine;

[GlobalClass]
public partial class PlayerCombatStateLight : PlayerCombatStateBase
{
	public override PlayerCombatState StateKey => PlayerCombatState.Light;
	
	// --- EVENTS ---
	public event Action LightComplete;
	
	// --- STATE METHODS ---
	public override void Enter()
	{
		base.Enter();
		Cig.Relight();
	}
	
	public override void Update(double delta)
	{
		base.Update(delta);
		// TODO: Change this an OnAnimationFinished handler once AnimationPlayer is implemented
		if (TimeInState >= 0.5f) StateMachine.ChangeState(PlayerCombatState.Idle);
	}

	public override void Exit()
	{
		base.Exit();
		LightComplete?.Invoke();
	}
}
