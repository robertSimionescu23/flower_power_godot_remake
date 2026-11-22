using Godot;

public partial class Enemy: CharacterBody2D
{
    [Export]
    public float Speed = 50.0f;
    public int Direction = -1;
    public bool IsAlive = true;
    public Timer KnockBackTimer;
    [Export]
    public Timer RagDollTimer;
    private float _knockBackStrength = 400f;


    public Player Player;

    public virtual Vector2 CalcKnockBackDirection()
    {
        Vector2 knockBackDirection = new Vector2(0.5f, -0.5f);

        var distanceToPlayer  = Player.GlobalPosition - GlobalPosition;
        var directionToPlayer = distanceToPlayer.Normalized();

        if (directionToPlayer.X > 0)
            knockBackDirection.X = -0.5f;

        return knockBackDirection;
    }

    public virtual void GetHit()
    {
        if(IsAlive){
            IsAlive = false;
            //TODO: Impelemnt animation

            Velocity  =  CalcKnockBackDirection() * _knockBackStrength;

            KnockBackTimer.Start();

            RagDollTimer.Start();
        }
    }

    public override void _Ready()
    {
        Player = GetTree().GetFirstNodeInGroup("Player") as Player;
    }

    public override void _PhysicsProcess(double delta)
    {
        MoveAndSlide();
    }
}
