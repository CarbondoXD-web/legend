# 往届赛项公开资料与决赛备赛方向

检索日期 2026-12-18。华中科技大学的往届公开报道确认了工程场景数字化赛项及整体校赛组织形式，本次未检索到学校公开发布的完整历年决赛抽签题目。以下备赛方向根据官方历年赛项范围及院校公开参赛案例推导，实际命题以明天现场发布为准。

## 可核实的公开资料

| 年份 | 资料 | 对备赛的影响 |
| --- | --- | --- |
| 2025 届 | 华中科技大学工程实践创新中心发布校赛报道，列出工程场景数字化，并介绍相关工业物流、避障、物料识别及救援等工程实践方向。[华中大校赛报道](https://etc.hust.edu.cn/info/1029/2767.htm) | 工业设施、运输、识别、机械操作和交互模块可作为通用储备。报道中的物流和救援本身属于其他赛项，不能视为工程场景数字化的往届抽题。 |
| 2023 届 | 国赛虚拟仿真赛道命题与运行文件将工程场景内容覆盖工程科普、物流和制造仿真、加工装配，以及节能环保等方向。[中国海洋大学教务处公布的正式文件，第15–16页](https://jwc.ouc.edu.cn/_upload/article/files/32/1e/34203e734544ab1414735c05f210/5c6c19c2-abf0-4c49-b79e-a6aeedd99fc2.pdf#page=15) | 资源库需同时准备生产设备、结构件、仓储运输、能源和环保素材。 |
| 2023 年国赛 | 武汉科技大学的两项参赛项目分别围绕 5G 通信及节能环保，公开报道还确认现场决赛重新抽取设计主题，限时开发。[武汉科技大学工程训练中心](https://www.wust.edu.cn/info/1521/410792.htm) | 准备通信设施、能源监测、电力和环保系统的独立资产，避免只准备初赛生产线。公开的项目主题为参赛作品题材。 |
| 2025 年湖北省赛 | 武汉东湖学院公开参赛实例涉及城市数字化、交通能源环境数据整合，以及工业生产优化、故障预警与调度。[武汉东湖学院新闻](https://www.wdu.edu.cn/gljg/cmxy/xyxw/202503/t4753752.shtml) | 准备城市道路、车辆、控制室、管网及可呈现状态或数据变化的设备。 |
| 2027 届公开命题文件 | 工程场景数字化关注数字化手段在真实工程系统中的价值，并以系统成本、效率、能源等性能指标评估改进。[南京航空航天大学教务处公开附件](https://aao.nuaa.edu.cn/_upload/article/files/64/62/86948fab4c828f3757ec5f2119a4/47f0a5a0-a8fa-48e9-ac59-d59262bdeef7.pdf#page=16)、[评分附件](https://aao.nuaa.edu.cn/_upload/article/files/64/62/86948fab4c828f3757ec5f2119a4/ea37c35d-1730-44a5-94a5-b66d1329a148.pdf#page=35) | 建议以工程指标和实际交互组织展示。明天华中大校赛仍以队员收到的正式赛项规则及现场任务为准。 |

## 现场根据题目快速找资源

下表为备赛方向和可选择的文件，供队员在现场确定布局、数据、交互及仿真方式。

| 方向 | 优先模型文件或目录 | 可考虑的工程指标 |
| --- | --- | --- |
| 制造生产线、加工装配和智能物流 | [Kenney Factory](Kenney/Kenney-factory-kit/)、[KernelCAD FBX](KernelCAD/FBX/) 的 belt-conveyor、roller-conveyor-line、pallet-rack-bay、weigh-hopper、machine-guard-enclosure；[Tevy](Tevy/) robot-arm、forklift、conveyor-roller-straight/curve、conveyor-belt-transfer | 每小时产量、节拍、运输时长、设备利用率、在制品 |
| 过程工业、设备运维、管路巡检 | [KernelCAD FBX](KernelCAD/FBX/) centrifugal-pump、valve-manifold-station、inline-flow-meter、vertical-storage-tank、plate-heat-exchanger、air-compressor、industrial-boiler、centrifugal-chiller | 流量、温度、液位、设备状态、故障响应时间 |
| 能源、电力与低碳环保 | [Kenney Industrial](Kenney/Kenney-city-kit-industrial/) solar-panel、windmill；[Tevy](Tevy/) wind-turbine、solar-farm-block、substation、overhead-power-line-span、street-recycling-bin、pump-water-filter；[KernelCAD](KernelCAD/) industrial-transformer、baghouse-dust-collector、evaporative-cooling-tower | 能耗、产能、资源利用、异常告警、环境指标 |
| 工程施工、吊装与安全培训 | [Tevy](Tevy/) excavator、tower-crane、mobile-crane、fire-engine、fire-hydrant、fire-extinguisher、first-aid-kit、quad-rotor-recon-drone；[KernelCAD](KernelCAD/) bridge-crane、gantry-crane、scissor-lift-table | 吊装作业时长、负载、工作半径、路径冲突、巡检时间 |
| 城市交通、物流枢纽与港口 | [道路](Kenney/Kenney-city-kit-roads/)、[车辆](Kenney/Kenney-car-kit/)、[水运](Kenney/Kenney-watercraft-kit/)；[Tevy](Tevy/) harbour-crane、reach-stacker、rail-tank-wagon；工业建筑的 shipping-container | 等待时间、周转效率、运输量、拥堵程度 |
| 通信、物联网及数字监控 | [Tevy](Tevy/) radio-mast-camp、wifi-router、control-room；[KernelCAD FBX](KernelCAD/FBX/) plc-control-rack、electrical-control-cabinet、variable-frequency-drive-cabinet | 通信状态、监控事件、告警响应、数据可用性 |

资源供现场建模和交互选择。设备外观、CAD 参数、模型可动节点和业务状态需依据现场工程任务确定，保留实际场景搭建、脚本挂载、测试及出处记录。赛前可熟悉独立模型和导入工具，比赛功能由队员根据实际任务自行实现。
