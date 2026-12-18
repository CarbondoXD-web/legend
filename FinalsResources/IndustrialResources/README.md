# 工业与通用工程素材扩展包

2026-12-18。根据工程场景数字化公开历年命题范围、院校参赛案例和本届校赛要求补充独立资源。

[往届公开资料及方向对应表](PastContest.md) · [逐文件来源和许可](AssetSources.csv) · [Unity 导入工具说明](ImportTools/README.md)

## 快速选用

| 目录 | 内容 | 格式与数量 |
| --- | --- | --- |
| [Kenney](Kenney/) | 工业机器、输送机、管道、开关、货箱、catwalk、工厂建筑、能源设施、道路、车辆及船舶 | 5 套 CC0，371 个原始 FBX，配套共享贴图与原包预览 |
| [KernelCAD](KernelCAD/) | 管泵阀流量计、换热器、空气压缩、环保设备、配电柜、PLC、吊装、货架、称量及输送设备 | 31 个 CC0 原始 GLB，11 个 STEP，31 个由 Unity 转换并复核的 FBX |
| [Tevy](Tevy/) | 中等细节叉车、机器人、输送设备、起重机、厂房和控制室，施工车辆、能源、电力、通信、安全及港口设施 | 29 个 CC0 GLB，包含官方 LOD 和可动节点记录 |
| [Poly Haven](PolyHaven/) | 防滑钢板、镀锌钢、工业地面及道路材料，车间和工厂外部光照 | 4 套 1K PBR 材质及 2 个 1K HDRI，共 20 个原始贴图/光照文件 |
| [ImportTools](ImportTools/) | Unity glTFast 与 KTX 官方离线包、meshopt 下载地址，已验证组合 | Apache-2.0 软件包与官方许可记录 |
| [Validation](Validation/) | Unity 6.6 实际模型导入与 FBX 转换验收、设备预览 | 65 个样本/GLB 导入、31 个转换 FBX 复核记录 |

所有新增设备模型以独立文件提供。共 431 个原始三维模型文件（371 FBX + 60 GLB），另外有 31 个 FBX 转换版及 11 个 STEP CAD 文件。

## 优先看模型

- [机械臂工作单元实际 Unity 预览](Validation/robot-arm-v1-lod1-unity-preview.png)、[叉车](Validation/forklift-v1-lod1-unity-preview.png)、[离心泵](Validation/centrifugal-pump-unity-preview.png)。
- Kenney Factory Kit 的 `Models/FBX format` 含输送机、机器人、料斗、仪表、玻璃管、结构和警示用品。
- KernelCAD 的 [FBX](KernelCAD/FBX/) 可直接导入 Unity。部分设备提供源 STEP 供队员使用 CAD 工具检查和修改。
- Tevy 的 [SOURCE_INDEX.json](Tevy/SOURCE_INDEX.json) 记录每件设备的官方版本、尺寸、三角面、运动节点和下载链接。例：机器人含 axis_1–axis_6、夹爪和门，叉车含桅杆、货叉及车轮，滚筒输送机含独立滚轴，风机包含转子和叶片。
- 每个 Kenney 包同目录 `Overview.html` 与 `Previews` 为原作者素材图册，选择模型后导入 FBX 和同级 `Textures`。建模时保留比例、层级和对应共享材质。

## Unity 导入和验证

1. FBX 可通过导入 Assets 文件夹直接使用。Kenney 包的共享色表位于 FBX format/Textures。先创建材质并关联色表，选择适合自己渲染管线的 Shader。
2. KernelCAD 的 FBX 是由已验证的 GLB 转换得到的独立模型，含基本材质颜色，原 GLB/STEP 同时保留。31 个 FBX 已经重新导入 Unity，网格数与相应原始 GLB 一致，尺寸相对偏差低于 2%。
3. GLB 使用 [导入工具安装说明](ImportTools/README.md)。本机 Unity 6000.6.0f1 导入全部 60 个原始 GLB 和每套 Kenney 1 个 FBX 样本，65/65 具有可渲染网格。GLB 压缩格式兼容性及命名层级已检查。Tevy 原 GLB 的 215 个标记可动节点均存在，Unity 导入后 214 个节点名直接对应，四旋翼无人机的原 quad_drone 根节点被重命名为模型文件名，操作时依据实际层级选择。
4. 模型文件中的可动节点为后续建模组件参考，运动约束、刚体、碰撞体、传感条件和工艺参数由队员在现场根据题目独立设置并验收。
5. Poly Haven 材质可导入 URP Lit。Diffuse 作为 Base Map，nor_gl 设为 Normal Map，Roughness 用于光滑度（需反相处理），Metal/AO 按材质需要设置。HDRI 可用于 Skybox/Panorama 和反射环境。尺寸和光照按题目自行调整。

## 来源

- Kenney、kernelCAD、tevy.dev 与 Poly Haven 原模型和纹理均注明 CC0 1.0，原出处及校验值已记在 [AssetSources.csv](AssetSources.csv)，每个来源目录保留原许可文件或索引。第三方资源如实登记。
- Unity 导入工具是软件依赖，按各原始软件许可使用，与模型资源的 CC0 许可区分。
- 本机 FBX 转换为格式适配，原模型作者仍为 kernelCAD；Unity 预览以及验证报告仅用于备赛。
- 《华中科技大学校赛工程场景数字化赛项比赛规则》允许独立素材与脚本资源，队员现场依据赛题完成工程组装、配置、交互实现和调试。第三方及 AI 辅助素材按实际情况记录，原创工作以团队实际完成的过程为准。
