using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public const int Size = 8;

    [SerializeField] GameObject cellPrefab;
    [SerializeField] Color emptyColor = new Color(0.17f, 0.22f, 0.32f);
    [SerializeField] Color obstacleColor = new Color(0.5f, 0.5f, 0.55f);

    readonly GameObject[,] placed = new GameObject[Size, Size];
    readonly GridCell[,] background = new GridCell[Size, Size];
    Vector3 origin; // posisi tengah sel (0,0)

    void Awake()
    {
        origin = transform.position - new Vector3(Size - 1, Size - 1, 0f) * 0.5f;

        // Sel latar kosong, masing-masing diberi trigger dan komponen GridCell
        for (int x = 0; x < Size; x++)
        {
            for (int y = 0; y < Size; y++)
            {
                GameObject bg = Instantiate(cellPrefab, CellToWorld(new Vector2Int(x, y)),
                    Quaternion.identity, transform);
                bg.GetComponent<SpriteRenderer>().sortingOrder = 0;

                BoxCollider2D trigger = bg.AddComponent<BoxCollider2D>();
                trigger.isTrigger = true;
                trigger.size = new Vector2(0.9f, 0.9f);

                GridCell cell = bg.AddComponent<GridCell>();
                cell.Init(emptyColor);
                background[x, y] = cell;
            }
        }
    }

    public Vector3 CellToWorld(Vector2Int c) => origin + new Vector3(c.x, c.y, 0f);

    public Vector2Int WorldToCell(Vector3 w) =>
        new Vector2Int(Mathf.RoundToInt(w.x - origin.x), Mathf.RoundToInt(w.y - origin.y));

    bool InBounds(int x, int y) => x >= 0 && x < Size && y >= 0 && y < Size;

    public bool CanPlace(BlockData data, Vector2Int at)
    {
        foreach (Vector2Int c in data.cells)
        {
            int x = at.x + c.x, y = at.y + c.y;
            if (!InBounds(x, y) || placed[x, y] != null) return false;
        }
        return true;
    }

    public bool CanPlaceAnywhere(BlockData data)
    {
        for (int x = 0; x < Size; x++)
            for (int y = 0; y < Size; y++)
                if (CanPlace(data, new Vector2Int(x, y))) return true;
        return false;
    }

    public void Place(BlockData data, Vector2Int at)
    {
        ClearHighlights();
        foreach (Vector2Int c in data.cells)
            SpawnCell(at.x + c.x, at.y + c.y, data.color);
    }

    public void ClearHighlights()
    {
        for (int x = 0; x < Size; x++)
            for (int y = 0; y < Size; y++)
                background[x, y].ResetHover();
    }

    GameObject SpawnCell(int x, int y, Color color)
    {
        GameObject go = Instantiate(cellPrefab, CellToWorld(new Vector2Int(x, y)),
            Quaternion.identity, transform);
        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        sr.color = color;
        sr.sortingOrder = 5;
        placed[x, y] = go;
        return go;
    }

    bool IsRowFull(int y)
    {
        for (int x = 0; x < Size; x++) if (placed[x, y] == null) return false;
        return true;
    }

    bool IsColumnFull(int x)
    {
        for (int y = 0; y < Size; y++) if (placed[x, y] == null) return false;
        return true;
    }

    // Coroutine: cari baris/kolom penuh, animasikan, lalu hancurkan
    public IEnumerator ClearFullLines(System.Action<int> onFinished)
    {
        var rows = new List<int>();
        var cols = new List<int>();
        for (int i = 0; i < Size; i++)
        {
            if (IsRowFull(i)) rows.Add(i);
            if (IsColumnFull(i)) cols.Add(i);
        }

        int lines = rows.Count + cols.Count;
        if (lines > 0)
        {
            // HashSet: sel perpotongan tidak dihitung dua kali
            var toClear = new HashSet<Vector2Int>();
            foreach (int y in rows)
                for (int x = 0; x < Size; x++) toClear.Add(new Vector2Int(x, y));
            foreach (int x in cols)
                for (int y = 0; y < Size; y++) toClear.Add(new Vector2Int(x, y));

            foreach (Vector2Int c in toClear)
            {
                GameObject go = placed[c.x, c.y];
                placed[c.x, c.y] = null;
                StartCoroutine(Shrink(go));
                yield return new WaitForSeconds(0.02f);
            }
            yield return new WaitForSeconds(0.2f);
        }
        onFinished?.Invoke(lines);
    }

    IEnumerator Shrink(GameObject go)
    {
        Vector3 start = go.transform.localScale;
        float t = 0f;
        while (t < 1f)
        {
            if (go == null) yield break;
            t += Time.deltaTime / 0.2f;
            go.transform.localScale = Vector3.Lerp(start, Vector3.zero, t);
            yield return null;
        }
        Destroy(go);
    }

    public void ResetGrid()
    {
        for (int x = 0; x < Size; x++)
        {
            for (int y = 0; y < Size; y++)
            {
                if (placed[x, y] != null) Destroy(placed[x, y]);
                placed[x, y] = null;
            }
        }
    }

    // Rintangan awal untuk level sulit
    public void FillRandom(int count)
    {
        int filled = 0;
        while (filled < count)
        {
            int x = Random.Range(0, Size);
            int y = Random.Range(0, Size);
            if (placed[x, y] != null) continue;
            SpawnCell(x, y, obstacleColor);
            filled++;
        }
    }
}