using System;
using Godot;

[GlobalClass]
public partial class WallClimbing: PlayerState
{
    int _climbDirection;
    Vector2 _currNormal;

    [Export]
    private bool TangentForceDebug = false;

    private float DEBUG_MaxWallTraversingSpeed = 0f;

    [Export]
    private float _pressureForce = 50f;
    public override void Enter()
    {
       Player.Attack();

        _currNormal = Player.ClimbCast.GetCollisionNormal(0);

       //Minus is used, because to go right on the horizontal plane, you must rotate the normal to -90 degs
        if(CheckNormalIsVertical()){
            //if the climb is starting on the horizontal direction, take into account player direction
            if(_currNormal.Y < 0)
                _climbDirection = Player.LastPositiveDirectionUsed; //If the normal is pointing up, to go right, the normal must be rotated clockwise, in direction of the player
            else
                _climbDirection = -Player.LastPositiveDirectionUsed; //If the normal is pointing down, to go right, the normal must be rotated counter clockwise, in opposite direction of the player
        }
        else
            //if the climb is starting on the vertical direction, go up every time
            _climbDirection = Player.LastPositiveDirectionUsed; //If the player is moving right (direction is 1), he will generate a left pointing horizontal normal
                                                                //That normal needs to be rotated 90 degs to go up. Same sotry but negative, for left
    }

    public override void Exit()
    {
       Player.AttackBufferTimer.Start();
    }


    public bool CheckNormalIsVertical()
    {

        bool normalIsVertical;
        //If the X of the normal is less that 0.4 (arbitrary), then the normal is vertical
        if (Mathf.Abs(_currNormal.X) < 0.4f)
            normalIsVertical = true;
        else
            normalIsVertical = false;

        return normalIsVertical;
    }

    public override void Update(double delta)
    {
        //TODO: Figure out if choosing a direction to go on grabbable walls is needed
        base.Update(delta);

        if (Player.ClimbCast.IsColliding())
        {
            _currNormal = Player.ClimbCast.GetCollisionNormal(0);

                                     //Arbitray number - the player can stick to corners and not loose too much speed
            var stickPressureCoeff = 1.4f * (Player.WallTraversingSpeed / Player.DefaultWallTraversingSpeed); // Increase stick pressure based on player speed

            var wallStickPressure   = -_currNormal * _pressureForce * stickPressureCoeff; //Keep the player stuck to the wall with pressure

            Vector2 tangentForce;
            tangentForce =  _currNormal.Rotated(_climbDirection * Mathf.Pi / 2); //Give the player speed parrallel to the wall

            if(TangentForceDebug){ // Debug - check how much speed the player actually has when ignoring the stick force apploed
                if(Player.WallTraversingSpeed > DEBUG_MaxWallTraversingSpeed){
                    DEBUG_MaxWallTraversingSpeed = Player.WallTraversingSpeed;
                    GD.Print(DEBUG_MaxWallTraversingSpeed + " tangent veloctiy - " + Player.Velocity.Project(tangentForce).Length());
            }}

            if (CheckNormalIsVertical() && Player.IsOnWall())
                EmitSignal(PlayerState.SignalName.Transitioned, this, "idle");

            if(!CheckNormalIsVertical() &&(Player.IsOnFloor() || Player.IsOnCeiling()))
                EmitSignal(PlayerState.SignalName.Transitioned, this, "idle");

            Player.Velocity = tangentForce * Player.WallTraversingSpeed + wallStickPressure;
        }
        else EmitSignal(PlayerState.SignalName.Transitioned, this, "idle");

        //Interrupt the wall climbing by jumping or ground pounding
        if (Input.IsActionJustPressed("jump"))
            EmitSignal(PlayerState.SignalName.Transitioned, this, "walljumping");
        if (Input.IsActionJustPressed("pound"))
            EmitSignal(PlayerState.SignalName.Transitioned, this, "groundpound");

    }
}
