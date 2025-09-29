using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SensitivitySettings : MonoBehaviour
{
    [Header("UI Components")]
    public Slider sensitivitySlider;
    public TMP_InputField sensitivityInput;

    [Header("References")]
    public MouseLook mouseLook;

    [Header("Settings")]
    public float minSensitivity = 50f;
    public float maxSensitivity = 300f;

    private bool updatingUI = false; // 防止循环更新

    void Start()
    {
        // 设置Slider的范围
        sensitivitySlider.minValue = minSensitivity;
        sensitivitySlider.maxValue = maxSensitivity;

        // 初始化值
        sensitivitySlider.value = mouseLook.mouseSensitivity;
        sensitivityInput.text = mouseLook.mouseSensitivity.ToString("F0");

        // 添加事件监听
        sensitivitySlider.onValueChanged.AddListener(OnSliderChanged);
        sensitivityInput.onValueChanged.AddListener(OnInputChanged);
        sensitivityInput.onEndEdit.AddListener(OnInputEndEdit);
    }

    // 当Slider值改变时调用
    void OnSliderChanged(float value)
    {
        if (updatingUI) return;
        updatingUI = true;
        // 更新鼠标灵敏度
        mouseLook.mouseSensitivity = value;
        // 更新InputField
        sensitivityInput.text = value.ToString("F0");
        updatingUI = false;
    }

    // 当InputField内容改变时调用
    void OnInputChanged(string value)
    {
        if (updatingUI) return;

        if (float.TryParse(value, out float numValue))
        {
            updatingUI = true;

            // 限制输入范围
            numValue = Mathf.Clamp(numValue, minSensitivity, maxSensitivity);

            // 更新鼠标灵敏度
            mouseLook.mouseSensitivity = numValue;

            // 更新Slider
            sensitivitySlider.value = numValue;

            updatingUI = false;
        }
    }

    // 当InputField编辑结束时调用（处理无效输入）
    void OnInputEndEdit(string value)
    {
        if (!float.TryParse(value, out float numValue) || updatingUI)
        {
            updatingUI = true;

            // 如果输入无效，恢复原值
            sensitivityInput.text = mouseLook.mouseSensitivity.ToString("F0");

            updatingUI = false;
        }
    }

    // 保存设置
    public void SaveSettings()
    {
        PlayerPrefs.SetFloat("MouseSensitivity", mouseLook.mouseSensitivity);
        PlayerPrefs.Save();
    }

    // 加载设置
    public void LoadSettings()
    {
        if (PlayerPrefs.HasKey("MouseSensitivity"))
        {
            float savedSensitivity = PlayerPrefs.GetFloat("MouseSensitivity");
            mouseLook.mouseSensitivity = savedSensitivity;

            updatingUI = true;
            sensitivitySlider.value = savedSensitivity;
            sensitivityInput.text = savedSensitivity.ToString("F0");
            updatingUI = false;
        }
    }
}