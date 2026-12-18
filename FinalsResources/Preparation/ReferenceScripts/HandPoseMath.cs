using UnityEngine;

// AI 辅助生成的独立姿态插值参考。仅计算权重和可达目标。
public static class HandPoseMath
{
    public static float BlendWeight(float current, float target,
        float changePerSecond, float deltaTime)
    {
        return Mathf.MoveTowards(Mathf.Clamp01(current),
            Mathf.Clamp01(target), Mathf.Max(0f, changePerSecond * deltaTime));
    }

    public static Vector3 LimitReach(Vector3 shoulder, Vector3 gripPoint,
        float upperArmLength, float forearmLength)
    {
        float maximumReach = Mathf.Max(0f, upperArmLength + forearmLength - 0.02f);
        return shoulder + Vector3.ClampMagnitude(gripPoint - shoulder, maximumReach);
    }
}
