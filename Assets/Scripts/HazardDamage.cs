
using UnityEngine;

public class HazardDamage : MonoBehaviour
{
    public int damage = 1;
    public float damageCooldown = 1f;

    private float nextDamageTime = 0f;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (Time.time >= nextDamageTime)
            {
                PlayerHealth health =
                    other.GetComponent<PlayerHealth>();

                if (health != null)
                {
                    health.TakeDamage(damage);

                    nextDamageTime =
                        Time.time + damageCooldown;
                }
            }
        }
    }
}
