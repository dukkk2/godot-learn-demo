using Godot;
using System;

public partial class MyScripts : TextureRect
{
	 public override void _EnterTree()
	{
		GD.Print("EnterTree");//在节点进入场景树时调用这个函数，这个比Ready更早，Ready是在节点进入场景树并且所有子节点都准备好后调用的，而EnterTree是在节点进入场景树时立即调用的。
	}
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GD.Print("Ready");//在节点准备好时调用这个函数，此时节点已经进入场景树，所有子节点也已经准备好。
		// GetTree().Quit();//退出游戏
		// this.QueueFree();//销毁节点
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		// GD.Print("Process");
		// GD.Print("Process");//每帧更新函数，适合处理非物理相关的逻辑，如动画、输入处理等。
	}
	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);//物理帧更新函数，默认每秒调用60次，适合处理物理相关的逻辑，如碰撞检测、物理运动等。
	}
	public override void _ExitTree()
	{
		GD.Print("ExitTree");//销毁节点会调用这个函数
	}

}
