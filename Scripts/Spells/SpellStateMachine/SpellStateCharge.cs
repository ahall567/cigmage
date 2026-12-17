using Godot;
using System;

namespace CigMage.Spells.SpellStateMachine;

[GlobalClass]
public partial class SpellStateCharge : SpellStateBase, IRequireSpellData
{
    public override SpellState StateKey => SpellState.Charge;

    private float _chargeTime;
    
    // --- EVENTS ---
    public event Action ChargeCompleted;
    
    // --- STATE METHODS ---
    public override void Update(double delta)
    {
        base.Update(delta);
        // TODO: Change this an OnAnimationFinished handler once AnimationPlayer is implemented
        if (TimeInState >= _chargeTime) SpellStateMachine.ChangeState(SpellState.Cast);
    }
    
    // --- IRequireSpellData IMPLEMENTATION ---
    public void InitFromData(SpellDataResource spellData)
    {
        _chargeTime = spellData.ChargeTime;
    }
}
