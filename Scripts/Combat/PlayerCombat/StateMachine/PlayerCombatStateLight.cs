using Godot;
using System;
using CigMage.PlayerCharacter.Cig;

namespace CigMage.Combat.PlayerCombat.StateMachine;

[GlobalClass]
public partial class PlayerCombatStateLight : PlayerCombatStateBase
{
	public override PlayerCombatState StateKey => PlayerCombatState.Light;

	public override bool CanEnter =>
		Cig is { IsEmpty: true }
		&& CigStateMachine.IsIdle;
	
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
