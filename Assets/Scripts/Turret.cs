using System.Collections;
using UnityEngine;

public class Turret : MonoBehaviour
{
    public Transform head;              
    public Transform bulletSpawn;       
    public GameObject bulletPrefab;     

    public float detectionRange = 30f;
    public float rotationSpeed = 3f;
    public float fireDelay = 1.5f;

    private Transform _player;
    private bool _canFire = true;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Tank");
        if (p != null) _player = p.transform;
    }

    void Update()
    {
        if (_player == null) return;   

        Vector3 dir = _player.position - head.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.01f || dir.magnitude > detectionRange) return;

        head.rotation = Quaternion.Slerp(head.rotation, Quaternion.LookRotation(dir), rotationSpeed * Time.deltaTime);

        Vector3 origin = bulletSpawn.position;
        Vector3 toPlayer = (_player.position + Vector3.up * 0.5f) - origin;

        RaycastHit hit;
        if (Physics.Raycast(origin, toPlayer.normalized, out hit, detectionRange))
        {
            Health h = hit.collider.GetComponentInParent<Health>();
            bool aimed = Vector3.Angle(head.forward, dir) < 15f;

            if (h != null && h.isPlayer && aimed && _canFire)
                StartCoroutine(Fire());
        }
    }

    private IEnumerator Fire()
    {
        _canFire = false;

        GameObject obj = Instantiate(bulletPrefab, bulletSpawn.position, Quaternion.LookRotation(head.forward));
        Bullet b = obj.GetComponent<Bullet>();
        b.targetTag = "Tank";
        b.owner = transform;

        yield return new WaitForSeconds(fireDelay);
        _canFire = true;
    }
}
