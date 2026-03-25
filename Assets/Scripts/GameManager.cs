using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject gameOverUI;
    public TextMeshProUGUI timeText;

    public void GameOver()
    {
        Time.timeScale = 0f;
        gameOverUI.SetActive(true);
        Score scoreScript = FindObjectOfType<Score>();
        if (scoreScript != null)
        {
            timeText.text = "Time Survived: " + scoreScript.timeAlive.ToString("F1");
        }
    }
}