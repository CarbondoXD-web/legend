# 水润荆楚 · 六田联调预览

任务编号 AGR-PREVIEW。Unity Hub 添加此分支根目录下的 `JingchuPreview`，进入后双击 [Jingchu.unity](Assets/Scenes/Jingchu.unity)，点击 Play。与原有 `Smart Agriculture` 工程分开保存。

![停机坪后方的农田环境监测屏](Preview/FieldBoard.png)

按 **2** 进入地面作业，站在停机坪南侧向北看。大屏每秒读取 4 次仿真状态，时钟显示本机时间。按 **Y** 切换天气，**H** 推进天气模拟。空气相对湿度按晴天、阴天、高温、极端干旱、小雨、暴雨分别预设为 60%、76%、38%、20%、87%、96%，没有接入外部传感器。

六块田按实际方位排列，根区含水率低于 18% 时显示橙色，白线表示 30% 目标。选中 A03，按 **X** 疏通后按 **I** 试灌，可同时观察含水率、剩余水量和管网状态。

![六田三维地下总览](Preview/SoilMap.png)

按 **3** 进入同一镜头内的六田三维地下总览。地块沿用地表的 X/Z 坐标，根层和管径作了放大示意。拖动旋转、中键平移、滚轮缩放、R 复位。点田号或按 Tab 只改变选区。**M** 展开或收起[水盐侧栏](Preview/WaterSalt.png)，仍可旋转[三维管网](Preview/SoilOrbit.png)。土色越深表示根区平均含水率越高，橙红阀门表示堵塞，青色动环表示正在供水。

[配水与巡田](Preview/LinkedAir.png) · [单田试灌](Preview/SoilFlow.png) · [灌溉终端](Preview/LinkedConsole.png) · [自动收割](Preview/AutoPilot.png)

本机 Unity 6000.6.0f1，使用 URP 和 Input System。打开 Assets/Scenes/Jingchu.unity 后播放。此副本由 AI 辅助搭建，供美术与交互讨论。校赛正式工程按赛规第 4.2 节由参赛学生自行搭建与验证。AI 和外部素材按实际用途登记，C4 自主创作另留学生原始文件。

## 试用顺序

1. 按 **3** 看地下全局，选南排中间 A03。按 **I** 确认堵塞时水量不下降，**X** 疏通，再按 **I**。约 12 秒后本轮 4.8 m³ 用完，含水率从 12% 升至约 23.85%。全程可观察六田、配水管、根区土色和剩余水量。选 A06 按 **M** 核对水分达标、EC 复测。
2. **Backspace** 重置本轮水量、读数、堵点和巡检记录，保留已收割的作物。选 A03 并疏通，**B** 切到精细均衡，**P** 启动，比较 A01、A03 和 A05 的读数。四种方案为固定顺序、缺水优先、分步均衡和精细均衡。供水中按 P 或 I 停泵，已送达水量保留。
3. 按 **1** 回空中，**Y** 选择天气，**H** 推进模拟。无雨每次 24 小时，有雨每次 1 小时。切天气本身不改变土壤水量。降雨或强风会停灌、限制起飞。晴天按 **L** 巡检六块田，热斑只标记异常，走近地面探头按 E 复核。
4. 在空中点选 A05，按 **J** 看收割机从车库出发、转向、降割台、直进收割、抬升倒出和回库。每次 J 从车库执行一行，再按可暂停或在允许偏差内继续。也可到车库登车后按 J 跟车观察。WASD、空格或手动切换割台会接管。手动驶离路线后须回到原路线并对正。地头狭窄、靠近喷头或阀门的边角留给人工处理。

## 原有操作

- 1 切空中，拖动旋转、中键平移、滚轮变焦、R 复位。点选田号，F 派机或返航。T 展开配水管理，右列是当前方案。
- **Q** 展开[六区航线](Preview/DroneRoute.png)。选田后点“加入航点”，再点“按序起飞”。停机时按 **L** 巡检全区，飞行中按 **F** 或 **L** 召回、**V** 跟机。低电或风雨时返航，降落后自动充电。
- 演示[模拟点喷](Preview/DroneSpray.png)时，晴天选 A05 按 **F**，等航拍标出“斑点”。点“导航至测点”，用 WASD 走到探头旁按 **E**，按 **1** 回空中，等飞机降落后点“模拟点喷”。中断后可续喷，完成后本轮锁定。A06 黄叶只提示复核。异常来自模拟读数和预设标签，电量与喷洒均为仿真。
- 2 切地面，WASD 行走，按住 Shift 跑步，V 切换跟随和第一人称，C 切换巡田员外观，E 查看附近探头的模拟复测值。
- 第三人称按住右键环视。[第一人称](Preview/FirstWalk.png) 和驾驶室视角直接跟随鼠标，Esc 释放光标，点击画面中间恢复。打开电脑终端时光标会自动释放。
- Assets/Jingchu/FarmMovement.cs 按实际位移同步步态，Resources 下的左右前臂从原 Kenney 角色待机姿势提取，复用原人物材质。行走和跑步时交替摆动，停步后自然垂下。
- 在地下总览按 Enter 或点击侧栏的“单田剖面”查看根系细节。单田剖面右键旋转、滚轮缩放，Esc 返回总览并保留观察位置和选区。
- 北排由西向东为 A04、A05、A06，南排为 A01、A03、A02。地面出生点面向北侧两栋房屋。左边为控制室，右边为农机库。
- 走进左屋，在电脑前按 E 或点绿色操作按钮，点击田号查看需水量。F 派机，3 查看剖面，E 或 Esc 退出终端。
- 走到右屋收割机旁按 E 登车。W/S 前进和倒车，A/D 转向，空格刹车，右键环视，V 切换驾驶室，G 放下或收起割台。放下割台后向前入田，回到路上停稳再按 E 下车。

## 数据与限制

初始值来自《水润荆楚_智慧农业游戏详细设计方案》，按编号依次为 15%、23%、12%、28%、19%、31%。每区 15 × 13.5 m，根区深度 0.2 m，目标 30%，每提高一个百分点需 0.405 m³。单泵流量 12 m³/h，演示时间加速 120 倍，忽略管损。配水表仅试算，泵运行时按实际模拟出水量扣水，遇堵塞停止。天气时段手动推进。

电导率 EC、总盐量和检测区间均为独立演示数据。没有检测结果的项目显示待检。土色显示根区平均含水率，保留各层原始明暗。无人机异常根据场景预设和模拟干旱标记，压力表、喷灌水束和作物外观均为示意。未连接真实农机、传感器或气象服务。

## 分工接手

- 联调基于预览版 `e0d5f87` 和技术分支的 [灌溉与巡检](Assets/JingchuIrrigation/)、[土色与水盐](Assets/JingchuSoil/)、[收割导航](Assets/JingchuHarvest/)。[FarmWaterPreview](Assets/Jingchu/FarmWaterPreview.cs) 处理模拟状态，[FarmControlHud](Assets/Jingchu/FarmControlHud.cs) 与 [FarmSoilHud](Assets/Jingchu/FarmSoilHud.cs) 复用原界面，[FarmPilot](Assets/Jingchu/FarmPilot.cs) 使用后轮转向与实际碰撞检查。固定路线按本场景车库及田块尺寸设计，不能直接用于其他场景或实车。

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
