using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("视角设置")]
    public float mouseSensitivity = 2f;
    public float maxLookAngle = 89f;

    [Header("移动设置")]
    public float walkSpeed = 3f;
    public float runSpeed = 5.5f;
    public float crouchSpeed = 1.5f;

    [Header("拟真参数（计划书M0.1）")]
    public float headTurnLag = 0.15f;   // 头转身体追的延迟
    public float walkBobAmount = 0.03f;
    public float runBobAmount = 0.06f;

    private CharacterController controller;
    private Transform camHolder;
    private Transform camTransform;

    // 视角
    private float pitch = 0f;          // 上下看
    private float yaw = 0f;            // 左右看

    // 身体延迟追踪
    private float bodyYaw = 0f;

    // 移动状态
    private bool isRunning = false;
    private bool isCrouching = false;
    private float currentSpeed;

    // 镜头晃动
    private float bobTimer = 0f;
    private float defaultCamY;

    // 重力
    private float verticalVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        camHolder = transform.Find("CameraHolder");
        camTransform = camHolder.GetComponentInChildren<Camera>().transform;
        defaultCamY = camTransform.localPosition.y;

        // 初始朝向
        yaw = transform.eulerAngles.y;
        bodyYaw = yaw;

        // 锁定鼠标到窗口中心
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // ⚠️ 第一人称铁律：此工程禁止第三人称相机
        // 任何 SetViewViewport / 多相机切换都不允许出现（架构红线）
    }

    void Update()
    {
        HandleLook();
        HandleMovement();
        ApplyHeadBob();
        ApplyGravity();
    }

    void HandleLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // 上下看：转相机（有限制，不能翻转）
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -maxLookAngle, maxLookAngle);
        camHolder.localRotation = Quaternion.Euler(pitch, 0, 0);

        // 左右看：先只转身体容器
        yaw += mouseX;
        transform.rotation = Quaternion.Euler(0, yaw, 0);
    }

    void HandleMovement()
    {
        // 状态切换
        isRunning = Input.GetKey(KeyCode.LeftShift) && !isCrouching;
        isCrouching = Input.GetKey(KeyCode.LeftControl);

        // 输入
        float h = Input.GetAxis("Horizontal"); // A/D
        float v = Input.GetAxis("Vertical");   // W/S
        Vector3 inputDir = (transform.right * h + transform.forward * v);

        if (inputDir.magnitude > 1f) inputDir.Normalize();

        // 速度选择
        if (isCrouching) currentSpeed = crouchSpeed;
        else if (isRunning) currentSpeed = runSpeed;
        else currentSpeed = walkSpeed;

        controller.Move(inputDir * currentSpeed * Time.deltaTime);
    }

    void ApplyHeadBob()
    {
        bool isMoving = controller.velocity.magnitude > 0.5f;
        float targetBob = isMoving ? (isRunning ? runBobAmount : walkBobAmount) : 0f;

        bobTimer += Time.deltaTime * (isRunning ? 10f : 6f);
        float bobOffset = Mathf.Sin(bobTimer) * targetBob;

        Vector3 camPos = camTransform.localPosition;
        camPos.y = defaultCamY + bobOffset;
        camTransform.localPosition = camPos;
    }

    void ApplyGravity()
    {
        if (controller.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;
        verticalVelocity += -9.8f * Time.deltaTime;
        controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);
    }

    // 供 HandSway 等组件查询状态
    public bool IsMoving()
    {
        return controller.velocity.magnitude > 0.5f;
    }

    public bool IsRunning()
    {
        return isRunning;
    }

}
