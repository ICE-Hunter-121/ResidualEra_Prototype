using UnityEngine;
using UnityEngine.UI;
using TMPro;   // ★ 新增

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance;

    [Header("引用")]
    public GameObject inventoryPanel;
    public Transform content;
    public GameObject slotTemplate;

    [Header("音效")]
    public AudioClip backpackSound;

    private bool isInventoryOpen = false;

    void Awake() { Instance = this; }

    void Start()
    {
        inventoryPanel.SetActive(false);
        if (slotTemplate.activeSelf) slotTemplate.SetActive(false);
    }

    void Update()
    {
        if (NoteReader.Instance != null && NoteReader.Instance.IsReading) return;

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleInventory();
        }

        // 数字键使用消耗品（备用方案，比点击更可靠）
        if (isInventoryOpen && Inventory.Instance != null)
        {
            var list = Inventory.Instance.GetItems();
            for (int i = 0; i < 9 && i < list.Count; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                {
                    TryUse(list[i]);
                    Refresh();
                }
            }
        }
    }

    void TryUse(string item)
    {
        if (item.Contains("水")) ConsumableItem.Use(item, 40f, true);
        else if (item.Contains("罐头") || item.Contains("食物"))
            ConsumableItem.Use(item, 40f, false);
        else Debug.Log($"[背包] {item}：材料/工具，暂不可直接使用");
    }

    public void ToggleInventory()
    {
        isInventoryOpen = !isInventoryOpen;
        inventoryPanel.SetActive(isInventoryOpen);
        if (isInventoryOpen) Refresh();

        if (backpackSound != null)
        {
            GameObject tempAudio = new GameObject("BackpackSound");
            var source = tempAudio.AddComponent<AudioSource>();
            source.clip = backpackSound;
            source.volume = 0.6f;
            source.Play();
            Destroy(tempAudio, backpackSound.length);
        }
    }

    public void Refresh()
    {
        foreach (Transform child in content)
        {
            if (child.name == "SlotTemplate") continue;
            Destroy(child.gameObject);
        }

        if (Inventory.Instance == null)
        {
            Debug.LogError("[InventoryUI] Inventory.Instance 为空！");
            return;
        }

        var items = Inventory.Instance.GetItems();

        if (items.Count == 0)
        {
            GameObject empty = Instantiate(slotTemplate, content);
            empty.name = "EmptyHint";
            SetSlotText(empty, "（空）");
            empty.SetActive(true);
            return;
        }

        for (int i = 0; i < items.Count; i++)
        {
            GameObject slot = Instantiate(slotTemplate, content);
            slot.name = "Slot_" + items[i];

            // ★ 兼容 TMP 和旧版 UI：两种文本组件都试
            SetSlotText(slot, $"[{i + 1}] {items[i]}（点击或按数字键）");

            Button btn = slot.GetComponent<Button>();
            if (btn == null) btn = slot.AddComponent<Button>();

            string captured = items[i];
            btn.onClick.AddListener(() => TryUse(captured));

            slot.SetActive(true);
        }
    }

    // ★ 统一处理：TMP 或旧 Text 都能写进去
    void SetSlotText(GameObject slot, string text)
    {
        TMP_Text tmp = slot.GetComponentInChildren<TMP_Text>(true);
        if (tmp != null) { tmp.text = text; return; }

        Text legacy = slot.GetComponentInChildren<Text>(true);
        if (legacy != null) legacy.text = text;
        else Debug.LogWarning("[InventoryUI] 槽位里找不到任何文本组件！");
    }
}
