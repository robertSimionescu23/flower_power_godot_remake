using Godot;
using System;
using System.Linq;

[GlobalClass]
public partial class BaseLevel: Node2D
{
    private TileMapLayer _frontTileMap;
    private TileMapLayer _backTileMap;
    private Node2D _exists;

    public override void _Ready()
    {
        _frontTileMap = GetNode<TileMapLayer>("ForeGroundTileMap");
        _backTileMap  = GetNode<TileMapLayer>("BackGroundTileMap");
        _exists       = GetNode<Node2D>      ("LevelExits"       );

        if (_exists.GetChildren().ToArray().Length <= 0)
            GD.PushError("Level has no next levels");
        if (_frontTileMap == null)
            GD.PushError("There is no foreground Tilemap");
        if (_backTileMap == null)
            GD.PushError("There is no background Tilemap");
    }
}
