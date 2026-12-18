# 素材来源和使用记录

记录日期 2026-12-18。初赛资料来自团队已存在的 GitHub 仓库，文件保持原目录和原内容，含原始 Unity .meta。详细逐文件记录在 [PreliminarySources.csv](PreliminarySources.csv) 与 [OnlineSources.csv](OnlineSources.csv)（SHA-256 为各文件实体校验值）。未公开声明许可的初赛文件按团队原有资料管理，无新许可声明。

## 初赛模型来源（依据初赛团队原始素材清单）

| 素材 | 源文件或出处 | 原始来源与许可核查 |
| --- | --- | --- |
| 托盘、推车、工件 | 托盘夹具.fbx、roller transfer car.fbx、raw.fbx、complete.fbx | 团队清单记录为队员自制；独立夹具部件原始出处仍待核实 |
| ABB 机械臂 | ABB IRB Robotic Arm.fbx | [ABB IRB 1200 产品资料](https://new.abb.com/products/robotics/zh/robots/articulated-robots/irb-1200)，原模型授权待核查 |
| Haas CNC | Haas Mill.fbx、Haas Mill Latest.fbx | [Haas 官方 CM-1 三维资源](https://www.haascnc.com/content/dam/haascnc/pdp_feed/3d/cm-1_solid_models_10_2022.zip)，原始模型授权待核查 |
| 龙门架及轨道 | track.fbx 等既有部件 | [爱给网 KBK 导轨](https://www.aigei.com/item/kbk_dao_gui_x.html)，原始资源和具体文件对应关系待核查 |
| 围网 | 围网.fbx、Purse seine.fbx 与合并网格 | [爱给网立体仓库配套围网](https://www.aigei.com/item/li_ti_cang_ku.html)，原模型授权待核查 |
| 堆垛机 | stacker new.fbx | [GrabCAD 原始资源包](https://grabcad.com/cads/files/0d2cb5822c110d076acc81fe5e3d6266/original.zip)，原模型授权待核查 |
| 输送机 | belt conveyors.fbx | 爱给网 Roller Conveyors，初赛记录装配文件 21-2-AG4.SLDASM；原始文件及授权对应待核查 |
| 电脑参考模型 | 初赛历史电脑参考 | Sketchfab personal-computer，模型标识 aa398650fe6e4baa8771c71266d842f4，具体作者/许可待核查 |
| 操作台 | 初赛历史参考 | 初赛记录为 Kimi 辅助生成的「车间龙门架与操作台.fbx」中的操作台部分 |
| 货架、控制柜、操作箱和夹爪 | storage rack、control cabinet、control panel、Fixture 等 | 初赛候选源 ASRS_ASSEMBLY.SLDASM、Assem cabinets.SLDASM、DDPMJ-03-00控制箱组件.SLDASM、Assem2.SLDASM，具体对应、作者与原授权待核查 |
| 工厂贴图 | ConcreteFloor02.jpg、FactoryWall.jpg | Rob Tuytel / Poly Haven [Concrete Floor 02](https://polyhaven.com/a/concrete_floor_02)、[Factory Wall](https://polyhaven.com/a/factory_wall)，[CC0 1.0 许可说明](https://polyhaven.com/license) |
| 加工机床音效 | FactoryMachining.wav | 初赛模型布局说明为本地合成主轴谐波与切削噪声 |
| 其余材质、脚本、网格、预制体及 UI | 初赛原有文件、团队开发记录 | 原始工程来源 [精确提交](https://github.com/epic699/epic/tree/031da4694f1eae64bb41b66fb1733c5375b8f368)，AI 辅助开发历史见初赛记录，外部依赖和未列明素材需核查 |

初赛源文件中的来源与授权是不同信息。外部模型及其衍生配置保留团队原有码放和来源记录；未核实的作者、授权、原创属性不作为自主原创素材依据。实际应用及进一步分发按原素材授权。

原清单：[素材来源与使用说明](PreliminaryReference/Documentation/Preliminary/素材来源与使用说明.txt)。原贴图记录：[ThirdPartyAssets.md](PreliminaryReference/Documentation/ThirdPartyAssets.md)。

## 网络资源与代码

| 资源/版本 | 作者 | 来源 | 许可与保留文件 |
| --- | --- | --- | --- |
| Mini Characters 2.0 | Kenney | [官网](https://kenney.nl/assets/mini-characters) | CC0 1.0 [License.txt](OnlineResources/Kenney-MiniCharacters/License.txt) |
| Animated Characters Survivors | Kenney | [官网](https://kenney.nl/assets/animated-characters-survivors) | CC0 1.0 [License.txt](OnlineResources/Kenney-AnimatedSurvivors/License.txt) |
| 35 Humanoid 动作 v1.0 | Quaternius；KinemIQ 重定向整理 | [原始发行版](https://github.com/Kinemiq/free-game-animations/releases/tag/v1.0) | CC0 1.0 [README.txt](OnlineResources/CC0-HumanoidAnimations/README.txt) |
| Road Worker v1 | tevy.dev | [模型页](https://tevy.dev/models/road-worker) | CC0 1.0 [SOURCE.txt](OnlineResources/Tevy-RoadWorker/SOURCE.txt) |
| OpenKCC 1.5.0 | Nick Maltbie | [固定提交](https://github.com/nicholas-maltbie/OpenKCC/tree/b7dfd21dbb7da98fa4d7df359a5f98fb9a055de0) | MIT [LICENSE.md](OnlineResources/OpenKCC-reference/LICENSE.md)，保留原示例来源与 Shader 单独许可；内嵌示例模型、动画和贴图原始授权未逐项核验 |
| Interaction Objects 1.0.2 | Egor Shesterikov / SST Systems | [固定提交](https://github.com/SST-Systems/Interaction-Objects/tree/efb3855cb817e64fd093f423d5525cd9b1159042) | MIT [LICENSE.md](OnlineResources/Interaction-Objects-reference/LICENSE.md) |
| Basic Character Controller | pheonise | [固定提交](https://github.com/pheonise/Basic-Character-Controller/tree/69163136226204bf62801ff8161ff5cb0e020f7b) | MIT [LICENSE](OnlineResources/BasicCharacterController-original/LICENSE)，Unity 2019 原版参考；内嵌媒体授权按各素材核对 |

CC0 许可全文链接 [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/)。
OpenKCC 原 .gitattributes 以 .gitattributes.upstream 文件名保存，避免本资源仓库将原文件转成 Git LFS 指针。第三方原源码及许可证保留，未额外授权。

## 研究参考及 AI 辅助记录

- Huang 等，*Leveraging large language models for efficient scheduling in Human–Robot collaborative flexible manufacturing systems*，npj Advanced Manufacturing，2025，2，47。[论文 DOI](https://doi.org/10.1038/s44334-025-00061-w)。
- 初赛代码、原场景模型配置、资料整理等的具体贡献与 AI 辅助历史按团队原记录声明。
- [Preparation/ReferenceScripts](Preparation/ReferenceScripts/) 的 CameraClearanceMath.cs 和 HandPoseMath.cs 为 AI 辅助生成的独立参考脚本，2026-12-18，本机 Unity 6.6 编译通过，需要学生自行接入验证。
- [Preparation](Preparation/) 的 Unity 预览、动画 GIF 和导入/交互测试报告由实际本机 Unity 验证生成，模型及动画来源依对应资源项。
- 大赛规则由队员提供的《华中科技大学校赛工程场景数字化赛项比赛规则》为准。自主建模认定按实际人员制作过程和赛项要求，避免把第三方素材、AI 辅助生成素材误填为独立原创。

## 现场建议填写格式

实际使用素材时，按赛方规定记下：资源文件、实际用途、作者/团队、原始 URL、许可、修改内容、队员本人完成的工作、AI 辅助范围。逐文件表可用于快速复制来源与链接。


## 2026-12-18 工业素材扩展

新增 Kenney 五套 CC0 模型、kernelCAD 31 个工业设备模型及部分 STEP、Tevy 29 个模型、Poly Haven 工业纹理和 HDRI，逐文件作者、许可、原链接、哈希见 [IndustrialResources/AssetSources.csv](IndustrialResources/AssetSources.csv)。Unity 格式转换记录、软件依赖许可及历届公开赛项出处分别见 [新增资源总览](IndustrialResources/README.md)、[往届资料](IndustrialResources/PastContest.md)。

## 2026-12-18 工程方法与知识储备

新增工程分析资料由 AI 辅助整理，原论文 PDF、开放数据均保持原文件；逐文件来源、作者、DOI、许可与 SHA-256 见 [EngineeringMethods/SourceIndex.csv](EngineeringMethods/SourceIndex.csv)，详细引文和限制见 [论文索引](EngineeringMethods/Papers/README.md) 与 [数据说明](EngineeringMethods/Datasets/README.md)。初赛论文以 CC BY-NC-ND 4.0 原样用于竞赛学习，其他开放论文及数据按各自许可署名。

## UI 模板与素材（2026-12-18）

[UI 模板源文件及授权](UITemplates/README.md#来源版本与授权)。Sinan Ata UI Toolkit Design System v1.6.1（MIT），Noto 字体（SIL OFL 1.1），Codigrate 示例主题（MIT），Kenney UI Pack – Sci-Fi 2.0（CC0）。原始许可保留，新增的 Unity Sprite .meta 为本机导入配置。
