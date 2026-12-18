# EPIC 决赛人物交互备赛资料

2026-12-18 · Unity 6000.6.0f1

本仓库中所有网络素材位于 [../OnlineResources](../OnlineResources/)，初赛脚本与模型位于 [../PreliminaryReference](../PreliminaryReference/)，下述素材相对路径以对应目录为起点。

## 1. 今晚优先测试的内容

- 人物采用 Kenney Mini Characters 2.0 的 character-worker，工人服、安全帽、行走、拾取、持物、单手操作动画统一，比赛时可以根据现场题目选用。
- 移动和相机优先沿用队伍已有的 EPIC FirstPersonWalker。需要新项目时，先搭建 CharacterController 与相机，再参考开源 OpenKCC，避免现场临时安装过多依赖。
- 普通物理拾取可单独练习 Interaction Objects 官方示例。包含鼠标瞄准、高亮、E 拾起/放下、鼠标左键释放投掷、质量影响及墙体阻隔。工厂生产流程的真实状态仍由队伍自己的交互逻辑管理。
- 需要肘腕弯曲和精确抓取时，优先选择 Kenney-AnimatedSurvivors 的完整骨架或 CC0-HumanoidAnimations 中的 66 骨骼人形模型；用原生 Animator IK 或 Animation Rigging。先确保手确实碰到目标，再加视觉特效。

## 2. 素材和开源代码

| 文件夹 | 用途 | 来源 / 许可 |
| --- | --- | --- |
| Kenney-MiniCharacters | 工人模型，40 个角色模型可选，内置动画 | https://kenney.nl/assets/mini-characters · CC0 |
| Kenney-AnimatedSurvivors | 有更细关节的备用模型，idle / jump / run 动作，人物贴图可替换 | https://kenney.nl/assets/animated-characters-survivors · CC0 |
| Tevy-RoadWorker | 更接近实际工厂工装、安全帽和反光背心，含手腕手指骨骼；GLB | https://tevy.dev/models/road-worker · CC0 |
| CC0-HumanoidAnimations | 66 骨骼人形骨架及 35 段 FBX 动作（交互、桌面拾取、负载行走） | https://github.com/Kinemiq/free-game-animations/releases/tag/v1.0 · Quaternius / KinemIQ · CC0 |
| OpenKCC-reference | OpenKCC 1.5.0，第一/第三人称相机、碰撞、移动算法参考 | https://github.com/nicholas-maltbie/OpenKCC · MIT |
| Interaction-Objects-reference | Interaction Objects 1.0.2，触发高亮、物理持物、开源演示场景 | https://github.com/SST-Systems/Interaction-Objects · MIT |
| BasicCharacterController-original | 原作者 2019 Unity 工程，门把手等操作参考，旧编辑器及旧包依赖，备用 | https://github.com/pheonise/Basic-Character-Controller · MIT |

每个第三方源码/素材文件夹保留原始许可证。决赛中按实际使用资源逐项记录出处与许可。Kenney 的模型是第三方素材，不能填为队伍自主建模。不要在工厂工程同时安装两套控制器或两套持物逻辑。

## 3. 先练习开源原版物体交互

1. 队员自行新建空白 3D 项目（Unity 6），采用 Built-in 或 URP。
2. Package Manager → + → Install package from disk，选择 Interaction-Objects-reference/package.json。
3. 选择该 Package → Samples → Import Demo Scene，打开导入后的 SampleScene.unity。
4. 点 Play。WASD 行走，鼠标环视，E 拾起/放下，Esc 解除鼠标锁定。原版左键是投掷，实际工程可绑定为合适的现场操作。
5. 用不同质量但尺寸相近的物体检查跟随差异，用墙验证遮挡自动释放。若示例没有识别输入系统，使用 Project Settings → Player → Active Input Handling → Input Manager (Old)，编辑器提示时重启。
6. OpenKCC 官方在线演示（需要网络） https://nickmaltbie.com/OpenKCC/ 。源码包的相机算法位于 OpenKCC/CameraControls，依赖多个第三方包，直接移植需要先完成 Package Manager 配置。

## 4. Kenney 工人模型与动作的手动导入演练

1. Assets 下建 Characters/Worker 目录，将 Kenney-MiniCharacters/Models/FBX format/character-worker.fbx 和同级 Textures/colormap.png 导入。
2. 选中 FBX，在 Import Settings → Rig，选择 Generic 并 Apply。工人的骨骼项目仅有头、躯干、左右臂、左右腿与根骨骼，没有独立肘腕。适合风格化拾取/操作动画。
3. Animation 页检查 idle、walk、sprint、pick-up、holding-right、holding-both、interact-right 等动画。测试模型在材质面板绑定 colormap.png 作为 Base Map（URP）或 Albedo（Built-in），检查 FBX 正面朝向及约 1.7 m 人物高度。
4. 创建 Animator Controller，参数 MoveSpeed(float)、Holding(bool)、Interact(trigger)。Idle/Walk/Sprint 建 1D Blend Tree，先用实测地面速度校准阈值；关掉 Apply Root Motion，保持 CharacterController 负责位置。拾取和操作动画 Exit Time 合理过渡，持物动作与真实 IsHolding 联动。动作实际触及物体的帧才表现抓取完成。
5. 第一人称可手动设置独立前臂/手部渲染，使用 Camera 下的 ArmsRoot，自己的手层仅由第一人称摄像机渲染；第三人称显示完整身体。将真实握点设置在物体表面，根据尺寸调整双手持物距离。预先检查手臂遮住准星、视角俯仰时穿过胸口，以及手与物体之间的空隙。
6. 带肘关节的角色使用 Humanoid Avatar 时，先在 Rig → Configure 验证 Avatar 必需骨骼映射，再在 Animator Layer 启用 IK Pass；Animator.SetIKPosition/SetIKRotation 要在 OnAnimatorIK 调用。手部目标是场景中已组装好的握点 Transform，先用 0→1 的渐变 IK 权重，手臂拉伸超长时必须限制到真人伸手范围。Unity 文档 https://docs.unity3d.com/6000.0/Documentation/Manual/InverseKinematics.html 。

### 肘腕与手指动作备用路线

- Kenney-AnimatedSurvivors/Model/characterMedium.fbx 经 FBX 结构检查有 58 个骨骼节点，其中包括左右肘、左右腕、食指和拇指。选一张正常人物贴图，导入 Rig → Humanoid 后确认 Avatar 为有效。
- CC0-HumanoidAnimations/KinemIQ_Mannequin.fbx 是动作源骨架。将其设置 Humanoid，再在相同骨架的 FBX 动作中选择 Rig → Humanoid → Copy From Other Avatar 并指定 Mannequin Avatar。使用 Action_interact、Action_pick_up_from_a_table、Walk_carrying、Walk_forwards、Idle_relaxed。
- Kenney AnimatedSurvivors 的 idle/run/jump 动作 FBX 在 Unity 6.6 实测需要 Rig = Humanoid、Avatar Definition = Create From This Model，因为其根节点与角色模型不同；仅 KinemIQ 统一骨架动画成功使用 Copy From Other Avatar。两套不同 Humanoid 骨架之间通过 Animator 重定向动作。不要将不同骨架的 Avatar 强行指定为对方的 Copy From Other Avatar；先在模型 Configure 检查有效性，再实际测试手肘及腕部。

- Tevy-RoadWorker 模型外观更接近实际工业工人，源文件中核实包含 55 个皮肤关节和 4 段动画（idle、look_around、walk、wave）。它采用 GLB 格式，本机尚未安装 glTFast，若现场选择这一款需要队员自行导入并构建 Humanoid Avatar，时间紧迫时先用已验证的 FBX。

## 5. EPIC 现有逻辑接入方案（队员根据现场题目实现）

具体代码位置（初赛项目）：

- Assets/Scripts/FirstPersonWalker.cs：已经拥有 WASD、鼠标视角、加减速、重力、跳跃和 F 全景切换。内部 firstPerson 表示正在漫游，新增第三人称时保持这个状态为 true。
- Assets/Scripts/Factory/FactoryPlayerInteraction.cs：第 66 行附近使用 walker.firstPersonCamera.ViewportPointToRay。原第一人称摄像机应继续保留在玩家头部，充当真实交互射线参考。
- Assets/Scripts/Factory/FactoryCarryInteraction.cs：IsHolding 和 HasTarget 为公开只读状态；held 是私有对象，持物、放置、库存、装夹均由原业务流程确认。
- FirstPersonWalker.SetFirstPerson 管理 MainCamera 标签及第一人称/全景启用状态。新增渲染相机时检查 Camera.main、AudioListener、URP 相机和用户界面准星。

建议交互约定：

- WASD、鼠标、E 等已有业务操作继续复用。V 在第一人称与肩后第三人称切换，F 保留全景。第三人称相机由头部朝向推算肩后位置；使用环境层 SphereCast 防止穿墙，靠近墙壁平滑收近，离开墙壁恢复。
- 第三人称准星必须与玩家真正可达的目标一致。可在显示相机中心瞄准后，由玩家眼部重新检查射线是否遮挡和距离，仍使用既有交互权限判断；不可通过镜头隔墙远程操作。
- 互动按钮点击只是请求，等待 FactoryCarryInteraction 或生产状态确认成功才驱动抓取动画；道具固定在唯一真实挂点，避免复制实体或让饰品浮空。
- 第一人称手采用独立显示层与持物握点，第三人称使用完整角色 Animator。角色视角切换时不能把正在手持的实体重新创建，不能破坏库存/装夹状态。

独立参考脚本位于 ReferenceScripts，需要队员调用、连接及检查。

## 6. 现场验收清单

- [ ] Play 后人物落地，不漂浮、不穿地；转向、停止、加速与动画协调。
- [ ] 第一/第三人称能反复切换，停留在现有场景位置；第三人称靠墙时摄像机自动缩近。
- [ ] 第一人称看到手部，操作按钮/拿放物体时有相应动作；抓取动作接触目标，持物受位置与尺寸约束。
- [ ] 隔墙、超出臂长、机器状态禁止操作时不得成功取放。
- [ ] 拿着物体切换视角仍持有同一件物体，放下后物品实际落在支持面上。
- [ ] 操作机器、电脑、完整业务流程正常，场景回归验证及最终构建由队员执行。
- [ ] 汇总外部资源出处、许可及实际使用情况。

决赛规则要求现场由队员本人完成导入、配置、整合、调试与构建，并在 08:10–12:10 的现场制作阶段按题目实施。今晚只用这些通用素材、开源原版示例和独立参考脚本练习；使用范围以现场赛题与规则为准。

## 7. 已完成的本地资源验收

Unity 6000.6.0f1 独立验证副本完成：
- character-worker：Generic Avatar 有效，成功导入 32 段动画，并实际采样了 interact-right。
- characterMedium：Humanoid Avatar 有效，原始三个动作分别使用 Create From This Model 成功导入；跨骨架采样 KinemIQ 桌面拾取动作成功，弯肘和手腕姿态见 Unity 预览图。
- KinemIQ_Mannequin：Humanoid Avatar 有效，桌面拾取、交互、负载行走、普通步行、放松待机五个 FBX 动作实际导入为 HumanMotion=True。两个独立参考 C# 数学脚本已随 Unity 编译通过。
- Interaction Objects 1.0.2 的原作者 SampleScene 在 Unity 6.6 实测进入 Play，3 个物理交互物体存在，自动验收通过了真实射线选中、拾取、持物和释放，报告见 InteractionObjects-unity-validation.txt。示例包含基本块体交互练习；角色手部显示及实际生产设备动作需要现场接入。
- FBX 导入报告和 preview.png 均来自本机 Unity 检查，对应原始第三方模型；预览只表现动画姿态，尚需队员连接实际操作逻辑。humanoid-pickup-unity-preview.gif 为在 Unity 实际采样的 16 帧桌面拾取动作循环，便于快速查看弯肘、手腕和身体姿态。

开源源码版本：
- OpenKCC 1.5.0 / b7dfd21dbb7da98fa4d7df359a5f98fb9a055de0
- Interaction Objects 1.0.2 / efb3855cb817e64fd093f423d5525cd9b1159042
- BasicCharacterController / 69163136226204bf62801ff8161ff5cb0e020f7b