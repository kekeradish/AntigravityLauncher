# AntigravityLauncher

一款专为 Windows 用户打造的 **Antigravity 极简代理启动器**——无需开启代理软件的全局 TUN 模式，无需修改系统环境变量，也无需对原程序进行 DLL 注入，双击即可自动识别安装目录与本地代理端口并安全启动。

## 界面预览

<p align="center">
  <img src="./assets/preview.png" alt="AntigravityLauncher 界面预览" width="460" />
</p>

## 为什么需要它？

* **不开 TUN 为什么连不上？**  
  很多桌面开发工具（包括 Antigravity 及其后台语言服务/Agent 进程）默认不读取 Windows 系统代理设置。平时往往需要开启全局 TUN 虚拟网卡来强行接管流量。
* **这个启动器如何解决？**  
  在拉起 `Antigravity.exe` 时，仅向其子进程环境注入标准代理变量（`HTTP_PROXY`、`HTTPS_PROXY`）并自动排除本地回环通信（`NO_PROXY=localhost,127.0.0.1`），让应用及所有后台子进程主动走代理端口，**既免去开 TUN 的麻烦，又完全不影响电脑上其他软件**。

## 核心特性

* **零侵入、不改原程序**：不替换文件、不注入 DLL，Antigravity 正常升级不受任何影响。
* **不污染全局环境**：仅对启动器拉起的 Antigravity 进程生效，关掉代理软件也不会影响其他终端或工具。
* **全自动智能识别**：
  * **自动找路径**：依次检索 `%LocalAppData%\Programs\antigravity`、`Program Files` 与系统注册表卸载记录。
  * **自动找端口**：优先读取 Windows 系统代理配置，若未开启则自动探测常见本地代理端口（`7890`、`7897`、`10809`、`10808`、`7891`、`1080`）。
* **浅色极简现代 UI**：基于原生 WPF 打造的圆角悬浮卡片界面，自带胶囊开关、状态指示灯与一键创建桌面快捷方式。
* **极轻量单文件**：基于 Windows 自带 `.NET Framework 4.x` 编译，**仅约 54 KB**，Win10 / Win11 双击即用，无需额外安装运行库。

## 使用方法

### 普通用户
1. 前往本仓库右侧 [Releases](../../releases) 页面下载最新版的 `AntigravityLauncher.exe`。
2. 放在任意位置双击运行，软件会自动检测本地代理端口（绿灯表示已就绪）。
3. 点击 **「立即启动 Antigravity」** 即可（也可展开下方「高级设置」一键创建桌面快捷方式）。

> 配置文件保存在 `%LocalAppData%\AntigravityLauncher\config.json`，不会在你放置 `.exe` 的桌面或文件夹生成杂乱文件。

### 开发者本地编译

无需安装 Visual Studio 或额外的 SDK，Win10 / Win11 使用系统自带的 PowerShell 即可一行编译：

```powershell
.\build.ps1
```

编译完成后会在当前目录生成 `AntigravityLauncher.exe`。

## 开源协议

基于 [MIT License](./LICENSE) 开源。
