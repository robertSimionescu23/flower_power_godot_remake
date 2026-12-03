using Godot;
using System;

public partial class Main : Node2D
{
    [Export]
    public PackedScene startLevel;
    [Export]
    public Vector2 FirstPosition;
    [Export]
    public HealthBar HealthBar;
    public BaseLevel CurrLevelInstance;
    public GameCamera ActiveCamera;
    public Player Player;
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        ActiveCamera = GetNode<GameCamera>("Camera2D");
        Player = GetNode<Player>("Player");

        ChangeCurrentLevel(startLevel, FirstPosition, 1);

        HealthBar.SetHearts(Player.MaxHealth);
        Player.HealthBar = HealthBar;
    }

    private void ChangeCurrentLevel(PackedScene currLevel, Vector2 NewPosition, int WalkInDirection)
    {
        CurrLevelInstance?.QueueFree();

        CurrLevelInstance = currLevel.Instantiate<BaseLevel>();

        ActiveCamera.AddSibling         (CurrLevelInstance);
        ActiveCamera.UpdateTilemapBounds(CurrLevelInstance);


        //TODO: Add a player animation of "walking in the door"
        Player.GlobalPosition = NewPosition - new Vector2(32f, 0); //make the player appear slightly behind the door
        Player.LastCheckPoint = NewPosition;

        Player.State.EmitSignal(PlayerState.SignalName.Transitioned, Player.State, "moving");
        Moving MovementState = Player.State as Moving;
        MovementState.WalkInLevel(WalkInDirection);

        Player.Visible        = true;

        ActiveCamera.GlobalPosition   = Player.GlobalPosition;
    }

    public void LevelChangeHandler(PackedScene currLevel, Vector2 NewPosition, int WalkInDirection)
    {
        CallDeferred(nameof(ChangeCurrentLevel), currLevel, NewPosition, WalkInDirection);
    }
}
