# Kirameki 形象适配 · 2026-12-03

使用内置 image_gen 编辑现有透明角色图，而不是重新生成 UI 效果图。实际图片在 SweetNotebook/Source/assets，运行时图在 Resources/SweetNotebook、Resources/CloseCompanion/chibi-sit.png 和 Resources/XqMusicCover.png；完整文件与 SHA-256 映射见 assets.json。原图由既有 Git 历史保留。

## 共用参考与提示词

身份参考：本机素材库 frill-beret/blue-hair-review/blue-hair-and-strap.jpg；现用 VRM 是原裙恢复版。保留各原插画的镜头、动作、穿搭、画幅、手部及道具；保留透明 alpha。只把头部身份换为：silver-white hair with pale ice-blue tips, layered straight bangs, LOW twin tails tied at neck level with cream cords, gentle gray-blue eyes, cream beret tilted to character left / viewer right with a pale blue bow and trailing ribbons, one real fluffy white cat ear visible with a tiny gold bell, the other ear tucked under the beret, fine white hairpins. Remove the fabric cat-ear headband, high pigtails, dark head bows and former red/purple eyes. No text, UI or scenery. Keep the premium soft anime illustration style.

- inori-frame：preserve the forward reaching hand, intimate leaning composition, ivory lace top and lavender cardigan; replace head identity only.
- journal-writing：preserve the seated writing pose, notebook, pen, cardigan and skirt; replace head identity only.
- memory-album：preserve the rose cardigan, finger heart and hugging the lavender book; replace head identity only.
- inori-coffee：preserve offering iced coffee, hand and wink, lavender cardigan and navy skirt; apply new head identity; move headphones to neck so the head traits remain visible.
- chibi-ivory：preserve the large cute chibi head and tiny hands resting on the lower edge, soft collectible sticker rendering and small neutral smile; apply new identity, readable at 80px.
- chibi-wink：edit the new neutral chibi; change only one eye to a wink and a cheerful small smile; keep the new head, hat, hair, hands, exact proportions and framing.
- chibi-heart：edit the new neutral chibi; change only expression and tiny hands to happily hug a pale rose heart below the chin; preserve identity and framing.
- chibi-sit：use old seated full-body sticker as pose/costume target and new neutral chibi as identity/style reference. Preserve the seated wave, cream cardigan, navy pleated skirt, tights and visible feet. Apply new head identity and soft detailed sticker style.

工具每张图片的原输出 basename 与消费路径已记录在 assets.json。import-assets.cjs 只做原文件复制，不重绘或剥离生成 alpha。UI 上的字、卡片和装饰不是 image_gen 输出，仍由原生/既有确定性导出流程绘制。

## 复现

1. node import-assets.cjs GENERATED_IMAGE_DIRECTORY 复制以上八份产物到原消费路径。
2. 安装 playwright 与 sharp，设置 XQ_NODE_MODULES 为其 node_modules 目录；运行 ../SweetNotebook/export.cjs，使用系统 Edge 导出既有三页 2880×1620 材质和动态文字槽位，布局不变。
3. Unity 运行 XqIdentityRefreshBuild.VerifyAndBuild，锁定原尺寸、无压缩和真实 alpha 后执行原构建入口 XiaoqiBuild.Win64。
4. 测试程序传入 -settings-v2 -xq-bench -xq-refresh-review OUTPUT_DIR。此检查不录音、不发聊天、不切歌或换模型。它测试偏移的桌宠窗口进近景/工作台、嵌入设置、导航返回、画框拖动和退出位置恢复。

已知衣装的高抬腿穿腿不属于本轮插画/窗口修复；现用 VRM、原生动作和唇形保持，配置在出包同步时保留。
