using UnityEngine;

public class DealDamage : MonoBehaviour
{
    [SerializeField] private int damage;
    [SerializeField] private string attackName;
    [SerializeField] private bool isWeapon;
    public GameObject impactSoundGameObject;
    private AudioSource impactSound;
    private BoxCollider hitbox;

    private void Awake()
    {
        hitbox = GetComponent<BoxCollider>();
        impactSound = impactSoundGameObject.GetComponent<AudioSource>();

        if (hitbox != null)
        {
            hitbox.enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!hitbox.enabled || !other.CompareTag("Zombie"))
        {
            return;
        }

        //Extraer zombiecontroller
        ZombieController zombieController = other.GetComponentInParent<ZombieController>();
        if (zombieController == null)
        {
            Debug.LogError("ZombieController is missing from the hit zombie.", other);
            return;
        }

        HealthSystem zombie = other.GetComponentInParent<HealthSystem>();
        if (zombie == null || zombie.IsDead)
        {
            return;
        }

        //Preguntar al zombie controller si el zombie esta alertado o no. Si no esta alertado 
        //el ataque sigiloso realiza 100 de daño y mata al zombi instantaneamente.
        float damageToDeal = zombieController.IsAlerted ? damage : (isWeapon? 100f : damage*2);
        zombie.TakeDamage(damageToDeal);
        impactSound.Play(0);
        Debug.Log($"attackName: {attackName}");

        if (attackName == "kick")
        {
            zombieController.SetStunned(1.0f, 1);
        } else
        {
            zombieController.SetStunned(0.2f, 0);
        }
        
        Debug.Log($"Melee damage: {damageToDeal}");
        
        SetMeleeHitboxEnabled(attackName, false);
        SendMessageUpwards(
            "EndMeleeAttack",
            SendMessageOptions.DontRequireReceiver);
    }

    private void EnableMeleeHitbox(string _attackName)
    {
        SetMeleeHitboxEnabled(_attackName, true);
    }

    private void DisableMeleeHitbox(string _attackName)
    {
        SetMeleeHitboxEnabled(_attackName, false);
    }

    private void SetMeleeHitboxEnabled(string _attackName, bool enabled)
    {
        if (_attackName != attackName)
        {
            return;
        }
        if (hitbox == null)
        {
            hitbox = GetComponent<BoxCollider>();
        }

        if (hitbox != null)
        {
            hitbox.enabled = enabled;
        }
    }
}
