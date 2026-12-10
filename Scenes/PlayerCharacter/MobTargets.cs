using Godot;
using CigMage.Utils;
using CigMage.Extensions;


namespace CigMage.PlayerCharacter;

public partial class MobTargets : Node3D
{
    private ShuffleBag<Node3D> _targets;

    public override void _Ready()
    {
        _targets = new ShuffleBag<Node3D>(this.GetChildrenByType<Node3D>());
    }

    public Node3D GetNextTarget()
    {
        return _targets.GetNext();
    }
}
