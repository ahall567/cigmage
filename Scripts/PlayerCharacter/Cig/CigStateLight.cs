using Godot;
using System;

namespace CigMage.PlayerCharacter.Cig;

[GlobalClass]
public partial class CigStateLight : CigStateBase
{
    public override CigState StateKey => CigState.Light;

    public event Action LightCompleted;
    
    // --- STATE METHODS ---
    public override void Exit()
    {
        base.Exit();
        LightCompleted?.Invoke();
    }
}
