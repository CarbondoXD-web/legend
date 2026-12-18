# Unity UI 模板与美术素材（A + C）

2026-12-18 · 决赛备赛资源 · 已下载原文件，来源见下表。

## 快速选型

**优先选 A 做完整的工程控制界面，优先选 C 给已有的 Canvas UI/HUD 换皮。** 两套素材均可离线使用。若现场采用旧项目里的 IMGUI（OnGUI）界面，C 的 PNG 可直接作为纹理替换，A 则需要把界面布局和事件连接迁移到 UI Toolkit。

| | A · Unity UI Toolkit Design System | C · Kenney UI Pack – Sci-Fi |
| --- | --- | --- |
| 美术风格 | 深色/浅色现代工业软件风，可调整统一主题色 | 有金属边框、进度条、按钮、准星的线框科技风 |
| 完整性 | **高**：作者记录 42 类控件、17 份 USS、121 个 SVG 图标、8 个等级图形，C# 行为、主题工具、原版展示工程 | **素材丰富**：130 种原始界面元素（官网计数），实际 740 张 PNG（五种颜色及 Extra，1×/2×）、370 个 SVG、2 款英文字体 |
| 可用控件 | 按钮、输入框、下拉、标签页、滑块、进度环、弹窗、提示、导航、复选框等 | 按钮、条形仪表、分段进度条、准星、面板等图片；交互由 Unity 控件和自身脚本负责 |
| 导入方式 | UI Toolkit 的 UXML/USS、UIDocument；6000.5+ 可使用 PanelRenderer | uGUI 的 Image/Button、UI Toolkit 背景图、OnGUI 纹理；PNG 已附 Sprite 导入设置 |
| 复用时间 | 新建 UI Toolkit 界面最快，现有 IMGUI/uGUI 业务要重新绑定 | 现有 Canvas 换皮最快；从空工程搭整套菜单仍需要布局和事件 |
| 本机验证 | Unity 6000.6.0f1 编译，加载 17 份 USS、121 个 SVG（VectorImage）、深浅两种主题及创建 Button 通过 | 同版 Unity 导入 740 张 PNG 并批量转为 Sprite 全部通过；两款字体加载通过 |

## A · 完整 UI Toolkit 设计系统（推荐）

- [作者原版效果截图](A-Unity-Design-System/docs/screenshots/showcase.png)
- [原版动态预览 GIF](A-Unity-Design-System/docs/screenshots/design_system_showcase.gif)
- [线上交互演示](https://sinanata.github.io/unity-ui-toolkit-design-system/)
- [本地原版项目](A-Unity-Design-System/) 与 [组件详细说明](A-Unity-Design-System/docs/COMPONENTS.md)

### 导入已有 Unity 工程

1. 从 [Assets/DesignSystem](A-Unity-Design-System/Assets/DesignSystem/) 复制整个文件夹及旁边的 DesignSystem.meta 到现场工程的 Assets。保留所有内部 .meta。也可在 Package Manager 里从该文件夹的 package.json 添加本地包；二选一。
2. 创建 UI Document，配置 Panel Settings，并新建 UXML；挂载原版 DesignSystem.uss。若用 Assets 复制方式，UXML 使用下方原版资源路径。
3. 根 VisualElement 使用 ds-root；按钮使用 ds-btn、ds-btn--primary 等原版样式类。在 UI Builder 调整布局，在 C# 中绑定交互与设备状态。
4. 主题选择与控件类见原作者 README。中文用项目的中文动态字体或明确添加中文 fallback；可用原版字体工具配置，现场应检查中文字符和边缘裁切。

    <ui:UXML xmlns:ui="UnityEngine.UIElements">
        <Style src="project://database/Assets/DesignSystem/Resources/UI/Styles/DesignSystem/DesignSystem.uss" />
        <ui:VisualElement class="ds-root">
            <ui:Button text="启动" class="ds-btn ds-btn--primary" />
        </ui:VisualElement>
    </ui:UXML>

完整的上游展示工程含 Assets、Packages、ProjectSettings 和原文档，入口 Assets/Showcase/Showcase.unity，原作者版本是 Unity 6000.6.7f1。本地原始核心组件已在 6000.6.0f1 验证，完整展示工程未在本机播放验收。完整项目及外部构建工具可从原仓库获取。决赛按实际题目由队员自行制作布局并接入业务流程。

## C · Kenney Sci-Fi（现有 HUD 快速换皮）

- [作者预览](C-Kenney-SciFi/Preview.png) · [原版使用示例](C-Kenney-SciFi/Sample.png)
- [官方下载原始 ZIP](C-Kenney-SciFi/kenney_ui-pack-space-expansion.zip)
- [已配置 Unity Sprite 的素材](C-Kenney-SciFi/Assets/KenneySciFi/) · [矢量源文件](C-Kenney-SciFi/Vector/)

1. 将 C-Kenney-SciFi/Assets/KenneySciFi 文件夹和同名 .meta 一起复制到现场项目 Assets，PNG 会以 Sprite (2D and UI) / Single 导入。对旧项目可只选 Double 文件夹内需要的画像和同名 .meta，避免载入重复分辨率。
2. 在 Canvas 下创建 Image/Button/Slider 等，拖动 PNG Sprite 到 Source Image；按钮绑定实际业务。在 UI Toolkit 可使用 sprite/纹理背景，在 IMGUI 可读取纹理。画面放大时优先选择 Double 目录。
3. 原始艺术资源包含分段进度条，可使用命名 _l、_m、_r 的组件拼接可变长度的进度条。需拉伸的面板在 Sprite Editor 按图实际边缘设置 Border 后使用 Sliced；本包未对所有图片预设九宫格边距。
4. Blue、Green、Grey、Red、Yellow 五套配色，每套为 120 张（两档分辨率），Extra 为 140 张。建议全局统一一个主色，警告用黄，危险用红，正向状态用绿。

## 来源、版本与授权

| 资源 | 来源 | 许可 |
| --- | --- | --- |
| A 核心和原作者展演源文件 | Sinan Ata / Leap of Legends，v1.6.1，[固定提交 33173d4954197344a96356e8c59196b4817ac80a](https://github.com/sinanata/unity-ui-toolkit-design-system/tree/33173d4954197344a96356e8c59196b4817ac80a) | [MIT，原始 LICENSE](A-Unity-Design-System/LICENSE) |
| A 展示工程附带 Noto 字体 | Noto Project Authors，原始许可位于各字体目录 [DsFonts](A-Unity-Design-System/Assets/Showcase/Resources/DsFonts/) | SIL Open Font License 1.1 |
| A 展示工程附带 Codigrate 示例主题 | [Codigrate Ghostty Terminal Themes](https://github.com/codigrate/ghostty-terminal-themes/tree/50eb162c326e58a0d3d238a559bc5eee20f66889) | [MIT 原文](A-Unity-Design-System/LICENSE-Codigrate.txt) |
| C 所有原始图像和字体 | Kenney，UI Pack – Sci-Fi 2.0，[官网](https://kenney.nl/assets/ui-pack-sci-fi)，原包日期 2024-08-19，[实际官方下载 URL](https://kenney.nl/media/pages/assets/ui-pack-sci-fi/d83f166279-1724181109/kenney_ui-pack-space-expansion.zip) | [CC0 原文](C-Kenney-SciFi/License.txt) |
| C 的 .meta | 本地 Unity 6000.6.0f1 生成，PNG 批量配置为 Sprite，关闭 mipmap 并使用无压缩纹理 | 导入配置由 AI 辅助生成；原始 PNG/SVG/TTF 字节未修改 |

C 原始 ZIP SHA-256：4ae5a4949b71ba6c08bfb4d4708b3880915782f7deae7bc5872e1d56f0a668af。

A 示例含原作者肖像和品牌标识，仅供查看原版示例，竞赛界面应换成自己团队内容。源代码及独立素材依据原许可使用，现场须按赛题由队员自行搭建界面与工程逻辑。参考 Unity 官方的 [Industry Fundamentals 工业仪表盘布局](https://unity.com/blog/industry-fundamentals-template-build-interactive-3d-applications)，可采用顶部总览、中央 3D 场景、侧栏详情和操作控制的方式组织信息。

[本机验证记录](Validation.md)
