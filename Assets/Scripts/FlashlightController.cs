using UnityEngine;
using System.Collections;

public class FlashlightController : MonoBehaviour
{
    [Header("开关")]
    public KeyCode toggleKey = KeyCode.F;

    [Header("电池")]
    public float maxBattery = 100f;
    public float drainPerSecond = 4f;
    public float batteryRefill = 50f;
    public float CurrentBattery { get; private set; }

    [Header("闪烁")]
    public bool enableFlicker = true;
    public float flickerChance = 0.0015f;
    public float minFlickerGap = 8f;

    [Header("音效")]
    public AudioClip lightOnSound;
    public AudioClip lightOffSound;
    public AudioClip batteryInsertSound;   // ★ 新增：电池插入音

    private AudioSource audioSource;
    private Light flashLight;
    private float flickerTimer;

    void Start()
    {
        flashLight = GetComponent<Light>();
        flashLight.enabled = false;
        CurrentBattery = maxBattery;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        flickerTimer = minFlickerGap;
    }

    void Update()
    {
        // 开关（唯一入口）
        if (Input.GetKeyDown(toggleKey))
        {
            if (flashLight.enabled)
            {
                flashLight.enabled = false;
                if (lightOffSound != null) audioSource.PlayOneShot(lightOffSound);
            }
            else if (CurrentBattery > 0)
            {
                flashLight.enabled = true;
                if (lightOnSound != null) audioSource.PlayOneShot(lightOnSound);
            }
            else
            {
                Debug.Log("手电筒没电了，找块电池！");
            }
        }

        // 耗电
        if (flashLight.enabled)
        {
            CurrentBattery -= drainPerSecond * Time.deltaTime;
            if (CurrentBattery <= 0)
            {
                CurrentBattery = 0;
                flashLight.enabled = false;
                if (lightOffSound != null) audioSource.PlayOneShot(lightOffSound); // ★ 新增：没电熄灯也有音效
                Debug.Log("手电筒没电了！");
            }
        }

        // 随机闪烁（原逻辑不变）
        if (enableFlicker && flashLight.enabled)
        {
            flickerTimer -= Time.deltaTime;
            if (flickerTimer <= 0f && Random.value < flickerChance)
            {
                StartCoroutine(FlickerOnce());
                flickerTimer = minFlickerGap;
            }
        }
    }

    // 电池充电接口（PickableItem 调用）
    public void AddBattery()
    {
        CurrentBattery = Mathf.Min(CurrentBattery + batteryRefill, maxBattery);
        Debug.Log($"手电筒充电！当前电量：{CurrentBattery:0}/{maxBattery}");

        // ★ 新增：电池插入音效
        if (batteryInsertSound != null)
            audioSource.PlayOneShot(batteryInsertSound);
    }

    IEnumerator FlickerOnce()
    {
        float originalIntensity = flashLight.intensity;
        flashLight.intensity = originalIntensity * 0.3f;
        yield return new WaitForSeconds(0.06f);
        flashLight.intensity = originalIntensity;
        yield return new WaitForSeconds(0.04f);
        flashLight.intensity = originalIntensity * 0.5f;
        yield return new WaitForSeconds(0.05f);
        flashLight.intensity = originalIntensity;
    }
}
