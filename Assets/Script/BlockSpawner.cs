using UnityEngine;

public class BlockSpawner : MonoBehaviour
{
    [SerializeField] GameObject cellPrefab;
    [SerializeField] Transform[] slots;
    [SerializeField] float trayScale = 0.6f;

    BlockData[] shapes;
    DraggableBlock[] current;

    void Awake()
    {
        shapes = Resources.LoadAll<BlockData>("Blocks");
        current = new DraggableBlock[slots.Length];
    }

    public int Remaining
    {
        get
        {
            int n = 0;
            foreach (DraggableBlock b in current) if (b != null) n++;
            return n;
        }
    }

    public void SpawnSet(GridManager grid)
    {
        ClearTray();

        // Coba beberapa kali supaya minimal satu blok pasti muat
        var pick = new BlockData[slots.Length];
        for (int attempt = 0; attempt < 30; attempt++)
        {
            bool anyFits = false;
            for (int i = 0; i < pick.Length; i++)
            {
                pick[i] = shapes[Random.Range(0, shapes.Length)];
                if (grid.CanPlaceAnywhere(pick[i])) anyFits = true;
            }
            if (anyFits) break;
        }

        for (int i = 0; i < slots.Length; i++)
        {
            var go = new GameObject("Block_" + pick[i].name);
            DraggableBlock block = go.AddComponent<DraggableBlock>();
            block.Init(pick[i], cellPrefab, slots[i].position, trayScale, i);
            current[i] = block;
        }
    }

    public void Consume(DraggableBlock block)
    {
        current[block.SlotIndex] = null;
        Destroy(block.gameObject);
    }

    public bool AnyPlaceable(GridManager grid)
    {
        foreach (DraggableBlock b in current)
            if (b != null && grid.CanPlaceAnywhere(b.Data)) return true;
        return false;
    }

    void ClearTray()
    {
        for (int i = 0; i < current.Length; i++)
        {
            if (current[i] != null) Destroy(current[i].gameObject);
            current[i] = null;
        }
    }
}