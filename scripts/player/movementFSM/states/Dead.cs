using Godot;

[GlobalClass]
public partial class Dead: PlayerState
{
    public override void Enter()
    {
        Player.Velocity = new Vector2 (- Player.Velocity.X, 2 * Player.JumpVelocity); //TODO: Change velocity to a variable and figure out while the x velocity works like this
        Player.GetNode<CollisionShape2D>("CollisionShape2D").Disabled = true;
        Player.GetNode<Area2D>("HurtBox").Monitoring                  = false;
        GetNode<Timer>("DeathDuration").Start();
    }

    public override void Exit()
    {
        Player.GetNode<CollisionShape2D>("CollisionShape2D").Disabled = false;
        Player.GetNode<Area2D>("HurtBox").Monitoring                  = true;
        Player.Rotation = 0f;
    }

    public override void Update(double delta)
    {
        base.Update(delta);

        Player.Rotate(Mathf.DegToRad(10));

        HandleGravity(delta);
    }

    public void OnDeathDurationTimeout()
    {
        Player.Respawn();
        EmitSignal(PlayerState.SignalName.Transitioned, this, "idle");
    }
}
