using Godot;
using System;
using CigMage.Extensions;
using CigMage.Combat.PlayerCombat;

namespace CigMage.PlayerCharacter.Cig;

public partial class CigBase : Node3D
{
    [Export] private ManaComponent _manaComponent;
    [Export] private float _refillRate;
    [Export] private float _maxLifetime;

    private CigInventory _inventory;

    public Label3D StateLabel;

    public event Action Emptied;

    private float _currentLifetime;
    public float CurrentLifetime
    {
        get => _currentLifetime;
        private set
        {
            float clampedValue = Mathf.Clamp(value, 0, _maxLifetime);
            if (Mathf.IsEqualApprox(_currentLifetime, clampedValue)) return;

            bool wasEmpty = IsEmpty;
            _currentLifetime = clampedValue;

            if (!wasEmpty && IsEmpty)
            {
                GD.Print("Cigarette is empty.");
                Emptied?.Invoke();
            }
        }
    }

    public bool IsEmpty => CurrentLifetime <= 0;
    
    // --- PUBLIC API ---
    public void RegenMana(double delta)
    {
        if (IsEmpty) return;

        float manaToAdd = Mathf.Min(_refillRate * (float)delta, _currentLifetime);
        _manaComponent.Increase(manaToAdd);
        CurrentLifetime -= manaToAdd;
        GD.Print($"Cig amount: {CurrentLifetime}");
    }

    public void Relight()
    {
        if (!IsEmpty)
        {
            GD.Print("Cigarette is already lit.");
            return;
        }
        if (_inventory.IsEmpty)
        {
            GD.Print("No Cigs in inventory");
            return;
        }

        _inventory.CurrentValue--;
        EventBus.Instance.PublishCigValueChanged(_inventory.CurrentValue);
        CurrentLifetime = _maxLifetime;
    }

    public void RefillInventory(int amount)
    {
        _inventory.CurrentValue++;
        EventBus.Instance.PublishCigValueChanged(_inventory.CurrentValue);
    }

    // --- GODOT OVERRIDES ---
    public override void _EnterTree()
    {
        StateLabel = this.GetChildByType<Label3D>();
        _inventory = this.GetChildByType<CigInventory>();
    }

    public override void _Ready()
    {
        _currentLifetime = _maxLifetime;
    }
}
