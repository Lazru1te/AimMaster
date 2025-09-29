using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
public class PlayerMovement : MonoBehaviour
{
    private CharacterController characterController;
    public float speed;//移动速度
    public float walkSpeed = 5f;//步行速度
    public float runSpeed = 10f;//奔跑速度
    public Vector3 moveDirection;//移动方向

    public Transform groundCheck;//地面检测点
    private float groundDistance = 0.1f;//地面检测距离
    public LayerMask groundMash;//地面图层

    public float jumpforce = 3f;//跳跃力度
    public Vector3 velocity;//Y轴速度
    public float gravity = -15f;//重力加速度

    private bool isJump;
    public bool isRun;//是否奔跑
    public bool isWalk;//是否步行
    private bool isGround;//是否在地面
    private bool wasGrounded;//上一帧是否在地面

    [SerializeField] public float slopeForce = 6f;//斜坡附着力
    [SerializeField] public float slopeForceRayLength = 2f;//斜坡检测射线长度

    [Header("声音设置")]
    [SerializeField] private AudioSource audioSource;//音频源组件
    public AudioClip walkingSound;//步行音效
    public AudioClip runningSound;//奔跑音效
    public AudioClip jumpSound;//跳跃音效
    public AudioClip landSound;//落地音效
    [SerializeField] private float footstepVolume = 0.7f;//脚步声音量
    [SerializeField] private float jumpVolume = 1f;//跳跃声音量
    [SerializeField] private float landVolume = 1f;//落地声音量
    [SerializeField] private float landSoundDelay = 0.1f;
    private Coroutine landSoundCoroutine;//用于控制落地声音延迟播放

    //键位设置
    [Header("键位设置")]
    [SerializeField][Tooltip("奔跑按键")] private KeyCode runinputName = KeyCode.LeftShift;
    [SerializeField][Tooltip("跳跃按键")] public string jumpinputName = "Jump";

    private void Start()
    {
        //获取CharacterController组件
        characterController = GetComponent<CharacterController>();

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
        audioSource.volume = footstepVolume;
        audioSource.loop = true;
        audioSource.playOnAwake = false;

        //初始化地面检测点
        if (groundCheck == null)
        {
            GameObject checkObj = new GameObject("CheckGround");
            checkObj.transform.parent = transform;
            checkObj.transform.localPosition = new Vector3(0, -characterController.height / 2 + groundDistance, 0);
            groundCheck = checkObj.transform;
        }

        //初始化地面状态
        wasGrounded = true;
        isGround = true;
    }

    private void Update()
    {
        wasGrounded = isGround;
        CheckGround();
        Move();
        CheckAndPlayLandSound();
        PlayFootStepSound();
    }

    /// <summary>
    /// 移动
    /// </summary>
    public void Move()
    {
        float h = Input.GetAxis("Horizontal");//水平输入
        float v = Input.GetAxis("Vertical");//垂直输入

        //处理奔跑/步行状态切换
        isRun = Input.GetKey(runinputName);
        isWalk = (Mathf.Abs(h) > 0.1f || Mathf.Abs(v) > 0.1f); //增加死区避免微小输入触发
        speed = isRun ? runSpeed : walkSpeed;

        //计算移动方向
        moveDirection = (transform.right * h + transform.forward * v).normalized;

        if (isGround)
        {
            //在地面时保持轻微向下的速度，确保贴合地面（防止浮空）
            velocity.y = -2f;
            Jump();
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
            isJump = false;
            if (audioSource.loop && audioSource.isPlaying)
            {
                audioSource.Pause();
            }
        }
        Vector3 totalDisplacement = moveDirection * speed;

        //斜坡处理：在斜坡上添加向下的附着力
        if (OnSlope())
        {
            totalDisplacement += Vector3.down * characterController.height / 2 * slopeForce;
        }

        //添加垂直速度到总位移
        totalDisplacement += velocity;
        characterController.Move(totalDisplacement * Time.deltaTime);
    }

    /// <summary>
    /// 跳跃逻辑（优化：添加跳跃时停止落地声协程，避免声音重叠）
    /// </summary>
    public void Jump()
    {
        //检测跳跃按键按下
        isJump = Input.GetButtonDown(jumpinputName);

        if (isJump)
        {
            //停止正在播放的落地声协程
            if (landSoundCoroutine != null)
            {
                StopCoroutine(landSoundCoroutine);
                landSoundCoroutine = null;
            }

            //计算跳跃初始速度
            velocity.y = Mathf.Sqrt(jumpforce * -2f * gravity);

            //播放跳跃音效
            if (audioSource != null && jumpSound != null)
            {
                if (audioSource.isPlaying)
                {
                    audioSource.Stop();
                }
                audioSource.loop = false;
                audioSource.volume = jumpVolume;
                audioSource.clip = jumpSound;
                audioSource.Play();
            }
        }
    }

    /// <summary>
    /// 检测落地瞬间并播放落地声音
    /// 当前在地面 + 上一帧不在地面 = 刚落地
    /// </summary>
    private void CheckAndPlayLandSound()
    {
        //1. 检测落地条件：刚从空中回到地面，且落地音效已赋值
        bool isLanding = isGround && !wasGrounded && landSound != null && audioSource != null;

        if (isLanding)
        {
            //2. 延迟播放落地声（避免与跳跃声结尾重叠，优化听觉体验）
            if (landSoundCoroutine != null)
            {
                StopCoroutine(landSoundCoroutine);
            }
            landSoundCoroutine = StartCoroutine(PlayLandSoundWithDelay());
        }
        //3. 非落地状态时，清除协程引用
        else if (!isGround && landSoundCoroutine != null)
        {
            StopCoroutine(landSoundCoroutine);
            landSoundCoroutine = null;
        }
    }

    /// <summary>
    /// 延迟播放落地声音的协程
    /// </summary>
    private IEnumerator PlayLandSoundWithDelay()
    {
        //等待设定的延迟时间
        yield return new WaitForSeconds(landSoundDelay);

        if (isGround)
        {
            if (audioSource.isPlaying)
            {
                audioSource.Stop();
            }

            //设置并播放落地声
            audioSource.loop = false;
            audioSource.volume = landVolume;
            audioSource.clip = landSound;
            audioSource.Play();
        }

        //协程结束，清除引用
        landSoundCoroutine = null;
    }

    /// <summary>
    /// 播放脚步声
    /// </summary>
    public void PlayFootStepSound()
    {
        bool shouldPlayFootstep = isGround
                                && moveDirection.sqrMagnitude > 0.09f
                                && !isJump
                                && (audioSource.clip != landSound || !audioSource.isPlaying);

        if (shouldPlayFootstep)
        {
            //切换步行/奔跑音效
            AudioClip targetClip = isRun ? runningSound : walkingSound;
            if (audioSource.clip != targetClip)
            {
                audioSource.Stop();
                audioSource.clip = targetClip;
                audioSource.loop = true;//恢复循环模式
                audioSource.volume = footstepVolume;
            }

            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
        else if (audioSource.loop && audioSource.isPlaying)
        {
            audioSource.Pause();
        }
    }

    /// <summary>
    /// 地面检测
    /// </summary>
    public void CheckGround()
    {
        //检测地面检测点周围是否有地面图层
        bool sphereCheck = Physics.CheckSphere(groundCheck.position, groundDistance, groundMash);
        isGround = sphereCheck && characterController.isGrounded;
    }

    /// <summary>
    /// 斜坡检测
    /// </summary>
    public bool OnSlope()
    {
        if (isJump) return false;

        RaycastHit hit;
        //从角色中心向下发射射线，检测是否在斜坡上
        if (Physics.Raycast(transform.position, Vector3.down, out hit, characterController.height / 2 * slopeForceRayLength))
        {
            //地面法线与垂直方向夹角大于1度，视为斜坡
            return Vector3.Angle(hit.normal, Vector3.up) > 1f;
        }
        return false;
    }

    private void OnDestroy()
    {
        if (landSoundCoroutine != null)
        {
            StopCoroutine(landSoundCoroutine);
        }
    }
}
