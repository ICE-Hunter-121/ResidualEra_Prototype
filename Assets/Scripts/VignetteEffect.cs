using UnityEngine;
using UnityEngine.UI;

public class VignetteEffect : MonoBehaviour
{
    Image img;

    void Start() { img = GetComponent<Image>(); }

    void Update()
    {
        if (SurvivalStats.Instance == null || img == null) return;

        // 口渴低于40开始出现暗角，越渴越重（无面板化的口渴表达）
        float t = SurvivalStats.Instance.thirst;
        float targetAlpha = t < 40f ? Mathf.InverseLerp(40f, 0f, t) * 0.7f : 0f;
        img.color = new Color(img.color.r, img.color.g, img.color.b,
            Mathf.Lerp(img.color.a, targetAlpha, Time.deltaTime * 2f));
    }
}
