using UnityEngine;

// AI 辅助生成的独立数学参考。需要队员接入现有控制器并配置碰撞层。
public static class CameraClearanceMath
{
    public static float ClearDistance(Vector3 pivot, Vector3 desiredPosition,
        float radius, float margin, LayerMask obstacleLayers)
    {
        Vector3 offset = desiredPosition - pivot;
        float distance = offset.magnitude;
        if (distance <= Mathf.Epsilon)
            return 0f;

        if (Physics.SphereCast(pivot, radius, offset / distance, out RaycastHit hit,
                distance, obstacleLayers, QueryTriggerInteraction.Ignore))
            return Mathf.Max(0f, hit.distance - margin);

        return distance;
    }
}
