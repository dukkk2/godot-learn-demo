using Godot;
using System;

public partial class LabelHp : Label
{
	private GameData data;

	public override void _Ready()
	{
		// 通过场景树查找 GameData 节点
		data = GetNode<GameData>("/root/GameData");
		if (data == null)
			data = GetNode<GameData>("../GameData");
	}

	public override void _Process(double delta)
	{
		if (data != null)
			Text = "HP: " + data.HP;
	}
}
