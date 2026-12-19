# BlockBurst

Game 2D puzzle sederhana yang dibuat dengan **Unity 6** sebagai tugas akhir mata kuliah **Pengembangan Game** (UCP 3).

## Tentang Game

Pemain menyusun blok berbagai bentuk ke dalam grid 8x8 dengan cara drag and drop. Setiap baris atau kolom yang terisi penuh akan hancur dan menambah skor. Beberapa hancuran beruntun menghasilkan combo. Game berakhir ketika tidak ada lagi blok yang muat di grid.

- **Genre:** 2D puzzle (terinspirasi Block Blast)
- **Mode:** Single-player, real-time
- **Engine:** Unity 6 (6000.x) dengan Input System
- **Level:** 3 level dengan target skor berbeda (misalnya 500, 1000, 2000). Mencapai target membuka level berikutnya.

## Kelompok

- Nama kelompok: `[isi nama kelompok]`
- Anggota:
  - `[Nama] - [NIM]`
  - `[Nama] - [NIM]`

## Alur Scene

`MainMenu` → `Game` (Level 1-3) → `Win`

Jika tidak ada blok yang bisa ditempatkan lagi → `GameOver` (pilihan Retry atau kembali ke Menu).

## Cara Bermain

1. Setiap giliran muncul 3 blok di bagian bawah layar.
2. Drag blok ke grid, lalu lepas untuk menempatkannya.
3. Susun blok hingga satu baris atau kolom penuh, maka baris/kolom itu hancur.
4. Hancurkan beberapa baris/kolom sekaligus untuk bonus skor dan combo.
5. Capai target skor level untuk lanjut ke level berikutnya.

## Kontrol

| Aksi | Input |
|---|---|
| Ambil dan geser blok | Klik tahan dan drag mouse (atau sentuh layar) |
| Tempatkan blok | Lepas klik di atas grid |

## Penerapan Konsep Perkuliahan

| Konsep | Implementasi |
|---|---|
| Player input | Drag and drop blok memakai Unity Input System (mouse/touch) |
| Trigger / collider | Deteksi posisi blok terhadap sel grid dan validasi penempatan |
| Instantiate dan Destroy | Spawn 3 blok baru tiap giliran, hancurkan sel saat baris/kolom penuh, efek partikel |
| Perpindahan dan perubahan object | Blok mengikuti kursor, snap ke grid, perubahan warna dan scale (dipilih sebagai pengganti Physics) |
| Audio | Musik latar dan efek suara (taruh blok, clear baris, combo, game over) |
| Coroutine | Animasi sel hancur berurutan, efek combo, transisi fade antar scene |
| User Interface | Menu utama, HUD (skor, high score, target level), layar Game Over dan Win |
| Scene flow | Perpindahan antar scene menu, game, game over, dan win |
| Data persistence | Penyimpanan high score dan progres level dengan PlayerPrefs |

## Struktur Project

```
Assets/
├── Scenes/      # MainMenu, Game, GameOver, Win
├── Scripts/     # GridManager, BlockSpawner, DraggableBlock, ScoreManager,
│                # GameManager, SceneLoader, UIManager
├── Prefabs/     # Cell, Block shapes
├── Sprites/
└── Audio/
```

## Cara Menjalankan

**Dari source code:**
1. Install Unity Hub dan Unity 6 (6000.x).
2. Clone repository ini: `git clone [url-repo]`
3. Buka folder project lewat Unity Hub.
4. Buka scene `Assets/Scenes/MainMenu` lalu tekan Play.

**Build siap main:** `[isi link publish game]`

## Aset

- Audio: `[isi sumber audio]`
- Visual: dibuat sendiri memakai sprite kotak sederhana

## Lisensi

Dibuat untuk keperluan akademik.
