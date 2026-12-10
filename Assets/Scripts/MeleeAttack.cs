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

    void Start()
    {
        anim = GetComponent<Animator>();
        healthSystem = GetComponent<HealthSystem>();
    }

    void Update()
    {
        stamina = anim.GetFloat("Stamina");
        isTired = stamina <= 10;
        isCrouching = anim.GetBool("Crouching");
        isJumping = anim.GetBool("Jump");

        if (healthSystem != null && healthSystem.IsDead)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Q) && !attackInProgress && !kickInProgress && !isTired && !isCrouching && !isJumping)
        {
            anim.SetTrigger("Kick");
            kickInProgress = true;
            attackName = "kick";
            hitboxRoutine = StartCoroutine(DisableMeleeHitboxAfterDelay(KickHitboxDelay, KickHitboxDuration));
        }

        // Solo ataca con clic izquierdo si está desarmado (0) o con machete (1)
        int currentWeapon = anim.GetInteger("weapon");
        bool canAttackWithLeftClick = (currentWeapon == 0 || currentWeapon == 1);

        if (canAttackWithLeftClick && Input.GetKeyDown(KeyCode.Mouse0) && !attackInProgress && !kickInProgress && !isTired && !isJumping)
        {
            anim.SetTrigger("Attack");
            attackInProgress = true;
            attackName = "punch";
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