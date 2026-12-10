using System.Collections;
using UnityEngine;
using StarterAssets;

public class MeleeAttack : MonoBehaviour, IAttackState
{
    private Animator anim;
    private float stamina;
    private bool isTired;
    private bool isCrouching;
    private bool isJumping;
    private int currentItem;
    private HealthSystem healthSystem;
    private Coroutine hitboxRoutine;
    private string attackName;
    private bool attackInProgress;
    private bool kickInProgress;

    public bool _isAttacking => attackInProgress;
    public bool _isKicking => kickInProgress;

    private const float MeleeHitboxDuration = 0.7f;
    private const float MeleeHitboxDelay = 0.3f;
    private const float KickHitboxDuration = 0.5f;
    private const float KickHitboxDelay = 0.2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        healthSystem = GetComponent<HealthSystem>();
    }

    // Update is called once per frame
    void Update()
    {
        stamina = anim.GetFloat("Stamina");
        isTired = stamina<=10;
        isCrouching = anim.GetBool("Crouching");
        isJumping = anim.GetBool("Jump");
        currentItem = anim.GetInteger("CurrentItem");

        if (healthSystem != null && healthSystem.IsDead)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Q) && !attackInProgress && !kickInProgress && !isTired && !isCrouching && !isJumping)
        {
            anim.SetTrigger("Kick");
            //kickHitbox.enabled = true;    
            kickInProgress = true;
            attackName = "kick";
            hitboxRoutine = StartCoroutine(DisableMeleeHitboxAfterDelay(KickHitboxDelay, KickHitboxDuration));
        }

        if (currentItem!=2 && Input.GetKeyDown(KeyCode.Mouse0) && !attackInProgress && !kickInProgress && !isTired && !isJumping)
        {
            anim.SetTrigger("Attack");
            attackInProgress = true;

            switch (currentItem)
            {
                case 0:
                    attackName = "punch";
                    break;
                case 1:
                    attackName = "machete";
                    break;
            }
            hitboxRoutine = StartCoroutine(DisableMeleeHitboxAfterDelay(MeleeHitboxDelay, MeleeHitboxDuration)); 
        }
    }

    private IEnumerator DisableMeleeHitboxAfterDelay(float delay, float duration)
    {
        yield return new WaitForSeconds(delay);
        BroadcastMessage(
            "EnableMeleeHitbox",
            attackName,
            SendMessageOptions.DontRequireReceiver);
        yield return new WaitForSeconds(duration);
        EndMeleeAttack();
    }

    private void EndMeleeAttack()
    {
        if (hitboxRoutine != null)
        {
            StopCoroutine(hitboxRoutine);
            hitboxRoutine = null;
        }
        kickInProgress = false;
        attackInProgress = false;

        BroadcastMessage(
            "DisableMeleeHitbox",
            attackName,
            SendMessageOptions.DontRequireReceiver);
    }
}
