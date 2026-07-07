using Godot;
using System;

public partial class SceneLearn : Node2D
{
	// Called when the node enters the scene tree for the first time.
	//场景加载
	[Export]
	public PackedScene otherScene;//定义一个PackedScene类型的变量，用于存储要切换的场景资源,
	//不过要在godot界面中的脚本的otherscene属性中手动将要切换的场景资源拖拽到这个变量上，
	// 才能在代码中使用这个变量来切换场景。
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		//场景加载
		if (Input.IsActionJustPressed("Jump"))
		{
			SceneTree st = GetTree();
			st.ChangeSceneToFile("res://Scene/Scene03.tscn");//切换场景
			st.ChangeSceneToPacked(otherScene);//切换场景，otherScene是一个PackedScene类型的变量，存储了要切换的场景资源
		}
	}
}
