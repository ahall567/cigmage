using CigMage.PlayerCharacter.Cig;
using Godot;

namespace CigMage.Combat.PlayerCombat.StateMachine;

[GlobalClass]
public partial class PlayerCombatStateDrag : PlayerCombatStateBase
{
    public override PlayerCombatState StateKey => PlayerCombatState.Drag;

    public override bool CanEnter => Cig is { IsEmpty: false };
    
    // --- STATE METHODS ---
    public override void Init()
    {
        base.Init();
        CigStateMachine.ExhaleCompleted += OnExhaleCompleted;
    }
    public override void Enter()
    {
        base.Enter();
        CigStateMachine.TooMuchSmoke += OnTooMuchSmoke;
        CigStateMachine.ChangeState(CigState.Windup);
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
        CigStateMachine.ChangeState(CigState.Exhale);
    }
    
    // --- GODOT OVERRIDES ---
    public override void _ExitTree()
    {
        UnsubscribeFromEvents();
    }
    
    // --- EVENT HANDLERS ---

    private void OnExhaleCompleted()
    {
        CigStateMachine.ChangeState(CigState.Idle);
    }

    private void OnTooMuchSmoke()
    {
        StateMachine.ChangeState(PlayerCombatState.Cough);
    }
    
    // --- INTERNAL LOGIC ---
    private void UnsubscribeFromEvents()
    {
        CigStateMachine.ExhaleCompleted -= OnExhaleCompleted;
        CigStateMachine.TooMuchSmoke -= OnTooMuchSmoke;
    }
}
