using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance;

    [Header("引用")]
    public GameObject inventoryPanel;
    public Transform content;
    public GameObject slotTemplate;

    [Header("音效")]
    public AudioClip backpackSound;   // ★ 新增：背包开关音（开关共用）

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
    }

    public void ToggleInventory()
    {
        isInventoryOpen = !isInventoryOpen;
        inventoryPanel.SetActive(isInventoryOpen);
        if (isInventoryOpen) Refresh();

        // ★ 新增：背包开关音效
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

        if (Inventory.Instance.GetItemCount() == 0)
        {
            GameObject empty = Instantiate(slotTemplate, content);
            empty.name = "EmptyHint";
            Text t = empty.GetComponentInChildren<Text>();
            if (t != null) t.text = "（空）";
            empty.SetActive(true);
            return;
        }

        foreach (string item in Inventory.Instance.GetItems())
        {
            GameObject slot = Instantiate(slotTemplate, content);
            slot.name = "Slot_" + item;
            Text t = slot.GetComponentInChildren<Text>();
            if (t != null) t.text = item;
            slot.SetActive(true);
        }
    }
}
