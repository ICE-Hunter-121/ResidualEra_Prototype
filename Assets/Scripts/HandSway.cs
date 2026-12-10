using UnityEngine;

public class HandSway : MonoBehaviour
{
    [Header("惯性延迟")]
    public float positionLag = 6f;    // 位置跟随速度（越小延迟越大）
    public float rotationLag = 8f;    // 旋转跟随速度

    [Header("走路摆臂")]
    public float swingAmount = 0.06f; // 摆动幅度
    public float swingSpeed = 7f;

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

        // 走路时前后摆臂
        bool isMoving = player != null && player.IsMoving();
        if (isMoving)
        {
            swingTimer += Time.deltaTime * swingSpeed * (player.IsRunning() ? 1.6f : 1f);
            targetPos.z += Mathf.Sin(swingTimer) * swingAmount;
            targetPos.y += Mathf.Cos(swingTimer * 0.5f) * swingAmount * 0.3f;
        }

        // 平滑跟随（产生延迟感）
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, positionLag * Time.deltaTime);

        // --- 2. 转身时的甩手惯性 ---
        float mouseX = Input.GetAxisRaw("Mouse X");
        // 快速转身时，手向反方向偏移一点
        Vector3 lagOffset = Vector3.right * (-mouseX * 0.01f);
        transform.localPosition += lagOffset;
    }
}
