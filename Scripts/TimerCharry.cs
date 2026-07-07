using Godot;
using System;

public partial class TimerCharry : Timer
{
	[Export]
	public PackedScene cherryScene; // 设置计时器的间隔
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void Timeout()
	{
		Area2D node=cherryScene.Instantiate<Area2D>();
		this.AddChild(node);
		node.Position=new Vector2(GD.RandRange(430, 1000), GD.RandRange(420, 424));

	}
}
