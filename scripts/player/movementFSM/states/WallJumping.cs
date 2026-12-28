using System.Transactions;
using Godot;

[GlobalClass]
public partial class WallJumping: PlayerState
{//TODO: Change so that you can move after a timer

    Timer _wallJumpingTimer;
    public Vector2 Trajectory;
    bool extraJumpReady = true;

    public override void _Ready()
    {
        _wallJumpingTimer = GetNode<Timer>("WallJumpingTimer");
    }

    public Vector2 CalculateTrajectory()
    {
        var wallNormal = Player.ClimbCast.GetCollisionNormal(0);
        Vector2 velocityDirection = Player.Velocity.Normalized();

        return (velocityDirection + wallNormal).Normalized();
    }


    public override void Enter()
    {
        Player.Attack();

        //Allowed one extra jump every time the state occurs
        extraJumpReady = true;

        _wallJumpingTimer.Start();//Avoid resticking to wall instantly

        //The jump will have 2 vector components:
        //The wall normal component, the jump goes away from the wall
        //The velocity component, the jump will take into consideration the current velocity
        //The final trajectory will be the normalised sum of the two components
        Trajectory = CalculateTrajectory();

        Player.Velocity = Trajectory * Player.WallJumpStrength;
    }

    public override void Exit()
    {
       Player.AttackBufferTimer.Start();
    }

    public override void Update(double delta)
    {
        base.Update(delta);

        if(!Player.GroundPoundRay.IsColliding() && Input.IsActionJustPressed("pound"))
            EmitSignal(PlayerState.SignalName.Transitioned, this, "groundpound");

        if(Input.IsActionJustPressed("jump") && extraJumpReady){
            Player.Velocity = Trajectory * Player.WallJumpStrength;
            extraJumpReady = false;
        }

        if(Player.IsOnFloor() || Player.IsOnWall() || Player.IsOnCeiling())
            EmitSignal(PlayerState.SignalName.Transitioned, this, "moving");

        else if(Player.ClimbCast.IsColliding() && _wallJumpingTimer.IsStopped())
            EmitSignal(PlayerState.SignalName.Transitioned, this, "wallclimbing");


        HandleGravity(delta);
    }
}
