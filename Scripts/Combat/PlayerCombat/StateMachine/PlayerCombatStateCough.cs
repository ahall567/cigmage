using Godot;

namespace CigMage.Combat.PlayerCombat.StateMachine;

[GlobalClass]
public partial class PlayerCombatStateCough : PlayerCombatStateBase
{
    public override PlayerCombatState StateKey => PlayerCombatState.Cough;

    private float _coughTime = 1f;

    public override void Enter()
    {
        base.Enter();
        CigStateMachine.StopSmoking();
    }

    public override void Update(double delta)
    {
        base.Update(delta);
        // TODO: Change this an OnAnimationFinished handler once AnimationPlayer is implemented
        if (TimeInState >= _coughTime) StateMachine.ChangeState(PlayerCombatState.Idle);
    }
}
