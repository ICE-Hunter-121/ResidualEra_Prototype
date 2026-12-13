using UnityEngine;

public class RandomCreakSound : MonoBehaviour
{
    [Header("参数")]
    public float minInterval = 6f;    // 最短间隔（秒）
    public float maxInterval = 15f;   // 最长间隔

    private AudioSource audioSource;
    private float timer;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = false;             // 用脚本控制，不用组件循环
        timer = Random.Range(minInterval, maxInterval);
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            audioSource.Play();
            timer = Random.Range(minInterval, maxInterval);  // 下次随机时间
        }
    }
}
