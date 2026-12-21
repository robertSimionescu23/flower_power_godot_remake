using Godot;


public partial class Player : CharacterBody2D
{
    //TODO: clean up some attributes here
    private AnimatedSprite2D AnimatedSprite;

    [Export]
    public float Speed = 300.0f;
    [Export]
    public float WallJumpStrength = 300f;
    [Export]
    public float JumpVelocity = -400.0f;
    [Export]
    public float DirectionChangeSpeed = 50f;
    [Export]
    public float DashStrength = 800f;
    public float WallTraversingSpeed = 350f;
    [Export]
    public float DefaultWallTraversingSpeed = 350f;
    [Export]
    public float MaxWallTraversingSpeed = 500f;
    [Export]
    public float WallSpeedIncreaseRate = 25f;
    [Export]
    public float GroundPoundStrength = 800;
    [Export]
    private float _knockBackStrength = 400f;
    [Export]
    public int MaxHealth = 3;
    public int CurrHealth;

    public PlayerFsm MovementFSM;

    public HealthBar HealthBar;

    public int Direction;

    public bool IsFreeFalling;

    public int LastPositiveDirectionUsed = 1;

    public Area2D AttackHitBox;
    public ShapeCast2D ClimbCast;
    public Area2D HurtBox;

    public RayCast2D GroundPoundRay;

    public PlayerState State;

    public bool CanMove = true;
    public bool isHit   = false;
    public bool isInvincible = false;
    public bool isAttacking  = false;
    public bool isDead       = false;

    public Timer KnockBackTimer;
    public Timer GraceTimer;
    public Timer AttackBufferTimer;

    public Vector2 LastCheckPoint;

    private AnimationPlayer _hurtEffectPlayer;

    private Shape2D _originalCollShape;
    private CircleShape2D _attackCollisionShape;
    private CollisionShape2D _playerCollisionShape;

    [Export]
    private float DEBUG_MaxWallTraversalSpeed;


    //TODO: Revamp animations (maybe use a animation tree)
    public override void _Ready(){
        AnimatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        AnimatedSprite.Play();

        _hurtEffectPlayer = GetNode<AnimationPlayer>("HurtEffectPlayer");
        _hurtEffectPlayer.Play("RESET");

        AttackHitBox        = GetNode<Area2D>("AttackHitBox");
        GroundPoundRay      = GetNode<RayCast2D>("RayCast2D");
        KnockBackTimer      = GetNode<Timer>("./Timers/KnockBackTimer");
        GraceTimer          = GetNode<Timer>("./Timers/GraceTimer");
        AttackBufferTimer   = GetNode<Timer>("./Timers/AttackBufferTimer");

        ClimbCast     = GetNode<ShapeCast2D>("ClimbCast");

        HurtBox                 = GetNode<Area2D>("HurtBox");

        _playerCollisionShape   = GetNode<CollisionShape2D>("CollisionShape2D");
        _originalCollShape      = _playerCollisionShape.Shape;
        _attackCollisionShape   = new CircleShape2D
        {
            Radius = 10f
        };


        MovementFSM = GetNode<PlayerFsm>("PlayerFsm");

        CurrHealth = MaxHealth;
    }

    //If hit by enemy(collision with enemy hurtbox while attack is not up), get knocked back and recover once on the ground
    public void GetDamaged(Vector2 damageDirection)
    {
        if(!isInvincible){
            isHit        = true;

            KnockBackTimer.Start();

            var knockBackDirection = new Vector2(0.5f, -0.5f);


            //Standardize knock back direction
            if(damageDirection.X < 0)
                knockBackDirection.X = -0.5f;
            if(damageDirection.Y > 0.3)
                knockBackDirection.Y = 0.5f;

            // GD.Print(damageDirection + " - damage direction " + knockBackDirection + " - knock back direction");

            var knockBackVelocity = _knockBackStrength * knockBackDirection;
            Velocity = knockBackVelocity;

            CurrHealth -= 1;

            if(CurrHealth > 0){
                _hurtEffectPlayer.Play("HurtBlink");
                isInvincible = true;
                CanMove      = false;
            }

            HealthBar.UpdateHearts(CurrHealth);

            if(CurrHealth <= 0)
            {
                isDead = true;
                // Respawn(); TODO: Look into doing this AFTER the death animation
            }
        }
    }


    public void OnHurtBoxEntered(Node2D body)
    {
        var attackedDirection =  GlobalPosition - body.GlobalPosition;
        if (body is TileMapLayer)
            GetDamaged(new Vector2(-Velocity.X, -Velocity.Y));
        else if(body is Enemy enemy){
            if (!enemy.IsAlive)
                return;
            if(isAttacking)
                return;
            GetDamaged(attackedDirection.Normalized());
        }
        else
            GetDamaged(attackedDirection.Normalized());
    }

    public void Respawn()
    {
        isDead      = false;
        CurrHealth  = MaxHealth;
        GlobalPosition = LastCheckPoint;

        HealthBar.ResetHearts();
        Velocity = new Vector2(0,0);
    }

    public void OnAttackShapeEntered(Node2D body)
    {
        var enemy = body as Enemy;
        enemy.GetHit();
    }

   public override void _PhysicsProcess(double delta)
    {
        if(isHit && IsOnFloor() && KnockBackTimer.IsStopped()){
            CanMove = true;
            isHit   = false;
            Velocity = new Vector2(0,0);

            GraceTimer.Start();
        }

        if (isAttacking) WallTraversingSpeed += WallSpeedIncreaseRate * (float)delta;
        else WallTraversingSpeed -= 3 * WallSpeedIncreaseRate * (float)delta;

        WallTraversingSpeed = Mathf.Clamp(WallTraversingSpeed, DefaultWallTraversingSpeed, MaxWallTraversingSpeed);
    }


    public void GraceTimerTimeout()
    {
        _hurtEffectPlayer.Play("RESET");
        isInvincible = false;
    }

    public void Attack()
    {
        _playerCollisionShape.Shape = _attackCollisionShape;
        isAttacking = true;
        AttackHitBox.Visible    = true;
        AttackHitBox.Monitoring = true;


        AttackBufferTimer.Stop(); //To prevent using the buffer time if the dash started before it ended
    }

    public void OnAttackBufferTimeout()
    {
        isAttacking = false;
        AttackHitBox.Visible    = false;
        AttackHitBox.Monitoring = false;

        _playerCollisionShape.Shape = _originalCollShape;
    }

}
