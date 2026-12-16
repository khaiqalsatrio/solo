# Pixel Quest

Game 2D platformer sederhana yang dibuat dengan **Unity 6** sebagai tugas akhir mata kuliah **Pengembangan Game** (UCP 3).

## Tentang Game

Seorang petualang kecil harus mengambil kembali koin kerajaan yang dicuri monster. Pemain melewati 3 level (padang rumput, gua, kastil) dengan cara berlari, melompat, mengumpulkan koin, menghindari rintangan, lalu mencapai pintu di ujung level.

- **Genre:** 2D platformer side-view (terinspirasi Super Mario Bros)
- **Mode:** Single-player, real-time
- **Engine:** Unity 6 (6000.x) dengan Input System

## Kelompok

- Nama kelompok: `[isi nama kelompok]`
- Anggota:
  - `[Nama] - [NIM]`
  - `[Nama] - [NIM]`

## Alur Scene

`MainMenu` → `Level1` → `Level2` → `Level3` → `Win`

Jika nyawa habis di level mana pun → `GameOver` (pilihan Retry atau kembali ke Menu).

## Kontrol

| Aksi | Tombol |
|---|---|
| Gerak kiri / kanan | A / D atau panah kiri / kanan |
| Lompat | Spasi |

## Penerapan Konsep Perkuliahan

| Konsep | Implementasi |
|---|---|
| Player input | Gerak dan lompat memakai Unity Input System |
| Trigger / collider | Pengambilan koin, duri, checkpoint, pintu level, injak musuh |
| Instantiate dan Destroy | Koin hilang saat diambil, efek partikel, spawn objek saat permainan berjalan |
| Physics | Rigidbody2D untuk gravitasi dan lompat |
| Audio | Musik latar dan efek suara (lompat, koin, damage, menang) |
| Coroutine | Efek berkedip setelah terkena damage, transisi fade antar scene, delay respawn |
| User Interface | Menu utama, HUD (skor, koin, nyawa), layar Game Over dan Win |
| Scene flow | Perpindahan antar scene menu, level, game over, dan win |
| Data persistence | Penyimpanan high score dan progres dengan PlayerPrefs |

## Struktur Project

```
Assets/
├── Scenes/      # MainMenu, Level1-3, GameOver, Win
├── Scripts/     # PlayerController, EnemyPatrol, Coin, Checkpoint,
│                # LevelExit, GameManager, SceneLoader, UIManager
├── Prefabs/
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

- Sprite: [Kenney.nl](https://kenney.nl)
- Audio: `[isi sumber audio]`

## Lisensi

Dibuat untuk keperluan akademik.
