using CigMage.Spells.SpellStateMachine;
using Godot;

namespace CigMage.Combat.PlayerCombat.StateMachine;

[GlobalClass]
public partial class PlayerCombatStateCast : PlayerCombatStateBase
{
    public override PlayerCombatState StateKey => PlayerCombatState.Cast;

    public override bool CanEnter =>
        SpellStateMachine.IsIdle
        && !CigStateMachine.IsBusy;

    // --- GODOT OVERRIDES ---
    public override void _ExitTree()
    {
        UnsubscribeFromEvents();
    }

    // --- STATE METHODS ---
    public override void Enter()
    {
        base.Enter();
        SpellStateMachine.RecoveryCompleted += OnRecoveryCompleted;
        SpellStateMachine.BeginCast();
    }

    public override void HandleInput(InputEvent @event)
    {
        base.HandleInput(@event);
        if (@event.IsActionReleased("primary_fire"))
        {
            StateMachine.ChangeState(PlayerCombatState.Idle);
        }
    }

    public override void Exit()
    {
        SpellStateMachine.RecoveryCompleted -= OnRecoveryCompleted;
        SpellStateMachine.ReleaseCast();
    }
    
    // --- INTERNAL LOGIC ---
    private void UnsubscribeFromEvents()
    {
        SpellStateMachine.RecoveryCompleted -= OnRecoveryCompleted;
    }
    
    // --- EVENT HANDLERS ---
    private void OnRecoveryCompleted() => StateMachine.ChangeState(PlayerCombatState.Idle);
}
