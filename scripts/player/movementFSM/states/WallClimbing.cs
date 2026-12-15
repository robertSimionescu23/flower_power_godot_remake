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

            var tangent             =  normal.Rotated(Mathf.Pi / 2); //Give the player speed parrallel to the wall
            var wallStickPressure   = -normal * _pressureForce;                 //Keep the player stuck to the wall with pressure

            Player.Velocity = tangent * Player.Speed + wallStickPressure;
        }
        if (Input.IsActionJustPressed("jump")) //TODO: Implement actual intreruptions: Make jumping go to the wall jumping state and change the direction based on normal
            EmitSignal(PlayerState.SignalName.Transitioned, this, "walljumping");
        if (Input.IsActionJustPressed("pound"))
            EmitSignal(PlayerState.SignalName.Transitioned, this, "groundpound");

    }
}
