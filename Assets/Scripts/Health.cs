using UnityEngine;

public class Health : MonoBehaviour
{
    public HealthData data;    
    public bool isPlayer;       

    private bool _isDead = false;

    void Awake()
    {
        if (data == null)
        {
            Debug.LogError("Health : data manquant sur " + name);
            return;
        }

        if (!isPlayer) data = Instantiate(data);
        data.ResetHealth();
    }

    public void TakeDamage(int amount)
    {
        if (_isDead) return;

        data.health -= amount;
        if (data.health <= 0) Die();
    }

    private void Die()
    {
        _isDead = true;

        if (isPlayer)
        {
            Camera cam = GetComponentInChildren<Camera>();
            if (cam != null) cam.transform.SetParent(null);
            GameEvents.TankDestroyed();
        }
        else
        {
            GameEvents.TurretDestroyed();
        }

        Destroy(gameObject);
    }
}
