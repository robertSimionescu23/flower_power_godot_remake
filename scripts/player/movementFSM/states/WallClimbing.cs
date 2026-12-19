using System;
using Godot;

[GlobalClass]
public partial class WallClimbing: PlayerState
{

    [Export]
    private float _pressureForce = 50f;
    public override void Enter()
    {
       Player.Attack();
    }

    public override void Exit()
    {
       Player.AttackBufferTimer.Start();
    }

    public override void Update(double delta)
    {
        //TODO: Figure out if choosing a direction to go on grabbable walls is needed
        base.Update(delta);

        if (Player.ClimbCast.IsColliding())
        {
            var normal = Player.ClimbCast.GetCollisionNormal(0);

            var wallStickPressure   = -normal * _pressureForce; //Keep the player stuck to the wall with pressure

            Vector2 tangentForce;
            if (Player.LastPositiveDirectionUsed == 1)
                tangentForce =  normal.Rotated(Mathf.Pi / 2); //Give the player speed parrallel to the wall
            else
                tangentForce =  normal.Rotated(- Mathf.Pi / 2); //Give the player speed parrallel to the wall

            bool normalIsVertical;
            //If the X of the normal is less that 0.4 (arbitrary), then the normal is vertical
            if (Mathf.Abs(normal.X) < 0.4f)
                normalIsVertical = true;
            else
                normalIsVertical = false;

            if (normalIsVertical && Player.IsOnWall())
                EmitSignal(PlayerState.SignalName.Transitioned, this, "idle");

            if(!normalIsVertical &&(Player.IsOnFloor() || Player.IsOnCeiling()))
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
