using UnityEngine;

public class CollisionLogger : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private float impluse = 5f;
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Touched" + collision.gameObject.name);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)){
            GetComponent<Rigidbody>().AddForce(Vector2.up * impluse, ForceMode.Impulse);

        }
    }
}
