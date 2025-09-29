using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SimpleQuitGame : MonoBehaviour
{
    [Header("退出设置")]
    public KeyCode quitKey = KeyCode.Escape; // 退出快捷键
    public bool enableQuitKey = true; // 是否启用快捷键退出

    [Header("UI按钮")]
    public Button quitButton;

    void Start()
    {
        if (quitButton != null)
        {
            quitButton.onClick.AddListener(QuitApplication);
        }
    }

    void Update()
    {
        // 检测退出快捷键
        if (enableQuitKey && Input.GetKeyDown(quitKey))
        {
            QuitApplication();
        }
    }

    // 退出应用程序
    public void QuitApplication()
    {
        PlayerPrefs.Save();

        // 在编辑器中停止播放，在构建版本中退出应用程序
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }

}