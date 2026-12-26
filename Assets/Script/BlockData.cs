using UnityEngine;

[CreateAssetMenu(fileName = "BlockData", menuName = "Blokku/Block Data")]
public class BlockData : ScriptableObject
{
    public Vector2Int[] cells; // posisi sel relatif terhadap sel asal (0,0)
    public Color color = Color.white;
}