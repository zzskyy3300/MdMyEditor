# md_myeditor UI 设计文档（v1.10）

> 文档版本：v1.10 ｜ 产品版本：v1.10 ｜ 日期：2026-12-25 ｜ 状态：已实现
> 依据：《需求文档》v1.10（产品 v1.10）、Douzy 官网 v0.15.6 界面截图
> 本篇是 v1.10 UI 改造的**编码依据**：配色、布局、控件、主题资源、实现步骤均以本文为准。

---

## 1. 设计目标与参照

把界面从 WPF 默认样式重塑为 Douzy 风格的现代桌面应用观感：**奶油底色 + 圆角白卡片 + 明快点缀色 + 侧栏图标导航 + 猫咪线稿插画**，并保持"阅读优先"的产品定位。

参照要素（来自 Douzy 官网截图与自荐帖）：
- 浅色 / 深色两套主题，配色明快
- 圆角白卡片、柔和阴影、大留白
- 侧栏顶部一排平台图标
- 猫咪线稿插画装饰空白区域
- 信息一屏可读

---

## 2. 设计原则

1. **卡片化**：工作区、侧栏、编辑区、预览区都是圆角卡片，用底色层次区分，不用粗边框
2. **色彩集中**：所有颜色定义在主题资源字典，XAML 只引用资源键，不散落硬编码
3. **整窗联动**：WPF 外壳与 WebView 预览区共用同一套主题状态
4. **功能优先于装饰**：插画与点缀色不侵占阅读区，动效克制
5. **原生实现**：仅用 WPF 原生控件 + 自定义模板，不引入第三方 UI 库

---

## 3. 视觉规范

### 3.1 配色方案

两套主题各定义一组语义色，组件只引用语义键。

**浅色主题（Light）**

| 语义键 | 色值 | 用途 |
| --- | --- | --- |
| `AppBackground` | `#FBF9F4` | 窗口背景（奶油白） |
| `SidebarBackground` | `#F3EFE6` | 侧栏卡片底 |
| `CardBackground` | `#FFFFFF` | 工作区/编辑/预览卡片底 |
| `PrimaryText` | `#2F2A26` | 主要文字 |
| `SecondaryText` | `#8A8178` | 次要文字、状态栏 |
| `AccentPink` | `#F3A6B8` | 品牌/选中主色 |
| `AccentBlue` | `#8FC5E6` | 按钮点缀 |
| `AccentGreen` | `#9AD4B4` | 按钮点缀 |
| `AccentAmber` | `#F2D08B` | 按钮点缀 |
| `AccentPurple` | `#C4AEE8` | 按钮点缀 |
| `CardBorder` | `#EDE8DE` | 卡片描边 |
| `EditorBackground` | `#FFFFFF` | 源码编辑区底 |
| `Divider` | `#E6E0D4` | 分隔线 |

**深色主题（Dark）**

| 语义键 | 色值 | 用途 |
| --- | --- | --- |
| `AppBackground` | `#1E1B19` | 窗口背景（暖深灰） |
| `SidebarBackground` | `#26221F` | 侧栏卡片底 |
| `CardBackground` | `#2E2A26` | 工作区/编辑/预览卡片底 |
| `PrimaryText` | `#F0EAE2` | 主要文字 |
| `SecondaryText` | `#A89E93` | 次要文字 |
| `AccentPink` | `#E08AA0` | 品牌/选中主色 |
| `AccentBlue` | `#6FA8C9` | 按钮点缀 |
| `AccentGreen` | `#79B897` | 按钮点缀 |
| `AccentAmber` | `#D4B26E` | 按钮点缀 |
| `AccentPurple` | `#A98FD0` | 按钮点缀 |
| `CardBorder` | `#3B3530` | 卡片描边 |
| `EditorBackground` | `#2E2A26` | 源码编辑区底 |
| `Divider` | `#3B3530` | 分隔线 |

> 注：预览区 HTML 主题（light.css / dark.css）是既有独立体系，本次**不改其色值**，只确保外壳切主题时同步调用 `SetThemeAsync`。上表仅用于 WPF 外壳。

### 3.2 圆角与间距

| 元素 | 圆角 | 内边距 |
| --- | --- | --- |
| 窗口卡片 | 14px | — |
| 侧栏卡片 | 14px | 16px |
| 编辑/预览卡片 | 12px | 14px |
| 操作按钮 | 9px | 10px × 6px |
| 大纲选中项 | 8px | 8px × 6px |

间距节奏：卡片间距 12px，按钮间距 8px，标题与内容间距 10px。

### 3.3 字体

- 界面文字：Microsoft YaHei UI / Segoe UI，13px
- 标题：15px / SemiBold
- 编辑区：Consolas, Microsoft YaHei，14px（沿用现状）
- 状态栏：12px，SecondaryText

### 3.4 插画素材

- 文件：`Assets/cat-mascot.png`（AI 生成，线稿风格猫咪）
- 处理：白底转透明，输出透明 PNG；深色主题下用轻微提亮或白色描边保证可辨
- 用途：侧栏底部（约 96×96 显示）、空状态（约 160×160 显示）
- 约束：不参与交互（IsHitTestVisible=False），不抢占阅读区

---

## 4. 布局结构

```
┌─────────────────────────────────────────────────────────┐
│  MdMyEditor v1.10        [文件][视图][帮助]   [◐主题]     │  ← 顶部标题/菜单栏（保留，样式美化）
├──────────┬──────────────────────────────────────────────┤
│          │  操作按钮：新建 打开 保存 | 阅读 编辑 分屏 | 主题 A+ A− │
│  侧栏卡片 │  ┌──────────────────┬──────────────────┐    │
│  ┌────┐  │  │                  │                  │    │
│  │图标│  │  │   编辑区卡片      │   预览区卡片      │    │
│  │导航│  │  │   (TextBox)      │  (WebView2)      │    │
│  └────┘  │  │                  │                  │    │
│  大纲列表 │  └──────────────────┴──────────────────┘    │
│          │                                              │
│  [猫咪]  │  状态栏卡片：就绪 · 系统 WebView2 …          │
└──────────┴──────────────────────────────────────────────┘
```

### 4.1 结构分解

| 区域 | 实现 | 说明 |
| --- | --- | --- |
| 窗口背景 | Window.Background = AppBackground | 奶油底 |
| 顶部菜单栏 | Menu（保留）| 样式改为扁平、透明底、圆角悬停 |
| 侧栏卡片 | Border + DockPanel | 圆角 14px，SidebarBackground |
| 功能图标区 | 一排 Button（自定义模板）| 文件/视图/帮助的图标化入口，彩色点缀 |
| 大纲列表 | TreeView（保留）| 选中项圆角高亮 AccentPink 系 |
| 猫咪插画 | Image | 侧栏底部，透明 PNG |
| 操作按钮行 | StackPanel + Button | 圆角彩色按钮，取代工具栏观感 |
| 编辑卡片 | Border + TextBox | 圆角 12px，CardBackground |
| 预览卡片 | Border + WebView2 | 圆角 12px，CardBackground |
| 状态栏 | Border + TextBlock | 圆角卡片，SecondaryText |

### 4.2 尺寸

- 窗口默认 1100×720，最小 700×400（沿用现状）
- 侧栏宽度 220（沿用现状），可拖拽
- 编辑/预览各占一半，可拖拽

---

## 5. 主题资源设计

### 5.1 资源字典

新建两份资源字典，集中定义第 3.1 节的语义色：

- `Resources/Themes/ShellLight.xaml`
- `Resources/Themes/ShellDark.xaml`

每个字典以 `SolidColorBrush` 形式定义语义键（如 `AppBackgroundBrush`、`AccentPinkBrush`）。

### 5.2 App.xaml 合并

默认合并 `ShellLight.xaml`。切换主题时替换 `Application.Current.Resources.MergedDictionaries` 中的外壳字典。

### 5.3 切换机制

- `MainViewModel` 维护 `CurrentTheme`（"light" / "dark"，沿用）
- `ThemeChanged` 事件触发 → MainWindow 同时执行两件事：
  1. 替换外壳资源字典（WPF 外壳换色）
  2. 调用 `_webViewService.SetThemeAsync()`（预览区换色）+ 设置 `PreviewView.DefaultBackgroundColor`
- 顺序：先换外壳资源，再换预览区，避免视觉不同步

### 5.4 插画深色适配

- 方案：生成时保留线稿为深色，深色主题下用 `OpacityMask` 或反色处理
- 简化方案：插画本身用中性灰线稿，在两套主题下都可见（浅色底深灰线、深色底浅灰线需两版）
- 实现：若需两版，生成 `cat-mascot-light.png` / `cat-mascot-dark.png`，主题切换时换 Source

---

## 6. 控件模板要点

### 6.1 圆角彩色按钮

- 模板：Border（圆角 9px）+ ContentPresenter
- 默认底色：对应 Accent 色；悬停：加深 10%；按下：加深 15%
- 前景：白色或深色文字（按对比度选）
- 不用渐变，用纯色 + 轻微描边

### 6.2 TreeView 大纲项

- 选中态：圆角 8px 高亮块，底色取 AccentPink 的浅色变体
- 层级缩进：沿用 `LevelToMarginConverter`
- 悬停：轻微底色变化

### 6.3 TextBox 编辑区

- 模板：Border（圆角 12px，CardBorder 描边）+ ScrollViewer + 文本
- 去掉默认焦点边框，改用 Accent 色细描边表示聚焦

### 6.4 模式按钮与选中态（v1.10 修改意见 1–3）

模式按钮（阅读 / 编辑 / 分屏）改用 `ToggleButton` 或带 `IsChecked` 的自定义按钮，状态绑定 `MainViewModel.CurrentMode`：

| 当前模式 | 阅读按钮 | 编辑按钮 | 分屏按钮 |
| --- | --- | --- | --- |
| Reading | 选中（AccentPink 实底 + 白字） | 常态 | 常态 |
| Editing | 常态 | 选中（AccentBlue 实底 + 白字） | 常态 |
| Split | 常态 | 常态 | 选中（AccentPurple 实底 + 白字） |

- 菜单「视图」下三项同步勾选标记（`IsCheckable="True"`，绑定 `CurrentMode`）
- 首次启动默认阅读模式，状态即为「阅读」选中
- 选中态与未选中态对比明显，不能只靠细微色差

**分屏切换状态机**（在 MainWindow 或 ViewModel 维护 `_modeBeforeSplit`）：

```
当前非分屏模式 M（Reading 或 Editing）
  └─ 点击「分屏」→ _modeBeforeSplit = M；CurrentMode = Split
       └─ 再次点击「分屏」→ CurrentMode = _modeBeforeSplit（返回 M）
```

- 从其他模式切走时（如分屏中点「阅读」），清除 `_modeBeforeSplit`
- `ApplyMode` 按 `CurrentMode` 统一设置列宽与可见性，不再单独判断按钮

**「默认配置」菜单项**：

- 位置：「视图」下拉菜单最底部，用 Separator 与上一组分隔
- 行为：`ResetToDefault()` → 模式=Reading、主题=light、字号=16，并写入 settings.json
- 效果：外壳资源字典切回 ShellLight、预览区切回 light、字号重置、分栏切回阅读；不清除当前打开的文档与最近文件列表

### 6.5 程序图标（v1.10 修改意见 4）

- 要求：与 Markdown 阅读功能相关、图形为主、圆弧边框、边框外透明
- **三个候选方案（2026-12-25 用户已选定 C）**：

| 方案 | 图形 | 边框 | 风格 |
| --- | --- | --- | --- |
| A · 书页 M | 展开的书页 + Markdown 的 M 折线与文本线 | 正圆（粉色系） | 最贴合"阅读 + Markdown"，一眼可辨 |
| B · 折角文档 | 折角文档 + 标题井号 `#` 与正文线 | 大圆角方形（蓝色系） | 最经典的文件图标，Windows 桌面辨识度高 |
| **C · 书签猫耳（已选）** | **书页 + 猫耳书签 + M 折线** | **正圆（琥珀色系）** | **呼应 Douzy 猫咪插画，最活泼** |

- 已选方案 C 规范：正圆圆弧边框（琥珀奶油底色 `#F5E6C8`，描边 `#D9B66B`），内部展开书页线稿（深棕 `#4A3F35`），上方居中猫耳书签，左页 M 折线、右页文本线；圆形以外全透明
- 生成 PNG（多尺寸）与 ICO，写入 `Assets/app-icon.ico`
- 接入：`MdMyEditor.csproj` 增加 `<ApplicationIcon>Assets\app-icon.ico</ApplicationIcon>`；`MainWindow` 不设空 `Icon`（v1.0 曾因 `Icon=""` 崩溃），改为显式绑定图标资源；两个 `.iss` 的 `SetupIconFile` 同步指向同一图标

### 6.6 `.md` 文件关联（v1.10 修改意见 5）

- 在 `install-online.iss` / `install-offline.iss` 增加 `[Tasks]` 项：`assocmd`（"关联 .md 文件"，默认勾选）
- 增加 `[Registry]` 段写入 `HKCU\Software\Classes\.md`、`HKCU\Software\Classes\MdMyEditor.md`、`shell\open\command` 与 `OpenWithProgids`，使「打开方式」列表出现 MdMyEditor（HKCU 级无需管理员写权限，但安装包本身是管理员权限）
- 增加 `[Icons]` 或 `[Code]` 刷新 Shell 关联通知（`SHChangeNotify`），避免重启资源管理器才生效
- 卸载时 `[UninstallDelete]` / `[Registry]` 清理上述键，且仅在未被其他程序接管时删除
- 绿色版不写注册表，在「使用说明」中补充手动关联指引

---

## 7. 实现步骤（编码顺序）

1. **准备素材**：`cat-mascot.png` 转透明，必要时生成深色版；确定并生成 `app-icon.ico`（3 选 1）
2. **建资源字典**：`ShellLight.xaml` / `ShellDark.xaml`，定义语义色
3. **改 App.xaml**：默认合并 ShellLight
4. **改 MainWindow.xaml**：按第 4 节布局重写，控件引用动态资源
5. **改 MainWindow.xaml.cs**：
   - 主题切换时替换外壳资源字典
   - 保留并复用现有的 `_webViewService.SetThemeAsync()` 与 `DefaultBackgroundColor` 逻辑
   - 模式切换（阅读/编辑/分屏）保持现有 `ApplyMode` 逻辑
6. **改 MainViewModel / MainWindow.xaml.cs**：实现模式状态绑定、分屏切换状态机（`_modeBeforeSplit`）、`ResetToDefault()`；修订 `AppInfo.UsageText` 中的操作说明以匹配新按钮
7. **构建 + 测试**：`dotnet build` / `dotnet test`，确保 27 个测试通过
8. **GUI 验证**：本机启动，截图确认浅色/深色两套观感；预览区用 Edge headless 渲染验证
9. **文件关联**：两个 `.iss` 增加 `[Tasks]` + `[Registry]` + `SHChangeNotify`，重新编译安装包
10. **文档回填**：《开发文档》《验收清单》补 v1.10 实现记录

---

## 8. 不变的模块（明确边界）

以下模块本次**不修改**，避免引入风险：

- `FileService` / `MarkdownService` / `SettingsService` / `WebViewService`（服务层）
- `light.css` / `dark.css`（预览区 HTML 主题，已在 v1.01 修复且验证）
- `AppInfo` 中的文案内容（除版本号外）
- 发布脚本与 iss 的业务逻辑（仅版本号改为 v1.10）

---

## 9. 验收对照

对应《需求文档》第 6 节验收标准：

| # | 设计保障 |
| --- | --- |
| A1 | 第 3 节配色 + 第 4 节布局 + 第 3.4 节插画 |
| A2 / A3 | 第 3.1 节两套配色 + 第 5 节资源字典 |
| A4 | 第 5.3 节切换机制 |
| A5 | 第 8 节不变模块 + 第 6 节控件仅换样式不换行为 |
| A6 | 第 7 节步骤 7 |
| A7 | 第 7 节步骤 8 |

---

## 10. 版本说明

- 产品版本 **v1.10**，UI 改造是本次主变更，已按本文实现
- 实现补充（相对本文初版）：
  - 图片资源通过 `<Resource ... Link="assets/...">` 以全小写键打包，避免 WPF pack URI 大小写不匹配；`Window.Icon` 使用 `app-icon-128.png`，Win32 应用图标使用 `app-icon.ico`
  - 两份外壳字典额外覆盖 `SystemColors.*BrushKey`，并给 `MenuItem` 显式设置 `CardBackgroundBrush`，修复深色主题下弹出菜单白底浅字问题
  - 猫咪插画仅保留侧栏底部常驻一只；大纲空状态只显示「暂无标题」文字，避免双猫重复
  - Inno Setup 6.7 的 `[Tasks]` 不支持 `Checked` 参数，改为 `[Code] CurPageChanged(wpSelectTasks)` 默认勾选「关联 .md 文件」
  - 静默安装如需关联 .md，需显式传 `/TASKS="assocmd"`；绿色版不写注册表
- 所有开发相关文档已同步至 v1.10
