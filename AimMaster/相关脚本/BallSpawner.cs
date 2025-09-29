using UnityEngine;
using System.Collections;

public class BallSpawner : MonoBehaviour
{
    [Header("生成设置")]
    public GameObject ballPrefab; // 小球预制体
    public Vector3 spawnAreaSize = new Vector3(10f, 5f, 10f); // 生成区域大小
    public int maxBalls = 1; // 最大小球数量

    [Header("小球属性")]
    public float ballSizeMin = 0.5f; // 小球最小尺寸
    public float ballSizeMax = 2.0f; // 小球最大尺寸
    public Color[] ballColors; // 小球可选颜色

    [Header("音效设置")]
    public AudioClip spawnSound; // 小球生成音效
    public AudioClip hitSound; // 小球被击中音效
    public AudioClip missSound; // 未击中音效
    [Range(0f, 1f)]
    public float volume = 0.7f; // 音效音量

    [Header("射线检测设置")]
    public Camera raycastCamera; // 用于射线检测的摄像机
    public LayerMask ballLayerMask = -1; // 设置为所有层

    private GameManager gameManager; // 游戏管理器引用
    private int currentBallCount = 0; // 当前小球数量
    private AudioSource audioSource; // 音频源组件
    private bool isSpawning = false; // 是否正在生成小球

    void Start()
    {
        // 初始化生成区域
        if (spawnAreaSize.y <= 0) spawnAreaSize.y = 0.1f;

        if (raycastCamera == null)
            raycastCamera = Camera.main;

        if (ballColors == null || ballColors.Length == 0)
        {
            ballColors = new Color[] {
                Color.red, Color.blue, Color.green, Color.yellow,
                Color.cyan, Color.magenta, Color.white
            };
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            audioSource.volume = volume;
            audioSource.spatialBlend = 0;
        }
        else
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.volume = volume;
            audioSource.spatialBlend = 0;
        }
    }

    void OnEnable()
    {
        if (!isSpawning)
        {
            SpawnInitialBalls();
        }
    }

    public void SpawnInitialBalls()
    {
        DestroyAllBalls();

        for (int i = 0; i < maxBalls; i++)
        {
            SpawnBall();
        }

        isSpawning = true;
        Debug.Log("生成初始小球完成");
    }

    //GameManager引用
    public void SetGameManager(GameManager manager)
    {
        gameManager = manager;

        // 根据游戏模式更新小球尺寸
        if (gameManager != null)
        {
            ballSizeMin = gameManager.GetBallSizeMin();
            ballSizeMax = gameManager.GetBallSizeMax();
            maxBalls = gameManager.GetMaxBalls();
        }
    }

    void Update()
    {
        // 只在游戏运行时检测点击
        if (gameManager != null && gameManager.isGameRunning)
        {
            if (Input.GetMouseButtonDown(0))
            {
                gameManager.RecordShot();

                CheckBallHit();
            }
        }
    }

    // 使用射线检测是否击中小球
    void CheckBallHit()
    {
        if (raycastCamera == null)
        {
            Debug.LogError("没有指定摄像机!");
            return;
        }

        Ray ray = raycastCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        // 检测射线是否击中小球
        if (Physics.Raycast(ray, out hit, Mathf.Infinity, ballLayerMask))
        {
            // 获取被击中的小球
            GameObject hitBall = hit.collider.gameObject;

            // 确保击中的是小球
            if (hitBall.CompareTag("Ball"))
            {
                Debug.Log("击中小球: " + hitBall.name);
                OnBallHit(hitBall);
            }
            else
            {
                // 击中了其他物体
                PlayMissSound();
                if (gameManager != null)
                {
                    gameManager.ResetCombo();
                }
            }
        }
        else
        {
            // 未击中任何物体
            PlayMissSound();
            if (gameManager != null)
            {
                gameManager.ResetCombo();
            }
        }
    }

    // 生成一个小球
    public void SpawnBall()
    {
        if (ballPrefab == null)
        {
            Debug.LogError("未指定小球预制体!");
            return;
        }

        // 计算随机位置
        Vector3 spawnPosition = new Vector3(
            transform.position.x + Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2),
            transform.position.y + Random.Range(0, spawnAreaSize.y),
            transform.position.z + Random.Range(-spawnAreaSize.z / 2, spawnAreaSize.z / 2)
        );

        // 实例化小球
        GameObject newBall = Instantiate(ballPrefab, spawnPosition, Quaternion.identity);
        newBall.transform.parent = transform;

        // 设置小球标签
        newBall.tag = "Ball";

        // 随机设置小球大小
        float randomSize = Random.Range(ballSizeMin, ballSizeMax);
        newBall.transform.localScale = Vector3.one * randomSize;

        // 随机设置小球颜色
        if (ballColors.Length > 0)
        {
            Color randomColor = ballColors[Random.Range(0, ballColors.Length)];
            Renderer ballRenderer = newBall.GetComponent<Renderer>();
            if (ballRenderer != null)
            {
                ballRenderer.material.color = randomColor;
            }
        }

        // 添加碰撞器
        Collider collider = newBall.GetComponent<Collider>();
        if (collider == null)
        {
            SphereCollider sphereCollider = newBall.AddComponent<SphereCollider>();
            sphereCollider.radius = randomSize / 2;
        }

        PlaySpawnSound();

        currentBallCount++;
        Debug.Log($"生成新小球，尺寸: {randomSize:F2}, 当前数量: {currentBallCount}");
    }

    // 播放生成音效
    void PlaySpawnSound()
    {
        if (spawnSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(spawnSound, volume);
        }
    }

    // 播放击中音效
    void PlayHitSound()
    {
        if (hitSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(hitSound, volume);
        }
    }

    // 播放未击中音效
    void PlayMissSound()
    {
        if (missSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(missSound, volume * 0.5f);
        }
    }

    // 当小球被击中时调用
    public void OnBallHit(GameObject ball)
    {
        Debug.Log("处理小球击中: " + ball.name);

        // 通知游戏管理器增加分数
        if (gameManager != null)
        {
            gameManager.AddScore();
        }

        // 播放击中音效
        PlayHitSound();

        // 添加击中效果
        StartCoroutine(HitEffect(ball));

        // 销毁小球
        Destroy(ball, 0.1f);
        currentBallCount--;

        // 延迟一段时间后生成新小球
        StartCoroutine(SpawnNewBallAfterDelay());
    }

    // 销毁所有小球
    public void DestroyAllBalls()
    {
        foreach (Transform child in transform)
        {
            if (child.CompareTag("Ball"))
            {
                Destroy(child.gameObject);
            }
        }
        currentBallCount = 0;
        Debug.Log("销毁所有小球完成");
    }

    // 击中效果协程
    IEnumerator HitEffect(GameObject ball)
    {
        if (ball == null) yield break;

        // 保存原始颜色
        Renderer renderer = ball.GetComponent<Renderer>();
        if (renderer == null) yield break;

        Color originalColor = renderer.material.color;

        // 闪烁效果
        renderer.material.color = Color.white;
        yield return new WaitForSeconds(0.05f);

        if (ball != null)
            renderer.material.color = originalColor;
    }

    // 延迟生成新小球
    IEnumerator SpawnNewBallAfterDelay()
    {
        yield return new WaitForSeconds(0.5f);

        if (gameManager != null && gameManager.isGameRunning)
        {
            SpawnBall();
        }
    }

    // 在Scene视图中绘制生成区域
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0, 0, 0.3f);
        Gizmos.DrawCube(transform.position, spawnAreaSize);
    }
}