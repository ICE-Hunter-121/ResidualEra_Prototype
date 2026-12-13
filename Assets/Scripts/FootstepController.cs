using UnityEngine;

public class FootstepController : MonoBehaviour
{
    [Header("脚步音效（拖入2~3个）")]
    public AudioClip[] stepClips;

    [Header("参数")]
    public float stepInterval = 0.55f;  // 每步间隔秒数
    public float volume = 0.4f;

    private CharacterController controller;
    private AudioSource audioSource;
    private float timer;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.volume = volume;
    }

    void Update()
    {
        bool isMoving = controller != null && controller.isGrounded
                        && new Vector3(Input.GetAxis("Horizontal"),
                                       0, Input.GetAxis("Vertical")).magnitude > 0.1f;

        if (isMoving)
        {
            timer += Time.deltaTime;
            if (timer >= stepInterval)
            {
                timer = 0;
                PlayStep();
            }
        }
        else
        {
            timer = stepInterval * 0.8f;  // 停下再走，立刻有第一步
        }
    }

    void PlayStep()
    {
        if (stepClips.Length == 0) return;
        // 随机挑一个 + 随机音调，避免机械重复感
        audioSource.clip = stepClips[Random.Range(0, stepClips.Length)];
        audioSource.pitch = Random.Range(0.9f, 1.1f);
        audioSource.Play();
    }
}
