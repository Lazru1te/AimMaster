using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("游戏设置")]
    public float gameTime = 60f; // 游戏总时长
    public BallSpawner ballSpawner;
    public bool hardMode = false; // 困难模式开关

    [Header("困难模式设置")]
    public float hardModeBallSizeMin = 0.3f;//困难模式小球设置
    public float hardModeBallSizeMax = 1.0f;
    public float hardModeTimeBonusMultiplier = 8f;
    public float hardModeBaseScore = 15f;
    public int hardModeBalls = 6;

    [Header("普通模式设置")]
    public float normalModeBallSizeMin = 0.5f;
    public float normalModeBallSizeMax = 2.0f;
    public int normalModeBalls = 3;

    [Header("得分设置")]
    public float baseScore = 10f;
    public float timeBonusMultiplier = 5f;
    public float maxTimeBonus = 50f;

    [Header("UI元素")]
    public Text timerText; // 计时器文本
    public Text scoreText; // 分数文本
    public Text accuracyText; // 准确率文本
    public Text comboText; // 连击文本
    public Text modeText; // 模式显示文本
    public GameObject gameOverPanel; // 游戏结束面板
    public Text finalScoreText; // 最终分数文本
    public Text finalAccuracyText; // 最终准确率文本
    public Button restartButton; // 重新开始按钮
    public Button toggleModeButton; // 切换模式按钮

    [Header("游戏状态")]
    public bool isGameRunning = false; // 游戏是否正在进行
    public int totalScore = 0; // 总分数
    public int shotsFired = 0; // 发射次数
    public int shotsHit = 0; // 命中次数
    public int comboCount = 0; // 连击次数
    public float lastHitTime = 0f; // 上次命中时间

    private float currentTime; // 当前剩余时间
    private float accuracy = 100f; // 准确率百分比

    [Header("重新开始设置")]
    public float restartDelay = 0.1f; 
    private AudioSource audioSource;

    void Start()
    {
        // 获取音频源组件
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        timerText.text = FormatTime(gameTime);
        scoreText.text = "分数: 0";
        accuracyText.text = "准确率: 100%";
        comboText.text = "连击: 0";
        UpdateModeUI();

        gameOverPanel.SetActive(false);

        // 设置重新开始按钮的点击事件
        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(RestartGame);
        }

        // 设置切换模式按钮的点击事件
        if (toggleModeButton != null)
        {
            toggleModeButton.onClick.RemoveAllListeners();
            toggleModeButton.onClick.AddListener(ToggleHardMode);
        }

        StartGame();
    }

    void Update()
    {
        if (isGameRunning)
        {
            // 更新计时器
            currentTime -= Time.deltaTime;

            // 更新UI
            if (timerText != null) timerText.text = FormatTime(currentTime);

            // 检查游戏是否结束
            if (currentTime <= 0)
            {
                EndGame();
            }
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            ToggleHardMode();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            EndGame();
        }
    }

    private bool isToggling = false; // 防止重复调用的标志

    // 切换困难模式
    public void ToggleHardMode()
    {
        // 防止重复调用
        if (isToggling) return;
        isToggling = true;

        Debug.Log("开始切换困难模式");

        hardMode = !hardMode;
        UpdateModeUI();

        Debug.Log($"困难模式: {(hardMode ? "开启" : "关闭")}");
        Debug.Log($"小球尺寸范围: {GetBallSizeMin()} 到 {GetBallSizeMax()}");

        // 更新小球生成器的尺寸参数
        if (ballSpawner != null)
        {
            ballSpawner.ballSizeMin = GetBallSizeMin();
            ballSpawner.ballSizeMax = GetBallSizeMax();
            ballSpawner.maxBalls = GetMaxBalls();
            Debug.Log($"BallSpawner 尺寸已更新: {ballSpawner.ballSizeMin} 到 {ballSpawner.ballSizeMax}");
        }

        // 如果游戏正在进行中，重新生成小球以应用新的尺寸设置
        if (isGameRunning && ballSpawner != null)
        {
            ballSpawner.DestroyAllBalls();
            ballSpawner.SpawnInitialBalls();
        }

        // 延迟一段时间后重置标志
        StartCoroutine(ResetTogglingFlag());

        Debug.Log("完成切换困难模式");
    }

    // 重置切换标志
    IEnumerator ResetTogglingFlag()
    {
        yield return new WaitForSeconds(0.1f); // 等待0.1秒
        isToggling = false;
    }

    // 更新模式UI显示
    private void UpdateModeUI()
    {
        if (modeText != null)
        {
            modeText.text = hardMode ? "困难模式" : "普通模式";
            modeText.color = hardMode ? Color.red : Color.white;
        }
    }

    // 获取当前小球最小尺寸
    public float GetBallSizeMin()
    {
        return hardMode ? hardModeBallSizeMin : normalModeBallSizeMin;
    }

    // 获取当前小球最大尺寸
    public float GetBallSizeMax()
    {
        return hardMode ? hardModeBallSizeMax : normalModeBallSizeMax;
    }

    public int GetMaxBalls()
    {
        return hardMode ? hardModeBalls : normalModeBalls;
    }

    // 获取当前基础得分
    public float GetBaseScore()
    {
        return hardMode ? hardModeBaseScore : baseScore;
    }

    // 获取当前时间奖励乘数
    public float GetTimeBonusMultiplier()
    {
        return hardMode ? hardModeTimeBonusMultiplier : timeBonusMultiplier;
    }

    // 开始游戏
    public void StartGame()
    {
        isGameRunning = true;
        currentTime = gameTime;
        totalScore = 0;
        shotsFired = 0;
        shotsHit = 0;
        comboCount = 0;
        accuracy = 100f;
        lastHitTime = 0f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        UpdateScoreUI();
        UpdateAccuracyUI();
        UpdateComboUI();
        UpdateModeUI();
        if (timerText != null) timerText.text = FormatTime(currentTime);

        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        // 启用小球生成器并设置参数
        if (ballSpawner != null)
        {
            ballSpawner.enabled = true;
            ballSpawner.SetGameManager(this);

            // 根据模式设置小球尺寸
            ballSpawner.ballSizeMin = GetBallSizeMin();
            ballSpawner.ballSizeMax = GetBallSizeMax();
            Debug.Log($"游戏开始，BallSpawner 尺寸: {ballSpawner.ballSizeMin} 到 {ballSpawner.ballSizeMax}");

            // 生成初始小球
            ballSpawner.SpawnInitialBalls();
        }
        else
        {
            Debug.LogError("BallSpawner 引用为空!");
        }
    }

    // 结束游戏
    public void EndGame()
    {
        isGameRunning = false;

        Cursor.lockState = CursorLockMode.None; 
        Cursor.visible = true; 

        // 显示游戏结束面板
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (finalScoreText != null) finalScoreText.text = "最终分数: " + totalScore;
            if (finalAccuracyText != null) finalAccuracyText.text = "最终准确率: " + accuracy.ToString("F1") + "%";
        }

        // 禁用小球生成器
        if (ballSpawner != null)
        {
            ballSpawner.enabled = false;
        }
    }

    // 记录射击
    public void RecordShot()
    {
        if (isGameRunning)
        {
            shotsFired++;
            UpdateAccuracyUI();
        }
    }

    // 增加分数
    public void AddScore()
    {
        if (isGameRunning)
        {
            shotsHit++;

            // 计算时间奖励
            float timeSinceLastHit = Time.time - lastHitTime;
            float timeBonus = 0f;

            if (lastHitTime > 0)
            {
                timeBonus = Mathf.Min(maxTimeBonus, GetTimeBonusMultiplier() / timeSinceLastHit);
            }

            // 计算连击奖励
            comboCount++;
            float comboBonus = comboCount * 1f;

            // 计算总得分
            float hitScore = GetBaseScore() + timeBonus + comboBonus;
            totalScore += Mathf.RoundToInt(hitScore);

            // 更新上次命中时间
            lastHitTime = Time.time;

            // 更新UI
            UpdateScoreUI();
            UpdateAccuracyUI();
            UpdateComboUI();

            Debug.Log($"得分: {hitScore:F1} (基础: {GetBaseScore()}, 时间奖励: {timeBonus:F1}, 连击奖励: {comboBonus:F1})");
        }
    }

    // 重置连击
    public void ResetCombo()
    {
        comboCount = 0;
        UpdateComboUI();
    }

    // 更新分数UI
    private void UpdateScoreUI()
    {
        if (scoreText != null) scoreText.text = "分数: " + totalScore;
    }

    // 更新准确率UI
    private void UpdateAccuracyUI()
    {
        if (shotsFired > 0)
        {
            accuracy = (float)shotsHit / shotsFired * 100f;
        }

        if (accuracyText != null) accuracyText.text = "准确率: " + accuracy.ToString("F1") + "%";
    }

    // 更新连击UI
    private void UpdateComboUI()
    {
        if (comboText != null) comboText.text = "连击: " + comboCount;
    }

    public void RestartGame()
    {
        Debug.Log("重新开始游戏按钮被点击");

        StopAllCoroutines();

        if (audioSource != null)
        {
            audioSource.Stop();
        }

        // 重置游戏状态
        isGameRunning = false;
        currentTime = gameTime;
        totalScore = 0;
        shotsFired = 0;
        shotsHit = 0;
        comboCount = 0;
        accuracy = 100f;
        lastHitTime = 0f;

        // 销毁所有现有小球
        if (ballSpawner != null)
        {
            ballSpawner.DestroyAllBalls();
            ballSpawner.StopAllCoroutines();
        }

        // 隐藏游戏结束面板
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }


        UpdateScoreUI();
        UpdateAccuracyUI();
        UpdateComboUI();
        if (timerText != null) timerText.text = FormatTime(currentTime);

        StartCoroutine(StartGameDelayed());
    }

    // 延迟开始游戏
    IEnumerator StartGameDelayed()
    {
        yield return new WaitForSeconds(restartDelay);
        StartGame();
    }

    private string FormatTime(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60f);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}