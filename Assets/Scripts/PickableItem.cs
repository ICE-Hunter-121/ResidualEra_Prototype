using UnityEngine;

public class PickableItem : MonoBehaviour
{
    [Header("物品信息")]
    public string itemName = "纸条";
    public AudioClip pickupSound;

    [Header("特殊用途")]
    public bool isBattery = false;    // 电池：拾取即充电，不进背包

    [Header("纸条内容")]
    [TextArea(3, 10)]
    public string noteContent = "";   // 纸条写内容，电池留空

    public void PickUp()
    {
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
        else
        {
            if (Inventory.Instance == null)
            {
                Debug.LogError("[PickableItem] Inventory.Instance 为空！场景里是否有挂 Inventory 脚本的物体？");
                return;
            }
            Inventory.Instance.AddItem(itemName);
            Debug.Log($"拾取了：{itemName}");

            // 有内容 → 立刻弹出阅读面板
            if (!string.IsNullOrEmpty(noteContent))
            {
                if (NoteReader.Instance != null)
                    NoteReader.Instance.OpenNote(noteContent);
                else
                    Debug.LogError("[PickableItem] 场景里没有 NoteReader！纸条内容无法显示");
            }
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
