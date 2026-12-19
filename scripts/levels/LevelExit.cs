using Godot;
using System;

public partial class LevelExit : Area2D
{
    //By how much the current level changes (1 is next level, -1 is previous level)
    [Export]
    public int LevelChangeValue;
    [Export]
    public Vector2 NewLocation;
    [Export]
    public bool isEnabled = false;
    public Main Main;
    public Player Player;
    [Export]
    public int WalkInDirection = 1;

    public Timer WalkInTimer;
    public Timer WalkOutTimer;

    [Signal]
    public delegate void LevelChangedEventHandler(int LevelChangeValue, Vector2 NewPosition, int WalkInDirection);

    public override void _Ready()
    {
        Main = GetTree().GetFirstNodeInGroup("Main") as Main;

        WalkInTimer = Main.Player.GetNode<Timer>("./Timers/WalkInTimer");
        WalkInTimer.Timeout += WalkInTimerTimeout;

        WalkOutTimer = Main.Player.GetNode<Timer>("./Timers/WalkOutTimer");
        WalkOutTimer.Timeout += WalkOutTimerTimeout;

        Player = GetTree().GetFirstNodeInGroup("Player") as Player;

        if (LevelChangeValue == 0){
            GD.PushError("Exit " + Name + " has no next level assigned");
            return;
        }
        if (Main is null){
            GD.PushError("Main class is not ready");
            return;
        }

        LevelChanged += Main.LevelChangeHandler;
    }

    public void WalkInTimerTimeout()
    {
        isEnabled = true;
    }

    public void WalkOutTimerTimeout()
    {
        EmitSignal(SignalName.LevelChanged, LevelChangeValue, NewLocation, WalkInDirection);
    }

    public void OnBodyEntered(Node2D body)
    {
        if(body.IsInGroup("Player") && LevelChangeValue != 0 && isEnabled){
            WalkInTimer.Start();
            Player.State.EmitSignal(PlayerState.SignalName.Transitioned, Player.State, "moving");
            Moving MovementState = Player.State as Moving;
            MovementState.WalkOutLevel(-WalkInDirection);
        }
    }
}
