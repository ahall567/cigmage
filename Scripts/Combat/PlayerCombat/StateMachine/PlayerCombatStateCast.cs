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

    // --- STATE METHODS ---
    public override void Enter()
    {
        base.Enter();
        SpellStateMachine.BeginCast();
    }

    public override void Update(double delta)
    {
        base.Update(delta);
        if (!SpellStateMachine.IsBusy)
        {
            StateMachine.ChangeState(PlayerCombatState.Idle);
        }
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
        SpellStateMachine.ReleaseCast();
    }
}
