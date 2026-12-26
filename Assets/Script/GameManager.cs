using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] GridManager grid;
    [SerializeField] BlockSpawner spawner;
     [SerializeField] ScoreManager score;
    [SerializeField] UIManager ui;
    [SerializeField] int[] levelTargets = { 500, 1000, 2000 };
    [SerializeField] int[] prefilledCells = { 0, 5, 7 };

    public bool IsBusy { get; private set; } = true;
    int level;

    void Awake() { Instance = this; }

    void Start()
    {
        score.OnScoreChanged += ui.SetScore;
        ui.SetScore(0, score.HighScore);
        StartLevel(0);
    }

    void OnDestroy()
    {
        if (score != null && ui != null) score.OnScoreChanged -= ui.SetScore;
    }

    void StartLevel(int index)
    {
        level = index;
        SaveData.BestLevel = Mathf.Max(SaveData.BestLevel, level + 1);
        grid.ResetGrid();
        grid.FillRandom(prefilledCells[level]);
        ui.SetLevel(level + 1, levelTargets[level]);
        spawner.SpawnSet(grid);
        IsBusy = false;
    }

    public void OnBlockPlaced(DraggableBlock block, Vector2Int origin)
    {
        IsBusy = true;
        AudioManager.Play(Sfx.Place);
        grid.Place(block.Data, origin);
        score.AddPlacement(block.Data.cells.Length);
        spawner.Consume(block);
        StartCoroutine(ResolveTurn());
    }

    IEnumerator ResolveTurn()
    {
        int lines = 0;
        yield return StartCoroutine(grid.ClearFullLines(l => lines = l));

        if (lines > 0)
        {
            AudioManager.Play(Sfx.Clear);
            int points = score.AddLines(lines);
            StartCoroutine(ui.ShowCombo(score.Combo, points));
        }
        else
        {
            score.ResetCombo();
        }

        if (score.Score >= levelTargets[level])
        {
            yield return StartCoroutine(LevelComplete());
            yield break;
        }

        if (spawner.Remaining == 0) spawner.SpawnSet(grid);

        if (!spawner.AnyPlaceable(grid))
        {
            yield return StartCoroutine(GameOver());
            yield break;
        }
        IsBusy = false;
    }

    IEnumerator LevelComplete()
    {
        AudioManager.Play(Sfx.Win);
        if (level >= levelTargets.Length - 1)
        {
            SaveData.LastScore = score.Score;
            yield return new WaitForSeconds(0.8f);
            SceneLoader.Load("Win");
            yield break;
        }
        yield return StartCoroutine(ui.ShowLevelComplete(level + 1));
        StartLevel(level + 1);
    }

    IEnumerator GameOver()
    {
        AudioManager.Play(Sfx.GameOver);
        SaveData.LastScore = score.Score;
        yield return new WaitForSeconds(1f);
        SceneLoader.Load("GameOver");
    }
}