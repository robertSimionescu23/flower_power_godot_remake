using Godot;

[GlobalClass]
public partial class Moving : PlayerState
{

    public bool Intrerrupt;
    [Export]
    public Timer WalkInTimer;
    [Export]
    public Timer WalkOutTimer;

    public override void Update(double delta)
    {
        if(!Intrerrupt){
            if(!Input.IsActionPressed("move_right") && !Input.IsActionPressed("move_left"))
                EmitSignal(PlayerState.SignalName.Transitioned, this, "idle");

            else if (Player.IsOnFloor() && Input.IsActionJustPressed("jump") )
                EmitSignal(PlayerState.SignalName.Transitioned, this, "jumping");

            else if(Player.Velocity.Y > 0)
                EmitSignal(PlayerState.SignalName.Transitioned, this, "falling" );

            HandleMovement();
        }

        HandleGravity(delta);
        base.Update(delta);
    }

    public void WalkInLevel(int walkInDirection)
    {
        Intrerrupt = true;
        WalkInTimer.Start();

        Player.Velocity = new Vector2(walkInDirection * Player.Speed, 0f);
    }

    public void WalkOutLevel(int walkInDirection)
    {
        Intrerrupt = true;
        WalkOutTimer.Start();

        Player.Velocity = new Vector2(walkInDirection * Player.Speed, 0f);
    }

    public void WalkTimerTimeout()
    {
        Intrerrupt = false;
        Player.Velocity = new Vector2(0f, 0f);
    }
}
