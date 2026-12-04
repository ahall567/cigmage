using Godot;

namespace CigMage.UI;

public partial class CigInventoryBox : HBoxContainer
{
	// --- GODOT OVERRIDES ---
	public override void _Ready()
	{
		EventBus.Instance.PlayerCigValueChanged += Update; // TODO: Add an EventHandler method instead of calling Update directly
		
	}
	
	public override void _ExitTree()
	{
		EventBus.Instance.PlayerCigValueChanged -= Update;
	}

	private void Update(int value)
	{
		for (int i = 0; i < GetChildCount(); i++)
		{
			var nextChild = GetChild(i);
			if (nextChild is Control control)
			{
				control.Visible = value > i;
			}
		}
	}
}
