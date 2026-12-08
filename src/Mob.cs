using Godot;
using System.Threading.Tasks;

public partial class Mob : RigidBody2D
{
    //[Export] private PackedScene ProjectileScene;
    [Export] private Marker2D FirePoint;
    [Export] private AnimatedSprite2D _sprite;
    //[Export] private Node2D _Rotater;
    [Export] public float MoveSpeed = 100f;
    [Export] public int MaxHealth = 500;

    private PackedScene ProjectileScene = GD.Load<PackedScene>("res://Projectile.tscn"); // Loads the projectile scene
    
    private Timer ShootTimer; 
    private Node2D Rotater;
    /*public override void _Ready() //old code stored just in case made by Kasper
    {
        _ShootTimer = GetNode<Label>($ShootTimer);
        _Rotater = GetNode<Label>($Rotater);
    }*/

    private int RotateSpeed = 100; //How fast the spawn points rotate
    private float ShooterTimerWaitTime = 0.2f; //How often the mob shoots bullets
    private int SpawnPointCount = 4; // How many spawn points
    private int Radius = 50; // how close the spawn points are around the mob


    private int _health;
    private float direction = 1f;
    private float moveTimer = 0f;
    private double shootTimer = 0f;
    private ProgressBar _healthBar;

    public bool CanMove = false;
    private RandomNumberGenerator rng = new();
    private bool _attacking = false;
    public override void _Ready()
    {
        rng.Randomize();

        // Initial random timers
        moveTimer = rng.RandfRange(1f, 3f);
        shootTimer = rng.RandfRange(0.5f, 2f);
        ShootTimer = new Timer();
        ShootTimer.OneShot = false; // Set the timer to repeat
        AddChild(ShootTimer);
        ShootTimer.Timeout += OnShootTimerTimeout;
        //_sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        
        //GD.Print(moveTimer +" "+ shootTimer);

        //_sprite.AnimationFinished += OnAnimationFinished;
        
        _health = MaxHealth;
        _healthBar = GetNode<ProgressBar>("../CanvasLayer/BossHealthBar");
        _healthBar.MaxValue = MaxHealth;
        _healthBar.Value = _health;

        /*Rotater = GetNode<Node2D>("Rotater");
        GD.Print("Rotater found");*/
        Rotater = GetNodeOrNull<Node2D>("Rotater");

        //GD.Print("Rotater found? " + (Rotater != null));
        //GD.Print("Rotater parent: " + Rotater.GetParent().Name);
    }
    public override void _Process(double delta){
        if (Rotater == null){
            return;
        }
        if (!_attacking){
            return;
        }
        float NewRotation = Rotater.RotationDegrees + RotateSpeed * (float)delta;
        //Rotater.GlobalPosition = GlobalPosition; // Keep the Rotater at the same position as the mob
        Rotater.RotationDegrees = (NewRotation +360) % 360; // Keep rotation between 0 and 360 degrees
        //GD.Print("Mob: " + GlobalPosition);
        //GD.Print("Rotater: " + Rotater.GlobalPosition);
    }

            private void OnShootTimerTimeout(){
                //GD.Print("OnShootTimerTimeout called");
                //GD.Print("Children count: " + Rotater.GetChildCount());
                foreach (Node child in Rotater.GetChildren()){ // Loop through each spawn point

                Node2D SpawnPoint = child as Node2D; 
                if (SpawnPoint == null){
                    continue;
                }
            
                Projectile projectile = ProjectileScene.Instantiate<Projectile>(); // Instantiate the projectile scene

                GetTree().CurrentScene.AddChild(projectile); // Add the projectile to the scene tree
                //GD.Print("projectile instantiated");

                projectile.GlobalPosition = SpawnPoint.GlobalPosition; // Set the projectile's position to the spawn point's position
                projectile.GlobalRotation = SpawnPoint.GlobalRotation; // Set the projectile's rotation to the spawn point's rotation
                
                projectile.Direction = Vector2.Right.Rotated(SpawnPoint.GlobalRotation);

                projectile.BulletOwner = Projectile.ProjectileOwner.Enemy;
                //GD.Print("projectile instantiated at spawn point");
                }
            }
    // Called every physics frame. 'delta' is the elapsed time since the previous frame. and is used for movement and shooting logic.
    public override void _PhysicsProcess(double delta)
    {
        if (!CanMove)
        return;
        float d = (float)delta;

        // Move left/right
        moveTimer -= d;

        if (moveTimer <= 0)
        {
            direction *= -1; // Switch direction
            moveTimer = rng.RandfRange(1f, 3f);
        }

        LinearVelocity = new Vector2(direction * 100f, 0);
        // Random shooting
        shootTimer -= d;

        if (shootTimer <= 0)
        {
            CanMove = true;
            _ = Attack();
            shootTimer = rng.RandfRange(0.5f, 2f);
        }
    }
    //Ramdomly selects a bullet pattern
    static int WhichBulletPattern(out int PatternNumber){
        PatternNumber = GD.RandRange(1,5);
        return PatternNumber;
    }
    
    public async Task Attack()
    {
        //GD.Print("Attack method called");
        int PatternNumber;
        WhichBulletPattern(out PatternNumber);
        //GD.Print("Pattern Number: " + PatternNumber);

        //GD.Print("_attacking before check: " + _attacking);
        if (_attacking)
            return;

        _attacking = true;
        //GD.Print("_attacking set to true");


        // chooses the ullet pattern 
        if (PatternNumber == 1){
            RotateSpeed = 100; // Set the rotation speed for pattern 1
            ShooterTimerWaitTime = 0.2f; // Set the shooting interval for pattern 1
            SpawnPointCount = 4; // Set the number of spawn points for pattern 1
            Radius = 50; // Set the radius for pattern 1

            float step = 2*Mathf.Pi / SpawnPointCount;

            for (int i =0; i < SpawnPointCount; i++){
                var SpawnPoint = new Node2D();
                var Pos = new Vector2(Radius, 0).Rotated(step * i);
                SpawnPoint.Position = Pos;
                SpawnPoint.Rotation = Pos.Angle();

                Rotater.AddChild(SpawnPoint);
                //GD.Print("Spawn point added");
            }
            ShootTimer.WaitTime = ShooterTimerWaitTime;
            ShootTimer.Start();

            for (int i = 0; i < 50; i++){
                //Shoot();
                await ToSignal(
                    GetTree().CreateTimer(0.2f), SceneTreeTimer.SignalName.Timeout // Wait for 0.2 seconds before shooting the next bullet
                );
            }
            ShootTimer.Stop();
            foreach (Node child in Rotater.GetChildren()){
                child.QueueFree(); // Remove the spawn points after shooting
            }
            

        }

        else if (PatternNumber == 2){

            RotateSpeed = 80; // Set the rotation speed for pattern 2
            ShooterTimerWaitTime = 0.2f; // Set the shooting interval for pattern 2
            SpawnPointCount = 3; // Set the number of spawn points for pattern 2
            Radius = 50; // Set the radius for pattern 2

            float step = 2*Mathf.Pi / SpawnPointCount;

            for (int i =0; i < SpawnPointCount; i++){
                var SpawnPoint = new Node2D();
                var Pos = new Vector2(Radius, 0).Rotated(step * i);
                SpawnPoint.Position = Pos;
                SpawnPoint.Rotation = Pos.Angle();

                Rotater.AddChild(SpawnPoint);
            }
            ShootTimer.WaitTime = ShooterTimerWaitTime;
            ShootTimer.Start();

            for (int i = 0; i < 50; i++){
                //Shoot();
                await ToSignal(
                    GetTree().CreateTimer(0.2f), SceneTreeTimer.SignalName.Timeout // Wait for 0.2 seconds before shooting the next bullet
                );
            }
            ShootTimer.Stop();
            foreach (Node child in Rotater.GetChildren()){
                child.QueueFree(); // Remove the spawn points after shooting
            }

        }
        
        else if (PatternNumber == 3){

            RotateSpeed = 0; // Set the rotation speed for pattern 3
            ShooterTimerWaitTime = 0.2f; // Set the shooting interval for pattern 3
            SpawnPointCount = 5; // Set the number of spawn points for pattern 3
            Radius = 50; // Set the radius for pattern 3

            float step = 2*Mathf.Pi / SpawnPointCount;

            for (int i =0; i < SpawnPointCount; i++){
                var SpawnPoint = new Node2D();
                var Pos = new Vector2(Radius, 0).Rotated(step * i);
                SpawnPoint.Position = Pos;
                SpawnPoint.Rotation = Pos.Angle();

                Rotater.AddChild(SpawnPoint);
            }
            ShootTimer.WaitTime = ShooterTimerWaitTime;
            ShootTimer.Start();

            for (int i = 0; i < 50; i++){
                //Shoot();
                await ToSignal(
                    GetTree().CreateTimer(0.2f), SceneTreeTimer.SignalName.Timeout // Wait for 0.2 seconds before shooting the next bullet
                );
            }
            ShootTimer.Stop();
            foreach (Node child in Rotater.GetChildren()){
                child.QueueFree(); // Remove the spawn points after shooting
            }

        }
        
        else if (PatternNumber == 4){

            RotateSpeed = 0; // Set the rotation speed for pattern 4
            ShooterTimerWaitTime = 0.5f; // Set the shooting interval for pattern 4
            SpawnPointCount = 7; // Set the number of spawn points for pattern 4
            Radius = 50; // Set the radius for pattern 4

            float step = 2*Mathf.Pi / SpawnPointCount;

            for (int i =0; i < SpawnPointCount; i++){
                var SpawnPoint = new Node2D();
                var Pos = new Vector2(Radius, 0).Rotated(step * i);
                SpawnPoint.Position = Pos;
                SpawnPoint.Rotation = Pos.Angle();

                Rotater.AddChild(SpawnPoint);
            }
            ShootTimer.WaitTime = ShooterTimerWaitTime;
            ShootTimer.Start();

            for (int i = 0; i < 50; i++){
                //Shoot();
                await ToSignal(
                    GetTree().CreateTimer(0.2f), SceneTreeTimer.SignalName.Timeout // Wait for 0.2 seconds before shooting the next bullet
                );
            }
            ShootTimer.Stop();
            foreach (Node child in Rotater.GetChildren()){
                child.QueueFree(); // Remove the spawn points after shooting
            }

        }
        
        else if (PatternNumber == 5){

            RotateSpeed = -50; // Set the rotation speed for pattern 5
            ShooterTimerWaitTime = 0.3f; // Set the shooting interval for pattern 5
            SpawnPointCount = 8; // Set the number of spawn points for pattern 5
            Radius = 50; // Set the radius for pattern 5

            float step = 2*Mathf.Pi / SpawnPointCount;

            for (int i =0; i < SpawnPointCount; i++){
                var SpawnPoint = new Node2D();
                var Pos = new Vector2(Radius, 0).Rotated(step * i);
                SpawnPoint.Position = Pos;
                SpawnPoint.Rotation = Pos.Angle();

                Rotater.AddChild(SpawnPoint);
            }
            ShootTimer.WaitTime = ShooterTimerWaitTime;
            ShootTimer.Start();

            for (int i = 0; i < 50; i++){
                //Shoot();
                await ToSignal(
                    GetTree().CreateTimer(0.2f), SceneTreeTimer.SignalName.Timeout // Wait for 0.2 seconds before shooting the next bullet
                );
            }
            ShootTimer.Stop();
            foreach (Node child in Rotater.GetChildren()){
                child.QueueFree(); // Remove the spawn points after shooting
            }

        }
        

        _attacking = false;
    }

    /*public override void _Process(double delta)
    {

    }*/
    private void Shoot() // This method is called when the mob shoots
    {      
        if (ProjectileScene == null || FirePoint == null)
        return;

        /*_sprite.Play("shoot");*///no shoot animation exists

        var projectile = ProjectileScene.Instantiate<Projectile>();

        projectile.GlobalPosition = FirePoint.GlobalPosition;
        projectile.Direction = Vector2.Down;
        projectile.BulletOwner = Projectile.ProjectileOwner.Enemy;

        GetTree().CurrentScene.AddChild(projectile);
    } 
    /*private void OnAnimationFinished() //no shoot animation exists 
    {
        if (_sprite.Animation == "shoot")
        {
            _sprite.Play("idle");
        }
    }*/
     public void TakeDamage(int amount)
    {
        _health -= amount;
        
        _healthBar.Value = _health;

        if (_health <= 0)
        {
            Die();
        }
    }
    public void Die()
    {
            _healthBar.Visible = false;
            QueueFree();
    }

}
