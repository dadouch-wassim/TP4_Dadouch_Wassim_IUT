using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject winText;      
    public GameObject loseText;     

    private int _turretsLeft;
    private bool _gameOver = false;

    void OnEnable()
    {
        GameEvents.OnTankDestroyed += Lose;
        GameEvents.OnTurretDestroyed += TurretDown;
    }

    void OnDisable()
    {
        GameEvents.OnTankDestroyed -= Lose;
        GameEvents.OnTurretDestroyed -= TurretDown;
    }

    void Start()
    {
        _turretsLeft = GameObject.FindGameObjectsWithTag("Tourelle").Length;
        winText.SetActive(false);
        loseText.SetActive(false);
    }

    private void TurretDown()
    {
        if (_gameOver) return;

        _turretsLeft--;
        if (_turretsLeft <= 0)
        {
            _gameOver = true;
            winText.SetActive(true);
            Restart();
        }
    }

    private void Lose()
    {
        if (_gameOver) return;
        _gameOver = true;
        loseText.SetActive(true);
        Restart();
    }

    private void Restart()
    {
        Invoke(nameof(ReloadScene), 3f);
    }

    private void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
