using UnityEngine;
using System.Collections;
using System.Security.Cryptography.X509Certificates;

public class StaminaSystem : MonoBehaviour
{
    [SerializeField] private RectTransform staminaBar;
    [SerializeField] private float stamina = 100;
    [SerializeField] private float meleeAttackStamina = 10;
    [SerializeField] private float jumpStamina = 20;
    [SerializeField] private float sprintStamina = 5;
    [SerializeField] private float coolDownDuration = 1.0f;

    private float currentStamina;
    private bool isSprinting;
    private bool isAttacking;
    private bool isJumping;
    private Coroutine regenStaminaRoutine;
    private Coroutine checkStaminaRoutine;
    private MeleeAttack meleeAttackComp;

    public float barWidth = 200f;
    public float barHeight = 50f;

    private Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        meleeAttackComp = GetComponent<MeleeAttack>();
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log($"Stamina: {stamina}");
        //isAttacking = anim.SetTrigger("Attack");
        float totalDecreaseAmmount = 0;
        isSprinting = anim.GetBool("Sprint");
        if (isSprinting)
        {
            totalDecreaseAmmount += sprintStamina;
        }
        isAttacking = meleeAttackComp._isAttacking;
        if (isAttacking)
        {
           totalDecreaseAmmount += meleeAttackStamina;
        } 
        isJumping = anim.GetBool("Jump");
        if (isJumping)
        {
            totalDecreaseAmmount += jumpStamina;
        }
        
        
        if (totalDecreaseAmmount>0 && checkStaminaRoutine == null)
        {
            checkStaminaRoutine = StartCoroutine(WaitCheckCoolDown(1.0f, totalDecreaseAmmount));
            //stamina -= 10;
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
            stamina += 10;
            yield return new WaitForSeconds(0.1f);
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
