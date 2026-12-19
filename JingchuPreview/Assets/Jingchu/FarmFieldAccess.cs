using UnityEngine;

/// <summary>
/// 去除玩家与农田之间的“空气墙”。
/// 场景里 6 块“种植床”位于 PlantLayer（第 8 层），它们的 BoxCollider 覆盖整块田
/// （15×1.53×13.5 m），玩家 CharacterController 会把它当成隐形墙，无法走进田里。
/// 本脚本让玩家的 CharacterController 在碰撞时排除该层：
///   - 只影响玩家自己的 CharacterController；
///   - 种植床的碰撞体保持不变，联合收割机的作物/车身检测（Physics.CheckBox 等）照常工作；
///   - 不需要修改场景或 ProjectSettings 的 Layer Collision Matrix。
/// 用法：FarmTour.Start() 会调用 Apply(walker) 自动接入；
/// 也可以把本组件手动挂到“巡田员”物体上，Awake 时同样生效。
/// </summary>
[DisallowMultipleComponent]
public sealed class FarmFieldAccess : MonoBehaviour
{
    // 与 FarmCombine.PlantLayer 保持一致：所有农田“种植床”的碰撞体都在第 8 层。
    const int PlantLayer = FarmCombine.PlantLayer;

    void Awake()
    {
        Apply(GetComponent<CharacterController>());
    }

    /// <summary>让指定的角色控制器忽略农田层，其它物体与农田的碰撞保持不变。</summary>
    public static void Apply(CharacterController controller)
    {
        if (controller == null) return;
        // excludeLayers 是 Unity 6 对单个碰撞体的层级覆盖（Layer Overrides → Exclude Layers）。
        // 用 |= 只追加排除层，不覆盖场景里已有的设置。
        controller.excludeLayers |= 1 << PlantLayer;
    }
}
