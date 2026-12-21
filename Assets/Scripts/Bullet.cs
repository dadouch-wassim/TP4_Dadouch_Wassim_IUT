using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 30f;
    public int damage = 50;
    public float lifeTime = 7f;

    public string targetTag;   
    public Transform owner;    

    void Start()
    {
        Collider myCol = GetComponent<Collider>();
        if (owner != null)
        {
            foreach (Collider c in owner.GetComponentsInChildren<Collider>())
                Physics.IgnoreCollision(myCol, c);
        }

        GetComponent<Rigidbody>().AddForce(transform.forward * speed, ForceMode.VelocityChange);
        Destroy(gameObject, lifeTime);   
    }

    void OnCollisionEnter(Collision collision)
    {
        Health h = collision.collider.GetComponentInParent<Health>();
        if (h != null && h.CompareTag(targetTag))
            h.TakeDamage(damage);

        Destroy(gameObject);
    }
}
