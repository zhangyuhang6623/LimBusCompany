# 边狱巴士 · 良秀「蜘蛛巢之刃」美术资源包

> **人格**：Blade of the House of Spiders Ryōshū ／ 蜘蛛巢之刃·良秀
> **社区俗称**：天杀良秀（人格特性含 *Tiansha Star / 天杀星*、*Dihui Star / 地慧星*）
> **游戏内部编号**：`10415`（资源代号 `Pinky_Father` / `pinkyfinger_father_ryoshu`）
> **版本**：Season 7「Kumo no ito • oti on akA」· Canto IX

---

## 1. 资源来源（游戏原文件，不是截图）

全部从本机 `D:\游戏\LimbusCompany_Data\` 的 Unity 资源包中直接解包，保留原始分辨率与透明通道：

- 资源包：`...\8df1ab6948f49560fb5242170636ebc5\1ec2b1065a2dd3beb9ef1748a21d7d39\__data`
- 容器路径（游戏内寻址名）：
  - `Assets/Resources_moved/Sprite/Unit/CG/10415_normal.png`、`10415_gacksung.png`
  - `Assets/Resources_moved/Sprite/Unit/Info/Normal/10415_*_info.png`
  - `Assets/Resources_moved/Sprite/Unit/Profile/Normal/10415_*_profile.png`
  - `Assets/Resources_moved/Sprite/UserInfoSuppotPortrait/10415_*_support_personality.png`
  - `Assets/Resources_moved/Sprite/SkillIcon/1041501~1041508.png`
  - `Assets/Resources_moved/Story/CG/Personality/10415_special*.png`
  - `Assets/Resources_moved/Prefab/SD/10415_Ryoshu_Pinky_FatherAppearance.prefab`（战斗小人）
- 解包方式：UnityPy 读取 UnityFS（该包版本串被改写为 `5.x.x / 0.0.0`，需指定 2022.3 兼容解析）。
- 身份确认方式：把解出的头像与官方 wiki 各人格头像做逐像素比对，「蜘蛛巢之刃」命中 **10415**（差值 0.0）。

---

## 2. 目录内容

| 目录 / 文件 | 内容 | 规格 | 用途 |
| --- | --- | --- | --- |
| `01_Illustration/` | 立绘图（初始 / 三阶突破） | 1920×1080 PNG RGBA | 图鉴大图、剧情演出、加载页 |
| `02_IdentityCard/` | 人格卡面（初始 / 三阶） | 537×827 PNG | 抽卡、图鉴卡片 |
| `03_Profile/` | 方形头像 ×2、支援竖半身像 ×2 | 256×256 / 197×982 | 编队头像、好友支援栏 |
| `04_SkillIcons/` | 技能图标 `1041501~1041508` + 变化图标 `1041504_4` | 256×256 PNG | 技能按钮、强化状态 |
| `05_BattleSD_Spine/` | **战斗小人 Spine 工程**：`pinkyfinger_father_ryoshu_idle.json`（骨架 + 动作）、`.atlas`、`.png` | 骨架 2587×2136，图集 1257×1257 | 战斗 2D 骨骼动画 |
| `05_BattleSD_Spine/动作参考/` | 透明底战斗姿态图：idle / guard / evade / hurt / move | 1071×885 等 | 不接 Spine 时可直接当序列帧/静态小人 |
| `06_StoryCG/` | 人格剧情 CG ×3 | 1920×1080 | 剧情演出、宣传 |
| `manifest.csv` | 全文件清单（路径/字节/尺寸） | — | 批量导入校验 |
| `spine_meta.json` | Spine 骨架元数据 | — | 版本、动作名、槽位 |

> 立绘与卡面的背景是**画进图里的**（官方原图如此，并非透明抠图）；需要透明立绘请看 `05_BattleSD_Spine/动作参考` 或自行从 Spine 皮肤切分。

---

## 3. Spine 使用说明（重点）

- 版本：**Spine 4.0.64** → 必须用 **spine-unity 4.0.x 运行时**（4.1/4.2 会报版本不匹配）。
- 皮肤（skins）：仅 `default` 一套；动作（animations）：`animation`（待机循环）。
- `.atlas` 页名为 `pinkyfinger_father_ryoshu_idle.png`，与包内 PNG 同名，**三个文件必须同目录且不要改名**。
- 图集区域名是英文（`head`、`body`、`hair_b`、`arm_r`、`weapon` 等），方便程序里按部件换装/挂特效。

### Unity 导入步骤
1. 把整个 `084Resource` 拖进 `Assets/`（例如 `Assets/084Resource/`）。
2. 所有 PNG：`Texture Type = Sprite (2D and UI)`、勾选 `Alpha Is Transparency`、`Compression = None`、`Max Size ≥ 2048`。
3. 导入 `spine-unity 4.0` 运行时后，选中 `.json` + `.atlas` + `.png` → 右键 `Spine → Import`，生成 `SkeletonDataAsset`，再放到 `SkeletonGraphic`（UI）或 `SkeletonAnimation`（场景）上。
4. 想省事：`动作参考/pose_*.png` 已裁好透明底，直接当 Sprite 用即可。

---

## 4. 版权与合规

- 美术版权归 **Project Moon** 所有。本包仅用于**个人学习 / 同人原型 / 本地测试**。
- 请勿商用、付费或二次公开分发；制作模组请遵守官方 Mod 政策（不售卖、不替换官方付费内容）。
- `05_BattleSD_Spine/动作参考/` 的透明姿态图来自官方 wiki 的游戏内渲染图。

---

## 5. 备选 / 未包含内容

游戏包里该人格还有 **动态立绘 Spine**（骨架 `pinkyfinger_father_ryoshu`，93 槽、4 段动作，图集分 4 页 `pinkyfinger_father_ryoshu_분리버전*`）和 **人格展示视频** `10415.mp4`。这两项因图集分页/合成关系较复杂，未放进本包，需要可以再单独导出。