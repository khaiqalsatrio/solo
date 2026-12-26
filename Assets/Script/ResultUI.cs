using TMPro;
using UnityEngine;

// Dipakai di scene GameOver dan Win
public class ResultUI : MonoBehaviour
{
    [SerializeField] TMP_Text scoreText, highScoreText;

    void Start()
    {
        scoreText.text = "Skor: " + SaveData.LastScore;
        highScoreText.text = "High Score: " + SaveData.HighScore;
    }
}