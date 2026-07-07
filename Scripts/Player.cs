using Godot;
using System;

public partial class Player : CharacterBody2D
{
    public const float Speed = 300.0f;
    public const float JumpVelocity = -400.0f;
    // public int HP=20;

    private AnimatedSprite2D animSprite;
    private float moveDirection;   // 记录水平输入方向，-1 / 0 / 1

    // 暴露玩家的视觉/碰撞中心位置（因为子节点偏移了约 103px）
    public Vector2 VisualCenter => GlobalPosition + new Vector2(103f, 74f);

    public override void _Ready()
    {
        animSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        // 重力
        if (!IsOnFloor())
        {
            velocity += GetGravity() * (float)delta;
        }

        // 跳跃
        if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
        {
            velocity.Y = JumpVelocity;
        }

        // 水平移动
        Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
        moveDirection = direction.X;   // 记录本次输入方向

        if (direction != Vector2.Zero)
        {
            velocity.X = direction.X * Speed;
        }
        else
        {
            velocity.X = Mathf.MoveToward(velocity.X, 0, Speed);
        }

        Velocity = velocity;
        MoveAndSlide();
        AnimationControll();
    }

    private void AnimationControll()
    {
        if(IsOnFloor())
        {
            if (Velocity.Length() > 10)
        {
            animSprite.Play("Run");
        }
            else
        {
            animSprite.Play("Idle");
        }
        }
        else
        {
            animSprite.Play("Jump");
        }

        // 用玩家输入的方向来翻转角色，避免碰撞卡住时方向不更新
        if (moveDirection > 0)
        {
            animSprite.FlipH = false;   // 向右
        }
        else if (moveDirection < 0)
        {
            animSprite.FlipH = true;    // 向左
        }
        // moveDirection == 0 时保持当前朝向不变
    }
}