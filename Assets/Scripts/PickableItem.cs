using UnityEngine;

public enum ItemType { Material, Food, Drink, Note, Tool }

public class PickableItem : MonoBehaviour
{
    [Header("物品信息")]
    public string itemName = "纸条";
    public ItemType itemType = ItemType.Material;
    public AudioClip pickupSound;

    [Header("消耗品参数")]
    public float statRestore = 40f;    // Food/Drink：恢复量

    [Header("电池（拾取即充电，不进背包）")]
    public bool isBattery = false;

    [Header("纸条内容（消耗品/材料留空）")]
    [TextArea(3, 10)]
    public string noteContent = "";

    public void PickUp()
    {
        // —— 电池：充电不进包 ——
        if (isBattery)
        {
            var battery = FindObjectOfType<FlashlightController>();
            if (battery != null)
            {
                battery.AddBattery();
                Debug.Log($"拾取了：{itemName}（已充电）");
            }
            else
            {
                Debug.LogError("[PickableItem] 场景里找不到 FlashlightController，电池没充上！");
            }
        }
        // —— 消耗品：进包，供背包点击使用 ——
        else if (itemType == ItemType.Food || itemType == ItemType.Drink)
        {
            if (Inventory.Instance == null)
            {
                Debug.LogError("[PickableItem] Inventory.Instance 为空！");
                return;
            }
            Inventory.Instance.AddItem(itemName);
            Debug.Log($"拾取了：{itemName}（消耗品，背包中点击使用）");
        }
        // —— 纸条：直接阅读不进包 ——
        else if (itemType == ItemType.Note || !string.IsNullOrEmpty(noteContent))
        {
            if (NoteReader.Instance != null)
                NoteReader.Instance.OpenNote(noteContent);
            else
                Debug.LogError("[PickableItem] 场景里没有 NoteReader！纸条内容无法显示");
        }
        // —— 材料/工具：进包 ——
        else
        {
            if (Inventory.Instance == null)
            {
                Debug.LogError("[PickableItem] Inventory.Instance 为空！");
                return;
            }
            Inventory.Instance.AddItem(itemName);
            Debug.Log($"拾取了：{itemName}");
        }

        if (pickupSound != null)
        {
            GameObject tempAudio = new GameObject("PickupSound");
            var source = tempAudio.AddComponent<AudioSource>();
            source.clip = pickupSound;
            source.Play();
            Object.Destroy(tempAudio, pickupSound.length);
        }

        Destroy(gameObject);
    }
}
