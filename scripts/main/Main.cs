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

    public int currLevelNumber = 0;
    const string LEVELBEGIN = "res://scenes/levels/Level";
    public override void _Ready()
    {
        ActiveCamera = GetNode<GameCamera>("Camera2D");
        Player = GetNode<Player>("Player");

        ChangeCurrentLevel(1, FirstPosition, 1);

        HealthBar.SetHearts(Player.MaxHealth);
        Player.HealthBar = HealthBar;
    }

    private void ChangeCurrentLevel(int LevelChangeValue, Vector2 NewPosition, int WalkInDirection)
    {
        //Get rid of Current Level
        CurrLevelInstance?.QueueFree();

        //Change current level number based on received signal
        var newLevelNumber = currLevelNumber + LevelChangeValue;
        currLevelNumber = newLevelNumber;

        GD.Print("Load in Level" + newLevelNumber);

        //Load the level based on the current level number
        CurrLevelInstance = ResourceLoader.Load<PackedScene>(LEVELBEGIN + newLevelNumber.ToString() + ".tscn").Instantiate<BaseLevel>();

        //Use AddSibling to ensure proper position in chain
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

    public void LevelChangeHandler(int LevelChangeValue, Vector2 NewPosition, int WalkInDirection)
    {
        CallDeferred(nameof(ChangeCurrentLevel), LevelChangeValue, NewPosition, WalkInDirection);
    }
}
