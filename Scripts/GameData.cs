using Godot;
using System;
using System.Text.Json;

public partial class GameData : Node
{
	public int HP = 20;
	public int Gold = 0;

	private string SavePath => ProjectSettings.GlobalizePath("res://") + "playerdata.json";

	public override void _Ready()
	{
		LoadData();
	}

	/// <summary>加载存档</summary>
	public void LoadData()
	{
		if (!FileAccess.FileExists(SavePath))
			return;

		using var file = FileAccess.Open(SavePath, FileAccess.ModeFlags.Read);
		string jsonData = file.GetAsText();
		var data = JsonSerializer.Deserialize<PlayerData>(jsonData);
		if (data != null)
		{
			HP = data.HP;
			Gold = data.Gold;
			GD.Print("存档加载成功: HP=" + HP + " Gold=" + Gold);
		}
	}

	/// <summary>保存存档到项目根目录</summary>
	public void SaveData()
	{
		PlayerData data = new PlayerData();
		data.HP = HP;
		data.Gold = Gold;
		string jsonData = JsonSerializer.Serialize(data);
		using var file = FileAccess.Open(SavePath, FileAccess.ModeFlags.Write);
		file.StoreString(jsonData);
		GD.Print("存档已保存: " + jsonData);
	}
}

public class PlayerData
{
	public int HP { get; set; }
	public int Gold { get; set; }
}	