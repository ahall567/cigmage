using Godot;
using System;
using CigMage.Extensions;
using CigMage.Combat;
using CigMage.PlayerCharacter;

namespace CigMage.Mobs;

public partial class MobController : CharacterBody3D
{
    [Export] private float _movementSpeed;
    
    private Node3D _target;

    private Timer _attackCooldown;
    
    private CombatHandler _combatHandler;
    private NavigationAgent3D _navAgent;
    
    // --- EVENTS ---
    public event Action<MobController> MobDied;
    
    // --- GODOT OVERRIDES ---
    public override void _Ready()
    {
        _combatHandler = this.GetChildByType<CombatHandler>();
        _navAgent = this.GetChildByType<NavigationAgent3D>();
        _navAgent.VelocityComputed += OnVelocityComputed;

        _attackCooldown = new Timer();
        _attackCooldown.WaitTime = 0.25f; // TODO: Un-magic number this
        _attackCooldown.OneShot = true;
        _attackCooldown.Timeout += OnAttackCooldownExpired;
        AddChild(_attackCooldown);
        _attackCooldown.Start();
        
        SubscribeToEvents();
    }

    public override void _PhysicsProcess(double delta)
    {
        _navAgent.TargetPosition = _target.GlobalPosition;
        
        // Check for gravity
        Vector3 velocity = Velocity;
        if (!IsOnFloor())
        {
            velocity += GetGravity() * (float)delta;
        }
        Velocity = velocity;

        Vector3 desired = Vector3.Zero;

        if (!_navAgent.IsNavigationFinished())
        {
            Vector3 next = _navAgent.GetNextPathPosition();
            Vector3 flat = new Vector3(next.X - GlobalPosition.X, 0f, next.Z - GlobalPosition.Z);

            if (flat.LengthSquared() > 0.0001f)
            {
                LookAt(new Vector3(next.X, GlobalPosition.Y, next.Z), Vector3.Up);
                desired = flat.Normalized() * _movementSpeed;
            }
        }

        if (_navAgent.AvoidanceEnabled)
        {
            _navAgent.Velocity = desired;
        }
        else
        {
            OnVelocityComputed(desired);
        }
    }

    public override void _ExitTree()
    {
        UnsubscribeFromEvents();
    }
    
    // --- PUBLIC API ---
    
    // Temporary logic for Player reference injection - find a better way to do this later
    public void Init(Node3D target)
    {
        _target = target;
        _movementSpeed = 3; // TODO: Un-Magic number this
    }

    // --- INTERNAL LOGIC ---
    private void SubscribeToEvents()
    {
        _combatHandler.HealthZero += OnHealthZero;
    }

    private void UnsubscribeFromEvents()
    {
        _combatHandler.HealthZero -= OnHealthZero;
        _navAgent.VelocityComputed -= OnVelocityComputed;
    }
    
    // --- EVENT HANDLERS ---
    private void OnVelocityComputed(Vector3 safeVelocity)
    {
        Vector3 velocity = Velocity;
        velocity.X = safeVelocity.X;
        velocity.Z = safeVelocity.Z;
        Velocity = velocity;
        MoveAndSlide();
    }
    
    private void OnAttackCooldownExpired()
    {
        _combatHandler.ImpulseAttack();
        _attackCooldown.Start();
    }
    
    private void OnHealthZero()
    {
        MobDied.Invoke(this);
        QueueFree();
    }
}
