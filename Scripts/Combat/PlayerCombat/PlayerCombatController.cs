using Godot;
using System.Collections.Generic;
using CigMage.Extensions;
using CigMage.Spells;
using CigMage.PlayerCharacter.Cig;

namespace CigMage.Combat.PlayerCombat;

[GlobalClass]
public partial class PlayerCombatController : Node3D
{
    private ManaComponent _manaComponent;
    private HealthComponent _healthComponent;
    private SpellBase _spell;
    private CigBase _cig;
    private CombatHandler _combatHandler;

    public HealthComponent HealthComponent => _healthComponent;
    public ManaComponent ManaComponent => _manaComponent;
    public SpellBase Spell => _spell;
    public CigBase Cig => _cig;
    
    
    // --- GODOT OVERRIDES ---
    public override void _Ready()
    {
        _manaComponent = this.GetChildByType<ManaComponent>();
        _spell = this.GetChildByType<SpellBase>();
        _healthComponent = this.GetChildByType<HealthComponent>();
        _cig = this.GetChildByType<CigBase>();
        _combatHandler = this.GetChildByType<CombatHandler>();

        if (_spell != null)
        {
            _spell.SpellSpawned += OnSpellSpawned;
            InitChildren();
        }

        if (_healthComponent != null)
        {
            _healthComponent.HealthChanged += OnHealthChanged;
            _healthComponent.HealthZero += OnHealthZero;
        }

        if (_combatHandler != null)
        {
            _combatHandler.CigRefillTaken += OnCigRefillTaken;
        }
    }

    public override void _ExitTree()
    {
        if(_spell != null) _spell.SpellSpawned -= OnSpellSpawned;
        if (_healthComponent != null)
        {
            _healthComponent.HealthChanged -= OnHealthChanged;
            _healthComponent.HealthZero -= OnHealthZero;
        }
        if (_combatHandler != null) _combatHandler.CigRefillTaken -= OnCigRefillTaken;
    }

    // --- PUBLIC API ---
    public float GetManaValue()
    {
        return _manaComponent.CurrentValue;
    }
    
    
    // --- INTERNAL LOGIC ---
    private void InitChildren()
    {
        List<Node> allChildren = this.GetChildrenByType<Node>();
        foreach (Node child in allChildren)
        {
            if (child is IRequireSpellData needsData)
            {
                needsData.InitFromData(_spell.SpellData);
            }
        }
    }
    
    // --- EVENT HANDLERS ---
    private void OnSpellSpawned(Node spellNode, SpellDataResource spellData)
    {
        _manaComponent.Decrease(spellData.ManaCost);
    }

    private void OnHealthChanged(float newValue, float maxValue)
    {
        EventBus.Instance.PublishPlayerHealthValueChanged(newValue, maxValue);
    }

    private void OnHealthZero()
    {
        EventBus.Instance.PublishPlayerHealthZero();
    }

    private void OnCigRefillTaken(int amount)
    {
        GD.Print("PlayerCombatController: OnCigRefillTaken");
        _cig?.RefillInventory(amount);
    }
}
