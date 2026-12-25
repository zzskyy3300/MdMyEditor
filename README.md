<div align="center">

<img src="docs/images/hero.png" alt="MdMyEditor 题图" width="100%">

</div>

<div align="center">

<img src="docs/logo.png" alt="MdMyEditor 图标" width="104" height="104">

# MdMyEditor

**以阅读为核心的 Windows Markdown 编辑器** · C# / WPF / .NET 10 · 本地离线 · 五种分发形态

[![Release](https://img.shields.io/badge/release-v1.10-2f6feb)](https://github.com/zzskyy3300/MdMyEditor/releases/latest)
[![Platform](https://img.shields.io/badge/platform-Windows%2010%20%2F%2011-0078d4)](https://github.com/zzskyy3300/MdMyEditor)
[![.NET](https://img.shields.io/badge/.NET-10.0-512bd4)](https://dotnet.microsoft.com/)

[⬇ 下载 v1.10](https://github.com/zzskyy3300/MdMyEditor/releases/tag/v1.10) ·
[全部版本](https://github.com/zzskyy3300/MdMyEditor/releases) ·
[问题反馈](https://github.com/zzskyy3300/MdMyEditor/issues)

</div>

---

## 这是什么

一个打开就能安静读文档的 Windows Markdown 编辑器。没有账号、没有云同步、没有联网上报，也不把界面塞满插件按钮——**阅读是主角，编辑随时可达**。

- **阅读优先**：默认进入阅读模式，只显示排版后的页面；圆角卡片与宽留白让长文更好读
- **三种模式**：阅读 / 编辑 / 分屏，按钮与菜单同步显示当前选中状态，分屏再点一次回到进入前的模式
- **整窗主题**：浅色 / 深色主题联动侧栏、卡片、按钮、编辑区与预览区，一键恢复默认配置
- **五种分发形态**：在线智能安装包、极简版、完整绿色版、离线完整安装包、离线绿色包，按需选择
- **不打扰**：完全本地，不收集任何信息；渲染引擎不可用时自动降级为纯编辑模式

## 界面

### 主界面：默认阅读模式

左侧是自动提取的目录大纲与猫咪线稿插画，右侧是干净清爽的阅读区，当前模式按钮高亮显示。

![主界面](docs/images/screenshot-main.png)

### 深色主题：整窗联动

切换主题时，外壳、编辑区与预览区一起变为深色，菜单与弹窗同步适配。

![深色主题](docs/images/screenshot-dark.png)

### 分屏模式：边写边看

左侧 Markdown 源码、右侧实时预览；再点一次「分屏」返回进入分屏前的模式（阅读或编辑）。

![分屏模式](docs/images/screenshot-split.png)

### 编辑模式：专注写作

只显示源码编辑区，适合快速起草与修改。

![编辑模式](docs/images/screenshot-editor.png)

### 视图菜单与默认配置

菜单项随模式打勾，最底部提供「默认配置」，一键回到 **阅读模式 + 浅色主题 + 字号 16**。

![视图菜单](docs/images/screenshot-menu-view.png)

### 关于与使用说明

「帮助 → 使用说明 / 关于」包含操作指引、版本信息、版权说明与 AI 辅助创作声明。

![关于窗口](docs/images/screenshot-about.png)

## 功能

| 分类 | 能力 |
|---|---|
| **文件** | 新建 / 打开 / 保存 / 另存为（`.md` / `.markdown` / `.txt`）；UTF-8 优先，GB18030 自动识别回退，保存统一 UTF-8 无 BOM |
| **阅读** | 默认阅读模式；Markdig + GFM 高级扩展（表格、代码块、任务列表、脚注、删除线、自动标题锚点） |
| **模式** | 阅读 / 编辑 / 分屏三态切换，按钮高亮与菜单勾选同步，分屏可来回切换 |
| **导航** | 左侧大纲自动列出标题，点击即可平滑跳转到对应位置 |
| **外观** | 浅色 / 深色整窗主题联动、字号缩放（12–28 px）、「视图 → 默认配置」一键恢复 |
| **集成** | 安装向导可选关联 `.md` 文件，右键「打开方式」出现 MdMyEditor 并可直接双击打开 |
| **离线** | 离线包内置 WebView2 固定版本运行时，无网、无预装运行时的机器也能渲染 |
| **隐私** | 无账号、无云同步、无网络请求、无遥测，设置只保存在本机 `%APPDATA%\MdMyEditor` |

## 三种工作模式

| 模式 | 显示内容 | 适用场景 |
|---|---|---|
| **阅读**（默认） | 只显示渲染后的页面 | 专注读书、长文审阅 |
| **编辑** | 只显示 Markdown 源码 | 起草、批量修改 |
| **分屏** | 左侧源码 + 右侧预览 | 边写边看、即时校对 |

当前模式通过三枚按钮的高亮状态与「视图」菜单中的勾选同步呈现；再次点击「分屏」会回到进入分屏前的模式。

## 五种分发版本，怎么选？

| 版本 | 文件名 | 体积 | 联网需求 | 前置条件 | 适合谁 |
| --- | --- | --- | --- | --- | --- |
| **在线智能安装包**（推荐） | `MdMyEditor-setup-online-v1.10.exe` | 约 2.80 MB | 首次安装需联网 | 无 | 大多数人；自动检测并按需下载 .NET 10 桌面运行时 |
| 极简版 | `MdMyEditor_lite_v1.10.exe` | 约 1.99 MB | 否 | 需已装 .NET 10 Desktop Runtime + WebView2 | 环境齐备的技术用户 |
| 完整绿色版 | `MdMyEditor_full_v1.10.exe` | 约 59.88 MB | 否 | 需已装 WebView2 | 免安装、单文件随身带 |
| 离线完整安装包 | `MdMyEditor-setup-offline-v1.10.exe` | 约 368.49 MB | 完全不需要 | 无 | 内网 / 无网络，但要正式安装与卸载入口 |
| 离线绿色包 | `MdMyEditor-offline-v1.10.zip` | 约 472.24 MB | 完全不需要 | 无 | 免安装、U 盘携带、多机拷贝 |

> 实际体积以 [Releases](https://github.com/zzskyy3300/MdMyEditor/releases) 为准。离线包的大头是内置的 WebView2 固定版本运行时（内核 159.0.4402.78），不依赖系统 Evergreen，也不会联网更新；固定版本需定期手动升级。

> **重要**：极简版要求的是 **.NET 10 Desktop Runtime**，不是 .NET 8，也不是普通 .NET Runtime，同时需要系统 WebView2 运行时。装错了会打不开。

> **离线绿色包需先解压整个压缩包再运行**，不要把 exe 单独拷出来。首次运行若出现 Windows SmartScreen 提示，请选择「更多信息 → 仍要运行」（程序未做代码签名）。

## 安装与 `.md` 文件关联

从 [Releases](https://github.com/zzskyy3300/MdMyEditor/releases/tag/v1.10) 下载安装包运行即可。安装向导为中文，**无需管理员权限**，默认创建开始菜单快捷方式与卸载入口，并默认勾选「关联 `.md` 文件」：

- 勾选后，`.md` 文件的右键「打开方式」会出现 MdMyEditor，也可以直接双击打开
- 不想关联可在向导中取消勾选，卸载时会清理该关联

绿色版按设计不改动系统关联。如需手动关联：右键 `.md` 文件 → 打开方式 → 选择其他应用 → 浏览并选中 `MdMyEditor.exe` → 设为默认值。

## 使用说明

程序内「帮助 → 使用说明」包含完整操作方法：基本操作、三种模式与状态说明、大纲导航、主题 / 字号 / 默认配置、支持的语法、离线说明、`.md` 手动关联指引与渲染降级说明。

## 技术栈

C# · .NET 10（`net10.0-windows`）· WPF · CommunityToolkit.Mvvm · Markdig 1.8.0（Advanced Extensions）· WebView2 · xUnit · Inno Setup 6

构建与测试：

```bash
# 需要 .NET 10 SDK
git clone https://github.com/zzskyy3300/MdMyEditor.git
cd MdMyEditor

dotnet build src/MdMyEditor/MdMyEditor.csproj -c Release
dotnet test tests/MdMyEditor.Tests/MdMyEditor.Tests.csproj -c Release

# 生成极简版 + 完整绿色版
powershell -File scripts/publish-lite.ps1
powershell -File scripts/publish-full.ps1

# 生成离线版（先准备运行时文件，需联网下载）
powershell -File scripts/prepare-runtime.ps1
powershell -File scripts/publish-offline.ps1

# 一键构建全部（需 Inno Setup 6.1+ 才能编译安装包）
powershell -File scripts/build-all.ps1
```

WebView2 固定版本运行时请从[微软官方页面](https://developer.microsoft.com/zh-cn/microsoft-edge/webview2)选择「固定版本 + x64」下载；解压请用 `expand -F:*` 或 WinRAR，不要用资源管理器拖拽，否则目录层级错误会导致找不到 `msedgewebview2.exe`。

### 版本号同步

版本号不自动递增，升级时需同步：

1. `src/MdMyEditor/AppInfo.cs` → `DisplayVersion`（程序内标题 / 使用说明 / 关于页）
2. `src/MdMyEditor/MdMyEditor.csproj` → `Version`（程序集版本）
3. `scripts/` 下发布脚本与 `.iss` → 产物文件名中的版本号
4. `README.md`、`版权与AI辅助声明.txt`、`docs/*_v<版本>.md`、`docs/AI辅助开发说明_v<版本>.md`

## 项目文档

过程性文档均带版本号后缀，便于对照不同版本的实现：

- [规划文档_v1.10.md](docs/规划文档_v1.10.md) — 目标边界、技术选型、发布方案与验收标准
- [需求文档_v1.10.md](docs/需求文档_v1.10.md) — 功能需求与 UI 改造需求
- [UI设计文档_v1.10.md](docs/UI设计文档_v1.10.md) — Douzy 风格界面、主题与插画规范
- [开发文档_v1.10.md](docs/开发文档_v1.10.md) — 模块设计、接口、脚本与任务拆解
- [验收清单_v1.10.md](docs/验收清单_v1.10.md) — 自动 / 手动 / 离线验收结果
- [人工验证手册_v1.10.md](docs/人工验证手册_v1.10.md) — 桌面环境可执行验证步骤
- [AI辅助开发说明_v1.10.md](docs/AI辅助开发说明_v1.10.md) — AI 辅助范围、人工决策与责任边界

## 目录说明

- `src/MdMyEditor/`：WPF 主程序（Models / Services / ViewModels / Views + 主题 CSS + 模板 + 图标插画）
- `tests/MdMyEditor.Tests/`：xUnit 单元测试（33 项）
- `scripts/`：发布脚本（publish-*.ps1）、运行时准备（prepare-runtime.ps1）、Inno Setup 脚本（install-*.iss）、一键构建（build-all.ps1）
- `docs/`：上述版本化文档与 `images/` 题图、界面截图
- `examples/`：功能演示 Markdown 文件
- `artifacts/`：发布产物（不入库）
- `LICENSE` + `版权与AI辅助声明.txt`：版权与 AI 辅助创作声明

## 许可与版权

Copyright © 2026 ZS（zzskyy3300），保留所有权利。

本项目**不附带开源许可证，仅供个人学习与自用**。未经作者书面许可，不得复制、修改、演绎、分发、公开传播或用于任何商业用途。完整条款见 [LICENSE](LICENSE)、[版权与AI辅助声明.txt](版权与AI辅助声明.txt) 与 [AI辅助开发说明_v1.10.md](docs/AI辅助开发说明_v1.10.md)。
