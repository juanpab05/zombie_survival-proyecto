using UnityEngine;

public class ZombieAttack : MonoBehaviour
{
    [SerializeField] private int damage;

    private BoxCollider hitbox;

    public GameObject impactSoundGameObject;
    private AudioSource impactSound;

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
        Debug.Log("Hit player");
        if (!hitbox.enabled || !other.CompareTag("Player"))
        {
            return;
        }

        //Extraer healthsystem
        //ZombieController zombieController = other.GetComponentInParent<ZombieController>();
        /*if (zombieController == null)
        {
            Debug.LogError("ZombieController is missing from the hit zombie.", other);
            return;
        }*/

        HealthSystem player = other.GetComponentInParent<HealthSystem>();
        if (player == null || player.IsDead)
        {
            return;
        }

        player.TakeDamage(damage);
        impactSound.Play(0);
        SetMeleeHitboxEnabled(false);
        /*SendMessageUpwards(
            "EndMeleeAttack",
            SendMessageOptions.DontRequireReceiver);*/
    }

    private void EnableMeleeHitbox()
    {
        SetMeleeHitboxEnabled(true);
    }

    private void DisableMeleeHitbox()
    {
        SetMeleeHitboxEnabled(false);
    }

    private void SetMeleeHitboxEnabled(bool enabled)
    {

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
