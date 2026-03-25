using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public float timeAlive = 0f;

    void Update()
    {
        timeAlive += Time.deltaTime;
        scoreText.text = "Time: " + timeAlive.ToString("F1");
    }
}