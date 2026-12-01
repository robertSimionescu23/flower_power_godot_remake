using Godot;
using System.Linq;

public partial class HealthBar : HBoxContainer
{
    [Export]
    public PackedScene HeartPanel;

    public void SetHearts(int health)
    {
        for (int i = 0; i < health; i++)
        {
            var HeartInstace = HeartPanel.Instantiate<Panel>();
            AddChild(HeartInstace);
        }
    }

    public void UpdateHearts(int health)
    {
        Panel[] Hearts = GetChildren().OfType<Panel>().ToArray();
        var numberOfHearts = Hearts.Length;


        for (int i = numberOfHearts - 1; i >= health; i--)
            Hearts[i].GetNode<Sprite2D>("Sprite2D").Frame = 1;
    }

    public void ResetHearts()
    {
        Panel[] Hearts = GetChildren().OfType<Panel>().ToArray();
        var numberOfHearts = Hearts.Length;

        for (int i = 0; i < numberOfHearts; i++)
            Hearts[i].GetNode<Sprite2D>("Sprite2D").Frame = 0;
    }
}
