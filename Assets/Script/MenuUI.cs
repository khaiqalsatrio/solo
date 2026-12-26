using TMPro;
using UnityEngine;
public class MenuUI : MonoBehaviour
{
    [SerializeField] TMP_Text highScoreText;
    void Start()
    {
        highScoreText.text =
        $"High Score: {SaveData.HighScore} | Level Terbaik: {SaveData.BestLevel}";
    }
}
