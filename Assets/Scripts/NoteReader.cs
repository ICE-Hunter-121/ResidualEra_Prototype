using UnityEngine;
using UnityEngine.UI;

public class NoteReader : MonoBehaviour
{
    public static NoteReader Instance;

    [Header("引用")]
    public GameObject notePanel;    // 拖 NotePanel
    public Text noteText;           // 拖 NotePanel 下的 Text

    [Header("音效")]
    public AudioClip openSound;     // 打开纸条音效
    public AudioClip closeSound;    // 关闭纸条音效

    private bool isReading = false;
    public bool IsReading => isReading;   // 给 InventoryUI 查询用

    void Awake() { Instance = this; }

    void Start()
    {
        notePanel.SetActive(false);
    }

    void Update()
    {
        if (isReading && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Tab)))
            CloseNote();
    }

    public void OpenNote(string content)
    {
        noteText.text = content;
        notePanel.SetActive(true);
        isReading = true;
        PlaySound(openSound, "打开音效");
        Debug.Log("[阅读] 打开纸条");
    }

    public void CloseNote()
    {
        notePanel.SetActive(false);
        isReading = false;
        PlaySound(closeSound, "关闭音效");
        Debug.Log("[阅读] 关闭纸条");
    }

    // 临时音频物体方案（与 PickableItem / InventoryUI 同款）
    void PlaySound(AudioClip clip, string label)
    {
        if (clip == null)
        {
            Debug.LogWarning($"[NoteReader] {label}未拖入，静默跳过");
            return;
        }
        GameObject tempAudio = new GameObject("NoteSound");
        var source = tempAudio.AddComponent<AudioSource>();
        source.clip = clip;
        source.volume = 0.7f;
        source.Play();
        Destroy(tempAudio, clip.length);
    }
}
