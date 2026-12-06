using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public int damage = 1;
    public float cooldown = 1f;

    private float nextDamageTime;

    private void OnTriggerStay(Collider other)
    {
        PlayerHealth health =
            other.GetComponentInParent<PlayerHealth>();

        if (health == null)
            return;

        if (Time.time < nextDamageTime)
            return;

        health.TakeDamage(damage);

        nextDamageTime = Time.time + cooldown;
    }
}
