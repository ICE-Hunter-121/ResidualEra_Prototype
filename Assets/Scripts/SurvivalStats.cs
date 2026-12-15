using UnityEngine;

public class SurvivalStats : MonoBehaviour
{
    public static SurvivalStats Instance;

    [Header("口渴")]
    public float thirst = 100f;
    public float thirstPerSecond = 0.5f;   // 原型期每秒扣0.5，约3分钟喝空，方便测试

    [Header("饥饿")]
    public float hunger = 100f;
    public float hungerPerSecond = 0.3f;

    [Header("警告间隔")]
    public float warnInterval = 5f;

    public bool IsDehydrated => thirst <= 0;
    public bool IsStarving => hunger <= 0;

    private float warnTimer;

    void Awake() { Instance = this; }

    void Update()
    {
        thirst = Mathf.Max(0f, thirst - thirstPerSecond * Time.deltaTime);
        hunger = Mathf.Max(0f, hunger - hungerPerSecond * Time.deltaTime);

        // 归零警告（无面板化铁律：不弹UI条，身体化表达在 HandSway / VignetteEffect）
        if (IsDehydrated || IsStarving)
        {
            warnTimer += Time.deltaTime;
            if (warnTimer >= warnInterval)
            {
                warnTimer = 0f;
                if (IsDehydrated) Debug.LogWarning("[状态] 严重脱水！需要喝水");
                if (IsStarving) Debug.LogWarning("[状态] 严重饥饿！需要进食");
            }
        }
    }

    // —— 给 ConsumableItem 调用 ——
    public void Drink(float amount)
    {
        thirst = Mathf.Min(100f, thirst + amount);
        Debug.Log($"[状态] 喝水 +{amount:0}，口渴 {thirst:0}/100");
    }

    public void Eat(float amount)
    {
        hunger = Mathf.Min(100f, hunger + amount);
        Debug.Log($"[状态] 进食 +{amount:0}，饥饿 {hunger:0}/100");
    }
}
