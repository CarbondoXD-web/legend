# 决赛独立资源定位表

按抽题后的实际设备或功能直接选取独立资源。本页仅链接仓库已有文件，素材作者、许可和原始出处见 [来源总表](../ResourceSources.md)、[工业素材逐文件来源](../IndustrialResources/AssetSources.csv) 和 [初赛逐文件来源](../PreliminarySources.csv)。涉及 C4 自主创作的模型由学生独立制作。

导入顺序建议为满足实际功能的简洁模型优先。已有 FBX 无额外格式插件；Tevy 的 GLB 有可动节点，需先确认离线 [glTF 导入工具](../IndustrialResources/ImportTools/README.md)。KernelCAD 31 个转换 FBX 曾在 Unity 6000.6.0f1 复核，Tevy 29 个 GLB 曾做网格/节点导入验收，Kenney 每套有一个 FBX 样本通过验收。所有新场景动作与碰撞仍需学生按题目实际配置和验证。

## 1. 按工程领域找模型

| 场景方向 | 可快速导入的独立 FBX | 需要更细节点/结构时的素材 |
| --- | --- | --- |
| 机床、产线自动化 | [机床](../PreliminaryReference/Assets/Models/Haas%20Mill%20Latest.fbx)、[ABB机械臂](../PreliminaryReference/Assets/Models/ABB%20IRB%20Robotic%20Arm.fbx)、[皮带输送机](../IndustrialResources/KernelCAD/FBX/belt-conveyor.fbx)、[滚筒输送线](../IndustrialResources/KernelCAD/FBX/roller-conveyor-line.fbx)、[安全围栏](../IndustrialResources/KernelCAD/FBX/machine-guard-enclosure.fbx) | [可动机器人](../IndustrialResources/Tevy/robot-arm-v1-lod1.glb)、[传送设备](../IndustrialResources/Tevy/conveyor-belt-transfer-v1-lod1.glb)、[直滚筒](../IndustrialResources/Tevy/conveyor-roller-straight-v1-lod1.glb)、[控制室](../IndustrialResources/Tevy/control-room-v1-lod1.glb) |
| 物流、调度、吊运 | [龙门吊](../IndustrialResources/KernelCAD/FBX/gantry-crane.fbx)、[桥式起重机](../IndustrialResources/KernelCAD/FBX/bridge-crane.fbx)、[电动吊具](../IndustrialResources/KernelCAD/FBX/electric-chain-hoist.fbx)、[货架](../IndustrialResources/KernelCAD/FBX/pallet-rack-bay.fbx)、[小车参考](../PreliminaryReference/Assets/Models/roller%20transfer%20car.fbx) | [叉车](../IndustrialResources/Tevy/forklift-v1-lod1.glb)、[港口起重机](../IndustrialResources/Tevy/harbour-crane-v2-lod1.glb)、[集装箱正面吊](../IndustrialResources/Tevy/reach-stacker-v1-lod1.glb) |
| 流体、水处理、状态监控 | [离心泵](../IndustrialResources/KernelCAD/FBX/centrifugal-pump.fbx)、[流量计](../IndustrialResources/KernelCAD/FBX/inline-flow-meter.fbx)、[阀组](../IndustrialResources/KernelCAD/FBX/valve-manifold-station.fbx)、[加药装置](../IndustrialResources/KernelCAD/FBX/chemical-metering-skid.fbx)、[储水罐](../IndustrialResources/KernelCAD/FBX/process-water-silo.fbx)、[管阀](../IndustrialResources/Kenney/Kenney-factory-kit/Models/FBX%20format/pipe-large-valve.fbx) | [泵与水过滤装置](../IndustrialResources/Tevy/pump-water-filter-v1-lod1.glb)、[管架](../IndustrialResources/KernelCAD/FBX/pipe-rack-bay.fbx)、[储罐](../IndustrialResources/KernelCAD/FBX/vertical-storage-tank.fbx) |
| 电力、能源、工业热力 | [变压器](../IndustrialResources/KernelCAD/FBX/industrial-transformer.fbx)、[配电柜](../IndustrialResources/KernelCAD/FBX/electrical-control-cabinet.fbx)、[柴油发电机](../IndustrialResources/KernelCAD/FBX/diesel-generator-set.fbx)、[板式换热器](../IndustrialResources/KernelCAD/FBX/plate-heat-exchanger.fbx)、[冷水机](../IndustrialResources/KernelCAD/FBX/centrifugal-chiller.fbx)、[锅炉](../IndustrialResources/KernelCAD/FBX/industrial-boiler.fbx) | [变电设备](../IndustrialResources/Tevy/substation-v2-lod1.glb)、[光伏阵列](../IndustrialResources/Tevy/solar-farm-block-v2-lod1.glb)、[风机](../IndustrialResources/Tevy/wind-turbine-v2-lod1.glb)、[输电设施](../IndustrialResources/Tevy/overhead-power-line-span-v1-lod1.glb) |
| 土建、园区、道路交通 | [直道](../IndustrialResources/Kenney/Kenney-city-kit-roads/Models/FBX%20format/road-straight.fbx)、[路口](../IndustrialResources/Kenney/Kenney-city-kit-roads/Models/FBX%20format/road-crossroad.fbx)、[路障](../IndustrialResources/Kenney/Kenney-city-kit-roads/Models/FBX%20format/construction-barrier.fbx)、[卡车](../IndustrialResources/Kenney/Kenney-car-kit/Models/FBX%20format/truck.fbx)、[工业建筑](../IndustrialResources/Kenney/Kenney-city-kit-industrial/Models/FBX%20format/building-a.fbx) | [挖掘机](../IndustrialResources/Tevy/excavator-v1-lod1.glb)、[塔吊](../IndustrialResources/Tevy/tower-crane-v2-lod1.glb)、[厂房](../IndustrialResources/Tevy/factory-hall-v1-lod1.glb)、[移动起重机](../IndustrialResources/Tevy/mobile-crane-v1-lod1.glb) |
| 安全应急、监控、通信 | [警示标志](../IndustrialResources/Kenney/Kenney-factory-kit/Models/FBX%20format/warning-orange.fbx)、[地面按钮](../IndustrialResources/Kenney/Kenney-factory-kit/Models/FBX%20format/button-floor-round.fbx)、[警告标牌](../IndustrialResources/Kenney/Kenney-city-kit-roads/Models/FBX%20format/road-sign-warning.fbx)、[PLC机架](../IndustrialResources/KernelCAD/FBX/plc-control-rack.fbx)、[变频柜](../IndustrialResources/KernelCAD/FBX/variable-frequency-drive-cabinet.fbx) | [灭火器](../IndustrialResources/Tevy/fire-extinguisher-v1-lod2.glb)、[消防栓](../IndustrialResources/Tevy/fire-hydrant-v1-lod1.glb)、[通信设施](../IndustrialResources/Tevy/radio-mast-camp-v1-lod1.glb)、[无人机](../IndustrialResources/Tevy/quad-rotor-recon-drone-v1-lod1.glb) |

更多设备可直接浏览 [KernelCAD FBX](../IndustrialResources/KernelCAD/FBX/)、[Tevy 节点和尺寸索引](../IndustrialResources/Tevy/SOURCE_INDEX.json)、[Kenney 工厂套件](../IndustrialResources/Kenney/Kenney-factory-kit/) 及 [Kenney 道路、车辆、工业建筑](../IndustrialResources/Kenney/)。Kenney 共享色表来自各包同级 Textures，不能遗漏。部分 Tevy 模型自带可动节点，仍需要学生设置运动控制和碰撞条件。

## 2. 人物、手部、控制交互

| 需要 | 快速入口 |
| --- | --- |
| 工人全身及常用动画 | [Kenney-MiniCharacters](../OnlineResources/Kenney-MiniCharacters/)、[实际模型预览](../Preparation/character-worker-unity-preview.png) |
| 肘腕骨骼、拾取与持物 | [Kenney Animated Survivors](../OnlineResources/Kenney-AnimatedSurvivors/)、[CC0 人形动作](../OnlineResources/CC0-HumanoidAnimations/)、[已采样动作 GIF](../Preparation/humanoid-pickup-unity-preview.gif) |
| 第一/第三人称与物理拾取学习 | [OpenKCC](../OnlineResources/OpenKCC-reference/README.md)、[Interaction Objects](../OnlineResources/Interaction-Objects-reference/README.md)、[原版验证记录](../Preparation/InteractionObjects-unity-validation.txt) |
| 近墙镜头和手部姿态数学参考 | [CameraClearanceMath.cs](../Preparation/ReferenceScripts/CameraClearanceMath.cs)、[HandPoseMath.cs](../Preparation/ReferenceScripts/HandPoseMath.cs) |
| 角色导入、动作与视角接入原理 | [人物交互备赛指南](../Preparation/README_决赛准备.md) |

## 3. UI、灯光与工业环境

- UI Toolkit 全套控件、USS 与设计系统：[模板 A](../UITemplates/A-Unity-Design-System/)。适合已有或准备采用 UI Toolkit 的工程。
- Canvas/UGUI 的颜色、图标、按钮与皮肤：[模板 C](../UITemplates/C-Kenney-SciFi/)。已有普通 Canvas 工程时优先选择独立 PNG Sprite。
- 两套 UI 的原始许可与实测导入情况见 [A/C 使用指南](../UITemplates/README.md) 及 [验证记录](../UITemplates/Validation.md)。
- [车间混凝土](../IndustrialResources/PolyHaven/concrete_floor_worn_001/)、[防滑金属板](../IndustrialResources/PolyHaven/metal_plate/)、[镀锌金属](../IndustrialResources/PolyHaven/galvanized_sheet_metal/)、[道路沥青](../IndustrialResources/PolyHaven/asphalt_02/)、[车间HDRI](../IndustrialResources/PolyHaven/machine_shop_03/) 可独立选择，仍需要匹配实际渲染管线。

## 4. 初赛代码参考定位（只选相关独立方法）

| 问题 | 参考文件 |
| --- | --- |
| 人物走动、俯视相机 | [FirstPersonWalker](../PreliminaryReference/Assets/Scripts/FirstPersonWalker.cs)、[FactoryLayoutView](../PreliminaryReference/Assets/Scripts/FactoryLayoutView.cs)、[RobotOrbitCamera](../PreliminaryReference/Assets/Scripts/RobotOrbitCamera.cs) |
| 交互射线、持物与放置 | [FactoryPlayerInteraction](../PreliminaryReference/Assets/Scripts/Factory/FactoryPlayerInteraction.cs)、[FactoryCarryInteraction](../PreliminaryReference/Assets/Scripts/Factory/FactoryCarryInteraction.cs)、[FactoryItemSocket](../PreliminaryReference/Assets/Scripts/Factory/FactoryItemSocket.cs) |
| 机器人、机床、轨道及输送 | [RobotGrabController](../PreliminaryReference/Assets/Scripts/RobotGrabController.cs)、[RobotRailController](../PreliminaryReference/Assets/Scripts/RobotRailController.cs)、[MachineOperationController](../PreliminaryReference/Assets/Scripts/MachineOperationController.cs)、[ConveyorFeedController](../PreliminaryReference/Assets/Scripts/ConveyorFeedController.cs) |
| AGV、吊运、空间净空 | [FactoryAgv](../PreliminaryReference/Assets/Scripts/Factory/FactoryAgv.cs)、[FactoryLoadingHoist](../PreliminaryReference/Assets/Scripts/Factory/FactoryLoadingHoist.cs)、[FactoryHoistLoad](../PreliminaryReference/Assets/Scripts/Factory/FactoryHoistLoad.cs)、[FactoryClearance](../PreliminaryReference/Assets/Scripts/Factory/FactoryClearance.cs) |
| 调度、状态、实验与异常 | [FactorySchedule](../PreliminaryReference/Assets/Scripts/Factory/FactorySchedule.cs)、[FactoryDispatch](../PreliminaryReference/Assets/Scripts/Factory/FactoryDispatch.cs)、[FactorySimulationKernel](../PreliminaryReference/Assets/Scripts/Factory/FactorySimulationKernel.cs)、[FactoryFaultManager](../PreliminaryReference/Assets/Scripts/Factory/FactoryFaultManager.cs)、[FactoryRunLog](../PreliminaryReference/Assets/Scripts/Factory/FactoryRunLog.cs) |
| 交互面板与反馈 | [FactoryGUI](../PreliminaryReference/Assets/Scripts/Factory/FactoryGUI.cs)、[FactoryOrderPanel](../PreliminaryReference/Assets/Scripts/Factory/FactoryOrderPanel.cs)、[FactoryMachinePanel](../PreliminaryReference/Assets/Scripts/Factory/FactoryMachinePanel.cs) |

初赛代码和历史工程配置存在相互依赖。阅读文件及调用方，抽取所需的独立知识和方法，再由学生按决赛题目自行实现、导入、挂载、运行和构建。不要一次复制整套初赛工程。

## 5. 文献、数据与验证入口

- [七类陌生赛题分析卡](../EngineeringMethods/03_题型分析卡与论文检索.md)及[工程指标和公式](../EngineeringMethods/02_工程知识与KPI公式.md)。
- [预备论文索引](../EngineeringMethods/Papers/README.md)有 7 项可离线阅读的全文和其他条目。
- [公开数据集](../EngineeringMethods/Datasets/README.md)覆盖设备故障、建筑能耗、交通及水处理。按题目的适用性选择，确认单位和样本性质。
- [工程故障速查](UnityTroubleshooting.md)、[任务开始和交接](OnsiteLaunch.md)、[资源及来源登记](../EngineeringMethods/04_现场记录模板.md)。
