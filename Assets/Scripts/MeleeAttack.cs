using System.Collections;
using UnityEngine;
using StarterAssets;

public class MeleeAttack : MonoBehaviour, IAttackState
{
    private Animator anim;
    private float stamina;
    private bool isTired;
    private HealthSystem healthSystem;
    private Coroutine hitboxRoutine;
    private bool attackInProgress;

    public bool _isAttacking => attackInProgress;

    private const float MeleeHitboxDuration = 1f;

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

        if (healthSystem != null && healthSystem.IsDead)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Mouse0) && !attackInProgress && !isTired)
        {
            anim.SetTrigger("Attack");
            attackInProgress = true;
            BroadcastMessage(
                "SetMeleeHitboxEnabled",
                true,
                SendMessageOptions.DontRequireReceiver);
            hitboxRoutine = StartCoroutine(DisableMeleeHitboxAfterDelay());
        }
    }

    private IEnumerator DisableMeleeHitboxAfterDelay()
    {
        yield return new WaitForSeconds(MeleeHitboxDuration);
        EndMeleeAttack();
    }

    private void EndMeleeAttack()
    {
        if (hitboxRoutine != null)
        {
            StopCoroutine(hitboxRoutine);
            hitboxRoutine = null;
        }

        BroadcastMessage(
            "SetMeleeHitboxEnabled",
            false,
            SendMessageOptions.DontRequireReceiver);
        attackInProgress = false;
    }
}
