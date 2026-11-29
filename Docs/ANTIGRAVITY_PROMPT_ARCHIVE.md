# DOKUMENTASI PROMPT FITUR (ANTIGRAVITY / GEMINI CODE ARCHIVE)
## Proyek: Moonlit Homestead (2D Time-Loop Cosmic Horror Farming Simulator)
**Author:** Muhammad Andra Ramadhani (5223600056)  
**Tujuan:** Katalog prompt terstruktur per modul fitur gameplay untuk eksekusi, re-run, atau referensi di Antigravity / Cursor / OpenCode.

---

### DAFTAR ISI FITUR
1. [Fitur 1: Karakter 2D, Animasi Action & Movement Lock](#fitur-1-karakter-2d-animasi-action--movement-lock)
2. [Fitur 2: Kamera Dinamis, Parallax Background & Viewport Clamping](#fitur-2-kamera-dinamis-parallax-background--viewport-clamping)
3. [Fitur 3: Sistem Pertanian Gotik & Evolusi 3 Fase Tanaman Anomali](#fitur-3-sistem-pertanian-gotik--evolusi-3-fase-tanaman-anomali)
4. [Fitur 4: Time Loop Manager & Transisi Layar Midnight Collapse](#fitur-4-time-loop-manager--transisi-layar-midnight-collapse)
5. [Fitur 5: Arsitektur Multi-Scene & Portal Border (Kebun <-> AltarJam)](#fitur-5-arsitektur-multi-scene--portal-border-kebun---altarjam)
6. [Fitur 6: Altar Chronos & Layar Kemenangan Fajar Pertama (Victory Screen)](#fitur-6-altar-chronos--layar-kemenangan-fajar-pertama-victory-screen)
7. [Fitur 7: UI Hotbar, Jam Saku, Sanity Stability & World-Space Prompt](#fitur-7-ui-hotbar-jam-saku-sanity-stability--world-space-prompt)

---

### FITUR 1: Karakter 2D, Animasi Action & Movement Lock

```markdown
Tolong implementasikan kontrol karakter 2D side-scroller Elian dan FSM animasi aksi bercocok tanam di Unity 2D "Moonlit Homestead" dengan prinsip NON-DESTRUCTIVE.

### ⚠️ SPESIFIKASI & TARGET:
1. Skrip `PlayerController2D.cs`:
   - Rigidbody2D movement horizontal (Input.GetAxisRaw("Horizontal")) dengan akselerasi halus.
   - Deteksi arah hadap (flip sprite via transform.localScale.x atau spriteRenderer.flipX).
   - Pengaturan physics: RigidbodyInterpolation2D.Interpolate aktif untuk mencegah jittering kamera.
   - Method publik: `LockMovement(float duration)` untuk mengunci momentum horizontal (velocity.x = 0) saat animasi aksi berjalan.
2. Skrip `PlayerInteraction.cs`:
   - Deteksi interaksi area depan bawah kaki menggunakan `Physics2D.OverlapCircleNonAlloc`:
     `[SerializeField] private float interactRange = 1.2f;`
     `[SerializeField] private Vector2 groundOffset = new Vector2(0.4f, -0.2f);`
   - Integrasi Animator Trigger:
     - `TriggerHoe`: Memainkan animasi mencangkul tanah (durasi ~0.5s).
     - `TriggerPlant`: Memainkan animasi menabur bibit (durasi ~0.5s).
     - `TriggerWater`: Memainkan animasi menyiram air sumur (durasi ~0.6s).
     - `TriggerHarvest`: Memainkan animasi memetik bunga kristal (durasi ~0.6s).
   - Selama durasi aksi di atas, panggil `controller.LockMovement(actionDuration)`.
```

---

### FITUR 2: Kamera Dinamis, Parallax Background & Viewport Clamping

```markdown
Tolong buatkan sistem kamera fokus halus, latar belakang parallax multi-layer, dan pembatas viewport anti-tembus void di Unity 2D "Moonlit Homestead".

### ⚠️ SPESIFIKASI & TARGET:
1. Skrip `CameraFollow2D.cs`:
   - Target tracking ke Player menggunakan `Vector3.SmoothDamp` (smoothTime = 0.15f) di `LateUpdate`.
   - Kamera zoom-in: `Camera.main.orthographicSize = 3.2f;`
   - Clamping viewport otomatis berdasarkan aspect ratio:
     - `camHalfHeight = cam.orthographicSize;`
     - `camHalfWidth = camHalfHeight * cam.aspect;`
     - `desiredPos.x = Mathf.Clamp(desiredPos.x, worldMinX + camHalfWidth, worldMaxX - camHalfWidth);`
     - `desiredPos.y = Mathf.Clamp(desiredPos.y, worldMinY + camHalfHeight, worldMaxY - camHalfHeight);`
   - OnDrawGizmosSelected menampilkan kotak hijau area aman kamera.
   - HAPUS DontDestroyOnLoad dari kamera agar setiap scene memiliki kamera lokal dengan batasnya sendiri di Inspector.
2. Skrip `ParallaxLayer.cs`:
   - Pasang pada layer background jauh (bulan & langit) dan layer background tengah (pepohonan siluet).
   - Hitung offset pergerakan kamera: `camDelta = targetCamera.position - startCameraPosition;`
   - Kalikan dengan faktor parallax: `parallaxEffectX` (0.1f untuk bulan, 0.4f untuk pepohonan).
```

---

### FITUR 3: Sistem Pertanian Gotik & Evolusi 3 Fase Tanaman Anomali

```markdown
Tolong buatkan sistem bercocok tanam gotik berbasis pot modular (Gothic Planter Pot) dan evolusi 3 fase tanaman anomali di script `FarmPlot.cs` Unity 2D.

### ⚠️ SPESIFIKASI & TARGET:
1. Hierarki GameObject Tiap Plot (`FarmPlot_1` s/d `FarmPlot_3`):
   ```text
   FarmPlot_1 (Transform di X = -4.5, Y = 0.0)
    ├── BoxCollider2D (isTrigger = true, Size: 1.2 x 1.8, Offset: 0, 0.9)
    ├── FarmPlot (Logika status ladang & interaksi)
    ├── Pot_Base (Sprite: prop_gothic_planter.png, Order = 2, Scale ~0.45)
    └── Crop_Plant (Sprite: Tanaman anomali, Order = 3, LocalPos: (0, 0.65, 0))
   ```
2. Logika Status Ladang (`PlotState`):
   - `Untilled` / `Tilled`: Pot siap tanam (Crop_Plant sprite = null).
   - `Planted`: Menampilkan tunas kosmik cyan (`crop_stage1_sprout.png`).
   - `Mutated`: Dipicu otomatis saat realitas runtuh di jam 00:00 (event TimeLoopManager.OnLoopReset). Tunas bermutasi menjadi sulur bertentakel ungu (`crop_stage2_mutated.png`).
   - `Resonated`: Terpicu saat disiram air suci sumur. Sulur ungu mekar menjadi bunga teratai kristal (`crop_stage3_resonated.png`).
   - `Harvest`: Pemain menekan [E] untuk memanen `Lunar Resonance Crystal`, memanggil `LoopBreakerManager.Instance.ObtainCrystal()`, dan mengosongkan pot kembali ke status Tilled.
```

---

### FITUR 4: Time Loop Manager & Transisi Layar Midnight Collapse

```markdown
Tolong buatkan sistem pengatur waktu siklus (Time Loop 18:00 - 00:00) dan efek visual runtuhnya realitas (Midnight Collapse) di Unity 2D.

### ⚠️ SPESIFIKASI & TARGET:
1. Skrip `TimeLoopManager.cs`:
   - Variabel: `dayDurationSeconds = 60f; startHour = 18f; endHour = 24f;`
   - Update waktu tiap frame dan kirim event: `OnTimeUpdated(CurrentHour, CurrentMinute)`.
   - Shortcut Debug Keyboard: Tombol `L` untuk memicu skip loop langsung.
   - Saat jam mencapai 00:00: Panggil `TriggerTimeLoop()`, naikkan `currentLoop++`, dan picu event `OnLoopReset(currentLoop)`.
2. Skrip `LoopTransitionUI.cs` (terpasang di `Loop_Transition_Overlay` dalam `HUD_Canvas`):
   - CanvasGroup dengan Image warna ungu-hitam pekat (`#0B0813`).
   - Berlangganan ke `TimeLoopManager.Instance.OnLoopReset`.
   - Coroutine Transisi:
     1. Kunci pergerakan Elian via `PlayerController2D.LockMovement(3.5f)`.
     2. Blokir raycast UI (`canvasGroup.blocksRaycasts = true`).
     3. Fade Out layar (alpha 0 -> 1 selama 0.7 detik).
     4. Tampilkan teks gotik cyan: `"REALITAS RUNTUH..."`, `"LOOP 02"`, dan kutipan narasi puitis.
     5. Pindahkan posisi Elian kembali ke titik respawn awal (`new Vector3(-4.5f, 0f, 0f)`).
     6. Tahan gelap 1.5 detik, lalu Fade In kembali ke senja 18:00 (alpha 1 -> 0 selama 0.8 detik).
```

---

### FITUR 5: Arsitektur Multi-Scene & Portal Border (Kebun <-> AltarJam)

```markdown
Tolong bangun arsitektur perpindahan antar-ruangan (Multi-Scene Portal) antara scene `Kebun.unity` dan `AltarJam.unity` di Unity 2D dengan retensi data DontDestroyOnLoad.

### ⚠️ SPESIFIKASI & TARGET:
1. Skrip `ScenePortal.cs`:
   - Pasang pada collider trigger di batas tebing (`Border_Right` di Kebun koordinat X=13.0f, dan `Border_Left` di AltarJam koordinat X=-9.5f).
   - Variabel: `targetSceneName`, `spawnPositionInTargetScene`, `portalLabel`, `walkThroughDirection`.
   - Deteksi interaksi: Munculkan prompt [E] saat player mendekat, dan picu transisi jika tombol [E] ditekan atau pemain menahan tombol arah menuju luar map.
   - Alur Transisi: Kunci player -> Fade Out layar -> `SceneManager.LoadSceneAsync(targetSceneName)` -> Pasang posisi baru player -> Fade In layar.
2. Persistensi Data Game Manager:
   - Pastikan root GameObject dari manajer berikut memanggil `DontDestroyOnLoad`:
     `TimeLoopManager`, `InventoryHotbar`, `RealityStabilitySystem`, `LoopBreakerManager`, `Interaction_Prompt`, dan `HUD_Canvas`.
3. Scene Baru `AltarJam.unity`:
   - Latar belakang kosmik dengan ParallaxLayer skala 1.8x.
   - Lantai platform batu/rumput dari X = -10 sampai +10.
   - Kamera lokal AltarJam dengan clamping ketat (`worldMinX = -6.15f`, `worldMaxX = 6.15f`).
```

---

### FITUR 6: Altar Chronos & Layar Kemenangan Fajar Pertama (Victory Screen)

```markdown
Tolong buatkan sistem Altar Jam Kuno pemecah loop dan Layar Kemenangan (The First Dawn) di Unity 2D "Moonlit Homestead".

### ⚠️ SPESIFIKASI & TARGET:
1. Skrip `ChronosAltar.cs` (terpasang di `Chronos_Altar` pada scene `AltarJam`):
   - BoxCollider2D trigger di depan pilar jam kuno.
   - Pengecekan Syarat Pecah Loop:
     - Pemain membawa `Lunar Resonance Crystal` (LoopBreakerManager.Instance.HasCrystal == true).
     - Waktu permainan telah memasuki ambang tengah malam: `currentHour >= 23`.
   - Tampilkan prompt [E]: Jika syarat terpenuhi tampilkan `[E] Pecahkan Loop`, jika belum tampilkan `[E] Periksa Altar`.
   - Saat [E] ditekan pada jam 23:00+: Panggil `LoopBreakerManager.Instance.TryBreakLoop()`.
2. Skrip `VictoryUI.cs` (terpasang di `Victory_Screen_Overlay` dalam `HUD_Canvas`):
   - Berlangganan ke `LoopBreakerManager.Instance.OnLoopBroken`.
   - Saat loop terpecahkan:
     1. Kunci pergerakan Elian selamanya (`LockMovement(9999f)`).
     2. Fade In layar fajar keemasan (`#0B1220`, alpha 0 -> 1 selama 2 detik).
     3. Tampilkan teks emas: `"FAJAR PERTAMA"` dan subjudul `"Siklus Malam Abadi Terpecahkan — Elian Menyambut Fajar"`.
     4. Tampilkan tombol "Ulangi Siklus" (me-reload scene Kebun dan memanggil `ResetState()` & `RestoreStability()`) serta tombol "Keluar Game".
```

---

### FITUR 7: UI Hotbar, Jam Saku, Sanity Stability & World-Space Prompt

```markdown
Tolong bangun sistem HUD terintegrasi: Hotbar 5 Slot, Jam Analog Astronomis, Stability Bar, dan Balon Interaksi World-Space di Unity 2D.

### ⚠️ SPESIFIKASI & TARGET:
1. Skrip `InventoryHotbar.cs` & `HotbarUI.cs`:
   - 5 Slot Inventori: [1] Cangkul, [2] Bibit Anomali, [3] Penyiram Seng, [4] Jam Saku, [5] Jurnal Pengamat.
   - Pemilihan slot via tombol angka 1-5 atau scroll mouse.
   - Tombol `F`: Gunakan item aktif secara langsung (mengecek jam saku atau membaca jurnal).
2. Skrip `GameHUD.cs`:
   - Putar jarum jam analog (`hourHandTransform` dan `minuteHandTransform`) secara dinamis mengikuti `OnTimeUpdated`.
   - Slider Stabilitas Realitas (`RealityStabilitySystem`): Berkurang pasif perlahan, dan memicu reset realitas jika menyentuh 0.
3. Skrip `InteractionPromptUI.cs` (World-Space Floating Bubble):
   - Canvas World-Space yang mengambang di atas kepala Player atau target interaksi.
   - Dilengkapi sistem **Ownership Requester (`this`)**: Mencegah konflik perebutan `Hide()` antara PlayerInteraction, ScenePortal, dan ChronosAltar.
   - Fitur **Auto-Rebind World Camera**: Otomatis mengikat ke `Camera.main` di scene yang baru saat terjadi transisi scene portal.
```
