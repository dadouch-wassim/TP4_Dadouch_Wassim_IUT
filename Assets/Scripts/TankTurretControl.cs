using System.Collections;
using UnityEngine;

public class TankTurretControl : MonoBehaviour
{
    public Transform turret;            
    public Transform bulletSpawn;       
    public GameObject bulletPrefab;     

    public float turretSpeed = 4f;
    public float fireDelay = 0.6f;

    private bool _canFire = true;
    private float _turretYaw = 0f;       

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            Cursor.lockState = CursorLockMode.None;

        float mouseX = Input.GetAxis("Mouse X") * turretSpeed;
        _turretYaw += mouseX;
        turret.Rotate(0f, mouseX, 0f, Space.World);

        if ((Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)) && _canFire)
            StartCoroutine(Fire());
    }

    private IEnumerator Fire()
    {
        _canFire = false;

        Vector3 direction = Quaternion.AngleAxis(_turretYaw, Vector3.up) * transform.forward;

        GameObject obj = Instantiate(bulletPrefab, bulletSpawn.position, Quaternion.LookRotation(direction));
        Bullet b = obj.GetComponent<Bullet>();
        b.targetTag = "Tourelle";
        b.owner = transform;

        yield return new WaitForSeconds(fireDelay);
        _canFire = true;
    }
}