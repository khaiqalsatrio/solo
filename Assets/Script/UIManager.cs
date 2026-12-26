using System.Collections;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] TMP_Text scoreText, highScoreText, levelText, targetText;
    [SerializeField] TMP_Text comboText, levelCompleteText;
    [SerializeField] GameObject levelCompletePanel;

    void Start()
    {
        comboText.gameObject.SetActive(false);
        levelCompletePanel.SetActive(false);
    }

    public void SetScore(int score, int high)
    {
        scoreText.text = "Skor: " + score;
        highScoreText.text = "High Score: " + high;
    }

    public void SetLevel(int level, int target)
    {
        levelText.text = "Level " + level;
        targetText.text = "Target: " + target;
    }

    public IEnumerator ShowCombo(int combo, int points)
    {
        comboText.text = combo > 1 ? $"COMBO x{combo}!\n+{points}" : $"+{points}";
        comboText.gameObject.SetActive(true);
        yield return new WaitForSeconds(0.8f);
        comboText.gameObject.SetActive(false);
    }

    public IEnumerator ShowLevelComplete(int level)
    {
        levelCompleteText.text = $"LEVEL {level} SELESAI!";
        levelCompletePanel.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        levelCompletePanel.SetActive(false);
    }
}