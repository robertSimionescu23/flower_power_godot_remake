using Godot;

[GlobalClass]
public partial class GroundPound : PlayerState
{
    [Export]
    private Timer _attackBufferTimer;
    private Timer _groundPoundDisabledTimer;

    public override void Enter()
    {
       Player.Attack();
       _groundPoundDisabledTimer.Start();
    }

    public override void _Ready()
    {
        _groundPoundDisabledTimer = GetNode<Timer>("GroundPoundDisabledTimer");
    }


    public override void Exit()
    {
       Player.AttackBufferTimer.Start();
    }
    public override void Update(double delta)
    {
        Player.Velocity =  new Vector2(0, Player.GroundPoundStrength);

        if (Player.ClimbCast.IsColliding() && Player.IsOnFloor())
            EmitSignal(PlayerState.SignalName.Transitioned, this, "wallclimbing" );
        else if(Player.IsOnFloor())
            EmitSignal(PlayerState.SignalName.Transitioned, this, "idle" );

        base.Update(delta);
    }

}
