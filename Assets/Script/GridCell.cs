using UnityEngine;

// Dipasang otomatis oleh GridManager pada tiap sel latar grid.
// Menyorot sel yang sedang dilewati blok yang di-drag.
public class GridCell : MonoBehaviour
{
    SpriteRenderer sr;
    Color baseColor;
    int overlaps;

    public void Init(Color color)
    {
        sr = GetComponent<SpriteRenderer>();
        baseColor = color;
        sr.color = color;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out BlockCellMarker _)) return;
        overlaps++;
        Refresh();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.TryGetComponent(out BlockCellMarker _)) return;
        overlaps = Mathf.Max(0, overlaps - 1);
        Refresh();
    }

    public void ResetHover()
    {
        overlaps = 0;
        Refresh();
    }

    void Refresh()
    {
        sr.color = overlaps > 0 ? Color.Lerp(baseColor, Color.white, 0.4f) : baseColor;
    }
}