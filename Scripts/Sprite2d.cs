using Godot;
using System;

public partial class Sprite2d : Sprite2D
{
	// Called when the node enters the scene tree for the first time.

	//动画播放
	[Export]//加上export属性，可以在godot界面右边的属性栏中修改这个变量的值，方便调整动画播放速度
	public int animationRate = 10;//动画播放速度，单位是帧每秒，默认值是10
	private double timer =0;//计时器，用于控制动画播放的时间
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		timer += delta;//每帧更新计时器，delta是每帧的时间间隔，单位是秒
		if (timer > 1.0 / animationRate)//当计时器的值大于等于动画播放速度的倒数时，说明需要切换到下一帧了
		{
			timer = 0;//重置计时器
			int frameNext = Frame + 1;
			//如果动画帧数是8，那么当Frame的值超过7时，会自动回到0，重新开始播放动画。
			if (frameNext >= 8)
				frameNext = 0;
			Frame = frameNext;
		}
	}
}
