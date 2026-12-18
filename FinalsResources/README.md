# EPIC 华中科技大学工程场景数字化决赛资源包

2026-12-19 决赛备赛资料 · 来源版本 2026-12-18。

本仓库汇总初赛已有资源、独立脚本与第三方开源资料。现场根据抽签题目由队员自行选择模型、导入 Unity、设置组件与动画、搭建业务流程并调试构建。

## 现场协作计划

[决赛执行总纲（合并版）与四人岗位](CompetitionPlan/README.md) · [Agent 通用指令](../AGENTS.md)。先核对赛题和工作范围，再按阶段节点、交接及验收要求执行。

[开局与 Agent 交接](CompetitionPlan/OnsiteLaunch.md) · [模型选择计划](CompetitionPlan/ModelSelection.md) · [具体资源定位](CompetitionPlan/ResourceQuickFind.md) · [Unity 故障速查](CompetitionPlan/UnityTroubleshooting.md)。

## 下载

- 图形界面：在 GitHub 仓库点 **Code → Download ZIP**，解压后直接浏览资源。首次下载前可检查磁盘空间。
- 命令行：`git clone https://github.com/CarbondoXD-web/legend.git`。
- 本仓库的模型、贴图、文档和视频存实际文件实体。独立原文件均小于 GitHub 普通文件大小上限，下载资源无需 Git LFS。
- Unity 推荐使用初赛已验证的 **6000.6.0f1**。决赛新工程由团队根据现场任务自行创建。选择要用的 Assets 文件及同名 .meta，保持原目录结构及 GUID。

## 往届赛项方向与新增工业资源

[工业与通用工程素材扩展包](IndustrialResources/README.md) · [往届公开资料及方向对应表](IndustrialResources/PastContest.md) · [新增素材逐文件出处](IndustrialResources/AssetSources.csv)

扩展包含工厂、工业建筑、机器、泵阀、能源、电网、施工、安全、通信及道路物流等共 431 个原始模型文件，另有 31 个已复核的原生 FBX 转换、11 个 STEP、工业贴图和 Unity 导入工具。

## 工程分析与论文准备

[陌生赛题工程分析速查](EngineeringMethods/README.md) · [论文索引](EngineeringMethods/Papers/README.md) · [公开数据](EngineeringMethods/Datasets/README.md)

七类工程场景分析卡、工程指标与模型公式、对照实验及答辩模板、10 项文献参考（7 份可离线原文）与 5 套公开数据。抽题后按对象和任务选择适用方法。

## UI 美术与交互界面素材

[A+C 原始 UI 资源和 Unity 导入指南](UITemplates/README.md) · [本机验证](UITemplates/Validation.md)。A 为完整 UI Toolkit 控件设计系统，C 为已配置 Sprite 导入的 Kenney Sci-Fi 视觉素材。

## 需要什么，去哪里找

| 现场工作 | 资源位置 | 先看 |
| --- | --- | --- |
| 人物与手部动作 | [OnlineResources](OnlineResources/) | Kenney 工人、CC0 Humanoid 动作包、Tevy 工人 |
| 人物控制和拾取 | [Preparation](Preparation/) / [Interaction Objects](OnlineResources/Interaction-Objects-reference/) / [OpenKCC](OnlineResources/OpenKCC-reference/) | 原版示例、相机算法、拾取测试报告 |
| 工业设备与模型 | [初赛模型](PreliminaryReference/Assets/Models/) | 21 个独立 FBX；机床、机器人、输送轨道、堆垛和库架、托盘工件 |
| 工厂材质、灯光、地面及墙面 | [Materials](PreliminaryReference/Assets/Materials/) / [Resources](PreliminaryReference/Assets/Resources/) / [Settings](PreliminaryReference/Assets/Settings/) | 材质、CC0 贴图、着色器、渲染及机械臂姿态参考 |
| 第一人称、全景、设备交互 | [Scripts](PreliminaryReference/Assets/Scripts/) | FirstPersonWalker、FactoryLayoutView、FactoryPlayerInteraction、FactoryCarryInteraction |
| 轨道、机械臂、机床、自动小车 | [Scripts](PreliminaryReference/Assets/Scripts/) | RobotRailController、RobotGrabController、MachineOperationController、FactoryAgv、FactoryLoadingHoist |
| 原料与托盘、库存、交接、成品 | [Factory](PreliminaryReference/Assets/Scripts/Factory/) | FactoryCarryable、FactoryItemSocket、FactoryPalletTransfer、FactoryWarehouseTransfer |
| UI 与控制电脑 | [Factory](PreliminaryReference/Assets/Scripts/Factory/) | FactoryGUI、DirectFactoryControls、FactoryOrderPanel、FactoryMachinePanel |
| 订单与调度算法，模拟和验收 | [Tools/Scheduling](PreliminaryReference/Tools/Scheduling/) / [Factory](PreliminaryReference/Assets/Scripts/Factory/) | seevo.py、FactorySchedule、FactoryDispatch、FactorySimulationKernel |
| 设备历史组合配置 | [Prefabs](PreliminaryReference/Assets/Prefabs/) / [Editor](PreliminaryReference/Assets/Editor/) | 初赛既有预制体配置及模型验收、碰撞检查方法，用于阅读和现场复建 |
| 答辩、操作演示及测试资料 | [Documentation](PreliminaryReference/Documentation/) / [docs](PreliminaryReference/docs/) | 操作与设计说明、团队交接、运行复算、视频和验证记录 |

初赛资源整体保留原相对路径，对应精确版本 `031da4694f1eae64bb41b66fb1733c5375b8f368`。原项目入口和团队历史记录见 [初赛仓库](https://github.com/epic699/epic/tree/031da4694f1eae64bb41b66fb1733c5375b8f368)。

## 最快的人物路线

1. [阅读人物交互备赛指南](Preparation/README_决赛准备.md)。
2. 在独立练习工程导入 Interaction Objects 原版 package.json 和 Demo Scene，可验证拾取与放置。该示例 Unity 6.6 Play、选中、拾取、持物、释放已验证。
3. 人形骨骼动作可以参考 [Unity 拾取动态预览](Preparation/humanoid-pickup-unity-preview.gif)。已实测验证工人 32 段动画、两套 Humanoid Avatar 和 5 段人形动作。
4. 使用初赛控制逻辑时，先理解 FirstPersonWalker 和原业务交互，再按比赛题目创建组件、设置手部握点和视角切换。

## 决赛现场复用顺序

- 先读题目与评分要求，分配模型、交互、业务流程、验收与答辩任务。
- 选定必须工作的设备，导入独立 FBX、贴图、素材以及必要的 .meta。
- 根据任务搭建场景，设置关节/碰撞/运动轨迹、组件及独立脚本。
- 利用初赛交互、调度、动画和仿真代码了解已有做法，根据新场景由队员连接和配置，测试输入、真实落位及状态变化。
- 在演示前做一遍完整流程，保留实际运行记录和资源出处表。

比赛规则允许独立资源与脚本及 AI 辅助开发。完整工程、场景、预制体组装和现场功能实现由队员本人按比赛题目完成。初赛的历史配置和开源原版示例是备赛学习参考，新的竞赛工程需要队员自行搭建。实际使用时按照资源原始许可及比赛要求填写素材来源。

## 文件出处

- [素材来源总表与授权说明](ResourceSources.md)
- [初赛每个文件的来源、版本、校验值](PreliminarySources.csv)
- [网络来源每个文件的来源、许可、校验值](OnlineSources.csv)
- [初赛原始素材来源清单](PreliminaryReference/Documentation/Preliminary/素材来源与使用说明.txt)
- [初赛第三方贴图说明](PreliminaryReference/Documentation/ThirdPartyAssets.md)
