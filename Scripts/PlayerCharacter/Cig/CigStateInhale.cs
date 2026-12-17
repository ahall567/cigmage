using Godot;
using System;

namespace CigMage.PlayerCharacter.Cig;

[GlobalClass]
public partial class CigStateInhale : CigStateBase
{
    public override CigState StateKey => CigState.Inhale;

    [Export] private float _maxInhaleTime = 3f; // TODO: Un-magic number this

    private bool _coughed;

    public event Action TooMuchSmoke;
    public event Action InhaleCompleted;
    
    
    // --- STATE METHODS ---
    public override void Enter()
    {
        base.Enter();
        _coughed = false;
    }
    public override void Update(double delta)
    {
        base.Update(delta);
        if (!_coughed && TimeInState >= _maxInhaleTime)
        {
            _coughed = true;
            TooMuchSmoke?.Invoke();
        }
        CigBaseParent.RegenMana(delta);
    }

    public override void Exit()
    {
        base.Exit();
        InhaleCompleted?.Invoke();
    }
}
