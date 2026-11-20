using Godot;
using System;
using System.Threading.Tasks;
using CigMage.PlayerCharacter.Cig;

namespace CigMage.Combat.PlayerCombat.StateMachine;

[GlobalClass]
public partial class PlayerCombatStateLight : PlayerCombatStateBase
{
	public override PlayerCombatState StateKey => PlayerCombatState.Light;
	
	// --- EVENTS ---
	public event Action LightComplete;
	
	// --- STATE METHODS ---
	public override async void Enter()
	{
		base.Enter();
		Cig.Relight();

		await WaitTime();
		LightComplete?.Invoke();
		StateMachine.ChangeState(PlayerCombatState.Idle);
	}
	
	// --- INTERNAL LOGIC ---
	// TODO: Remove coroutine once AnimationPlayer is implemented.
	private async Task WaitTime()
	{
		await ToSignal(GetTree().CreateTimer(0.5f), SceneTreeTimer.SignalName.Timeout);
	}
}
