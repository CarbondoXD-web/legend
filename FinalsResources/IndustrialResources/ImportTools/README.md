# Unity GLB 导入工具

本机 Unity **6000.6.0f1** 在独立验证副本采用以下三个官方 Unity Registry 软件包，全部 60 个新增 GLB 导入成功，见 [Unity 实测报告](../Validation/UnityIndustrialImportValidation.txt)。

| 软件包 | 验证版本 | 来源与用途 |
| --- | --- | --- |
| `com.unity.cloud.gltfast` | 6.22.0 | GLB/glTF 导入器，Apache-2.0，[Unity 官方项目](https://github.com/Unity-Technologies/com.unity.cloud.gltfast)、[官方包文档](https://docs.unity3d.com/Packages/com.unity.cloud.gltfast@6.22/manual/index.html) |
| `com.unity.cloud.ktx` | 3.8.0 | KTX2/Basis Universal 纹理解码，Apache-2.0，[官方包文档](https://docs.unity3d.com/Packages/com.unity.cloud.ktx@3.8/manual/index.html) |
| `com.unity.meshopt.decompress` | 0.3.0-exp.1 | meshoptimizer 解码，Unity Registry 实验版本，[官方包文档](https://docs.unity3d.com/Packages/com.unity.meshopt.decompress@0.3/manual/index.html)，适用 Unity Terms of Service |

本目录提供未经修改的原始 glTFast 和 KTX 安装 tgz，许可/第三方声明保留在压缩包及对应子目录。meshopt 通过 Unity 官方 registry 安装或从 [Unity 官方 tarball](https://download.packages.unity.com/com.unity.meshopt.decompress/-/com.unity.meshopt.decompress-0.3.0-exp.1.tgz) 获取。三个包精确下载地址与 SHA-256 见 [PACKAGE_INDEX.json](PACKAGE_INDEX.json)。

## 安装方法

1. 使用 Unity Hub 打开自己的练习或决赛新工程。
2. Window → Package Manager → + → Install package from tarball，选择本目录 `com.unity.cloud.gltfast-6.22.0.tgz`。
3. 同样安装 `com.unity.cloud.ktx-3.8.0.tgz`。
4. 通过 Package Manager 的 Install package by name，输入 `com.unity.meshopt.decompress`，指定版本 `0.3.0-exp.1`。已有官方 tgz 时也可从 tarball 安装。
5. 导入 `Tevy` 或 `KernelCAD` 的模型文件。Tevy 文件使用 EXT_meshopt_compression、KHR_mesh_quantization、KHR_texture_basisu 等压缩扩展，该组合负责解码。模型在 Inspector 显示网格与材质后，由队员自行放置并配置关节、碰撞和输入。
6. glTFast 的 Unity 包依赖包括 Burst、Collections、Mathematics 等，首次安装可能需要 Unity Registry 下载。现有 EPIC Unity 6.6 的依赖版本已可支持本次验证。现场无网络时优先使用本仓库中的原生 FBX 模型与 31 个经检验的 CAD FBX。

独立的 STEP 可使用支持 STEP 的 CAD 软件处理，Unity 中优先使用对应 FBX 或 GLB。
