using Godot;

[GlobalClass]
public partial class WallJumping: PlayerState
{//TODO: Change so that you can move after a timer
    public override void Enter()
    {
        Player.Velocity = Player.ClimbCast.GetCollisionNormal(0) * Player.WallJumpStrength;
    }

    public override void Update(double delta)
    {
        base.Update(delta);

        if(!Player.GroundPoundRay.IsColliding() && Input.IsActionJustPressed("pound"))
            EmitSignal(PlayerState.SignalName.Transitioned, this, "groundpound");

        else if(Input.IsActionJustPressed("dash"))
            EmitSignal(PlayerState.SignalName.Transitioned, this, "dashing");

        else if(Player.IsOnFloor())
            EmitSignal(PlayerState.SignalName.Transitioned, this, "moving");

        HandleGravity(delta);
    }
}
