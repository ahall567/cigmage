using CigMage.PlayerCharacter.Cig;
using Godot;

namespace CigMage.Combat.PlayerCombat.StateMachine;

[GlobalClass]
public partial class PlayerCombatStateDrag : PlayerCombatStateBase
{
    public override PlayerCombatState StateKey => PlayerCombatState.Drag;

    public override bool CanEnter =>
        Cig is { IsEmpty: false }
        && CigStateMachine.IsIdle
        && !SpellStateMachine.IsBusy;
    
    // --- STATE METHODS ---
    public override void Enter()
    {
        base.Enter();
        CigStateMachine.TooMuchSmoke += OnTooMuchSmoke;
        CigStateMachine.BeginSmoking();
    }

    public override void HandleInput(InputEvent @event)
    {
        base.HandleInput(@event);
        if (@event.IsActionReleased("take_drag"))
        {
            StateMachine.ChangeState(PlayerCombatState.Idle);
        }
    }

    public override void Exit()
    {
        CigStateMachine.TooMuchSmoke -= OnTooMuchSmoke;
        CigStateMachine.StopSmoking();
    }
    
    // --- GODOT OVERRIDES ---
    public override void _ExitTree()
    {
        UnsubscribeFromEvents();
    }
    
    // --- EVENT HANDLERS ---

    private void OnTooMuchSmoke()
    {
        StateMachine.ChangeState(PlayerCombatState.Cough);
    }
    
    // --- INTERNAL LOGIC ---
    private void UnsubscribeFromEvents()
    {
        CigStateMachine.TooMuchSmoke -= OnTooMuchSmoke;
    }
}
