using Godot;

namespace CigMage.Combat.Effects;

[GlobalClass]
public partial class CigRefillEffect : CombatEffect
{
	[Export] public int Amount { get; set; } = 1;

	public override void Apply(CombatHandler target, in CombatContext context)
		=> target.ApplyCigRefill(Amount);
}
