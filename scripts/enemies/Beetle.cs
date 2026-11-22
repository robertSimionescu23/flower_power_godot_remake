using Godot;
using System;

public partial class Beetle : Enemy
{

    public RayCast2D GroundCheck;
    public RayCast2D WallCheck;
    private CollisionShape2D _hurtBox;

    public override void _Ready()
    {
        base._Ready();
        GroundCheck     = GetNode<RayCast2D>("GroundCheck");
        WallCheck       = GetNode<RayCast2D>("WallCheck");
        KnockBackTimer  = GetNode<Timer>("KnockBackTimer");
        RagDollTimer  = GetNode<Timer>("RagDollTimer");
        _hurtBox        = GetNode<CollisionShape2D>("HurtBox");

        RagDollTimer.Timeout += RagDollTimerTimeout;
    }

    public virtual void ChangeDirection()
    {
        Direction = -Direction;

        Vector2 scale = Scale;
        scale.X = -scale.X;
        Scale = scale;
    }

    public virtual Vector2 Move(){

        var canGo = GroundCheck.IsColliding() && IsOnFloor() && !WallCheck.IsColliding();

        if(IsAlive && canGo)
            return new Vector2(Speed * Direction, Velocity.Y);
        if(IsAlive && !canGo)
            ChangeDirection();
        if(!IsAlive && IsOnFloor() && KnockBackTimer.IsStopped()) //Velocity after being hit is imposed in the GetHit function
            return new Vector2(0,0);
        return Velocity;
    }

    public virtual Vector2 HandleGravity(double delta)
    {
        Vector2 velocity = Velocity;

        velocity.Y = Mathf.Clamp(velocity.Y, -400f, 400f);
        velocity += GetGravity() * (float)delta;

        return velocity;
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);

        Velocity = Move();
        Velocity = HandleGravity(delta);
    }

    public void RagDollTimerTimeout()
    {
        QueueFree();
    }


}
