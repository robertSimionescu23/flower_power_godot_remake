using Godot;
using System;

public partial class LevelExit : Area2D
{
    [Export]
    public PackedScene NextLevel;
    [Export]
    public Vector2 NewLocation;
    [Export]
    public bool isEnabled = false;
    public Main Main;
    [Export]
    public int WalkInDirection = 1;

    public Timer WalkInTimer;

    [Signal]
    public delegate void LevelChangedEventHandler(PackedScene NextLevel, Vector2 NewPosition, int WalkInDirection);

    public override void _Ready()
    {
        Main = GetTree().GetFirstNodeInGroup("Main") as Main;
        WalkInTimer = Main.Player.GetNode<Timer>("./Timers/WalkInTimer");
        WalkInTimer.Timeout += WalkInTimerTimeout;

        if (NextLevel is null){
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

    public void OnBodyEntered(Node2D body)
    {
        if(body is CharacterBody2D && NextLevel != null && isEnabled){
            GD.Print("Level Change");
            EmitSignal(SignalName.LevelChanged, NextLevel, NewLocation, WalkInDirection);
        }
    }
}
