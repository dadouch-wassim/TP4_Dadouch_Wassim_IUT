using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Scriptable Objects/Health Data")]
public class HealthData : ScriptableObject
{
    public UnityEvent updated;

    public int maxHealth = 200;

    [SerializeField] private int _health;

    public int health
    {
        get { return _health; }
        set
        {
            _health = Mathf.Clamp(value, 0, maxHealth);
            updated?.Invoke();
        }
    }

    void OnEnable()
    {
        if (updated == null) updated = new UnityEvent();
    }

    public void ResetHealth()
    {
        health = maxHealth;
    }
}
