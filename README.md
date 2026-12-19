# Blokku

Game puzzle 2D bertema blok yang dibuat dengan **Unity 6** untuk memenuhi tugas akhir (UCP 3) mata kuliah **Pengembangan Game**.

## Daftar Isi

- [Tentang Game](#tentang-game)
- [Fitur](#fitur)
- [Cara Bermain](#cara-bermain)
- [Sistem Skor dan Level](#sistem-skor-dan-level)
- [Alur Scene](#alur-scene)
- [Penerapan Konsep Perkuliahan](#penerapan-konsep-perkuliahan)
- [Penjelasan Script](#penjelasan-script)
- [Struktur Project](#struktur-project)
- [Teknologi](#teknologi)
- [Cara Menjalankan](#cara-menjalankan)
- [Status Pengembangan](#status-pengembangan)
- [Kelompok](#kelompok)
- [Aset](#aset)

## Tentang Game

Blokku adalah game puzzle single-player. Pemain menyusun blok berbagai bentuk ke dalam grid 8x8 dengan cara drag and drop. Baris atau kolom yang terisi penuh akan hancur dan menambah skor. Game berakhir ketika tidak ada lagi blok yang muat di grid.

- **Genre:** 2D puzzle (terinspirasi Block Blast)
- **Mode:** Single-player, real-time
- **Engine:** Unity 6 (6000.x) dengan Input System
- **Platform:** `[Desktop / WebGL / Android]`

## Fitur

- Grid 8x8 dengan blok berbagai bentuk
- Drag and drop dengan snap otomatis ke grid
- Hancur baris/kolom otomatis, bisa beberapa sekaligus
- Sistem combo dan pengali skor
- 3 level dengan target skor yang meningkat
- Deteksi game over otomatis
- High score tersimpan antar sesi permainan
- Musik latar dan efek suara

## Cara Bermain

1. Setiap giliran muncul 3 blok di bagian bawah layar.
2. Drag blok ke grid, lalu lepas untuk menempatkannya. Blok hanya bisa ditempatkan di sel yang kosong.
3. Baris atau kolom yang penuh akan hancur dan menambah skor.
4. Hancurkan beberapa baris/kolom sekaligus atau secara beruntun untuk mendapat combo.
5. Setelah ketiga blok terpakai, 3 blok baru muncul.
6. Capai target skor level untuk lanjut ke level berikutnya.
7. Jika tidak ada blok yang bisa ditempatkan lagi, game over.

Blok tidak bisa diputar.

### Kontrol

| Aksi | Input |
|---|---|
| Ambil dan geser blok | Klik tahan dan drag mouse (atau sentuh layar) |
| Tempatkan blok | Lepas klik di atas grid |
| Batalkan | Lepas di luar grid, blok kembali ke posisi awal |

## Sistem Skor dan Level

| Kejadian | Skor |
|---|---|
| Menempatkan blok | 1 poin per sel |
| Menghancurkan 1 baris/kolom | 10 poin |
| Menghancurkan beberapa baris/kolom sekaligus | 10 poin x jumlah garis x jumlah garis |
| Combo beruntun | Pengali bertambah tiap giliran berturut-turut yang menghancurkan garis |

| Level | Target Skor |
|---|---|
| 1 | 500 |
| 2 | 1000 |
| 3 | 2000 |

Setelah target level 3 tercapai, pemain menang dan masuk ke layar Win.

## Alur Scene

```
MainMenu → Game (Level 1 → 2 → 3) → Win
              ↓
          GameOver (Retry / Menu)
```

| Scene | Fungsi |
|---|---|
| `MainMenu` | Judul, tombol Play dan Quit, tampilan high score |
| `Game` | Permainan utama, HUD skor dan target level |
| `GameOver` | Skor akhir, tombol Retry dan Menu |
| `Win` | Layar kemenangan setelah level 3 |

## Penerapan Konsep Perkuliahan

| Konsep | Implementasi |
|---|---|
| Player input | Drag and drop blok memakai Unity Input System (mouse/touch) |
| Trigger / collider | Deteksi sel grid yang tumpang tindih dengan blok yang sedang di-drag untuk validasi penempatan |
| Instantiate dan Destroy | Spawn 3 blok baru tiap giliran, instantiate sel pada blok dan grid, destroy sel saat baris/kolom penuh, efek partikel |
| Perpindahan dan perubahan object | Blok mengikuti kursor, snap ke grid, perubahan warna dan scale saat dipilih atau ditempatkan (dipilih sebagai pengganti Physics) |
| Audio | Musik latar dan efek suara (ambil blok, taruh blok, clear baris, combo, game over, menang) |
| Coroutine | Animasi sel hancur berurutan, efek combo, transisi fade antar scene |
| User Interface | Menu utama, HUD (skor, high score, target level), layar Game Over dan Win |
| Scene flow | Perpindahan antar `MainMenu`, `Game`, `GameOver`, `Win` |
| Data persistence | Penyimpanan high score dan progres level dengan PlayerPrefs |

## Penjelasan Script

| Script | Fungsi |
|---|---|
| `GridManager` | Menyimpan state grid 8x8 dalam array 2D, mengecek penempatan blok, baris/kolom penuh, dan menghancurkannya |
| `BlockSpawner` | Membuat 3 blok baru tiap giliran dari daftar bentuk |
| `BlockData` | `ScriptableObject` untuk mendefinisikan bentuk dan warna tiap blok |
| `DraggableBlock` | Menangani drag, snap ke grid, dan pengembalian posisi jika penempatan tidak valid |
| `ScoreManager` | Menghitung skor, combo, dan menyimpan high score |
| `GameManager` | Mengatur status game, level, target skor, dan deteksi game over |
| `SceneLoader` | Memuat scene dengan transisi fade (coroutine) |
| `UIManager` | Memperbarui tampilan HUD dan panel UI |
| `AudioManager` | Memutar musik latar dan efek suara |

## Struktur Project

```
Assets/
├── Scenes/      # MainMenu, Game, GameOver, Win
├── Scripts/     # Script game (lihat tabel di atas)
├── ScriptableObjects/  # Data bentuk blok
├── Prefabs/     # Cell, Block
├── Sprites/
└── Audio/
```

## Teknologi

- Unity 6 (6000.x)
- C#
- Unity Input System
- TextMeshPro
- Git dan GitHub

## Cara Menjalankan

**Dari source code:**
1. Install Unity Hub dan Unity 6 (6000.x).
2. Clone repository ini:
   ```
   git clone [url-repo]
   ```
3. Buka folder project lewat Unity Hub (**Add → Add project from disk**).
4. Buka scene `Assets/Scenes/MainMenu`.
5. Tekan tombol **Play**.

**Build siap main:** `[isi link publish game]`

## Status Pengembangan

- [x] Setup project dan repository
- [ ] Scene `MainMenu`
- [ ] Grid dan sistem penempatan blok
- [ ] Spawner dan bentuk blok
- [ ] Hancur baris/kolom dan sistem skor
- [ ] Sistem level dan target skor
- [ ] Scene `GameOver` dan `Win`
- [ ] Audio
- [ ] Data persistence (high score)
- [ ] Testing dan publish build

## Kelompok

- Nama kelompok: `[isi nama kelompok]`

| Nama | NIM | Peran |
|---|---|---|
| `[Nama]` | `[NIM]` | `[Peran]` |
| `[Nama]` | `[NIM]` | `[Peran]` |

## Aset

- Visual: dibuat sendiri memakai sprite kotak sederhana
- Audio: `[isi sumber audio]`

## Lisensi

Dibuat untuk keperluan akademik.
