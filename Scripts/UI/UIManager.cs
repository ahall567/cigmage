using Godot;

namespace CigMage.UI;

public partial class UIManager : Control
{
	private Control _pausePanel;
	private Control _playerUIPanel;
	private Control _deathPanel;
	
	
	// --- GODOT OVERRIDES ---
	public override void _Ready()
	{
		_pausePanel = GetNode<Control>("PausePanel");
		_playerUIPanel = GetNode<Control>("PlayerUIPanel");
		_deathPanel = GetNode<Control>("DeathPanel");
		
		_pausePanel.Hide();
		_deathPanel.Hide();
		_playerUIPanel.Show();
		Input.MouseMode = Input.MouseModeEnum.Captured;
		
		SubscribeToEvents();
	}

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("toggle_pause"))
		{
			switch (GetTree().Paused)
			{
				case true:
					Unpause();
					break;
				case false:
					Pause();
					break;
			}
		}
	}

	public override void _ExitTree()
	{
		UnsubscribeFromEvents();
	}

	// --- INTERNAL LOGIC ---
	private void Pause()
	{
		_playerUIPanel.Hide();
		Input.MouseMode = Input.MouseModeEnum.Visible;
		_pausePanel.Show();
		GetTree().Paused = true;
		EventBus.Instance.PublishGamePaused(true);
	}

	private void Unpause()
	{
		_pausePanel.Hide();
		Input.MouseMode = Input.MouseModeEnum.Captured;
		_playerUIPanel.Show();
		GetTree().Paused = false;
		EventBus.Instance.PublishGamePaused(false);
	}

	private void SubscribeToEvents()
	{
		EventBus.Instance.PlayerHealthZero += OnPlayerHealthZero;
	}

	private void UnsubscribeFromEvents()
	{
		EventBus.Instance.PlayerHealthZero -= OnPlayerHealthZero;
	}
	
	// --- EVENT HANDLERS ---
	private void OnPlayerHealthZero()
	{
		_playerUIPanel.Hide();
		Input.MouseMode = Input.MouseModeEnum.Visible;
		_deathPanel.Show();
		GetTree().Paused = true;
		EventBus.Instance.PublishGamePaused(true);
	}
}
