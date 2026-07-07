using Godot;
using System;

public partial class NodeLearn : Node2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		//GetNode
		//相对路径
		Node node =	GetNode("/root/Scene02/TextureRect2");//如果节点4挂载在节点3上，可以用 “节点3/节点4” 定位节点4
		//如果节点4挂载到节点三上，销毁节点3后节点4也会被销毁
		//绝对路径是从场景树的根节点开始定位节点，根节点用"/root/场景名称"表示
		node.QueueFree();

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
