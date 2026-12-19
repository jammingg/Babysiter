using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private BabyCounter babyCounter;
    [SerializeField] private GameObject gameOverPanel;

    private void OnEnable()
    {
        babyCounter.onGameOver.AddListener(ShowGameOver);
    }

    private void OnDisable()
    {
        babyCounter.onGameOver.RemoveListener(ShowGameOver);
    }

    private void ShowGameOver()
    {

        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;

    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}