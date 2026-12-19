using UnityEngine;
public class RayCastHit : MonoBehaviour
{
    [SerializeField] private LayerMask targets;
    [SerializeField] private float range = 8f;
    private Collider previous;
    private void Update()
    {
        bool found = Physics.Raycast(transform.position,
            transform.forward, out RaycastHit hit, range,
            targets, QueryTriggerInteraction.Ignore);
        Debug.DrawRay(transform.position,
     transform.forward * range, Color.green);
        Collider current = found ? hit.collider : null;
        if (current == previous) return;
        previous = current;
        Debug.Log(current != null ? current.name : "No target");
    }
}