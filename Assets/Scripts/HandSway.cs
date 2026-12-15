using UnityEngine;

public class HandSway : MonoBehaviour
{
    [Header("惯性延迟")]
    public float positionLag = 6f;
    public float rotationLag = 8f;

    [Header("走路摆臂")]
    public float swingAmount = 0.06f;
    public float swingSpeed = 7f;

    [Header("饥饿手抖（无面板化：饥饿<25时手持物微抖）")]
    public float starveShakeAmount = 0.01f;

    private Vector3 originalLocalPos;
    private Quaternion originalLocalRot;
    private FirstPersonController player;
    private float swingTimer;

    void Start()
    {
        originalLocalPos = transform.localPosition;
        originalLocalRot = transform.localRotation;
        player = GetComponentInParent<FirstPersonController>();
    }

    void LateUpdate()
    {
        // --- 1. 惯性：手稍微落后于相机转动 ---
        Vector3 targetPos = originalLocalPos;

        bool isMoving = player != null && player.IsMoving();
        if (isMoving)
        {
            swingTimer += Time.deltaTime * swingSpeed * (player.IsRunning() ? 1.6f : 1f);
            targetPos.z += Mathf.Sin(swingTimer) * swingAmount;
            targetPos.y += Mathf.Cos(swingTimer * 0.5f) * swingAmount * 0.3f;
        }

        // --- 2. 饥饿手抖（噪声抖动，站立时也抖，饥饿感更强） ---
        if (SurvivalStats.Instance != null && SurvivalStats.Instance.hunger < 25f)
        {
            float shake = Mathf.PerlinNoise(Time.time * 9f, 0f) - 0.5f;
            float shakeY = Mathf.PerlinNoise(0f, Time.time * 9f) - 0.5f;
            targetPos += new Vector3(shake, shakeY, 0f) * starveShakeAmount;
        }

        // 平滑跟随（产生延迟感）
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, positionLag * Time.deltaTime);

        // --- 3. 转身时的甩手惯性 ---
        float mouseX = Input.GetAxisRaw("Mouse X");
        Vector3 lagOffset = Vector3.right * (-mouseX * 0.01f);
        transform.localPosition += lagOffset;
    }
}
