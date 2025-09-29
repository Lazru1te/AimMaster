using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WeaponController : MonoBehaviour
{
    public PlayerMovement PM;
    public Transform shooterPoint;//射击位置

    public int bulletsMag = 30;//弹匣子弹数量
    public int range = 100;//武器射程
    public int bulletLeft = 300;//备弹数量
    public int currentBullets;//当前子弹数量

    private bool GunShootInput;

    private bool isReload;
    private bool isAiming;

    public float fireRate = 0.1f;//射速
    private float fireTimer = 0;//计时器

    public Light muzzleFlashLight; 

    [Header("键位设置")]
    [SerializeField][Tooltip("填装子弹按键")] private KeyCode reloadInputName;

    [Header("UI设置")]
    public Image CrossHairUI;
    public Text AmmoTextUI;

    private Animator anim;
    private Camera mainCamera;


    /*音频参数*/
    private AudioSource audioSource;
    public AudioClip AK47SoundClip;
    public AudioClip reloadAmmoLeftClip;
    public AudioClip reloadOutAmmoLeftClip;

    // Start is called before the first frame update
    void Start()
    {
        mainCamera = Camera.main;
        audioSource = GetComponent<AudioSource>();
        anim = GetComponent<Animator>();
        reloadInputName = KeyCode.R;
        currentBullets = bulletsMag;
    }

    // Update is called once per frame
    void Update()
    {
        GunShootInput = Input.GetMouseButton(0);
        if (GunShootInput)
        {
            GunFire();
        }
        else
        {
            muzzleFlashLight.enabled = false;
        }

        //获取是否正在播放动画的信息
        AnimatorStateInfo info = anim.GetCurrentAnimatorStateInfo(0);
        if (info.IsName("Reload") || info.IsName("ReloadNoAmmo"))
        {
            isReload = true;
        }
        else
        {
            isReload = false;
        }

        DoingAim();

        if (Input.GetKeyDown(reloadInputName) && currentBullets < bulletsMag)
        {
            Reload();
        }
        anim.SetBool("Run",PM.isRun);
        anim.SetBool("Walk", PM.isWalk);

        //通过计时器减少每秒的射击判定，从而降低射速
        if (fireTimer < fireRate)
        {
            fireTimer += Time.deltaTime;
        }
    }

    ///射击
    public void GunFire()
    {
        if(fireTimer < fireRate || currentBullets <= 0 || isReload || PM.isRun)
        {
            return;
        }
        RaycastHit hit;
        Vector3 shootDirection = shooterPoint.forward;
        if (Physics.Raycast(shooterPoint.position, shootDirection, out hit, range))//如果击中物体
        {
            Debug.Log(hit.transform.name + "打到了");
        }
        if (!isAiming)
        {
            anim.CrossFadeInFixedTime("Fire", 0.1f);//播放腰射开火动画，创建淡入淡出效果
        }
        else
        {
            anim.CrossFadeInFixedTime("Aimshoot", 0.1f);
        }

        PlayerShootSound();
        muzzleFlashLight.enabled = true;

        currentBullets--;
        

        fireTimer = 0f;
    }

    /// <summary>
    /// 填装弹药
    /// </summary>
    public void Reload()
    {
        DoReloadAnimation();
        if (bulletLeft < 0)
        {
            return;
        }

        int bulletToLoad = bulletsMag - currentBullets;//需要填装的子弹数
        int bulletToReduce = (bulletLeft > bulletToLoad) ? bulletToLoad : bulletLeft;
        bulletLeft -= bulletToReduce;
        currentBullets += bulletToReduce;
        
    }

    ///实现瞄准效果
    public void DoingAim()
    {
        if(Input.GetMouseButton(1) && !isReload && !PM.isRun)
        {
            isAiming = true;
            anim.SetBool("Aim", true);
            CrossHairUI.gameObject.SetActive(false);
            mainCamera.fieldOfView = 25;//摄像机视野变小
        }
        else
        {
            isAiming = false;
            anim.SetBool("Aim", false);
            CrossHairUI.gameObject.SetActive(true);
            mainCamera.fieldOfView = 50;
        }
    }

    /// <summary>
    /// 播放装弹动画
    /// </summary>
    public void DoReloadAnimation()
    {
        if(currentBullets > 0)
        {
            anim.Play("Reload",0,0);
            audioSource.clip = reloadAmmoLeftClip;
            audioSource.Play();
        }
        if(currentBullets == 0)
        {
            anim.Play("ReloadNoAmmo", 0, 0);
            audioSource.clip = reloadOutAmmoLeftClip;
            audioSource.Play();
        }
    }

    public void PlayerShootSound()
    {
        audioSource.clip = AK47SoundClip;
        audioSource.Play();
    }


}
