# 手账全文、设置底版与跨屏拖动修复 · 2026-12-04

## 改动

用户截图中的“她留下的话”和“一页手账”共用 `SweetModal`。缺少默认控件主题时，原 ScrollView 没有形成受约束的视口，正文也没有提供实际换行后的内容高度，长文从圆角面板下方漏出。

现在只裁剪无圆角的矩形正文视口，圆角外卡保持可见溢出，避开 Unity 透明窗口的白色遮罩问题。正文按视口宽度测量换行后的完整高度，同时设置标签与滚动内容高度；保留所有文字、自然段和空行，不使用省略号。页头与关闭按钮固定，正文底部留出阅读提示。此刻来信、手账人物画框、手账左页三个入口共同生效。

设置页移除额外浅紫底层和白色大书页填充，沿用此刻/手账/记忆原有的蓝粉网格、渐变、侧栏与页头。`SweetNotebook/export-settings.cjs` 直接读取已有 `Source/preview.html`，只隐藏页面内容并高亮齿轮，导出同源空内容壳；没有另起一套底版设计。原生设置卡与分区透明，仅保留细分隔线和控件。设置打开时暂隐展示内容，数据刷新继续保持设置底版，关闭后恢复原页。Unity 导入显式指定 Texture2D、无压缩、原尺寸，避免新图被自动识别为其他纹理形态。

同时纳入原工作树中必要的两行设置入口接线（`OpenMaintenance` 与 tools 点击回调），使 Git 检出后也能进入工作台内偏好页；其余既有衣装、模型菜单和 Unity 自动改写文件没有混入本轮提交。

工作台此前被当前显示器的工作区及展开窗口固定逻辑双重约束。现在拖动使用 Windows 桌面坐标并捕获鼠标，跨边界后更新目标显示器工作区；按抓取点在工作台内的相对位置继续移动，适配目标屏幕，松开/退出释放捕获。仍保留屏内安全边距；这允许整块工作台移到另一屏，不将面板内容截在原窗口边缘。空白处或顶部可开始拖动，控件与正文滚动区域仍用于自身交互。

## 复现与证据

1. 安装 playwright，设置 `XQ_NODE_MODULES` 为其 node_modules 目录，运行 `Assets/Xiaoqi/Editor/SweetNotebook/export-settings.cjs`。输出 `Resources/SweetNotebook/preferences-surface.png`，2880×1620，与原工作台同源。
2. Unity 执行 `XqIdentityRefreshBuild.VerifyAndBuild -> XiaoqiBuild.Win64`；正式构建日志 `E:/dsh-pet-projects/logs/journal-multiscreen-build-20261204.log`，退出 0，既有 7 项用量和 36 项行为检查通过。
3. 正式 Windows Player 带 `-settings-v2 -xq-bench -xq-mode bench -xq-journal-layout-review OUTPUT_DIR`。测试只临时使用内存中的合成长文，不保存偏好、发送聊天、录音、切歌或换模型。

46 项原生回归结果见 [journal-layout-verification.json](journal-layout-verification.json)。三个真实入口均以含 35 个自然段的 2082 字符文本验证完整内容、换行宽度、矩形裁剪、可滚动范围、滚至末行以及页脚分离，实际滚动范围/末端偏移均为 2253px；四个设置分类验证透明底层、共用网格壳和返回展示。两块真实显示器验证窗口原点、工作区尺寸、进入另一屏后继续移动、相机全屏及返回原屏；副屏的工作区原点为 `(-1920,-680)`，验证负坐标与上下错位排列。

实机截图与原始报告：`E:/dsh-pet-projects/.journal-layout-20261204/runtime-final/`。`letter-start.png` / `letter-bottom.png` 为此刻来信，`portrait-start.png` / `portrait-bottom.png` 为手账画框，`diary-start.png` / `diary-bottom.png` 为左侧书页；`settings-0.png`、`settings-3.png` 为统一底版后的设置；`display-0.png`、`display-1.png` 为跨屏后的实际 UI。截图直接来自 Unity 原生 UI，未美化。跨屏检查真实移动本进程窗口，调用与鼠标拖动共用的坐标转换/显示器选择路径；滚动为程序内驱动。不冒充物理滚轮/鼠标的完整手感验收或所有 DPI 组合。

## Windows 安装与边界

日用目录为 `E:/dsh-pet-projects/Xiaoqi-Tonight/Xiaoqi`，通过 robocopy `/E` 同步，排除模型目录、个人配置和缓存，不使用 `/MIR`。安装日志 `E:/dsh-pet-projects/logs/journal-layout-install-20261204.log`。源/目标 `Assembly-CSharp.dll` SHA-256 均为 `87bbfd2b349c7fbd73d6df96b51ddc91b995ef7d14a7f252a78a121f1f893fc6`。配置与现用 Kirameki 原裙 VRM 保持；前后指纹、程序备份在 `.journal-layout-20261204/`，程序备份不含仍原地保留的模型和缓存。

本机二进制仍为完整现有工作树构建，包含接手前已有的未提交模型/衣装功能；Git 提交范围单独提取本轮增量及上述必要接线。未改 Brain/QQ 或线上服务，没有线上部署。原有 Steam/本地化警告和衣装高抬腿穿模仍属既有事项。
