using Godot;
using System.Threading.Tasks;

public partial class Player : Area2D {
	[Export] public int Speed { get; set; } = 400; //Speed of the player in pixels per second
	[Export] public int MaxHealth = 5;
	[Export] public float InvincibilityTime = 1.0f;
	public Vector2 ScreenSize; //Size of the game window

	private int _health;
    private Label _healthLabel;
	private bool _invincible = false;
	public bool CanControl = true;

	private PackedScene projectileScene =
        GD.Load<PackedScene>("res://Projectile.tscn");

	public override void _Ready() {
	   ScreenSize = GetViewportRect().Size;
	    _health = MaxHealth;

		_healthLabel = GetNode<Label>("../CanvasLayer/HealthLabel");  
		UpdateHealthUI();
	}

	public override void _Process(double delta) {
 	   var velocity = Vector2.Zero; // The player's movement vector.

    	if (!CanControl)
        	return;

	    if (Input.IsActionPressed("move_right")) {
 	       velocity.X += 1;
	  	}

	    if (Input.IsActionPressed("move_left")) {
 	       velocity.X -= 1;
	  	}

 	   if (Input.IsActionPressed("move_down")) {
  	      velocity.Y += 1;
		}

 	   if (Input.IsActionPressed("move_up")) {
  	      velocity.Y -= 1;
	    }

	    var animatedSprite2D = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

    	if (velocity.Length() > 0) {
     	   velocity = velocity.Normalized() * Speed;
      	  animatedSprite2D.Play();
    	}
    
		else {
  	      animatedSprite2D.Stop();
   	 }
		Position += velocity * (float)delta;
		Position = new Vector2(
  	  		x: Mathf.Clamp(Position.X, 0, ScreenSize.X),
 	   		y: Mathf.Clamp(Position.Y, 0, ScreenSize.Y)
		);

		if (Input.IsActionJustPressed("shoot"))
		{
			Shoot();
		}
	}
	  private void UpdateHealthUI()
    {
        _healthLabel.Text = $"Health: {_health}";
    }

    public async void TakeDamage(int damage)
    {
		if (_invincible)
            return;
        _health -= damage;

        UpdateHealthUI();

        GD.Print($"Player health: {_health}");

        if (_health <= 0)
        {
            Die();
			return;
        }
		 _invincible = true;

		 for (int i = 0; i < 10; i++)
			{
			    Visible = !Visible;
			    await ToSignal(GetTree().CreateTimer(0.1f), "timeout");
			}
			Visible = true;

 		await ToSignal(GetTree().CreateTimer(InvincibilityTime), SceneTreeTimer.SignalName.Timeout);

        _invincible = false;
    }

    private void Die()
    {
        game_over();
    }
	  private void Shoot()
    {
		var spawnPoint = GetNode<Node2D>("ProjectileSpawn");
		Projectile projectile =
        projectileScene.Instantiate<Projectile>();

    	projectile.GlobalPosition = spawnPoint.GlobalPosition; 
		projectile.Direction = Vector2.Up; // <- important
		projectile.BulletOwner = Projectile.ProjectileOwner.Player;

    	GetParent().AddChild(projectile);

    }
	private void game_over()
	{
		GetNode<Main>("/root/Main").ShowGameOver();
	}
}

