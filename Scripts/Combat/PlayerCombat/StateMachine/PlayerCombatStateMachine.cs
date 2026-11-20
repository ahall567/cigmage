using CigMage.StateMachine;
using Godot;
using CigMage.PlayerCharacter.Cig;
using CigMage.Spells.SpellStateMachine;

namespace CigMage.Combat.PlayerCombat.StateMachine;

[GlobalClass]
public partial class PlayerCombatStateMachine : StateMachine<PlayerCombatState>
{
    [Export] private PlayerCombatState _initialState;
    
    [Export] public CigStateMachine CigStateMachine { get; private set; }
    [Export] public SpellStateMachine SpellStateMachine { get; private set; }

    public override void _Ready()
    {
        InitialState = _initialState;
        base._Ready();
    }
}
