using Godot;
using System;

public partial class LabelGold : Label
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
		if (data != null)
			Text = "Gold: " + data.Gold;
	}
}
