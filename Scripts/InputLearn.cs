using Godot;
using System;

public partial class InputLearn : Node2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)//每帧更新函数，适合处理非物理相关的逻辑，如动画、输入处理等。
    //在做人物移动时，应该使用_PhysicsProcess函数，因为它的调用频率是固定的，可以保证物理相关的逻辑在每秒调用60次，
    // 避免因为帧率波动导致人物移动不稳定。
    {
    	// if (Input.IsKeyPressed(Key.Space))
    	// {
    	// 	GD.Print("按下了Space");
    	// }

		//Jump-Space按键映射绑定实现输入检测

		// if (Input.IsActionJustPressed("Jump"))//IsActionJustPressed()函数传递字符串，字符串就是输入映射中定义的动作名称
		// {
		// 	GD.Print("按下了Jump");
		// }else if (Input.IsActionPressed("Jump"))
		// {
		// 	GD.Print("按住了Jump");
		// }else if (Input.IsActionJustReleased("Jump"))
		// {
		// 	GD.Print("释放了Jump");}
		//这种方案可以用于游戏中的跳跃



		// float jump=Input.GetActionStrength("Jump");//GetActionStrength()函数用于获取输入动作的强度值，返回一个0到1之间的浮点数，表示输入动作的强度。
		// GD.Print($"Jump强度：{jump}");
		//这种方案可以用于游戏中的模拟摇杆输入，或者根据按键的持续时间来调整跳跃的高度等。



		// float h = Input.GetAxis("Left","Right");//左右的轴，两个动作组成一个轴
		// GD.Print(h);

		// Vector2 dir =Input.GetVector("Left","Right","Up","Down");//方向有顺序，是左右上下的顺序,方法返回的是一个长度为1的向量
		// GD.Print(dir);
    }


	//通过使用事件函数来检测按键和鼠标事件
    public override void _Input(InputEvent @event)
    {
        // if (@event is InputEventKey )
		// {
		// 	var key = @event as InputEventKey;
		// 	if ( key.Keycode == Key.Space)
		// 	{
		// 		if (key.IsReleased())//IsReleased()函数用于检测按键是否被释放，如果返回true，表示按键已经被释放了。
		// 		//按下，按中，都会触发IsReleased()函数，但是只有在按键被释放的时候，IsReleased()函数才会返回true。
		// 		{
		// 			GD.Print("speace realesed");
		// 		}
		// 		// else if (key.IsEcho())
		// 		// {
		// 		// 	GD.Print("Space 按中");
		// 		// }
		// 		else if(key.IsPressed())//IsPressed()函数用于检测按键是否被按下，也可以检测按中，按中时也会返回true，
		// 		//此处因为if循环，所以从上往下执行到了IsEcho，所以按中会调用上面的
		// 		//如果只想检测按下那一刻，就要用  key.IsPressed()&& !key.IsEcho()，这样就可以排除按中时的情况了。
		// 		{
		// 			GD.Print("Space 按下");
		// 		}

		// 	}
		// }

		if (@event is InputEventMouseButton)
		{
			var mouseButton = @event as InputEventMouseButton;
			if (mouseButton.ButtonIndex == MouseButton.Left)
			{
				if (mouseButton.IsPressed())
				{
					GD.Print("鼠标左键按下");
					GD.Print($"鼠标位置：{mouseButton.Position}");//获取鼠标位置
				}
				else
				{
					GD.Print("鼠标左键释放");
				}
			}
			else if (mouseButton.ButtonIndex == MouseButton.Right)
			{
				if (mouseButton.IsPressed())
				{
					GD.Print("鼠标右键按下");
					GD.Print($"鼠标位置：{mouseButton.Position}");//获取鼠标位置
				}
				else
				{
					GD.Print("鼠标右键释放");
				}
			}
			else if (mouseButton.ButtonIndex == MouseButton.Middle)
			{
				if (mouseButton.IsPressed())
				{
					GD.Print("鼠标中键按下");
					GD.Print($"鼠标位置：{mouseButton.Position}");//获取鼠标位置
				}
				else
				{
					GD.Print("鼠标中键释放");
				}
			}
		}
    }



}
