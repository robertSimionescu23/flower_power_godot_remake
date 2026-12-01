using Godot;

public partial class VerticalBeetle: Beetle
{
    [Export]
    private bool _topOnRight = true;
    private Vector2 localGravity = new Vector2(-1f, 0f);

    public override void _Ready()
    {
        base._Ready();
        if (!_topOnRight){
            Vector2 scale = Scale;
            scale.X = -scale.X;
            Scale = scale;

            localGravity = -localGravity;
        }
    }

    public override void ChangeDirection()
    {
        Direction = -Direction;
        Scale = new Vector2(Scale.X, -Scale.Y);
    }

    public override Vector2 Move()
    {
        var canGo = GroundCheck.IsColliding() && IsOnWall() && !WallCheck.IsColliding();

        if(IsAlive && canGo)
            return new Vector2(Velocity.X, Speed * Direction);
        if(IsAlive && !canGo)
            ChangeDirection();
        if(!IsAlive && IsOnWall() && KnockBackTimer.IsStopped()) //Velocity after being hit is imposed in the GetHit function
            return new Vector2(0,0);
        return Velocity;
    }

    public override Vector2 HandleGravity(double delta)
    {
        Vector2 velocity = Velocity;

        velocity.X = Mathf.Clamp(velocity.X, -400f, 400f);
        velocity += localGravity * 400f * (float)delta;

        return velocity;
    }

    public override  Vector2 CalcKnockBackDirection()
    {
        var xDirection = _topOnRight? 0.5f : -0.5f;

        Vector2 knockBackDirection = new Vector2(xDirection, -0.5f);

        // var distanceToPlayer  = Player.GlobalPosition - GlobalPosition;
        // var directionToPlayer = distanceToPlayer.Normalized();


        return knockBackDirection;
    }

}
