using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//摄像机的旋转

public class MouseLook : MonoBehaviour
{
    public float mouseSensitivity = 150f;//鼠标灵敏度
    public Transform playerBody;//玩家身体
    public float xRotation = 0f;
    // Start is called before the first frame update
    void Start()
    {
        //隐藏光标
        Cursor.lockState = CursorLockMode.Locked;

    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);//限制轴值的累积

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up*mouseX);
    }
}
