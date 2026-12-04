
using UnityEngine;

public class PickupCube : MonoBehaviour
{
    private bool collected;

    private void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player"))
            return;

        collected = true;

        Debug.Log("Pickup Collected");

        gameObject.SetActive(false);
    }
}
