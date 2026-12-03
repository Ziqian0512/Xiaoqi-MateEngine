# Kirameki 形象、工作台设置与窗口适配

2026-12-03，开发目录 `E:/dsh-pet-projects/Xiaoqi-ME-p2`，分支 `xiaoqi/p2-agy4`。

## 本轮交付

- 八份透明角色图按现用 Kirameki 原裙版的头部身份编辑，覆盖十四个源图/运行时消费路径；重新烘焙此刻、手账、记忆三张 2880×1620 工作台材质。不同页保留原动作、衣装与镜头，统一低双马尾、冰蓝发尾、灰蓝眼、斜戴奶白贝雷帽、浅蓝蝴蝶结、真实猫耳与小金铃。近景侧坐 Q 版和播放器默认封面一并更新，系统提供的真实音乐封面仍优先。
- 工作台偏好作为原生书页呈现在工作台内：保留外层导航，去掉第二套竖向侧栏，使用横向四分类、奶白双页、淡横线、页缝、灰紫开关/滑杆/行入口与小祈页脚贴图。设置项仍接实际已有偏好；模型选择、隐私和关于在本页内返回，不另开旧弹窗。桌宠/近景的独立设置入口保留。
- 近景与工作台进入时按角色所在显示器的工作区域展开自身窗口，屏幕定位不再继承桌宠窗口偏移；退出后恢复原窗口矩形。仅定位当前进程的 Unity 窗口，主相机 rect 保持全屏。工作台空白处接入已有拖动流程，进入时居中，移动限制在显示区；设置内点击不穿透到下层页面。

## 源图与复现

使用内置 image_gen 编辑既有透明角色图。提示词、身份参考和各图说明见 [PROMPTS.md](PROMPTS.md)，原输出与消费路径 SHA-256 映射见 [assets.json](assets.json)。原图在 Git 历史中保留。

`import-assets.cjs` 复制生成原图；`../SweetNotebook/export.cjs` 通过系统 Edge 确定性导出工作台材质。设置页由 `UI2/XqNotebookSettings.cs` 的 UI Toolkit 控件与 Painter2D 绘制，无浏览器页面嵌套或预览专用效果。纹理原尺寸、透明 alpha 和无压缩设置由 `XqIdentityRefreshBuild.VerifyAndBuild` 验证后调用既有 `XiaoqiBuild.Win64`。

## 实际验证

- [asset-verification.json](asset-verification.json)：十四个消费文件与三张烘焙材质，共 17 项通过；比对尺寸、SHA-256 与透明 alpha。
- [native-verification.json](native-verification.json)：正式 Windows Player 的 37 项检查通过。分别把桌宠窗口移至 `(-750,-480)`、`(740,390)`，验证进入近景的工作区原点/尺寸、主相机全屏、工作台居中/边界、设置归属与区域、四分类导航、隐私返回、高级选项滚动、画框移动/约束以及回桌宠恢复矩形。实际客户区为 1920×1032，工作台为 1440×810。
- 构建日志 `E:/dsh-pet-projects/logs/client-identity-release-build-20261203.log`：`XiaoqiBuild.Win64` 成功退出 0；既有 7 项用量和 36 项行为检查通过。已有 SteamDRM、本地化/Steam 初始化警告未在本轮扩展处理。
- 实际 UI/帧图与原始报告：`E:/dsh-pet-projects/.client-refresh-20261203/runtime-release/`。设置示例 `notebook-0-ui.png`，四分类为 `notebook-0` 至 `notebook-3`，插画为 `now-ui.png`、`top-left-journal-ui.png`、`top-left-memory-ui.png`；`top-left-close-frame.png` 包含真实 3D 角色与近景。

窗口检查运行在原生程序中；拖动检查调用鼠标拖动也使用的移动/约束函数。Windows 交互工具未能枚举透明 Unity 窗口，因此不声称完成了物理鼠标拖动全流程。多屏与不同 DPI、实际鼠标手感、真人麦克风/物理快捷键仍需日用体验；本轮没有录音、发聊天、切歌、换 VRM 或修改云端规则。

## Windows 本地安装与 Git 边界

`robocopy /E` 已同步至 `E:/dsh-pet-projects/Xiaoqi-Tonight/Xiaoqi`，退出码 3；未使用 `/MIR`，排除个人配置、模型目录及缓存。同步日志为 `E:/dsh-pet-projects/logs/client-identity-install-20261203.log`。源/目标 `Assembly-CSharp.dll` SHA-256 均为 `f9f9ab46f7ab0d72da129304203fb40cd9e69bdd56b33de9bb924061d149c9d4`。个人配置 SHA-256 保持 `f7465d69d7e29ce1436cf0ccddbb40d7ef52b864ab43552bd079937bc33b0fe3`；现用 `Xiaoqi-Kirameki-original-skirt.vrm` 保持 `6cdd794fad173f69dc34b63ba343affbd9c585f40b77f0694d997947ed1a58fd`。安装启动日志 `E:/dsh-pet-projects/logs/client-identity-installed-startup-20261203.log`。

安装前程序备份在 `E:/dsh-pet-projects/.client-refresh-20261203/before-package`，不含仍原地保留的模型目录与缓存；配置与模型前后哈希见同目录上级 `before-install-hashes.json`、`install-hashes.json`。未改变衣装主线的回退入口。

工作树原有衣装驱动、模型菜单等未提交变化已保留。Git 本次仅提交相对于接手时工作树的 UI/资源/窗口修复增量；本机二进制为完整现有工作树构建，包含这些原有变化，不将其冒称为本次独立提交的内容。没有 Brain/QQ 接口变更，没有线上部署。
