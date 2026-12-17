using Godot;
using System;
using System.Threading.Tasks;

namespace CigMage.PlayerCharacter.Cig;

[GlobalClass]
public partial class CigStateExhale : CigStateBase
{
    public override CigState StateKey => CigState.Exhale;
    public override bool BlocksOtherActions => false;

    // --- EVENTS ---
    public event Action ExhaleCompleted;
    
    // --- STATE METHODS ---
    public override void Update(double delta)
    {
        base.Update(delta);
        // TODO: Change this an OnAnimationFinished handler once AnimationPlayer is implemented
        if (TimeInState >= 0.5f) CigStateMachine.ChangeState(CigState.Idle);
    }

    public override void Exit()
    {
        base.Exit();
        ExhaleCompleted?.Invoke();
    }
}
