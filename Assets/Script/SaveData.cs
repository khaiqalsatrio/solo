using UnityEngine;
public static class SaveData
{
    const string HighScoreKey = "HighScore";
    const string BestLevelKey = "BestLevel";
    // Tidak disimpan ke disk, hanya dioper antar scene
    public static int LastScore;
    public static int HighScore
    {
        get => PlayerPrefs.GetInt(HighScoreKey, 0);
        set { PlayerPrefs.SetInt(HighScoreKey, value); PlayerPrefs.Save(); }
    }
    public static int BestLevel
    {
        get => PlayerPrefs.GetInt(BestLevelKey, 1);
        set { PlayerPrefs.SetInt(BestLevelKey, value); PlayerPrefs.Save(); }
    }
}