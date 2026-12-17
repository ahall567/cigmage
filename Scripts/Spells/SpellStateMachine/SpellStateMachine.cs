using Godot;
using System;
using CigMage.StateMachine;

namespace CigMage.Spells.SpellStateMachine;

[GlobalClass]
public partial class SpellStateMachine : StateMachine<SpellState>
{
    private SpellState _initialState = SpellState.Idle;
    public bool IsIdle => CurrentState.StateKey == SpellState.Idle;
    
    // --- EVENTS ---
    public event Action ChargeCompleted;
    public event Action RecoveryCompleted;
    public event Action SpellCastFailed;

    // --- GODOT OVERRIDES ---
    public override void _Ready()
    {
        InitialState = _initialState;
        base._Ready();

        SubscribeToEvents();
    }

    public override void _ExitTree()
    {
        UnsubscribeFromEvents();
    }
    
    // --- PUBLIC API ---
    public void BeginCast() => ChangeState(SpellState.Charge);

    public void ReleaseCast()
    {
        if (CurrentState.StateKey is SpellState.Charge or SpellState.Cast)
        {
            ChangeState(SpellState.Recover);
        }
    }

    // --- INTERNAL LOGIC ---
    private void SubscribeToEvents()
    {
        if (States[SpellState.Charge] is SpellStateCharge chargeState) chargeState.ChargeCompleted += OnChargeCompleted;
        if (States[SpellState.Cast] is SpellStateCast castState) castState.CastFailed += OnCastFailed;
        if (States[SpellState.Recover] is SpellStateRecover recoverState) recoverState.RecoveryCompleted += OnRecoveryCompleted;
    }

    private void UnsubscribeFromEvents()
    {
        if (States[SpellState.Charge] is SpellStateCharge chargeState) chargeState.ChargeCompleted -= OnChargeCompleted;
        if (States[SpellState.Cast] is SpellStateCast castState) castState.CastFailed -= OnCastFailed;
        if (States[SpellState.Recover] is SpellStateRecover recoverState) recoverState.RecoveryCompleted -= OnRecoveryCompleted;
    }
    
    // --- EVENT HANDLERS ---
    private void OnChargeCompleted()
    {
        ChargeCompleted?.Invoke();
    }

    private void OnCastFailed()
    {
        SpellCastFailed?.Invoke();
        ReleaseCast();
    }
    
    private void OnRecoveryCompleted()
    {
        RecoveryCompleted?.Invoke();
    }
}
