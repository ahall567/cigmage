using Godot;
using System;
using System.Threading.Tasks;

namespace CigMage.PlayerCharacter.Cig;

[GlobalClass]
public partial class CigStateWindup : CigStateBase
{
    public override CigState StateKey => CigState.Windup;
    
    // --- EVENTS ---
    public event Action WindupCompleted;

    public override void Update(double delta)
    {
        base.Update(delta);
        // TODO: Change this an OnAnimationFinished handler once AnimationPlayer is implemented
        if (TimeInState >= 0.5f) CigStateMachine.ChangeState(CigState.Inhale);
    }

    public override void Exit()
    {
        base.Exit();
        WindupCompleted?.Invoke();
    }
}
