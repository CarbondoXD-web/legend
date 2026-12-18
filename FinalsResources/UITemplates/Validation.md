# Unity 6.6 验证记录

验证日期 2026-12-18，Unity 6000.6.0f1，在独立空白项目中执行批处理；源项目、资源包和旧工程独立。

- A：复制原始 Assets/DesignSystem 与对应 meta，添加 Unity 自带 UIElements、Vector Graphics、UnityWebRequest 等模块。运行 C# 验证并确认没有编译异常。加载 17 个 StyleSheet、121 个 SVG 图标（Unity 导入类型 VectorImage）、Dark/Light 两个主题；建立 VisualElement，附加主样式并创建 Button。
- C：导入 740 张 PNG 和 2 款字体；批量设置全部 PNG 为 Sprite (2D and UI) / Single、Alpha is Transparency、无 mipmap、无纹理压缩，再逐一检查 Sprite 资源。全部 740/740 加载成功。生成的 .meta 随素材提供。

实际日志成功标记：

    UI_RESOURCE_ICON_TYPES VectorImage
    UI_RESOURCE_PROBE_OK A: 17 USS, 121 imported icons, 2 themes, button created; C: 740 PNG textures, 2 fonts, sample converted to Sprite.
    KENNEY_SPRITE_PREPARATION_OK 740/740

验证范围是资源导入、核心源码编译和控件构造。A 原作者完整展示项目目标 6000.6.7f1，未在本机播放验收。实际比赛项目的布局、设备数据绑定、显示与事件响应需按新赛题由队员现场验证。

原始文件校验：A 从固定 Git 提交导出的 694 个文件逐一匹配 SHA-256；C 的 1115 个原始文件逐一匹配官方下载 ZIP 中的 SHA-256（原始 URL 快捷方式仅保留在 ZIP）。
