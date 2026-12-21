using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public HealthData data;     

    private Image _image;

    void Awake()
    {
        _image = GetComponent<Image>();
    }

    void OnEnable()
    {
        if (data != null) data.updated.AddListener(UpdateBar);
    }

    void OnDisable()
    {
        if (data != null) data.updated.RemoveListener(UpdateBar);
    }

    void Start()
    {
        UpdateBar();
    }

    private void UpdateBar()
    {
        _image.fillAmount = (float)data.health / data.maxHealth;
    }
}
