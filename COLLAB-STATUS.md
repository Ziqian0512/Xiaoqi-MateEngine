# Xiaoqi-MateEngine (`xiaoqi/p2-agy4`) 多 Agent 协作状态板

> 最后更新：2026-12-04
> 仓库：`https://github.com/Ziqian0512/Xiaoqi-MateEngine.git`
> 协作主开发分支：**`xiaoqi/p2-agy4`**（对应本地 `E:\dsh-pet-projects\Xiaoqi-ME-p2`）

---

> 当前工作台采用原生窗口自由拖动，见第 15 节；第 14 节的按屏切换拖动方案已替代。手账全文和共用网格底版仍沿用第 14 节修复；形象插画见第 13 节，日用模型与回退见第 12 节。

## 1. 已完成（Current State，2026-11-19 获批 V4 落地）
- 三形态沿用成熟的模式切换、现有 3D 模型与表情链路；新增统一的柔白紫烘焙材质 `XqMoonSurface`。桌宠气泡/胶囊同步材质，近景与工作台采用获批布局。没有启用原生桌面背景模糊。
- **近景中间镂空**：全屏 host 无背景，不覆盖桌面；保留时钟、真实日期/地点/天气、偏移便签和无框活动线。移除旧假日程进度、固定天气与满屏频谱柱。音乐上移并压缩高度，保留上一首/播放暂停/下一首；无封面为中性音符，未提供时间线时显示 `--:--`。
- 近景右侧收口摸头、听我说、看我屏幕、安静陪伴；沿用现有短眨眼/表情恢复，没有扩展僵硬的全身动作池。添加少量现有蝴蝶结/云朵贴纸和绘制式猫耳。底部低幅折线仅取 Unity 自身实际音频（当前 TTS），无声时平直。
- **工作台当前主线**：后续由 `28363b6` 更新为此刻/手账/记忆三页的二维图形拼贴，底部设置入口。本轮增加独立 `-xq-campus-preview`「窗边大学生活」此刻页样片，默认工作台保留；详情见第 7 节与 CAMPUS-PREVIEW.md。
- **交互**：工作台按下后在同一目标松开且位移不超过 8px 才执行；拖动不切页。照片预览期间阻止底层点击，Esc 优先关预览。近景新侧栏使用既有几何命中链路；输入框补提示，静音设置修复重复翻转。
- 真实聊天与 IndexTTS、近景必播/桌宠概率播报，以及网易云 SMTC 链路沿用第 4/5 节结果。播放器未返回的能力不伪造。

## 2. 待推进 / 共同任务（Shared Backlog）
1. 用户实机观感验收：3D 人物与面板的桌面合成、浅色/深色/复杂背景可读性、多屏/DPI、透明窗口点击与听感。本轮已完成 Unity 面板实际渲染检查；窗口工具未能枚举透明窗口，不能把面板渲染图称为完整桌面截图。
2. Windows 本机中文识别已接入（见第 10 节）；真人麦克风准确率与跨应用热键手感仍需体验。云端 STT 路由目前仍为 404，识别无结果不发送内容。
3. 当前网易云 SMTC 未返回时长，封面流尚未读通；完整歌单由网易云管理。音乐页提供打开网易云入口，后续再评估可用的歌单接口。
4. 原生背景模糊保持实验状态。继续使用可实现的烘焙材质基线；不承诺复制网页 backdrop-filter 效果。
5. 如需单眼闭合或新动作，先验证模型通道和已有素材，再逐个加入反馈；不急于铺全量动作池。Brain / 控制台联调仍在关联 Amamiya-Inori 仓库。

---
## 3. 已知硬坑（踩坑记录，接手必看）
- **禁止在圆角 `VisualElement` 上设 `overflow = Overflow.Hidden`**：Unity 6 UI Toolkit 在透明桌面窗口下会触发圆角裁剪遮罩 Bug，导致整个卡片变成实心纯白块。
- **禁止缩小 `MainCamera.rect`**：会导致透明窗口底部区域每帧不被清屏，产生叠纸牌残影拖尾。
- **禁止用 `git checkout --` 清理 Unity 自动改写的资产**：`addressables_content_state.bin`、`ProjectSettings.asset`、`lilToonSetting.json`、`EditorUserSettings.asset` 勿强行还原，提交代码时只 `git add Assets/Xiaoqi/` 与文档即可。

## 4. 2026-11-19 链路真实性与近景反馈第一轮
- 聊天改接现有 `POST /v1/chat/completions`（非流式响应，客户端逐字呈现）；删除离线预设回复。发送新消息先清旧回复，忙碌时保留输入，防止并发轮次错位。
- TTS 修正为 `POST /api/voice/preview` 后下载返回的 WAV；内网音频下载绕过系统代理。已实测本机 `127.0.0.1:8008/health` 在线（IndexTTS-2.5），云端语音合成返回真实 `/voice/preview-*.wav`。
- 聊天端到端请求到达云端，但模型上游返回 **HTTP 402 Payment Required**（已只读核对 dspet-relay 日志）；需检查上游账户额度，尚未验收真实聊天成功。未修改或重启云端服务。
- STT 尚无已确认可用的服务；删除无麦克风/识别失败后自动编造问题发送的行为，明确提示失败。语音识别仍待联调，不能视为已接通。
- 音乐尚未接入真实播放源：移除内置模拟歌单与推进，禁用近景播放按钮、显示未接入；频谱仅使用本地实际音频输出（当前 TTS），外部播放器标题只作窗口元数据，不假装测得系统频谱。
- “歌单音乐”导航改称“陪伴控制”，与现有 Brain 控制内容对应；相册与文字记忆拆分仍待办。
- 近景进入、摸头、表情按钮复用现有表情控制器，增加短眨眼、渐入/停留/恢复和 1.6 秒防重复触发；原“比心”仅改变表情，改名“开心”。没有新增全身动作或单眼通道。
- 尚需用户实际观感验收：表情幅度、眨眼速度、透明窗口命中、近景完整体验。单眼闭合虽有底层通道，未验证模型支持，本轮不启用。
- 验证：Unity 6000.2.6f2 / XiaoqiBuild.Win64 最终构建成功并退出 0；robocopy 同步到 Xiaoqi-Tonight，退出码 3（成功），保留 xiaoqi_config.json。云端生成音频下载 HTTP 200，audio/wav，88108 字节，RIFF/WAVE 文件头通过。尚未完成窗口内听感与交互观感验收。

### 充值后链路复验（2026-11-19）
- 用户已充值上游模型，重新测试真实 /v1/chat/completions，返回非空回复：收到，我在这，听得见。此前 HTTP 402 阻塞本次未复现。
- 将实际回复提交 /api/voice/preview，IndexTTS 合成成功；下载音频 HTTP 200，191532 字节，RIFF/WAVE 头有效。聊天→语音合成→音频下载验证通过。
- 这是接口链路验证，未替代桌宠内实际听感与交互验收；麦克风 STT 仍待接通。仅更新文档，无代码或构建变更。

## 5. 2026-11-19 按形态播报 + Windows 音乐会话（模板另行评审）
- 近景直接回复自动播报；桌宠直接回复默认 35%，偏好设置可轮换 0/35/65/100%。工作台默认不自动播报。自动语音总开关、静音、勿扰、办公隐藏私聊优先；播放中切静音/勿扰会停止声音。
- 新一轮输入可中断上一轮逐字显示和播报，不排队播放旧回应。近景字幕默认保留，偏好设置可以关闭；错误、录音和等待状态仍保留可见文字。
- 新收到的私聊 feed 也按形态处理：初始历史不补播，直接聊天回复去重，桌宠主动内容再降低概率并加 60 秒冷却。
- 新增 XqMediaSession.txt（ASCII Windows PowerShell 5.1 WinRT helper）。Unity 持有一个隐藏子进程，经 stdin/stdout 读系统当前会话和发送控制，退出时清理自己创建的进程；不使用模拟歌单或全局媒体键。
- 网易云 PC 3.1.43 起初未开启 SMTC；已在其“设置→系统→开启SMTC”勾选。实测能读曲名、歌手、播放状态，支持暂停/恢复；测试中暂停后 playing=false、恢复后 playing=true。未改歌单。
- 当前网易云会话没有返回时间线时长（duration=0），封面流在 PowerShell 接口下尚未成功读出。对应时间显示 --:--、封面留空；没有补假进度。上一首/下一首按实际可用能力启用，未通过切歌打断用户当前歌曲。
- 音乐收藏不属于系统媒体能力，继续禁用。系统频谱仍只取 Unity 自身实际声音，不将媒体会话元数据当作音频采样。
- 已运行 11 项语音策略断言（近景、桌宠概率阈值及 0/100%、静音、勿扰、办公与总开关）；编译日志 build-media-final.log。
- 三形态面板仅制作评审模板：E:\dsh-pet-projects\design-previews\2026-11-19\index.html；可切换形态、深浅桌面、字幕及相册预览。图片与文字均为构图示例，近景/桌宠实施仍保留现有 3D 模型。用户尚未批准面板重排，不将模板样式写入 Unity。
- 最终构建成功（Unity 退出 0），11 项策略检查通过；已同步到 Xiaoqi-Tonight（robocopy 成功），保留配置文件。模板已用独立浏览器检查三态切换、相册大图、字幕及摸头示例，无脚本异常，760px 视口无横向溢出。桌宠内实际听感与操作仍待用户验收。

## 6. 2026-11-19 获批模板实施与交付记录
- 用户批准 V4 开工；当前状态以第 1/2 节为准。第 4/5 节是过程历史，其中“音乐未接入”“模板未获批”等描述已被后续结果替代。
- 实施集中在 `XqApprovedPresentation.cs` 和既有面板接线；保留 MainCamera 全屏清屏，没有新增圆角 Overflow.Hidden。`XqApprovedReview` 仅在显式传入 `-xq-approved-review <目录>` 时启动，不发送聊天，不在正常运行中抓图。
- 实际渲染检查发现并修复：旧高光层改变子元素索引导致活动文字被隐藏、假进度残留；卡片旧高光/投影残留；封面空白；静音设置二次翻转。装饰忽略命中；近景聊天和模式入口不再随视差漂移。
- 最终编译：`XqVoicePolicyChecks.VerifyAndBuild` 内运行 11 项语音策略断言，再调用 `XiaoqiBuild.Win64`，Unity 6000.2.6f2 构建成功，退出 0。日志 `build-approved-delivery.log`。
- 成品通过 robocopy 同步到 `E:\dsh-pet-projects\Xiaoqi-Tonight\Xiaoqi`，退出码 3；配置文件保留，Assembly-CSharp.dll 源/目标 SHA256 相同。Unity 自动改写资产不混入本轮提交。
- 渲染产物在 `E:\dsh-pet-projects\design-previews\2026-11-19\unity-delivery-review`。图像是运行中 UI Toolkit 面板输出，透明处在查看器中可能呈黑色；不含相机渲染的 3D 人物，不代表 3D 被移除。完整桌面合成与操作手感仍需用户验收。
- 最终七张面板输出均非空；近景中央 1000×500 像素区域 alpha 均为 0（覆盖像素数 0），运行日志完成三态往返与五个工作台页面检查，无新增面板异常。报告 render-checks.json。

## 7. 2026-11-19 近景 V20 视觉重塑与桌宠修复交付记录
- **3D 与音频**：`XqCloseCamera.cs` 修复工作台返回桌宠/近景时 3D 本体丢失（保持 `cam.rect = (0,0,1,1)` 与 `cullingMask` 不被覆盖）；`XqSysAudioBridge.cs` 接入 Windows CoreAudio `IAudioMeterInformation` 系统级实时音量峰值与 `XqMusicBridge.IsPlaying` 兜底，驱动底部 160-bar 粉色声浪。
- **工作台左侧栏**：`BuildApprovedRail()` 重塑为 64px 极简圆角胶囊侧栏，`设置` 按钮独立固定于最底部。
- **近景 V20 布局与二次元自定义贴纸**：
  - 左上时钟区仅保留左上角单枚蝴蝶结与高对比深紫日期/地点/天气块。
  - 右上角重构为 Q 版探头竖卡（`XqChibiPeek.png`）+ 翅膀星星竖向 `TOKEN 80%` 能量柱（`XqStarTop.png`）。
  - 右下角将“正在做的事”胶囊上移至模式切换条正上方对齐。
  - 左下 Spotify 风格音乐卡彻底清除外层紫框（`XqMoonStyle.Clear(_cardMusic)`），底部控制键改为亮白高对比；歌名/歌手限制单行省略防穿模。
  - 4 个互动组件围绕小祈左右各 2 个四散布局，接入 4 套透明二次元贴纸素材：`XqBadgeHeart.png`（摸摸头）、`XqBadgeCassette.png`（听我说）、`XqBadgeWindow.png`（看我屏幕）、`XqBadgeMoon.png`（安静陪伴）。
  - 底部中央堆叠为：`AMAMIYA Inori` 签名（下移放大）→ 粉色声浪条 → 单行黑字右对齐回复 → 细长柔紫微雾输入框。
- **构建与同步**：Unity 6000.2.6f2 `XiaoqiBuild.Win64` 退出码 0（`build_v20.log`）；`robocopy` 同步至 `E:\dsh-pet-projects\Xiaoqi-Tonight\Xiaoqi`（退出码 3）；已实机拉起 `Xiaoqi.exe`。

## 7. 2026-11-19 可复现的「窗边大学生活」此刻页样片
- 用户要求预览必须能在 Unity 成品复现。本轮仅深化此刻页，以显式 `-xq-campus-preview` 开关评审，未替换其他 agent 已提交的默认三页设计。工具入口跳转既有浏览器控制台，展示页不新增重度设置。
- 以小祈港大计算机大一身份制作两张实际运行素材：XqCampusRoom.png（1672x941 宿舍背景），XqCampusInori.png（1024x1536 真透明银白发/猫耳发箍、针织衫、耳机、笔记本立绘）。内置 image_gen 生成后原样复制到 Assets/Xiaoqi/Resources；完整提示词保存在本机 campus-sample/PROMPTS.md。
- 背景、人物、真实 UI 控件为分层二维实现；空间光影来自背景插画，不依赖实时三维房间、桌面模糊或新动作池。预览由实际 Windows player 的同一个 UI Toolkit 面板直接输出，捕获逻辑不注入示例数据、不重排截图、不修图。
- 布局：中央人物、左侧香港时间/真实天气地点/近况/日程、右侧真实留言（无留言回退到已有手账并改标题）/两张可展开插画/真实系统媒体上一首、暂停、下一首。缺失数据有空态，没有填固定天气、模拟歌曲或同步百分比。素材与纸卡共享运行代码。
- 导入检查发现 Unity 默认 NPOT 缩放会改变人物比例；已锁定 NPOT=None、无压缩、关闭 mipmap 和人物透明边缘处理，并逐张断言导入尺寸等于 PNG 原始尺寸。XqCampusPreviewBuild.VerifyAndBuild 随后执行既有 11 项语音策略检查和 XiaoqiBuild.Win64。
- 最终构建 build-campus-release.log 成功退出 0。最终运行检查：1920x1080 视口，舞台裁切恰为 1440x810，左右列不交叠；照片真实展开/关闭、手账→记忆→此刻往返检查通过，无新增页面异常。已有 localization/SteamDRM 警告未在此轮处理。
- 成品已 robocopy 同步到 Xiaoqi-Tonight/Xiaoqi（退出码 3），保留配置。独立启动入口 E:\dsh-pet-projects\Xiaoqi-Tonight\5-campus-preview.cmd。正常显示只需要 preview 开关，不需要 capture 开关。时间、消息和当前媒体会随真实数据变化，布局/素材与截图一致。
- 最终预览与几何报告：E:\dsh-pet-projects\design-previews\2026-11-19\campus-sample\final\campus-now-panel.png / campus-now-full.png / layout.json。复现操作、素材路径及约束见仓库 CAMPUS-PREVIEW.md。下一步由用户评审此刻页，再决定是否扩展其他页面。
- 用户报告旧版桌宠叠出后，只读实测一度存在 G55/Build/Xiaoqi/Xiaoqi.exe（-deme-audit）及 Tonight 新版两个独立进程。本轮脚本未引用 G55，未能确认旧版启动来源；再次复查时均已退出，未自动重启。样片启动入口新增已有 Xiaoqi 进程检查，拒绝从该入口叠开实例。未修改或终止其他历史工程。此补充仅修改启动脚本与文档，Unity 代码及已验收预览保持不变。

## 8. 2026-11-19 获批「软糖手账」三页实装
- 根据用户最终确认稿替换默认工作台：此刻采用奶白探身；手账采用修正比例后的大画框版本（书页 720x378、人物框 500x535）；记忆采用玫瑰穿搭与相册。三页保留同一套雾蓝网格、纸张、挂件、蝴蝶结与独立表情小头像。
- 预览与实机共用实际美术素材。装饰层以 2 倍尺寸烘焙，动态时间、日期、消息、生活状态、日程、日记、记忆、成长与播放器均由 Unity 原生控件呈现；演示文案没有烘入动态区域。原始排版、素材、导出脚本和构建说明已纳入 Assets/Xiaoqi/Editor/SweetNotebook 与 SWEET-NOTEBOOK.md，可复现。
- 手账每次最多四条主线日程，支持日期/周切换、分页与全文弹层；历史通过既有只读日期接口获取，独立于当前缓存，并防止迟到响应覆盖新选择。记忆优先展示关于用户及相处默契的真实记录，长文本可展开；没有虚构关系百分比或同步条。
- 播放器复用真实系统媒体桥，包含上一首、播放暂停、下一首及长曲名查看；评审未切歌或发送聊天。工具入口只在用户点击后打开既有老板控制台，没有联动启动老板项目或旧 G55 程序。近景与桌宠沿用现有代码路径。
- Unity 6000.2.6f2 / XqSweetNotebookBuild.VerifyAndBuild -> XiaoqiBuild.Win64 最终成功退出 0，日志 sweet-notebook-build-ship.log。7 张运行纹理全部保留原始尺寸、NPOT=None、不压缩、关闭 mipmap；既有 11 项语音策略检查通过。
- 最终真实运行视口 1920x1080，舞台 1440x810。11 项运行检查通过：三页命中区域、三页弹层、手账/记忆分页、进入手账、前一天真实数据读取、导航往返。时钟、日期标识、分页信息与人物框标题没有截断。电脑操作工具无法枚举本机透明 Unity 窗口，因此命中与操作使用生产相同坐标函数和动作处理器复验，尚未宣称完成所有操作系统鼠标实点验收。
- 实机装饰层逐像素核对同源预览纹理，RGB 平均通道误差分别为 0.438 / 0.485 / 0.476（0-255）。这仅证明美术复现，动态真实文案与示例自然不同。三页与历史页实际截图、完整屏幕占位和原始报告位于 E:/dsh-pet-projects/design-previews/2026-11-19/sweet-notebook/runtime-final/；仓库保存无私人内容的 verification.json 汇总。
- robocopy 同步至 Xiaoqi-Tonight/Xiaoqi，退出码 3；Assembly-CSharp.dll 哈希一致，xiaoqi_config.json 哈希仍为 DF05C28AF5A1F44E0D687F35198861D3404F03F6E888327CBBA50A6A1B2DF198。新增入口 E:/dsh-pet-projects/Xiaoqi-Tonight/6-sweet-notebook.cmd，带已有实例检查，不含假数据或评审开关。旧 Campus 样片仅通过显式开关保留。
- 剩余验收：用户亲自体验鼠标点击、透明窗口边缘和实际屏幕阅读感受；既有 localization / SteamDRM 警告不属于本轮新增问题。未改变云端 Brain、QQ 服务或个人配置。

## 9. 2026-11-20 获批近景第三稿：材质与真实互动
- 按获批第三稿替换近景，删除人物外圈、重复矩形互动底框和写死的 80% 用量试管。采用预览同源 2 倍透明素材：爱心／磁带／圆形屏幕章／悬挂月亮、云朵近况、唱片播放器与局部连线。签名和粉紫声浪保持原位置及尺寸；角色仍由原 Unity 3D 模型、材质、动作与面部控制器呈现。默认工作台和桌宠布局未重做。
- `XqCompanionClose.cs` 用原生控件显示真实文字和提供实际按钮；中心没有底板或整片隐形命中区。输入框补占位提示，近景局部采用与预览一致的 Windows 微软雅黑常规字体，其他平台回退原字体。长回复、完整曲名和用量明细可展开；按播放器会话能力启停上一首／播放暂停／下一首，时间轴缺失显示 --:--，占位插画不冒充真实封面。
- 用量只读生产 `/api/budget` 的 `usage.tokens`，每 30 秒更新今日累计。本轮 usage 缺失、全零占位、负数或总分不一致时保持未知，不估算预算百分比。实际服务账本获取成功；生产聊天响应本轮没有有效 usage，界面因此不编造本轮数字。
- 爱心复用既有眨眼／开心短反馈；磁带与输入条麦克风共用录音状态，20 秒上限、开始录音停止 TTS、退出近景取消未发送录音，忙碌时防止重复操作。云端 STT 当前 404，本机已有 zh-CN System.Speech 组件，已接入自有隐藏进程进行本地 WAV 识别，完成／超时即清理。中文合成样本识别返回文字（仍可能有同音字），静音样本返回空；未声称完成真人麦克风环境准确率验收。后备云端 WAV 上传统一绕过 Tailscale 系统代理。
- 发现个人配置 `dnd_until=forever`，修正月亮对真实勿扰状态的显示：静音或勿扰开启时显示“恢复声音”，用户点击可同时解除两者。正式同步保留原配置，未擅自取消勿扰。只在 Build 独立测试配置解除勿扰，实际 AI 连接测试收到回复，TTS 真正开始播放（voice-check/integration.json 为 reply=True、tts=True）。普通启动不发送测试消息。
- 屏幕入口仍是既有窗口标题陪伴，不是视觉截图理解。近景期间记住最近的非自身应用标题，隐私窗口清空缓存；无有效窗口不虚构空闲状态推送。提示标明只分享标题，保留云端开关状态反馈，未自动上传用户屏幕或切动用户歌曲。
- `XqCompanionBuild.VerifyAndBuild` -> 7 项用量解析检查、原有 11 项语音策略检查、`XiaoqiBuild.Win64`。最终构建日志 `E:/dsh-pet-projects/logs/companion-build-release.log`，成功退出 0；9 张运行纹理保持原始尺寸、NPOT=None、无压缩、无 mipmap。
- 最终实机输出与报告在 `E:/dsh-pet-projects/design-previews/2026-11-20/close-refine/runtime-release/`。1920×1080 实际 UIDocument 与帧截图，1366×768 同一原生布局离屏输出；中心脸区 UI 最大 alpha=0、实际帧角落 alpha=0、MainCamera.rect 全屏、签名与声浪锚点误差≤1px。完整及紧凑尺寸的按能力命中检查、三种全文弹层、近景→工作台→桌宠→近景往返全部通过。截图目标释放前等待渲染帧结束，本轮往返未重现旧评审捕获后的崩溃。
- 电脑操作工具仍不能枚举全屏透明 Unity 窗口，故没有冒充完成操作系统鼠标实点验收；紧凑图片也不冒充物理显示器分辨率。无私人文案的验证汇总、同源预览源码、SVG 和导出脚本已归档 `Assets/Xiaoqi/Editor/CloseCompanion/`；说明见 `CLOSE-COMPANION.md`。
- 已 robocopy 同步 `Xiaoqi-Tonight/Xiaoqi`（退出码 3），新增防重复启动入口 `Xiaoqi-Tonight/7-close-companion.cmd`。Build／Tonight 的 Assembly-CSharp.dll SHA256 均为 E41479102ECC60CD93F33BD5281E1E71C6365B1E6E215FA7114972B5221539B6；同步后个人配置 SHA256 保持 DF05C28AF5A1F44E0D687F35198861D3404F03F6E888327CBBA50A6A1B2DF198。没有联动启动老板项目或历史 G55，未改 Brain／QQ 服务。

## 10. 2026-11-20 获批近景第七稿与桌宠菜单

- 近景按第七稿落地：高清侧坐 Q 版、(80,690,468,300) 唱片播放器、72px 时钟、左侧灰紫轻签名与同源连线；磁带移右下。保留真实媒体控制/状态及缺失时间线空态。声浪锚点、原 3D 材质和动作保持，脸部中央透明。形态入口收为输入条右侧 54px 按钮，点击展开；Esc 优先关弹层。
- 桌宠统一单枚猫耳入口、靠近展开的打字/语音/形态、勿扰月亮徽标和有界的单条回复。停用重叠的旧 HUD 胶囊、HeadAnchor 标签和 PetBubble 画面。Windows 桌宠/近景全局接管准确的 Ctrl+N，按住录音、松开发送、Esc 取消；普通 N、Ctrl+Shift+N、Ctrl+Alt+N 保留。鼠标麦克风、重试及菜单语音项同样采用按住/松开规则，失焦和切形态取消；退出释放键盘钩子。工作台不接管语音键。
- 右键分为说说话 / 和她互动 / 桌面位置 / 声音与勿扰，顶部显式“今天”。舞蹈只列去重内置 ID，并在同一二级面板返回，不加第三列；外出/睡眠/模型未就绪/未坐窗口提供禁用原因。偏好设置独立，行为与声音入口直达对应页；Q 版比例移外观，长期勿扰留声音页。
- 修复坐窗口配置来源分歧、主屏归位改为自身进程及角色所在显示器、换姿势改走已有平滑过渡、手动摸头不再依赖云端情绪开关且能恢复中性。连接测试实际 GET 状态接口并验格式，不冒称测试了 AI/STT/TTS。屏幕入口明确为窗口标题分享；版本与互动日志名称纠正。
- 气泡与 TTS 解耦，新增独立 office_mode 保留办公隐私优先级；旧 bubble=false 保护性迁移，旧办公入口同步新字段。首启只按批准迁移 voice_hotkey=Ctrl+N 并补 office_mode，保留连接、音量、勿扰等原值。勿扰和静音分别显示。
- 最终构建 `XqCompanionBuild.VerifyAndBuild -> XiaoqiBuild.Win64` 成功退出 0，日志 `E:/dsh-pet-projects/logs/companion-v7-pet-release.log`。7 项用量、13 项语音策略、5 项组合键检查通过；运行纹理保持原尺寸、不压缩、无 mipmap。
- 正式启动参数 `-settings-v2 -xq-bench` 下，1920/1366 两尺寸命中、三态往返、五组菜单边界、透明中心与真实 3D 渲染通过。实际输出和报告在 `E:/dsh-pet-projects/design-previews/2026-11-20/pet-refine/runtime-release/`，无私人文案的摘要在 `Assets/Xiaoqi/Editor/PetCompanion/verification.json`。抓图先清空目标纹理，避免误把复用 GPU 内存当成界面残影；主相机 rect 始终全屏。
- 获批预览及 38 项原始审计在 Editor/CloseCompanion 和 Editor/PetCompanion，原审计中的“待修复”是评审时记录，当前结果以本节为准。真人麦克风准确率、跨应用物理快捷键、多屏/DPI 鼠标手感与五支舞蹈观感仍需用户体验；自动渲染与钩子安装不冒充全量真人验收。原有 localization/SteamDRM 警告未在本轮扩展处理。未改云端 Brain、QQ 或老板项目。
- 已用 robocopy 同步至 `Xiaoqi-Tonight/Xiaoqi`，退出码 3；源/目标 Assembly-CSharp.dll SHA256 同为 `66287BB57C378EEEE4FE8A6AFDBD2A3168EFB5384A7F4E4E1D0E3A916C04AC06`。正式成品已从 Tonight 目录以近景启动，语音钩子 ready。个人配置逐字段指纹复核仅 voice_hotkey 与新增 office_mode 变化，其余值保持；原勿扰没有擅自关闭。继续使用 `7-close-companion.cmd` 可启动新版，已有实例时请在其形态按钮中切换。

## 11. 2026-11-20 获批桌宠三条对话与统一设置

- 按用户最终黑底白边参考直接实装，无新增设计预览流程。桌宠只留人物右下 36px 形态按钮；双方共用三条消息，旧消息上移、字号和宽度递减，无主语、语音卡或标记。黑底不透明度 38%，白字；小祈 1px 细白边，用户不描边。普通长句撑高换行，极长全文有界滚动，不省略。忙碌及合成/播放期间保持显示，空闲 8 秒清空显示历史；逐字更新不新增消息，打断时保留完整已收到回复。
- 桌宠只允许全局 Ctrl+N 按住录音、松开发送、Esc 取消；删除桌宠鼠标录音、打字工具条及菜单重复入口。右键保留“和她互动 / 桌面位置 / 声音与勿扰”及今天入口、固定热键说明。近景第七稿的声浪、签名、播放器和人物排布沿用既有版本。
- 自动发声读取控制台 `/api/budget` 的 `budget.voice.enabled/probability`，30 秒同步，最多缓存 120 秒；未知或过期只显示文字。去掉旧本地概率及主动 feed 的第二次 0.35 抽样。只读实测控制台返回 12%，程序不硬编码这个数。该规则准确表示配置概率，不冒充 QQ 后端包含情绪、预算和通道限制的每轮决策。近景自动语音与桌宠概率语音均受本机静音、勿扰、office_mode 优先限制；所有直接回复始终显示文字。
- 主动 feed 尊重服务端私聊可见规则，不补弹初始历史，不播重复直接回复；桌宠停止调用旧 PetBubble 重复显示。合成过程中开启静音/勿扰/办公隐私会停止待播声音，不让隐藏的合成等待导致对话先消失。
- 设置改为统一 576×566 物理像素奶白实底面板，145px 灰紫侧栏：相处习惯 / 语音与消息 / 桌面显示 / 更多与维护。低频动作、性能和连接配置折叠；取消旧胶囊、重复概率、旧气泡总开关、部分假主题切换。安静与隐私、关于与许可保留在同一面板内。旧设置入口统一转入新版，设置打开及关页点击期间拦截下层模式、播放器和角色拖动。
- 连接诊断分别展示状态、对话、识别、声音播放的真实验证记录；连接测试只 GET 并校验状态接口。令牌用密码掩码，不在报告输出。打开控制台只在明确点击时访问既有 `/p/set`，不启动老板项目。保留用户连接、音量、勿扰和隐私值。- 最终构建 `XqCompanionBuild.VerifyAndBuild -> XiaoqiBuild.Win64` 退出 0，日志 `E:/dsh-pet-projects/logs/pet-care-delivery-20261120.log`；7 项用量解析、36 项消息/去重/概率/组合键检查通过。原生窗口 57 项检查通过：三态往返、三条顺序及描边、换行无省略、八秒清空、700 字完整内容及滚到底部、四组设置导航、关于返回、所有高级项滚动与页脚隔离。实际视口 1905×1080；1366×768 为原生离屏近景布局复验，不冒充更改显示器分辨率。
- 补查修复无默认控件主题时 ScrollView 视口不受约束的问题：只对无圆角矩形 viewport 裁剪；高级内容不会漏出面板，超长回复不被压缩成不可滚动标签。700 字消息滚动范围 676px，底部偏移 674px；显示高级页底部偏移 94px，可触达末项。原生输出在 `E:/dsh-pet-projects/design-previews/2026-11-20/pet-care-release/runtime-delivery/`；不含私人文案和密钥的摘要在 `Assets/Xiaoqi/Editor/PetCompanion/care-verification.json`。已有 localization / SteamDRM 警告未扩展处理；物理快捷键、真人麦克风准确率与多屏鼠标手感仍需体验。
- 已 robocopy 同步 `Xiaoqi-Tonight/Xiaoqi`，退出码 3。Build / Tonight 的 Assembly-CSharp.dll SHA256 同为 `3A965F5D51501E1ABA257137A7AE567399C946D7C9EA6FEC4175A38CAC436F7E`；个人配置同步前后 SHA256 同为 `F8232DBCC72935113836C6BBF8D83D5DC1E9DC4CBCBEEB54EFF9D4AB6D655D86`，没有关闭原勿扰或改动音量、连接。正常入口仍为 `7-close-companion.cmd`，已运行时从人物右下按钮切换形态。
## 12. Kirameki 原裙版日用模型登记（2026-12-03）

本节接收衣装主线已确认、已实装的版本并做文件、配置及既有启动日志核对；本次只更新客户端记录，没有重新构建、安装、切换模型、运行回退或部署服务器。进一步衣装修改仍由衣装本体对话负责。

### 现用模型与来源

- 日用模型：[Xiaoqi-Kirameki-original-skirt.vrm](E:/dsh-pet-projects/Xiaoqi-Tonight/Xiaoqi/XiaoqiData/Xiaoqi-Kirameki-original-skirt.vrm)。现场读取 `Xiaoqi-Tonight/Xiaoqi/xiaoqi_config.json` 的 `model_path`，确认指向这个文件；未复制或展示配置中的连接令牌。
- 素材库来源：[原裙恢复记录](E:/dsh-pet-projects/xiaoqi-wardrobe-kb/assets/source-library/shinano-kirameki-tail-review/frill-beret/skirt-and-loafers-review/original-skirt-restore/README.md)，归档 VRM 与日用文件 SHA-256 均为 `6cdd794fad173f69dc34b63ba343affbd9c585f40b77f0694d997947ed1a58fd`。
- 素材库本地提交：`ce864bb1c55869d4c39585b40c209b0adaf02ea0`。此为衣装产物提交，不是客户端程序构建号；本机已核对该提交存在。素材库未配置 origin，本条不声称已经推送远端。
- 衣装主线确认的范围：恢复第一次改裙摆前的蓝白发版裙片、金色横扣与裙侧流苏，内搭及左右吊带为原版；保留帽冠等比放大 10%、朝中线内收 12 毫米、抬高 5 毫米的斜戴适配，以及乐福鞋内脚背和丝袜修正。帽冠依据见[适配记录](E:/dsh-pet-projects/xiaoqi-wardrobe-kb/assets/source-library/shinano-kirameki-tail-review/frill-beret/skirt-and-loafers-review/hat-clasp-fit/README.md)。衣装数据核对见[网格验证](E:/dsh-pet-projects/xiaoqi-wardrobe-kb/assets/source-library/shinano-kirameki-tail-review/frill-beret/skirt-and-loafers-review/original-skirt-restore/mesh-verification.json)，不沿用中间裙版的防穿模结论。

### 加载证据与程序边界

- [已有安装启动日志](E:/dsh-pet-projects/.wardrobe-kirameki-original-skirt/desktop-install/desktop-Install.log) 同时记录本轮模型的 `XIAOQI_SYSTEMS ready`、`XQ_MODEL startup ready`、`XQ_HOST ... animator=True proxy=True` 和 `XQ_IDLE bound ... cur=0 pool=10`，支持普通 VRM 加载与原生待机控制器绑定已成功的交接结论。本次没有重新启动客户端或独立复验坐姿、唇形。
- 本轮读取日志时 SHA-256 为 `ae78edc0d300f13b386bbd1f087ab4275e264d7ffac9436327a30b00e3fa52bd`。脚本再次安装可能重写日志，追溯时需核对模型名和记录时间。
- 现场日用 `Xiaoqi_Data/Managed/Assembly-CSharp.dll` SHA-256 为 `21dc0da0c1f63fa89f4ef509c29f50504562c3e80cb8661c87bda2872fed3c4a`；仅记录当前磁盘程序，不将它归因为本次构建或旧 `4a2c50b` 包。沿用普通 VRM 和原生桌宠动作。
- 已知限制：高抬腿原生坐姿仍有原裙的局部穿腿；恢复原网格与权重不等于解决这项问题。衣装调整继续留在本体对话。

### 保留与回退

- 回退入口：[Restore Previous Kirameki.cmd](<E:/dsh-pet-projects/.wardrobe-kirameki-original-skirt/desktop-install/Restore Previous Kirameki.cmd>)。已核对文件存在并调用同目录 `Launch Xiaoqi.ps1 -Mode Restore`；本次未执行。
- 前一版 `Xiaoqi-Kirameki-hat-and-loafers.vrm` 仍在日用 `XiaoqiData` 中，SHA-256 为 `03e68bf8e2061ac40037c6129f86ce3ee9f45fd740661104b210525656d81faa`，与回退脚本要求一致。
- 切换前配置快照 `E:/dsh-pet-projects/.wardrobe-kirameki-original-skirt/desktop-install/xiaoqi_config.before-install.json` 已保留，快照 `model_path` 指向上述前一版。已阅读恢复逻辑：从快照取回模型路径，仅替换当前配置的 `model_path`，保留当前其他设置，不将整份旧配置覆盖回来。

Git 登记范围仅本状态板；不包含工作树中其他任务未提交的模型菜单、衣装驱动或 Unity 自动改写文件。Windows 本机构建/安装：本次均无；线上部署：无。后续以日用文件、配置和实际加载记录为准，不以历史模型数量或旧构建哈希推断当前状态。

## 13. 2026-12-03 Kirameki 插画、工作台手账式设置与展开定位

- 目标：按现用 Kirameki 头部身份适配工作台/近景的角色图片；设置页的样式与排版融入工作台；解决桌宠偏移导致近景/工作台缩在角落，以及工作台无法拖动。完整范围、复现与证据见 [IdentityRefresh/README.md](Assets/Xiaoqi/Editor/IdentityRefresh/README.md)。
- 八份透明图片覆盖十四个源图及运行时消费路径，三张 2880×1620 工作台材质重新导出。保留各页衣装、动作与镜头，统一冰蓝发尾低双马尾、灰蓝眼、奶白斜戴贝雷帽、浅蓝缎带、真实猫耳和小金铃。更新近景侧坐 Q 版及播放器默认封面，真实音乐封面仍优先。提示词、消费路径和文件指纹已归档。
- 工作台设置使用原生横向四分类与奶白双书页，统一开关、滑杆和整行入口，移除第二套竖栏与旧弹窗外壳。模型、隐私、关于仍在同页返回，导航可直接退出设置。桌宠/近景独立设置保持；当前模型说明从配置读取，避免显示过时的 16.vrm。
- 新增自身进程窗口适配：进入近景/工作台时按角色所在显示器工作区展开，退出恢复原矩形；主相机 rect 始终全屏。工作台每次进入居中，空白区接入可约束的拖动，设置点击不穿透下层。
- 资源 17 项校验通过；Windows Player 原生 37 项检查通过，覆盖两种大幅偏移起点、近景屏幕原点/尺寸、工作台居中与边界、设置归属/导航/滚动、画框移动和退出恢复。原始 UI/帧图及报告在 `E:/dsh-pet-projects/.client-refresh-20261203/runtime-release/`，无令牌的报告为 [native-verification.json](Assets/Xiaoqi/Editor/IdentityRefresh/native-verification.json)。Windows 交互工具无法枚举透明 Unity 窗口；拖动检查验证共享移动/约束函数，不冒充物理鼠标全流程。多屏/DPI 与鼠标手感仍待日用体验。
- Windows 本机构建：`XqIdentityRefreshBuild.VerifyAndBuild -> XiaoqiBuild.Win64` 退出 0，既有 7 项用量、36 项行为检查通过，日志 `E:/dsh-pet-projects/logs/client-identity-release-build-20261203.log`。原有本地化/SteamDRM/Steam 初始化警告未扩展处理。
- Windows 本地安装：已 robocopy `/E` 同步 Tonight，退出码 3，排除模型、个人配置和缓存；Build/Tonight 的 Assembly-CSharp.dll 均为 `f9f9ab46f7ab0d72da129304203fb40cd9e69bdd56b33de9bb924061d149c9d4`。个人配置与第 12 节 Kirameki 原裙模型的 SHA-256 前后相同。已从 Tonight 启动工作台，加载日志为 `E:/dsh-pet-projects/logs/client-identity-installed-startup-20261203.log`。程序备份在 `.client-refresh-20261203/before-package`，原模型仍原地保留。
- Git：仅纳入本轮相对于接手时工作树的 UI/资源/窗口增量，原有未提交衣装与模型功能保持。安装二进制包含完整现有工作树，不将其他任务变化归为本次提交。线上部署：无；Brain/QQ 接口无变更。高抬腿裙摆穿腿仍归衣装任务，本轮没有修改 VRM 或动作。

## 14. 2026-12-04 手账全文、设置共用底版与跨屏拖动

> 本节的跨屏拖动策略已由第 15 节普通应用窗口式的自由拖动替代。

- 修复“她留下的话”“一页手账”及手账左页共用全文弹层：只裁剪矩形正文视口，按实际宽度测量完整文本高度，固定标题、关闭按钮与页脚，长句换行、全文可滚到底部，不再从面板下方漏出，也不以省略号代替正文。
- 设置移除第 13 节额外浅紫底层和白色大书页，复用前三页同源的蓝粉网格、渐变、侧栏、页头。打开设置只暂隐展示内容，关闭还原原页；齿轮高亮，不让原页面导航保持错误选中。无新增底版设计或图片生成；空内容壳由原 Source/preview.html 的相同 CSS 确定性导出。
- 工作台跨屏拖动改用桌面绝对坐标与鼠标捕获，越过显示器边界后适配目标工作区，保留抓取点继续移动；松开或切形态释放捕获。屏内安全边距保留，不再把拖动锁在来源显示器。顶部/空白处用于拖动，控件与正文用于自身交互。
- 正式 Windows Player 的 46 项回归通过，见 [journal-layout-verification.json](Assets/Xiaoqi/Editor/IdentityRefresh/journal-layout-verification.json)：三入口 2082 字符长文、2253px 末端滚动、四组设置透明底层与返回、鼠标捕获/释放、两块真实显示器的工作区原点/尺寸、继续移动、全屏相机和返回原屏。副屏原点 `(-1920,-680)`，覆盖负坐标与上下错位排列。程序内驱动共享拖动/滚动路径，不冒充物理鼠标手感或所有 DPI 组合。
- Windows 构建与安装、原生截图、SHA-256、复现命令见 [JOURNAL-LAYOUT-20261204.md](Assets/Xiaoqi/Editor/IdentityRefresh/JOURNAL-LAYOUT-20261204.md)。正式构建调用 XiaoqiBuild.Win64，既有 7 项用量与 36 项行为检查通过；robocopy `/E` 同步 Tonight，排除模型、配置和缓存，个人配置与 Kirameki 原裙 VRM 前后指纹相同。
- Git 仅纳入本轮修复及原工作树已有但尚未提交的两行必要设置入口接线，保证检出后 tools 进入工作台内偏好页。其余未提交模型/衣装功能保持，二进制仍基于完整现有工作树。没有线上部署或 Brain/QQ 接口变更。多种 DPI/实际鼠标手感继续日用体验；原有衣装穿模、Steam/本地化警告没有扩展处理。

## 15. 2026-12-04 工作台改为原生窗口自由拖动

- 按用户纠正，从“全屏透明窗口内移动面板/越界切屏”改为直接移动真实 Unity 窗口。工作台初次进入时居中适配，客户区以 1440×810 为上限；面板填满客户区。拖动只应用桌面鼠标位移，`SWP_NOSIZE` 保持窗口大小，无单屏边界夹取或屏幕编号依赖，可跨在两块屏幕之间。右侧新增屏幕不需要补方向逻辑。
- 近景继续按窗口所在屏幕展开，回桌宠恢复原窗口；相机 rect 保持全屏。窗口尺寸/UI 单位变化时重建排版，设置重新挂回同一工作台，外框不再整体视差偏移。显示拓扑变化后仅找回完全不可触达的窗口，普通拖动不受限制。
- 正式 Windows Player 67 项原生检查通过，见 [free-window-verification.json](Assets/Xiaoqi/Editor/IdentityRefresh/free-window-verification.json)：真实双屏、跨缝停留、1px 连续位移、任意方向与更远右侧坐标、尺寸保持、缩小窗口后设置归属、三态窗口恢复，以及手账/设置回归。右侧 `(2160,60)` / `(4080,60)` 是原生坐标验证，不冒称新增了实屏；鼠标手感和其他混合 DPI/热插拔仍待实际体验。
- Windows 本机构建成功，既有 7 项用量与 36 项行为检查通过。已 robocopy `/E` 安装 Tonight，退出 3，配置与 Kirameki 原裙 VRM 不变；源目标 DLL SHA-256 为 `5dbdc8c17f4ed3bb0e0e38868b75ad70be906ca9feb35ae3cc2b6f62853f755d`，并已从 Tonight 启动。源码范围、复现、截图、构建/安装/启动日志见 [FREE-WINDOW-20261204.md](Assets/Xiaoqi/Editor/IdentityRefresh/FREE-WINDOW-20261204.md)。
- 本轮仅客户端窗口与 UI 适配，原有未提交模型/衣装变化保留；二进制基于完整现有工作树。没有线上部署或 Brain/QQ 接口变化。
