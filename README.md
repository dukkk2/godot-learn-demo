# 磁盘空间不足导致项目导出失败及解决

![](/assets/posts/image-20260708005630774.png)

在项目导出可执行文件到指定位置时出错，因为在做的时候要编译脚本代码所以就排除了 .NET 的问题，底下 MSBuild 报错：

> 未能从 "https://api.nuget.org/v3-flatcontainer/microsoft.aspnetcore.app.runtime.win-x64/8.0.28/microsoft.aspnetcore.app.runtime.win-x64.8.0.28.nupkg" 下载包 "Microsoft.AspNetCore.App.Runtime.win-x64.8.0.28"。<br>磁盘空间不足。 : 'C:\\Users\\admin\\AppData\\Local\\Temp\\NuGetScratch\\...'

后台运行程序太多后 C 盘磁盘空间不足会导致项目导出失败。

可以使用命令跳过 MSBuild：

## 一、首先导出 pck 包

（要先去把对应版本的 template 模板下载导入，要下载对应版本的包，不同版本的不兼容）

```bash
/d/Godot/Godot_v4.6.3-stable_mono_win64_console.exe \\
  --headless \\
  --export-release "Windows Desktop" \\
  "/e/tu/shili.exe" \\
  --path /d/Godot/projects/shili
```

- `--headless` — 无界面运行
- `--export-release` — 用 release 模式导出
- `"Windows Desktop"` — 对应 `export_presets.cfg` 里的预设名称
- `"/e/tu/shili.exe"` — 输出路径

## 二、模板修改器写不出 exe，手动写

```bash
cp "$APPDATA/Godot/export_templates/4.6.3.stable.mono/templates/windows_release_x86_64.exe" \\
   /e/tu/shili.exe
```

然后就可以了。
