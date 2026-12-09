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
    public GameObject voiceSoundGameObject;
    private AudioSource voiceSound;
    private bool isVoiceSoundPlaying = false;
    public GameObject attackVoiceSoundGameObject;
    private AudioSource attackVoiceSound;
    public GameObject painVoiceSoundGameObject;
    private AudioSource painVoiceSound;
    public GameObject shortPainVoiceSoundGameObject;
    private AudioSource shortPainVoiceSound;
    public GameObject leftAttackGameObject;
    private BoxCollider leftAttackHitbox;
    public GameObject rightAttackGameObject;
    private BoxCollider rightAttackHitbox;
    public GameObject kickGameObject;
    private BoxCollider kickHitbox;
    private int attackToRealize;
    private BoxCollider currentAttackHitbox;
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
    //[SerializeField] private float stunTime = 1.0f;
    [SerializeField] private float damage = 20f;
    [SerializeField] private float attackCooldown = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        zombieHitbox = GetComponent<CapsuleCollider>();
        zombieRigidbody = GetComponent<Rigidbody>();
        navZombie= GetComponent<NavMeshAgent>();

        leftAttackHitbox = leftAttackGameObject.GetComponent<BoxCollider>();
        rightAttackHitbox = rightAttackGameObject.GetComponent<BoxCollider>();
        kickHitbox = kickGameObject.GetComponent<BoxCollider>();

        voiceSound = voiceSoundGameObject.GetComponent<AudioSource>();
        //voiceSound.loop = true;
        attackVoiceSound = attackVoiceSoundGameObject.GetComponent<AudioSource>();
        painVoiceSound = painVoiceSoundGameObject.GetComponent<AudioSource>();
        shortPainVoiceSound = shortPainVoiceSoundGameObject.GetComponent<AudioSource>();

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

        anim.SetBool("isAlerted", isAlerted);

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
            return;
        }

        if (navZombie == null || !navZombie.isActiveAndEnabled || !navZombie.isOnNavMesh)
        {
            //anim.SetFloat("Speed", 0.0f);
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
            if (!voiceSound.isPlaying && !attackVoiceSound.isPlaying && 
                !painVoiceSound.isPlaying && !shortPainVoiceSound.isPlaying && !isDead)
            {
              voiceSound.Play(0);
            }
            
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
            voiceSound.Stop();
        }

        //DetectPlayerHit();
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
        voiceSound.Stop();
        attackVoiceSound.Stop();
        painVoiceSound.Stop();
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


        DeactivateAttackHitbox();
        

        if (zombieHitbox != null)
        {
            disableZombieHitboxRoutine = StartCoroutine(DisableZombieHitboxAfterDelay());
        }
    }

    // attackType = tipo de ataque recibido por el zombi: 0 = puño (aturdimiento leve), 1 = patada (aturdimiento largo)
    public void SetStunned(float stunTime, int attackType)
    {
        if (isDead)
        {
            return;
        }

        isStunned = true;
        voiceSound.Stop();
        attackVoiceSound.Stop();
        if (!painVoiceSound.isPlaying && !shortPainVoiceSound.isPlaying)
        {
            if (attackType == 0)
            {
                shortPainVoiceSound.Play(0);
            }
            if (attackType == 1)
            {
                painVoiceSound.Play(0);  
            }
        }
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

        stunRoutine = StartCoroutine(EndStunAfterDelay(stunTime));
    }

    private IEnumerator EndStunAfterDelay(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        isStunned = false;
        anim.SetBool("Stunned", false);
        stunRoutine = null;
    }

    private IEnumerator PerformAttack()
    {
        attackToRealize = Random.Range(0, 3);
        switch (attackToRealize)
        {
            case 0:
            anim.SetTrigger("LeftAttack");
            currentAttackHitbox = leftAttackHitbox;
            break;

            case 1:
            anim.SetTrigger("RightAttack");
            currentAttackHitbox = rightAttackHitbox;
            break;

            case 2:
            anim.SetTrigger("Kick");
            currentAttackHitbox = kickHitbox;
            break;
        }

        voiceSound.Stop();

        //if (!isAttackVoiceSoundPlaying)
        if (!attackVoiceSound.isPlaying)
        {
            attackVoiceSound.Play(0);
            //isAttackVoiceSoundPlaying = true;
        }

        yield return null;

        while (!isDead && !(anim.GetCurrentAnimatorStateInfo(0).IsName("LeftAttack") 
                            || anim.GetCurrentAnimatorStateInfo(0).IsName("RightAttack") 
                            || anim.GetCurrentAnimatorStateInfo(0).IsName("Kick")))
        {
            yield return null;
        }

        if (!isDead && currentAttackHitbox != null)
        {
            ActivateAttackHitbox();
        }

        while (!isDead && (anim.GetCurrentAnimatorStateInfo(0).IsName("LeftAttack") 
                            || anim.GetCurrentAnimatorStateInfo(0).IsName("RightAttack") 
                            || anim.GetCurrentAnimatorStateInfo(0).IsName("Kick")))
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
        //attackHitbox.enabled = true;
        currentAttackHitbox.enabled = true;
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

        /*if (attackHitbox != null)
        {
            attackHitbox.enabled = false;
        }*/
        currentAttackHitbox.enabled = false;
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

}
