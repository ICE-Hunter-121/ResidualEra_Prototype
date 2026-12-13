using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("昼夜时长（现实秒）")]
    public float dayDuration = 2160f;    // 白天 36 分钟
    public float nightDuration = 1440f;  // 夜晚 24 分钟（流速1.5倍）

    [Header("太阳引用")]
    public Light sunLight;

    [Header("亮度")]
    public float dayIntensity = 1.2f;
    public float nightIntensity = 0.05f;

    [Header("天空/雾色")]
    public Color dayFogColor = new Color(0.75f, 0.78f, 0.82f);
    public Color sunsetFogColor = new Color(0.85f, 0.55f, 0.38f);
    public Color nightFogColor = new Color(0.06f, 0.08f, 0.12f);

    [Header("环境音交叉淡化")]
    public AudioSource dayAmbience;
    public AudioSource nightAmbience;
    public float audioFadeSpeed = 0.3f;

    [Range(0f, 1f)] public float startTime = 0.3f;  // 0.3 = 上午开局

    // 过渡缓冲带（各约3.6分钟，真实日出日落感）
    private const float sunriseStart = 0.16f, sunriseEnd = 0.24f;
    private const float sunsetStart = 0.76f, sunsetEnd = 0.84f;

    private float timeOfDay;

    void Start()
    {
        timeOfDay = startTime;

        if (dayAmbience != null) { dayAmbience.loop = true; dayAmbience.Play(); }
        if (nightAmbience != null) { nightAmbience.loop = true; nightAmbience.Play(); }
        ApplyAudioInstant();
    }

    void Update()
    {
        AdvanceTime();
        UpdateSun();
        UpdateFogAndAmbient();
        UpdateAudio();
    }

    // ===== 时间推进：白天/夜晚不同流速 =====
    void AdvanceTime()
    {
        bool isDay = timeOfDay >= sunriseEnd && timeOfDay < sunsetStart;
        float span = isDay ? (sunsetStart - sunriseEnd)
                           : (1f - (sunsetEnd - sunriseStart));
        float dur = isDay ? dayDuration : nightDuration;

        timeOfDay += Time.deltaTime * (span / dur);
        if (timeOfDay >= 1f) timeOfDay -= 1f;
    }

    // ===== 太阳角度/亮度/颜色 =====
    void UpdateSun()
    {
        float dayProgress = Mathf.InverseLerp(sunriseStart, sunsetEnd, timeOfDay);
        float sunAngle = Mathf.Lerp(-10f, 190f, dayProgress);
        sunLight.transform.rotation = Quaternion.Euler(sunAngle, -30f, 0f);

        bool isDay = timeOfDay >= sunriseEnd && timeOfDay < sunsetStart;
        float sunHeight = Mathf.Sin(dayProgress * Mathf.PI);

        if (isDay)
        {
            // 白天：低角度柔光 → 正午全亮
            sunLight.intensity = Mathf.Lerp(0.3f, dayIntensity, sunHeight);
        }
        else
        {
            // 夜晚：接近地平线时微亮，深夜最黑
            float nightDepth = Mathf.InverseLerp(sunsetStart, sunsetEnd,
                timeOfDay >= sunsetStart ? timeOfDay : timeOfDay + 1f);
            if (timeOfDay < sunriseEnd)
                nightDepth = 1f - Mathf.InverseLerp(sunriseStart, sunriseEnd, timeOfDay);
            sunLight.intensity = Mathf.Lerp(0.15f, nightIntensity, nightDepth);
        }

        // 颜色：低角度橙红 → 高角度暖白
        float t = Mathf.InverseLerp(0.05f, 0.35f, sunHeight);
        sunLight.color = Color.Lerp(new Color(1f, 0.5f, 0.28f), new Color(1f, 0.96f, 0.85f), t);
    }

    // ===== 雾色与环境光渐变 =====
    void UpdateFogAndAmbient()
    {
        Color targetColor;
        float ambientTarget;

        if (timeOfDay >= sunriseEnd && timeOfDay < sunsetStart)
        {
            // 白天：正午最亮
            float dayProgress = Mathf.InverseLerp(sunriseEnd, sunsetStart, timeOfDay);
            float noonness = Mathf.Sin(dayProgress * Mathf.PI);
            targetColor = Color.Lerp(sunsetFogColor, dayFogColor, Mathf.InverseLerp(0.1f, 0.5f, noonness));
            ambientTarget = Mathf.Lerp(0.3f, 0.6f, noonness);
        }
        else
        {
            // 夜晚（含黄昏/黎明过渡）：日落橙 → 深夜蓝黑
            float duskT;
            if (timeOfDay >= sunsetStart)
                duskT = Mathf.InverseLerp(sunsetStart, sunsetEnd, timeOfDay);
            else // 0 ~ sunriseEnd：黎明前
                duskT = 1f - Mathf.InverseLerp(sunriseStart, sunriseEnd, timeOfDay);

            targetColor = Color.Lerp(sunsetFogColor, nightFogColor, duskT);
            ambientTarget = Mathf.Lerp(0.3f, 0.13f, duskT);
        }

        // 缓动，绝不突变
        RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, targetColor, Time.deltaTime * 0.5f);
        RenderSettings.ambientIntensity = Mathf.Lerp(RenderSettings.ambientIntensity, ambientTarget, Time.deltaTime * 0.5f);
    }

    // ===== 昼/夜环境音交叉淡化 =====
    void UpdateAudio()
    {
        if (dayAmbience == null || nightAmbience == null) return;

        // 过渡带内：两轨各50%（用环形距离判断，跨午夜也正确）
        bool nearSunrise = Mathf.Abs(Mathf.DeltaAngle(timeOfDay * 360f, sunriseEnd * 360f)) < 12f;
        bool nearSunset = Mathf.Abs(Mathf.DeltaAngle(timeOfDay * 360f, sunsetStart * 360f)) < 12f;
        bool inTransition = nearSunrise || nearSunset;

        bool isDay = timeOfDay >= sunriseEnd && timeOfDay < sunsetStart;

        float dayTarget, nightTarget;
        if (inTransition) { dayTarget = 0.5f; nightTarget = 0.5f; }
        else if (isDay) { dayTarget = 0.8f; nightTarget = 0f; }
        else { dayTarget = 0f; nightTarget = 0.7f; }

        dayAmbience.volume = Mathf.MoveTowards(dayAmbience.volume, dayTarget, Time.deltaTime * audioFadeSpeed);
        nightAmbience.volume = Mathf.MoveTowards(nightAmbience.volume, nightTarget, Time.deltaTime * audioFadeSpeed);
    }

    void ApplyAudioInstant()
    {
        bool isDay = timeOfDay >= sunriseEnd && timeOfDay < sunsetStart;
        if (dayAmbience != null) dayAmbience.volume = isDay ? 0.8f : 0f;
        if (nightAmbience != null) nightAmbience.volume = isDay ? 0f : 0.7f;
    }
}
