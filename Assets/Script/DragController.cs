using UnityEngine;
using UnityEngine.InputSystem;

public class DragController : MonoBehaviour
{
    [SerializeField] GridManager grid;
    [SerializeField] float liftOffset = 1.5f;

    Camera cam;
    DraggableBlock dragging;

    void Awake() { cam = Camera.main; }

    void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.IsBusy) return;

        Pointer pointer = Pointer.current; // mouse atau touch
        if (pointer == null) return;

        Vector3 world = cam.ScreenToWorldPoint(pointer.position.ReadValue());
        world.z = 0f;

        if (dragging == null && pointer.press.wasPressedThisFrame)
            TryPickup(world);

        if (dragging != null)
        {
            dragging.transform.position = world + Vector3.up * liftOffset - dragging.CenterOffset;
            if (pointer.press.wasReleasedThisFrame) Drop();
        }
    }

    void TryPickup(Vector3 world)
    {
        Collider2D hit = Physics2D.OverlapPoint(world);
        if (hit == null) return;
        DraggableBlock block = hit.GetComponentInParent<DraggableBlock>();
        if (block == null) return;

        dragging = block;
        block.BeginDrag();
        AudioManager.Play(Sfx.Pick);
    }

    void Drop()
    {
        DraggableBlock block = dragging;
        dragging = null;

        Vector2Int cell = grid.WorldToCell(block.transform.position);
        if (grid.CanPlace(block.Data, cell))
        {
            block.transform.position = grid.CellToWorld(cell);
            GameManager.Instance.OnBlockPlaced(block, cell);
        }
        else
        {
            AudioManager.Play(Sfx.Invalid);
            block.ReturnHome();
        }
    }
}