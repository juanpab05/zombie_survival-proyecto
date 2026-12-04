using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using StarterAssets;

public class ZombieController : MonoBehaviour
{   
    public float lookRadius = 10f;

    public float alertRadiusUncrouched = 2f;

    public float attackRange = 1.0f;

    [SerializeField] private float visionAngle = 150f;

    Transform target;
    private ThirdPersonController playerController;
    NavMeshAgent navZombie;

    private bool isAlerted = false;

    private Animator anim;
    private BoxCollider attackHitbox;
    private CapsuleCollider zombieHitbox;
    private Rigidbody zombieRigidbody;
    private bool isDead;
    private bool isStunned;
    private bool attackInProgress;
    private Coroutine stunRoutine;
    private Coroutine disableAttackHitboxRoutine;
    private Coroutine disableZombieHitboxRoutine;
    private bool hasHitPlayer;

    public bool IsAlerted => isAlerted;

    [SerializeField] private float attackHitboxDuration = 0.3f;
    [SerializeField] private float attackHitboxDelay = 0.3f;
    [SerializeField] private float stunTime = 1.0f;
    [SerializeField] private float damage = 20f;
    [SerializeField] private float attackCooldown = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        zombieHitbox = GetComponent<CapsuleCollider>();
        zombieRigidbody = GetComponent<Rigidbody>();
        if (zombieRigidbody != null)
        {
            zombieRigidbody.isKinematic = true;
            zombieRigidbody.useGravity = false;
        }

        if (PlayerManager.instance == null)
        {
            Debug.LogError("PlayerManager instance was not found.", this);
            enabled = false;
            return;
        }

        if (PlayerManager.instance.Player == null)
        {
            Debug.LogError("Player is not assigned in PlayerManager.", this);
            enabled = false;
            return;
        }

        target = PlayerManager.instance.Player.transform;
        playerController = target.GetComponentInChildren<ThirdPersonController>();
        if (playerController == null)
        {
            Debug.LogError("ThirdPersonController is missing from the player.", this);
        }

        navZombie= GetComponent<NavMeshAgent>();
        attackHitbox = GetComponent<BoxCollider>();

        if (attackHitbox == null)
        {
            attackHitbox = GetComponentInChildren<BoxCollider>(true);
        }

        if (attackHitbox != null)
        {
            attackHitbox.isTrigger = true;
            attackHitbox.enabled = false;
        }
        else
        {
            Debug.LogError("Zombie attack BoxCollider was not found on this zombie or its bones.", this);
        }

        if (navZombie == null)
        {
            Debug.LogError("NavMeshAgent is missing from this zombie.", this);
            enabled = false;
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (isDead)
        {
            return;
        }

        if (isStunned)
        {
            if (navZombie != null && navZombie.isActiveAndEnabled && navZombie.isOnNavMesh)
            {
                navZombie.isStopped = true;
                navZombie.velocity = Vector3.zero;
            }

            anim.SetFloat("Speed", 0.0f);
            return;
        }

        if (target == null)
        {
            //anim.SetFloat("Speed", 0.0f);
            return;
        }

        if (navZombie == null || !navZombie.isActiveAndEnabled || !navZombie.isOnNavMesh)
        {
            anim.SetFloat("Speed", 0.0f);
            return;
        }

        float distance = Vector3.Distance(target.position, transform.position);
        bool isUncrouchedPlayerNearby = playerController != null &&
            !playerController.IsCrouching &&
            distance <= alertRadiusUncrouched;

        if ((distance <= lookRadius && (IsPlayerInVision() || isAlerted)) ||
            isUncrouchedPlayerNearby)
        {
            isAlerted = true;
            if (distance <= attackRange && !attackInProgress)
            {
                navZombie.isStopped = true;
                navZombie.ResetPath();

                Vector3 direction = target.position - transform.position;
                direction.y = 0f;
                if (direction.sqrMagnitude > 0.001f)
                {
                    transform.rotation = Quaternion.LookRotation(direction);
                }

                attackInProgress = true;
                StartCoroutine(PerformAttack());
            }
            else if (distance > attackRange)
            {
                navZombie.isStopped = false;
                navZombie.SetDestination(target.position);
            }
        }
        else
        {
            navZombie.isStopped = true;
            navZombie.ResetPath();
            isAlerted = false;
        }

        DetectPlayerHit();
        anim.SetFloat("Speed", navZombie.velocity.magnitude);
    }

    private bool IsPlayerInVision()
    {
        Vector3 directionToPlayer = target.position - transform.position;
        directionToPlayer.y = 0f;

        Vector3 forward = transform.forward;
        forward.y = 0f;

        if (directionToPlayer.sqrMagnitude <= 0.001f)
        {
            return true;
        }

        return forward.sqrMagnitude > 0.001f &&
            Vector3.Angle(forward, directionToPlayer) <= visionAngle * 0.5f;
    }

    public void SetDead(bool dead)
    {
        isDead = dead;

        if (!isDead)
        {
            return;
        }

        /*if (anim != null)
        {
            anim.SetFloat("Speed", 0.0f);
        }*/

        if (navZombie != null && navZombie.isActiveAndEnabled)
        {
            if (navZombie.isOnNavMesh)
            {
                navZombie.isStopped = true;
                navZombie.ResetPath();
                navZombie.velocity = Vector3.zero;
            }

            navZombie.speed = 0f;
        }

        if (zombieRigidbody != null)
        {
            if (!zombieRigidbody.isKinematic)
            {
                zombieRigidbody.linearVelocity = Vector3.zero;
                zombieRigidbody.angularVelocity = Vector3.zero;
            }
            zombieRigidbody.isKinematic = true;
        }

        if (attackHitbox != null)
        {
            DeactivateAttackHitbox();
        }

        if (zombieHitbox != null)
        {
            disableZombieHitboxRoutine = StartCoroutine(DisableZombieHitboxAfterDelay());
        }
    }

    public void SetStunned()
    {
        if (isDead)
        {
            return;
        }

        isStunned = true;
        anim.SetBool("Stunned", true);
        if (navZombie != null && navZombie.isActiveAndEnabled && navZombie.isOnNavMesh)
        {
            navZombie.isStopped = true;
            navZombie.ResetPath();
            navZombie.velocity = Vector3.zero;
        }

        anim.SetFloat("Speed", 0.0f);
        
        if (stunRoutine != null)
        {
            StopCoroutine(stunRoutine);
        }

        stunRoutine = StartCoroutine(EndStunAfterDelay());
    }

    private IEnumerator EndStunAfterDelay()
    {
        yield return new WaitForSeconds(stunTime);
        isStunned = false;
        anim.SetBool("Stunned", false);
        stunRoutine = null;
    }

    private IEnumerator PerformAttack()
    {
        anim.SetTrigger("Attack");
        yield return null;

        while (!isDead && !anim.GetCurrentAnimatorStateInfo(0).IsName("Attack"))
        {
            yield return null;
        }

        if (!isDead && attackHitbox != null)
        {
            ActivateAttackHitbox();
        }

        while (!isDead && anim.GetCurrentAnimatorStateInfo(0).IsName("Attack"))
        {
            yield return null;
        }

        if (!isDead)
        {
            yield return new WaitForSeconds(attackCooldown);
        }

        attackInProgress = false;
    }

    private void ActivateAttackHitbox()
    {
        hasHitPlayer = false;
        //attackHitbox.enabled = true;

        if (disableAttackHitboxRoutine != null)
        {
            StopCoroutine(disableAttackHitboxRoutine);
        }

        disableAttackHitboxRoutine = StartCoroutine(DisableAttackHitboxAfterDelay());
    }

    private IEnumerator DisableAttackHitboxAfterDelay()
    {
        yield return new WaitForSeconds(attackHitboxDelay);
        attackHitbox.enabled = true;
        yield return new WaitForSeconds(attackHitboxDuration);
        DeactivateAttackHitbox();
    }

    private void DeactivateAttackHitbox()
    {
        if (disableAttackHitboxRoutine != null)
        {
            StopCoroutine(disableAttackHitboxRoutine);
            disableAttackHitboxRoutine = null;
        }

        if (attackHitbox != null)
        {
            attackHitbox.enabled = false;
        }
        hasHitPlayer = false;
    }

    private IEnumerator DisableZombieHitboxAfterDelay()
    {
        yield return new WaitForSeconds(2.0f);
        DeactivateZombieHitbox();
    }

    private void DeactivateZombieHitbox()
    {
        if (disableZombieHitboxRoutine != null)
        {
            StopCoroutine(disableZombieHitboxRoutine);
            disableZombieHitboxRoutine = null;
        }

        if (zombieHitbox != null)
        {
            zombieHitbox.enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        TryDamagePlayer(other);
    }

    private void DetectPlayerHit()
    {
        if (attackHitbox == null || !attackHitbox.enabled)
        {
            return;
        }

        Collider[] overlaps = Physics.OverlapBox(
            attackHitbox.bounds.center,
            attackHitbox.bounds.extents,
            attackHitbox.transform.rotation,
            ~0,
            QueryTriggerInteraction.Collide);

        foreach (Collider overlap in overlaps)
        {
            TryDamagePlayer(overlap);
            if (hasHitPlayer)
            {
                break;
            }
        }
    }

    private void TryDamagePlayer(Collider other)
    {
        if (attackHitbox == null || !attackHitbox.enabled || hasHitPlayer)
        {
            return;
        }

        HealthSystem playerHealth = other.GetComponentInParent<HealthSystem>();
        if (playerHealth == null || !playerHealth.CompareTag("Player") || playerHealth.IsDead)
        {
            return;
        }

        hasHitPlayer = true;
        playerHealth.TakeDamage(damage);
        DeactivateAttackHitbox();
    }
}
