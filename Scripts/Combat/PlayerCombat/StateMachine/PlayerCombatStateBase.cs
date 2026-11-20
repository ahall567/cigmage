using Godot;
using CigMage.Extensions;
using CigMage.PlayerCharacter;
using CigMage.PlayerCharacter.Cig;
using CigMage.StateMachine;
using CigMage.Spells;
using CigMage.Spells.SpellStateMachine;
namespace CigMage.Combat.PlayerCombat.StateMachine;

public abstract partial class PlayerCombatStateBase : State<PlayerCombatState>
{
    [Export] protected Label3D StateLabel;
    
    protected PlayerCombatController PlayerCombatControllerParent => Parent as PlayerCombatController;
    
    protected SpellStateMachine SpellStateMachine;
    protected SpellBase Spell => SpellStateMachine.Parent as SpellBase;
    
    protected CigStateMachine CigStateMachine;
    protected CigBase Cig => CigStateMachine.Parent as CigBase;

    public override void Init()
    {
        if (StateMachine is PlayerCombatStateMachine machine)
        {
            CigStateMachine = machine.CigStateMachine;
            SpellStateMachine = machine.SpellStateMachine;
        }
        else
        {
            GD.PushError($"{Name}: parent is not a PlayerCombatStateMachine");
        }
    }

    public override void Enter()
    {
        base.Enter();
        StateLabel.Text = $"PlayerCombatState: {StateKey.ToString()}";
    }
}