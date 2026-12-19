using Godot;

[GlobalClass]
public partial class WallJumping: PlayerState
{//TODO: Change so that you can move after a timer

    Timer _wallJumpingTimer;
    Vector2 _jumpingDirection = new Vector2(0,0);

    public override void _Ready()
    {
        _wallJumpingTimer = GetNode<Timer>("WallJumpingTimer");
    }
    public override void Enter()
    {
        _wallJumpingTimer.Start();

        var normal = Player.ClimbCast.GetCollisionNormal(0);

        _jumpingDirection = normal;

        GD.Print(normal + " " + Player.WallJumpStrength);
        Player.Velocity = normal * Player.WallJumpStrength;

        Player.MoveAndSlide();
    }

    public override void Exit()
    {
       Player.AttackBufferTimer.Start();
    }

    public override void Update(double delta)
    {
        base.Update(delta);

        if(Player.IsOnFloor())
            GD.Print("ON floor");

        if(!Player.GroundPoundRay.IsColliding() && Input.IsActionJustPressed("pound"))
            EmitSignal(PlayerState.SignalName.Transitioned, this, "groundpound");

        if(Input.IsActionJustPressed("dash"))
            EmitSignal(PlayerState.SignalName.Transitioned, this, "dashing");

        if(Player.IsOnFloor())
            EmitSignal(PlayerState.SignalName.Transitioned, this, "moving");

        else if(Player.ClimbCast.IsColliding() && _wallJumpingTimer.IsStopped())
            EmitSignal(PlayerState.SignalName.Transitioned, this, "wallclimbing");


        HandleGravity(delta);
    }
}
