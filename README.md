# Amphetamine for Windows

一个轻量的 Windows 系统托盘小工具，复刻 macOS 上 [Amphetamine](https://apps.apple.com/app/amphetamine/id937984704) 的核心体验：**让你的电脑、显示器、硬盘随时保持唤醒**，阻止系统自动休眠、息屏和启动屏保。

使用 C# / .NET 8 + WinForms 编写，底层通过 Win32 `SetThreadExecutionState` API 实现，无后台服务、无管理员权限要求。

## 功能

- **系统托盘图标 + 右键/左键菜单**，图标随状态变化（灰色=未激活、亮蓝=保持显示器唤醒、暗蓝=仅保持系统唤醒）
- **会话（Session）机制**：从菜单选择保持唤醒的时长
  - 快捷时长：30 分钟 / 1 小时 / 2 小时 / 4 小时（可在设置里改）
  - **无限期**
  - **自定义时长**（小时 + 分钟）
  - 托盘提示实时显示剩余时间倒计时
- **保持显示器唤醒** 开关：取消后仅阻止系统休眠，但允许息屏 / 锁屏（适合下载、跑后台任务时锁屏离开）
- **触发器（Triggers）** —— 满足任一条件时自动保持唤醒：
  - 接通电源（交流电）时
  - 连接外接显示器时
  - 指定程序运行时（按进程名，逗号分隔）
  - CPU 占用高于设定阈值时
- **开机自启**（写入当前用户的注册表 Run 键，无需管理员）
- **会话开始 / 结束通知**（气泡提示）
- 设置持久化到 `%APPDATA%\Amphetamine\settings.json`
- 单实例运行（重复启动会提示已在运行）

## 环境要求

- Windows 10 / 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)（仅构建需要；用下方的自包含发布命令产出的 exe 在无 .NET 的机器上也能运行）

## 构建与运行（在 Windows 上）

```powershell
# 直接运行
dotnet run --project src\Amphetamine.csproj

# 或编译 Release
dotnet build src\Amphetamine.csproj -c Release
```

也可以用 Visual Studio 2022 直接打开 `Amphetamine.sln`，按 F5 运行。

### 发布为单文件 exe

```powershell
# 依赖已安装的 .NET 运行时（体积小）
dotnet publish src\Amphetamine.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true

# 完全自包含，目标机器无需安装 .NET（体积较大）
dotnet publish src\Amphetamine.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

产物位于 `src\bin\Release\net8.0-windows\win-x64\publish\Amphetamine.exe`，双击即可，图标出现在系统托盘。

### 在 macOS / Linux 上仅做编译校验

WinForms 应用只能在 **Windows** 上运行，但可在其他系统上验证代码能否编译：

```bash
dotnet build src/Amphetamine.csproj -c Release -p:EnableWindowsTargeting=true
```

## 使用方法

1. 启动后，托盘区出现一个胶囊（药丸）形图标。
2. **左键或右键单击**图标弹出菜单。
3. 选择一个时长开始会话，或选「无限期」。期间电脑不会休眠 / 息屏。
4. 想提前结束，点「结束当前会话」。
5. 在「设置…」里调整默认时长、快捷时长、通知、开机自启，以及配置触发器。

## 项目结构

```
Amphetamine.sln
src/
├── Amphetamine.csproj
├── app.manifest                 # DPI / 权限清单
├── Program.cs                   # 入口、单实例
├── Native/NativeMethods.cs      # Win32 P/Invoke（SetThreadExecutionState、GetSystemTimes）
├── Power/WakeGuard.cs           # 唤醒状态的唯一管理者
├── Sessions/SessionManager.cs   # 会话与倒计时
├── Triggers/                    # 触发器系统（电源 / 显示器 / 进程 / CPU）
├── Settings/                    # 配置模型与 JSON 持久化
├── Startup/StartupManager.cs    # 开机自启（注册表 Run 键）
└── UI/                          # 托盘上下文、设置窗口、自定义时长对话框、图标绘制
```

## 与 macOS 版的差异说明

- macOS 上的「合盖仍唤醒」依赖 Apple 的电源管理；Windows 没有完全等价的公开 API，本项目通过 `SetThreadExecutionState` 阻止系统休眠达到类似效果（笔记本合盖行为仍受 Windows「合上盖子时」电源策略控制）。
- 托盘图标为运行时绘制，未附带 `.ico` 资源文件；如需自定义图标，可在 `csproj` 中添加 `<ApplicationIcon>` 并替换 `UI/IconFactory.cs` 的绘制逻辑。
