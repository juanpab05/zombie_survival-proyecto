using UnityEngine;
using System.Collections;
using System.Security.Cryptography.X509Certificates;
using StarterAssets;

public class StaminaSystem : MonoBehaviour
{
    [SerializeField] private RectTransform staminaBar;
    public GameObject tiredSoundGameObject;
    private AudioSource tiredSound;
    [SerializeField] private float stamina = 100;
    [SerializeField] private float staminaRegeneration = 10;
    [SerializeField] private float staminaRegenerationCrouch = 20;
    [SerializeField] private float meleeAttackStamina = 10;
    [SerializeField] private float kickStamina = 5;
    [SerializeField] private float jumpStamina = 20;
    [SerializeField] private float sprintStamina = 5;
    [SerializeField] private float coolDownDuration = 1.0f;
    private float currentStamina;
    private bool isSprinting;
    private bool isAttacking;
    private bool isKicking;
    private bool isJumping;

    private bool isCrouching;
    private Coroutine regenStaminaRoutine;
    private Coroutine checkStaminaRoutine;
    private ThirdPersonController thirdPersonController;
    private MeleeAttack meleeAttack;

    public float barWidth = 200f;
    public float barHeight = 50f;

    private Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        thirdPersonController = GetComponent<ThirdPersonController>();
        meleeAttack = GetComponent<MeleeAttack>();
        tiredSound = tiredSoundGameObject.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log($"Stamina: {stamina}");
        if (!tiredSound.isPlaying && stamina <= 10)
        {
            tiredSound.Play(0);
        }
        float totalDecreaseAmmount = 0;
        isCrouching = anim.GetBool("Crouching");
        isSprinting = anim.GetBool("Sprint");
        isJumping = anim.GetBool("Jump");
        //isAttacking = thirdPersonController != null && thirdPersonController.IsAttacking;
        if (meleeAttack)
        {
            isAttacking = meleeAttack._isAttacking;
            isKicking = meleeAttack._isKicking;
        }

        if (isSprinting)
        {
            totalDecreaseAmmount += sprintStamina;
        }
        
        //isAttacking = anim.GetBool("Attack");
        if (isAttacking)
        {
           totalDecreaseAmmount += meleeAttackStamina;
        } 
        
        if (isJumping)
        {
            totalDecreaseAmmount += jumpStamina;
        }

        if (isKicking)
        {
            totalDecreaseAmmount += kickStamina;
        }
        
        
        if (totalDecreaseAmmount>0 && checkStaminaRoutine == null)
        {
            checkStaminaRoutine = StartCoroutine(WaitCheckCoolDown(1.0f, totalDecreaseAmmount));
        }
        anim.SetFloat("Stamina", stamina);
        updateStaminaBar(stamina);
        if (stamina < 100 && regenStaminaRoutine == null)
        {
            regenStaminaRoutine = StartCoroutine(WaitRegenCoolDown());
        }
    }

    private IEnumerator WaitCheckCoolDown(float waitTime, float decreaseAmmount)
    {
        
        yield return new WaitForSeconds(waitTime);
        DecreaseStamina(decreaseAmmount);
    }

    private void DecreaseStamina(float ammount)
    {
        if (checkStaminaRoutine != null)
        {
            StopCoroutine(checkStaminaRoutine);
            checkStaminaRoutine = null;
        }
        stamina -= ammount;
    }

    private IEnumerator WaitRegenCoolDown()
    {
        currentStamina = stamina;
        yield return new WaitForSeconds(coolDownDuration);
        if (currentStamina == stamina)
        {

            yield return RegenerateStamina();
            
            
        }
        regenStaminaRoutine = null;
    }

    private IEnumerator RegenerateStamina()
    {
        while (stamina < 100 && currentStamina == stamina)
        {
            if (isCrouching)
            {
              stamina += staminaRegenerationCrouch;  
            }
            else
            {
                stamina += staminaRegeneration;
            }
            
            yield return new WaitForSeconds(0.1f);
        }
        if(stamina > 100)
        {
            stamina = 100;
        }
    }

    public void updateStaminaBar(float h)
    {
        if (staminaBar == null)
        {
            return;
        }

        float newWidth = (Mathf.Clamp(h, 0f, 100f) / 100f) * barWidth;

        staminaBar.sizeDelta = new Vector2(newWidth, barHeight);

    }

    
}
