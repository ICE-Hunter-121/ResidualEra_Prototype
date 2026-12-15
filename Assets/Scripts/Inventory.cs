using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance;   // 全局唯一入口

    [Header("背包数据")]
    private List<string> items = new List<string>();

    void Awake()
    {
        // 单例：确保场景中只有一个 Inventory
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // 添加物品
    public void AddItem(string name)
    {
        items.Add(name);
        Debug.Log($"[背包] 当前物品数：{items.Count}");
    }

    // 获取全部物品（供UI读取）
    public List<string> GetItems()
    {
        return items;
    }

    // 获取物品数量（供UI判断空包）—— 缺的就是它
    public int GetItemCount()
    {
        return items.Count;
    }

    // 判断是否拥有某物品（以后做用途系统用）
    public bool HasItem(string name)
    {
        return items.Contains(name);
    }

    // 移除物品（消耗品使用后调用）
    public void RemoveItem(string name)
    {
        if (items.Contains(name))
        {
            items.Remove(name);
            Debug.Log($"[背包] 移除 {name}，剩余 {items.Count} 件");
        }
    }

}
