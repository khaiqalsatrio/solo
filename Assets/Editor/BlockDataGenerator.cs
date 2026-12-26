using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class BlockDataGenerator
{
    // Baris dibaca dari atas ke bawah, X = sel terisi
    static readonly string[][] Shapes =
    {
        new[] { "X" },
        new[] { "XX" }, new[] { "X", "X" },
        new[] { "XXX" }, new[] { "X", "X", "X" },
        new[] { "XXXX" }, new[] { "X", "X", "X", "X" },
        new[] { "XXXXX" }, new[] { "X", "X", "X", "X", "X" },
        new[] { "XX", "XX" },
        new[] { "XXX", "XXX", "XXX" },
        new[] { "X.", "XX" }, new[] { ".X", "XX" }, new[] { "XX", "X." }, new[] { "XX", ".X" },
        new[] { "X..", "X..", "XXX" }, new[] { "..X", "..X", "XXX" },
        new[] { "XXX", "X..", "X.." }, new[] { "XXX", "..X", "..X" },
        new[] { "XXX", ".X." }, new[] { ".X.", "XXX" },
        new[] { "XX.", ".XX" }, new[] { ".XX", "XX." },
    };

    [MenuItem("Blokku/Generate Block Data")]
    static void Generate()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder("Assets/Resources/Blocks"))
            AssetDatabase.CreateFolder("Assets/Resources", "Blocks");

        for (int i = 0; i < Shapes.Length; i++)
        {
            string[] rows = Shapes[i];
            var cells = new List<Vector2Int>();
            for (int r = 0; r < rows.Length; r++)
                for (int x = 0; x < rows[r].Length; x++)
                    if (rows[r][x] == 'X')
                        cells.Add(new Vector2Int(x, rows.Length - 1 - r));

            var data = ScriptableObject.CreateInstance<BlockData>();
            data.cells = cells.ToArray();
            data.color = Color.HSVToRGB(i / (float)Shapes.Length, 0.55f, 0.95f);
            AssetDatabase.CreateAsset(data, $"Assets/Resources/Blocks/Block_{i:00}.asset");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Block data dibuat: " + Shapes.Length);
    }
}