using Godot;
using System;
using CigMage.StateMachine;

namespace CigMage.PlayerCharacter.Cig;

[GlobalClass]
public partial class CigStateMachine : StateMachine<CigState>
{
    private CigState _initialState = CigState.Idle;

    public bool IsIdle => CurrentState.StateKey == CigState.Idle;

    public event Action WindupCompleted;
    public event Action ExhaleCompleted;
    public event Action TooMuchSmoke;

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
    public void BeginSmoking() => ChangeState(CigState.Windup);
    public void StopSmoking()
    {
        if (CurrentState.StateKey is CigState.Windup or CigState.Inhale)
        {
            ChangeState(CigState.Exhale);
        }
    }
    
    // --- INTERNAL LOGIC ---
    private void SubscribeToEvents()
    {
        if (States[CigState.Windup] is CigStateWindup windupState) windupState.WindupCompleted += OnWindupCompleted;
        if (States[CigState.Exhale] is CigStateExhale exhaleState) exhaleState.ExhaleCompleted += OnExhaleCompleted;
        if (States[CigState.Inhale] is CigStateInhale inhaleState) inhaleState.TooMuchSmoke += OnTooMuchSmoke;
    }

    private void UnsubscribeFromEvents()
    {
        if (States[CigState.Windup] is CigStateWindup windupState) windupState.WindupCompleted -= OnWindupCompleted;
        if (States[CigState.Exhale] is CigStateExhale exhaleState) exhaleState.ExhaleCompleted -= OnExhaleCompleted;
        if (States[CigState.Inhale] is CigStateInhale inhaleState) inhaleState.TooMuchSmoke -= OnTooMuchSmoke;
    }
    
    // --- EVENT HANDLERS ---
    private void OnWindupCompleted()
    {
        WindupCompleted?.Invoke();
    }

    private void OnExhaleCompleted()
    {
        ExhaleCompleted?.Invoke();
    }

    private void OnTooMuchSmoke()
    {
        TooMuchSmoke?.Invoke();
    }
}
