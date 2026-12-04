
using UnityEngine;

public class StarPickup : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        StarManager.instance.AddStar();

        Destroy(gameObject);
    }
}
