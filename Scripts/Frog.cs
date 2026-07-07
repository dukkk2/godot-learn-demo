using Godot;
using System.Threading.Tasks;

public partial class Frog : CharacterBody2D
{
    public const float Speed = 100.0f;
    public const float MaxChaseDistance = 300.0f;

    private bool isChasing = false;
	private bool IsDie = false;
    private Player player;
    private GameData data;
    private AnimatedSprite2D animSprite;

    public override void _Ready() 
    {
        animSprite = GetNode<AnimatedSprite2D>("CollisionShape2D/AnimatedSprite2D");
        data = GetNode<GameData>("/root/GameData");
    }

    public override void _PhysicsProcess(double delta)
    {
        if (IsDie)return;
		Vector2 velocity = Velocity;

        // 重力始终生效
        if (!IsOnFloor())
        {
            velocity += GetGravity() * (float)delta;
        }

        // 超出最大追击距离则停止追击
        if (isChasing && player != null)
        {
            float distX = Mathf.Abs(player.VisualCenter.X - GlobalPosition.X);
            if (distX > MaxChaseDistance)
            {
                isChasing = false;
                player = null;
            }
        }

        // 只有正在追捕且玩家存在时才修改水平速度
        if (isChasing && player != null)
        {
            float direction = player.VisualCenter.X - GlobalPosition.X;
            if (Mathf.Abs(direction) > 5)   // 避免到达后原地抖动
            {
                velocity.X = direction > 0 ? Speed : -Speed;
            }
            else
            {
                velocity.X = 0;
            }

            // 根据移动方向翻转方向
            if (velocity.X < 0)
                animSprite.FlipH = false;
            else if (velocity.X > 0)
                animSprite.FlipH = true;
        }
        else
        {
            // 不追时水平速度归零（也可以保留惯性，看需求）
            velocity.X = Mathf.MoveToward(velocity.X, 0, Speed);
        }

        Velocity = velocity;
        MoveAndSlide();

        // 更新动画
        if (isChasing && Mathf.Abs(velocity.X) > 10)
            animSprite.Play("Jump");
        else
            animSprite.Play("Idle");
    }

    public void OnPlayerBodyEntered(Node2D body)
    {
        if (body is Player p)
        {
            player = p;
            isChasing = true;
        }
    } 
	public async void OnDeathEnter(Node2D body)
	{
		 if(body.Name=="Player")
		{
			Velocity = Vector2.Zero;
			IsDie =true;
			animSprite.Play("Death"); 
            await ToSignal(animSprite,AnimatedSprite2D.SignalName.AnimationFinished);
            this.QueueFree();
        }
	}
    public void OnPlayerAttackEnter(Node2D body)
    {
        if (body is Player p)
        {
            data.HP -= 3;
            data.SaveData();
        }
    }
    
}