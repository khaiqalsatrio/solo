using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public int Score { get; private set; }
    public int Combo { get; private set; }
    public int HighScore { get; private set; }
    public event Action<int, int> OnScoreChanged; // (skor, highScore)

    void Awake() { HighScore = SaveData.HighScore; }

    public void AddPlacement(int cellCount)
    {
        Score += cellCount;
        Notify();
    }

    public int AddLines(int lines)
    {
        Combo++;
        int points = 10 * lines * lines * Combo;
        Score += points;
        Notify();
        return points;
    }

    public void ResetCombo() { Combo = 0; }

    void Notify()
    {
        if (Score > HighScore)
        {
            HighScore = Score;
            SaveData.HighScore = HighScore;
        }
        OnScoreChanged?.Invoke(Score, HighScore);
    }
}