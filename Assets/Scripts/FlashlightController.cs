using UnityEngine;

public class FlashlightController : MonoBehaviour
{
    [Header("开关设置")]
    public KeyCode toggleKey = KeyCode.F;
    public bool enableFlicker = true;

    [Header("闪烁设置")]
    public float flickerChance = 0.0015f;  // 大约每10秒闪一次
    public float minFlickerGap = 8f;       // 两次闪烁之间的最短间隔（秒）

    [Header("音效")]
    public AudioClip lightOnSound;
    public AudioClip lightOffSound;
    private AudioSource audioSource;

    private Light flashLight;
    private float flickerTimer;   // 闪烁冷却计时

    void Start()
    {
        flashLight = GetComponent<Light>();
        flashLight.enabled = false;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        flickerTimer = minFlickerGap;
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            flashLight.enabled = !flashLight.enabled;

            if (flashLight.enabled && lightOnSound != null)
                audioSource.PlayOneShot(lightOnSound);
            else if (!flashLight.enabled && lightOffSound != null)
                audioSource.PlayOneShot(lightOffSound);
        }

        // 随机闪烁（带冷却，避免连续闪）
        if (enableFlicker && flashLight.enabled)
        {
            flickerTimer -= Time.deltaTime;
            if (flickerTimer <= 0f && Random.value < flickerChance)
            {
                StartCoroutine(FlickerOnce());
                flickerTimer = minFlickerGap;  // 闪完进入冷却
            }
        }
    }

    System.Collections.IEnumerator FlickerOnce()
    {
        float originalIntensity = flashLight.intensity;

        // 短促抖两下，像接触不良
        flashLight.intensity = originalIntensity * 0.3f;
        yield return new WaitForSeconds(0.06f);
        flashLight.intensity = originalIntensity;
        yield return new WaitForSeconds(0.04f);
        flashLight.intensity = originalIntensity * 0.5f;
        yield return new WaitForSeconds(0.05f);
        flashLight.intensity = originalIntensity;
    }
}
