using Godot;
using System;

public partial class Cherry : Area2D
{
	// Called when the node enters the scene tree for the first time.
	private GameData data;
	public override void _Ready()
	{
		data = GetNode<GameData>("/root/GameData");
		if (data == null)
			data = GetNode<GameData>("../GameData");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void OnPlayerBodyEntered(Node2D body)
	{
		if (body.Name=="Player")
		{
			// GD.Print("Player eat a cherry");
			// this.QueueFree();
			data.Gold += 1;
			data.SaveData();
			Tween tween = GetTree().CreateTween();
			tween.TweenProperty(this, "position", Position+new Vector2(0, -50),0.3);// 上升动画
			//其中的TweenProperty方法的参数分别是：要进行动画的对象、要进行动画的属性、动画结束时的属性值、动画持续时间。
			//Vector2(0, -100)表示在Y轴上向上移动100个单位，0.5表示动画持续时间为0.3秒。
			//这里做的是Cherry在被吃掉时，向上移动100个单位的动画效果。
			tween.TweenProperty(this, "modulate:a", 0, 0.3);// 渐隐动画
			//现在是先播放上面的上升动画，然后再播放渐隐动画。TweenProperty方法的参数分别是：要进行动画的对象、要进行动画的属性、动画结束时的属性值、动画持续时间。
			//如果想要两者同时播放可以分别设置tween1和tween2
			tween.TweenCallback(Callable.From(() => QueueFree()));// 动画结束后删除节点
		}
	}
}
