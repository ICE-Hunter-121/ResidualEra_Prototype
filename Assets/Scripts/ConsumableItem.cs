using UnityEngine;

// 消耗品使用逻辑：由 InventoryUI 的槽位点击调用（静态工具类，不挂场景）
public static class ConsumableItem
{
    // 饱满时不浪费
    public static void Use(string itemName, float restore, bool isDrink)
    {
        if (SurvivalStats.Instance == null)
        {
            Debug.LogError("[消耗] SurvivalStats.Instance 为空！Player 上没挂 SurvivalStats");
            return;
        }

        if (isDrink)
        {
            if (SurvivalStats.Instance.thirst >= 99f)
            {
                Debug.Log("[状态] 现在不渴，省着点喝");
                return;   // 不消耗物品
            }
            SurvivalStats.Instance.Drink(restore);
        }
        else
        {
            if (SurvivalStats.Instance.hunger >= 99f)
            {
                Debug.Log("[状态] 现在不饿");
                return;
            }
            SurvivalStats.Instance.Eat(restore);
        }

        Inventory.Instance.RemoveItem(itemName);
        Debug.Log($"[消耗] 使用了 {itemName}");
    }
}
