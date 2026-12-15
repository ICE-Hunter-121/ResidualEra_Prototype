using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class GlowingBulb : MonoBehaviour
{
    void Start()
    {
        Renderer r = GetComponent<Renderer>();
        Material mat = r.material;   // 运行时实例化副本

        // 开启自发光并设置 HDR 亮黄（Intensity 4）
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", new Color(1f, 0.8f, 0.5f) * 4f);
        mat.SetColor("_BaseColor", new Color(1f, 0.9f, 0.6f));
    }
}
