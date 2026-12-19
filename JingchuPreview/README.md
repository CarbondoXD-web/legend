# 水润荆楚 · 基础场景预览

任务编号 AGR-PREVIEW。Unity Hub 添加此分支根目录下的 `JingchuPreview`，进入后双击 [Jingchu.unity](Assets/Scenes/Jingchu.unity)，点击 Play。与原有 `Smart Agriculture` 工程分开保存。

![地面巡田](Preview/Probe.png)

[六区总览](Preview/Overview.png) · [灌溉终端](Preview/Console.png) · [收割机](Preview/Combine.png) · [模拟收割](Preview/Harvest.png)

本机 Unity 6000.6.0f1，使用 URP 和 Input System。打开 Assets/Scenes/Jingchu.unity 后播放。此副本由 AI 辅助搭建，供美术与交互讨论。校赛正式工程按赛规第 4.2 节由参赛学生自行搭建与验证。AI 和外部素材按实际用途登记，C4 自主创作另留学生原始文件。

- AGR-PREVIEW 开场导览由 AI 辅助编写。播放后镜头用约 11 秒从农田全景绕到巡田员，停留在菜单等待选择。点「开始巡田」、回车或空格进入地面，点下列功能对应的菜单行或按 1 / 2 / 3 可随时直达该视角。
- `Assets/Jingchu/FarmOpening.cs` 与 `FarmTour.cs`、`FarmHud.cs` 同属 FarmTour，复用原场景相机、角色和图标。独立预览无需另挂组件。正式工程由学生按实际相机和田间通道自行设置镜头并验证遮挡。
- 1 切空中，拖动旋转、中键平移、滚轮变焦、R 复位。点选田号，F 派机或返航。T 对比两种配水方案。
- 2 切地面，WASD 行走，按住 Shift 跑步，V 切换跟随和第一人称，C 切换巡田员外观，E 查看附近探头的模拟复测值。
- 第三人称按住右键环视。[第一人称](Preview/FirstWalk.png) 和驾驶室视角直接跟随鼠标，Esc 释放光标，点击画面中间恢复。打开电脑终端时光标会自动释放。
- Assets/Jingchu/FarmMovement.cs 按实际位移同步步态，Resources 下的左右前臂从原 Kenney 角色待机姿势提取，复用原人物材质。行走和跑步时交替摆动，停步后自然垂下。
- 3 切地下，右键旋转、滚轮缩放，Tab 轮换地块。根系剖面是放大的示意图。橙色管段表示 A03 的模拟堵点。
- 北排由西向东为 A04、A05、A06，南排为 A01、A03、A02。地面出生点面向北侧两栋房屋。左边为控制室，右边为农机库。
- 走进左屋，在电脑前按 E 或点绿色操作按钮，点击田号查看需水量。F 派机，3 查看剖面，E 或 Esc 退出终端。
- 走到右屋收割机旁按 E 登车。W/S 前进和倒车，A/D 转向，空格刹车，右键环视，V 切换驾驶室，G 放下或收起割台。放下割台后向前入田，回到路上停稳再按 E 下车。

数值按《水润荆楚_智慧农业游戏详细设计方案》设为 15%、23%、12%、28%、19%、31%。每区 15 × 13.5 m，根区深度假设为 0.2 m，目标 30%，供水 4.8 m³。按管路通畅且无损耗试算。读数、压力表、流向和堵点均为示意。实际泵阀控制、维修状态、传感器采集、水量结算与无人驾驶待接入。

## 分工接手

- 田间操作、摄像机和试算数据在 [FarmTour.cs](Assets/Jingchu/FarmTour.cs)。[FarmHud.cs](Assets/Jingchu/FarmHud.cs) 使用队伍提供的《01_米白翠绿》风格和 Art/FarmIcons.png 图标。
- [FarmCombine.cs](Assets/Jingchu/FarmCombine.cs) 将油门、转向、制动和时间步长交给 Advance 函数，更新车辆、割台和轮轴位置。[MaizePatch.cs](Assets/Jingchu/MaizePatch.cs) 以网格模拟割台覆盖面积，重复经过不重复计数。面积仅用于演示，未进行真实亩产测算。
- 人物、设备、玉米与材质在 Assets/Jingchu。保留资源配套的 .meta，修改场景前先协调编辑人。仓库只包含可编辑场景与运行依赖，未收录本地临时生成和测试工具。
- Windows Unity 编辑器已验证六区、进门、终端、上下车、转向、车库后墙停车与模拟收割。尚未验证独立打包和其他系统的中文字体。

## 资源与改动

- [队伍 smart-agriculture 分支，23d9e60](https://github.com/CarbondoXD-web/legend/tree/23d9e60c6ecf44d051debe84a7995d7b1c4de006/FinalsResources/SmartAgriculture) 的 Smart Agriculture 工程模板、AI_Pump、AI_RootSection、AI_SoilProbe、AI_Valve、AI_WaterTank。模型做了比例和色彩适配。预览副本省去可选的 Unity AI Assistant 包。
- 仓库 FinalsResources/OnlineResources 中的 [Kenney Animated Characters Survivors 1.1](https://kenney.nl/assets/animated-characters-survivors)，使用 characterMedium、survivorMaleB、survivorFemaleA 和原包待机、跑步动作，按约 1.76 m 显示。CC0，见 Kenney-Survivors-License.txt。
- [KinemIQ Free Animation Pack](https://github.com/Kinemiq/free-game-animations/releases/tag/v1.0) 的 Walk_forwards 与 Idle_sitting 通过 Unity Humanoid 重定向到同一模型，KinemIQ_Mannequin 只用于骨架映射。CC0，见 KinemIQ-CC0.txt。
- [Kenney Car Kit 3.1](https://kenney.nl/assets/car-kit) 的农用轮胎与色表，CC0，见 Kenney-CarKit-License.txt。收割机车身、割台、房屋、图标和交互脚本由 AI 辅助制作。
- [Vinish.dev](https://vinish.dev/free-3d-models/) 的 Folding Camera Drone 和 Low Poly Corn Field，[CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)。队友从 GLB 转为 FBX，预览调整配色、尺寸、旋翼轴心和摆放。
- 桌面工创目录的三套状态玉米 FBX 与仓库 CornVariants 对应文件 Git 对象一致。灌溉器及管道集为本地提供，按原资源授权使用。模型采用平涂材质，管道集中的排水槽用于工具棚屋檐。
- 布局与分镜参考《水润荆楚_三视角协同灌溉设计方案》，调度思路参考《一泵四田》。新增低多边形设施、景观、视角控制和演示逻辑为 AI 辅助内容。
