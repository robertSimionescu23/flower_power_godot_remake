using Godot;
using System;

[GlobalClass]
public partial class BaseLevel: Node2D
{
    public Vector2 StartLocation;
    public Vector2 FinsihLocation;
    [Export]
    public PackedScene NextLevel;
    [Export]
    public PackedScene PrevLevel;

    [Signal]
    public delegate void LevelChangedEventHandler(PackedScene NextLevel);
    public override void _Ready()
    {
        Area2D finish = GetNode<Area2D>("Finish");
        Area2D start  = GetNode<Area2D>("Start");

        if (finish == null)
            GD.PushError(GetType().Name + ": No finish point defined");
        else {
            FinsihLocation   = finish.GlobalPosition;
            finish.BodyEntered += OnFinishBodyEntered;
        }

        if (start == null)
            GD.PushError(GetType().Name + ": No start point defined");
        else {
            StartLocation   = start.GlobalPosition;
        }

        if (NextLevel == null)
            GD.PushError(GetType().Name + ": No Next Level defined");
    }

    public void OnFinishBodyEntered(Node2D body)
    {
        if(body is CharacterBody2D && NextLevel != null){
            GD.Print("Finished");
            EmitSignal(SignalName.LevelChanged, NextLevel);
        }
    }
}
