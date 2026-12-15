using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("引用")]
    public Camera playerCamera;

    [Header("交互参数")]
    public float interactRange = 2.5f;      // 可交互距离（米）
    public KeyCode interactKey = KeyCode.E;

    [Header("准星提示 UI（下一版做，先留空）")]
    public GameObject interactPrompt;       // 屏幕中央提示文本

    private PickableItem currentItem;       // 当前瞄准的可拾取物

    public static PlayerInteraction Instance;
    void Awake() { Instance = this; }


    void Update()
    {
        DetectItem();

        if (currentItem != null && Input.GetKeyDown(interactKey))
        {
            currentItem.PickUp();
            currentItem = null;
        }
    }

    // 从屏幕中心发射射线，检测可拾取物
    void DetectItem()
    {
        Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f));
        RaycastHit hit;

        // 球形扫描：半径0.3米的"粗射线"
        if (Physics.SphereCast(ray, 0.3f, out hit, interactRange))
        {
            // 先查自身，再查父物体（兼容方案二的子碰撞体）
            PickableItem item = hit.collider.GetComponentInParent<PickableItem>();

            if (item != null)
            {
                currentItem = item;
                if (interactPrompt != null)
                {
                    interactPrompt.SetActive(true);
                    interactPrompt.GetComponent<TMPro.TextMeshProUGUI>().text =
                        $"[E] 拾取 {item.itemName}";
                }
                return;
            }

        }

        currentItem = null;
        if (interactPrompt != null) interactPrompt.SetActive(false);
    }

}
