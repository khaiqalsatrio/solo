using System.Collections;
using UnityEngine;

public class DraggableBlock : MonoBehaviour
{
    public BlockData Data { get; private set; }
    public int SlotIndex { get; private set; }
    public Vector3 CenterOffset { get; private set; } // titik tengah blok

    Vector3 homePosition;
    float homeScale;
    SpriteRenderer[] renderers;
    BoxCollider2D pickCollider;

    public void Init(BlockData data, GameObject cellPrefab, Vector3 slotPosition,
                     float scale, int slot)
    {
        Data = data;
        SlotIndex = slot;
        homeScale = scale;

        // Rigidbody2D kinematic hanya supaya trigger pada GridCell terpanggil
        Rigidbody2D rb = gameObject.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        Vector2Int min = data.cells[0], max = data.cells[0];
        foreach (Vector2Int c in data.cells)
        {
            min = Vector2Int.Min(min, c);
            max = Vector2Int.Max(max, c);

            GameObject cell = Instantiate(cellPrefab, transform);
            cell.transform.localPosition = new Vector3(c.x, c.y, 0f);
            cell.GetComponent<SpriteRenderer>().color = data.color;

            // Trigger kecil di tengah sel, ditandai agar dikenali GridCell
            BoxCollider2D probe = cell.AddComponent<BoxCollider2D>();
            probe.isTrigger = true;
            probe.size = new Vector2(0.2f, 0.2f);
            cell.AddComponent<BlockCellMarker>();
        }

        CenterOffset = new Vector3((min.x + max.x) / 2f, (min.y + max.y) / 2f, 0f);

        homePosition = slotPosition - CenterOffset * scale;
        transform.position = homePosition;
        transform.localScale = Vector3.one * scale;

        renderers = GetComponentsInChildren<SpriteRenderer>();
        SetSorting(10);

        // Collider besar untuk memilih blok dengan klik
        pickCollider = gameObject.AddComponent<BoxCollider2D>();
        pickCollider.isTrigger = true;
        pickCollider.size = new Vector2(max.x - min.x + 1.5f, max.y - min.y + 1.5f);
        pickCollider.offset = new Vector2(CenterOffset.x, CenterOffset.y);
    }

    public void BeginDrag()
    {
        transform.localScale = Vector3.one;
        SetSorting(20);
        SetAlpha(0.75f);
    }

    public void ReturnHome() { StartCoroutine(MoveHome()); }

    IEnumerator MoveHome()
    {
        pickCollider.enabled = false;
        SetSorting(10);
        SetAlpha(1f);

        Vector3 startPos = transform.position;
        Vector3 startScale = transform.localScale;
        Vector3 endScale = Vector3.one * homeScale;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.15f;
            transform.position = Vector3.Lerp(startPos, homePosition, t);
            transform.localScale = Vector3.Lerp(startScale, endScale, t);
            yield return null;
        }
        transform.position = homePosition;
        transform.localScale = endScale;
        pickCollider.enabled = true;
    }

    void SetSorting(int order)
    {
        foreach (SpriteRenderer r in renderers) r.sortingOrder = order;
    }

    void SetAlpha(float a)
    {
        foreach (SpriteRenderer r in renderers)
        {
            Color c = r.color;
            c.a = a;
            r.color = c;
        }
    }
}