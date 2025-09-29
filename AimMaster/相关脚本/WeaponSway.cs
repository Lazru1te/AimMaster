using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponSway : MonoBehaviour
{
    //武器摇摆幅度
    public float amout;//摇摆幅度
    public float smoothAmout;
    public float maxAmout;

    [SerializeField]private Vector3 originPosition;//初始位置


    // Start is called before the first frame update
    void Start()
    {
        originPosition = transform.localPosition;//相对于父级物体的变换位置

    }

    // Update is called once per frame
    void Update()
    {
        //获取鼠标位置
        float movementX = -Input.GetAxis("Mouse X") * amout;
        float movementY = -Input.GetAxis("Mouse Y") * amout;

        movementX = Mathf.Clamp(movementX, -maxAmout, maxAmout);
        movementY = Mathf.Clamp(movementY, -maxAmout, maxAmout);

        Vector3 finallyposition = new Vector3(movementX, movementY, 0);
        //手臂位置变化
        transform.localPosition = Vector3.Lerp(transform.localPosition, finallyposition + originPosition, Time.deltaTime);


    }
}
