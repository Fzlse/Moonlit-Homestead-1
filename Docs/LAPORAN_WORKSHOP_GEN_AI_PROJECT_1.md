# LAPORAN WORKSHOP KECERDASAN BUATAN GENERATIF UNTUK GAME

Disusun untuk memenuhi tugas  
Mata Kuliah: Workshop Kecerdasan Buatan Generatif untuk Game  

Oleh :  
**Muhammad Andra Ramadhani (5223600056)**  

## PROGRAM STUDI SARJANA TERAPAN TEKNOLOGI GAME
### JURUSAN TEKNOLOGI MULTIMEDIA KREATIF
### POLITEKNIK ELEKTRONIKA NEGERI SURABAYA
### 2026

---

## I. Dasar Teori

Kecerdasan Buatan Generatif (*Generative Artificial Intelligence* / Gen AI) merupakan cabang dari *machine learning* yang berfokus pada pembuatan konten baru secara otomatis, mencakup teks, kode program, citra digital, hingga audio berdasarkan input berupa instruksi bahasa alami (*prompting*). Dalam industri pengembangan game (*Game Development Pipeline*), adopsi teknologi Gen AI membawa disrupsi positif dalam memangkas waktu produksi (*rapid prototyping*), baik pada ranah rekayasa perangkat lunak maupun perancangan aset visual.

1. **Large Language Models (LLM) untuk Game Programming:**
   Model bahasa besar seperti ChatGPT, Gemini, dan coding agent (OpenCode, Antigravity, Cursor) mampu memahami arsitektur pemrograman berorientasi objek (OOP), *design patterns* game engine (seperti Singleton, Observer/Event-driven, dan Finite State Machine), serta API spesifik Unity C#. AI berperan sebagai *technical co-pilot* yang membantu menyusun skrip *gameplay*, logika matematika kamera, manajemen state permainan, serta mempercepat proses *debugging* dan *refactoring*.

2. **AI Image Generation untuk Game 2D Assets:**
   Pemanfaatan model generasi citra (seperti Google Gemini / Imagen dan model difusi) memungkinkan pembuatan aset konsep, prop lingkungan, hingga lembaran sprite (*sprite sheet*) dalam waktu singkat. Namun, dalam konteks game 2D berbasis sprite, terdapat tantangan teknis berupa distorsi perspektif, inkonsistensi skala piksel (*pixel density*), serta kesulitan pembuatan latar belakang transparan. Oleh karena itu, diperlukan teknik *prompt engineering* tingkat lanjut (menentukan *orthographic side-view*, garis *ink outlines* tegas, palet warna terbatas, dan latar belakang abu-abu netral) serta tahapan pemrosesan lanjutan (*post-processing slicing*) agar aset dapat berfungsi sebagai sprite game engine.

3. **Prinsip Human-in-the-Loop & Modular Prototyping:**
   Penggunaan AI generatif dalam gamedev tidak serta-merta menggantikan peran programmer atau artis game. Pendekatan terbaik adalah *Human-in-the-Loop* (HITL), di mana pengembang manusia bertindak sebagai arsitek sistem yang mengontrol batasan desain, mengkurasi aset hasil generasi, serta menguji integrasi fungsional di game engine secara iteratif (per fitur/per modul) guna menghindari halusinasi kode atau regresi sistem.

---

## II. Alat dan Bahan

1. **Perangkat Keras (Laptop / PC):**
   - Laptop: Lenovo Legion / Acer Aspire / PC Workstation
   - Prosesor: Multi-core High Performance CPU
   - Memori (RAM): 16 GB DDR4/DDR5
   - Kartu Grafis (GPU): NVIDIA GeForce RTX Series
2. **Koneksi Internet:** Untuk akses cloud API model AI.
3. **Gen AI Tools:**
   - **Gemini (Google):** Generasi aset visual (karakter, background, prop, dan sprite tanaman) serta asistensi kode.
   - **ChatGPT (OpenAI):** Perumusan prompt engineering dan brainstorming game loop.
   - **AI Coding Agent (OpenCode / Antigravity / Cursor):** Eksekusi kode C# Unity, arsitektur scene, dan *safe refactoring*.
4. **Game Engine & Editor:**
   - Unity Engine (Unity 2D - Built-in / URP)
   - Visual Studio Code / IDE pendukung

---

## III. Laporan Percobaan

### A. Spesifikasi yang Digunakan

- **Hardware:**
  - Laptop: [Isi Model Laptop Kamu, misal: Acer Aspire 7 / Lenovo Legion]
  - Prosesor: [Isi Seri CPU Kamu, misal: AMD Ryzen 7 / Intel Core i5/i7]
  - RAM: 16 GB
  - GPU: [Isi Seri GPU Kamu, misal: NVIDIA GeForce RTX 3050 / 4060]
- **Software:** Windows 11, Unity Editor 2022.3 / 6, Visual Studio Code.
- **AI Assistant:** Google Gemini, ChatGPT, Antigravity / OpenCode (terintegrasi dengan workspace Unity).

---

### B. Asset yang Digunakan

#### a. Asset Visual

| No | Aset | Model | Prompt | Slot yang Diperbaiki | Hasil | Keputusan |
| :---: | :--- | :---: | :--- | :--- | :---: | :---: |
| 1 | Karakter Elian (Idle Sprite) | Gemini | *2D side-scroller character sprite, occult researcher young man Elian, Darkest Dungeon gothic style, front side view, plain dark gray background.* | Perbaikan proporsi tubuh dan penyesuaian baseline kaki menyentuh Y = 32px. | Gambar karakter gotik dengan mantel gelap. | Disetujui |
| 2 | Karakter Elian (Walk Animation Sheet) | Gemini | *2D character walking sprite sheet, 4 frames side-scroller walk cycle, identical height baseline, wide negative space.* | Penambahan frame langkah kaki dan sinkronisasi pivot alas bawah. | 4 frame animasi jalan terisolasi. | Disetujui |
| 3 | Background Langit Malam & Bulan (`bg_far_moon.png`) | Gemini | *2D parallax background layer, giant pale moon in dark indigo starry cosmic sky, flat orthographic, dark vignette edges.* | Penyesuaian skala horizontal agar mencakup rasio layar 16:9 tanpa void. | Langit malam gotik dengan bulan purnama dingin. | Disetujui |
| 4 | Background Hutan Cemara Siluet (`bg_mid_treeline.png`) | Gemini | *2D parallax midground layer, layered misty pine tree silhouettes, bloodborne atmospheric fog, transparent sky.* | Pemisahan layer kabut agar bisa bergerak dengan kecepatan parallax berbeda. | Siluet deretan pohon pinus berkabut. | Disetujui |
| 5 | Ground & Cliff Tilemap (`tile_grass_surface`, `tile_cliff_edge_*`) | Gemini | *2D top-down and side-scroller tilemap terrain, dark overgrown mossy gothic grass, dirt underground cross-section.* | Pemotongan seamless tile 256x256 px untuk tebing kiri, kanan, dan rumput rata. | Set tile permukaan tanah dan potongan tebing. | Disetujui |
| 6 | Sumur Kuno Reruntuhan (`prop_ancient_well.png`) | Gemini | *2D game environment prop, weathered ancient stone water well, gothic occult carvings, glowing faint cyan water inside, front orthographic.* | Penyesuaian pivot alas bawah `{0.5, 0.0}` dan skala agar seimbang dengan Elian. | Sumur batu berlumut dengan air berpendar. | Disetujui |
| 7 | Petak Tanah Ladang Awal (`tile_tilled_soil.png`) | Gemini | *2D side-scroller tilled farm dirt plot tile, dark damp fertile soil texture.* | Dicoba dipasang di atas tilemap rumput, namun terjadi tumpang tindih visual (*clutter*). | Kotak tanah cangkul 256x256 px. | **Revisi (Diganti ke Sistem Pot)** |
| 8 | Pot Tanaman Gotik Kuno (`prop_gothic_planter.png`) | Gemini | *2D video game environment prop, gothic occult gardening planter pot, direct front-side orthographic view. Heavy weathered cast-iron and dark stone urn, ornate brass filigree rims, faint glowing cyan runes, wide top opening filled with dark rich soil.* | Menggantikan petak tanah tilemap menjadi wadah pot gotik modular di atas rumput. | Pot tempa perunggu gotik dengan tanah siap tanam. | **Disetujui (Sangat Pas)** |
| 9 | Tanaman Anomali Fase 1 - Tunas Kosmik (`crop_stage1_sprout.png`) | Gemini | *2D side-scroller crop growth stage 1, small celestial cosmic seedling sprout emerging from dark soil, glowing faint turquoise stardust leaves, orthographic view.* | Penyesuaian ketinggian bibir pot dan pemotongan RGBA bersih. | Tunas mungil cyan berpendar halus. | Disetujui |
| 10 | Tanaman Anomali Fase 2 - Sulur Mutasi Ungu (`crop_stage2_mutated.png`) | Gemini | *2D side-scroller crop growth stage 2, mutated cosmic horror plant, twisted thorny dark purple vine stem, sinister unopened pod with glowing eye runes, ominous mist.* | Ukuran sprite diperbesar bertahap untuk mencerminkan mutasi akibat reset loop. | Sulur berduri ungu pekat dengan mata anomali. | Disetujui |
| 11 | Tanaman Anomali Fase 3 - Teratai Kristal Resonansi (`crop_stage3_resonated.png`) | Gemini | *2D side-scroller crop growth stage 3, fully bloomed celestial lunar crystal lotus flower, luminous translucent teal crystal petals, radiant starlight core.* | Penambahan partikel pendaran cyan saat bunga siap dipanen. | Teratai kristal bulan yang mekar megah. | Disetujui |
| 12 | Altar Jam Kuno Chronos (`prop_chronos_altar.png`) | Gemini | *2D environment prop asset, ancient gothic chronos clock altar shrine, stone pillar with embedded cracked antique brass clockwork mechanism, frozen clock hands at 12:00, hollow socket pedestal.* | Penempatan ceruk bejana di tengah pilar untuk memasang kristal anomali. | Pilar altar batu gotik dengan mekanisme jam kuno. | Disetujui |
| 13 | UI Hotbar & Slot Inventori | Gemini | *Dark gothic fantasy game HUD hotbar, 5 item slots, ornate bronze borders, dark slate slots.* | Penyesuaian layout 5 slot untuk Cangkul, Bibit, Penyiram, Jam Saku, dan Jurnal. | Panel Hotbar horizontal bawah layar. | Disetujui |
| 14 | UI Balon Interaksi World-Space (`prompt_banner_plaque.png`, dll.) | Gemini | *2D fantasy UI interaction prompt bubble, gothic brass key badge with 'E' hotkey, parchment text plaque.* | Penyesuaian world-space canvas dan ikon aksi kontekstual (Cangkul, Tanam, Siram, Panen, Altar). | Balon interaksi mengambang di atas target. | Disetujui |
| 15 | UI Transisi Loop & Layar Kemenangan (Midnight Collapse & First Dawn) | Gemini | *Fullscreen UI overlay, cosmic midnight dark vignette, elegant serif golden text layout.* | Penyesuaian CanvasGroup fade effect untuk transisi reset realitas dan ending screen. | Layar sinematik Midnight Collapse & Fajar Pertama. | Disetujui |

**Flow Membuat Visual hingga Masuk ke Unity:**
1. **Definisi Spesifikasi & Art Direction:** Menentukan format 2D *side-scroller* dengan sudut pandang *direct front-side orthographic* (bebas kemiringan 3D), gaya gotik ala *Darkest Dungeon*, serta palet warna kosmik (cyan, indigo, dan emas fajar).
2. **Generasi via Gemini Prompting:** Memasukkan prompt dengan batasan ketat: latar belakang warna solid netral (*flat dark gray background*), kontur tinta tegas, dan celah antar-aset yang lebar (*wide negative margins*).
3. **Evaluasi & Kurasi:** Memeriksa apakah bentuk prop memiliki alas yang datar (*grounded base*) dan tidak ada bayangan menyamping yang merusak perataan game 2D.
4. **Ekstraksi & Standardisasi Transparansi:** Menggunakan skrip Python (PIL/NumPy) untuk menghapus latar belakang abu-abu menjadi PNG transparan (RGBA), memangkas batas objek (*tight bounding box*), dan mengatur *Pivot point* tepat di bagian tengah bawah alas ({x: 0.5, y: 0.0}).
5. **Importing & Wiring di Unity:** Mengimpor file ke dalam folder `Assets/Sprites/...`, mengatur `Sprite Mode = Single`, `Pixels Per Unit (PPU)` yang proporsional (160–280), `Filter Mode = Bilinear/Point`, dan menugaskan *Sorting Layer* agar urutan kedalaman gambar (*rendering order*) tidak saling menimpa.

---

#### b. Asset Script (Sistem & Gameplay)

Dalam pengembangan logika game, AI (OpenCode / Antigravity) digunakan dengan metode **iteratif per fitur modular** menggunakan prompt teknis terstruktur dengan prinsip **Non-Destructive Refactoring**.

Berikut adalah contoh prompt utama yang digunakan untuk merekayasa logika game:

##### 1. Prompt Sistem Kamera Fokus & Anti-Tembus Viewport Clamping:
```markdown
Tolong buatkan sistem kamera fokus dinamis dan batas absolut viewport di Unity 2D "Moonlit Homestead" dengan prinsip NON-DESTRUCTIVE.

TUJUAN:
1. Kamera mengikuti pergerakan Player secara halus menggunakan Vector3.SmoothDamp (bebas jittering).
2. Kamera zoom-in (orthographicSize = 3.2f) agar karakter dan animasi aksi terlihat jelas.
3. Menghitung batas pergerakan tepi layar kamera secara matematis berdasarkan aspect ratio layar:
   - camHalfHeight = cam.orthographicSize;
   - camHalfWidth = camHalfHeight * cam.aspect;
   - Kamera berhenti persis sebelum tepi layar menembus batas pulau kebun (worldMinX dan worldMaxX), mencegah terlihatnya black void.
4. Tampilkan garis batas hijau di Scene View menggunakan OnDrawGizmosSelected.
```

##### 2. Prompt Sistem Pertanian Gotik & Siklus 3 Fase Tanaman Anomali:
```markdown
Tolong integrasikan sistem pot ladang mandiri (Gothic Planter Pot) dan evolusi 3 fase tanaman anomali pada script FarmPlot.cs di Unity 2D.

TUJUAN:
1. Hierarki FarmPlot terdiri dari:
   - Pot_Base (SpriteRenderer: prop_gothic_planter.png, sortingOrder = 2)
   - Crop_Plant (SpriteRenderer: sortingOrder = 3, localPosition di bibir pot)
2. Logika Siklus Hidup Tanaman (PlotState):
   - Untilled / Tilled: Menampilkan pot siap tanam.
   - Planted: Menampilkan tunas kosmik cyan (crop_stage1_sprout.png).
   - Mutated (Dipicu saat TimeLoopManager me-reset waktu pukul 00:00): Tunas bermutasi menjadi tanaman anomali ungu berduri (crop_stage2_mutated.png).
   - Resonated (Setelah disiram air sumur suci): Bunga mekar memancarkan kristal bulan (crop_stage3_resonated.png).
   - Harvest: Pemain memanen Lunar Resonance Crystal dan mengembalikan pot ke status siap tanam.
3. Kunci pergerakan horizontal pemain selama animasi mencangkul, menanam, menyiram, dan memanen berlangsung.
```

##### 3. Prompt Sistem Multi-Scene Portal & Altar Pemecah Loop:
```markdown
Tolong bangun arsitektur Multi-Scene Transition antara scene Kebun dan AltarJam menggunakan ScenePortal.cs dan ChronosAltar.cs.

TUJUAN:
1. Di border kanan Kebun (X = 13.0f), pasang trigger trigger portal dengan balon interaksi [E] "Menuju Reruntuhan Altar".
2. Saat pemain masuk portal, jalankan Fade Out layar, muat scene "AltarJam" secara asinkron, dan spawn pemain di titik awal Altar.
3. Pastikan Game Manager (TimeLoopManager, InventoryHotbar, RealityStabilitySystem, LoopBreakerManager, GameHUD) berstatus DontDestroyOnLoad agar data waktu dan kantong inventori tidak ter-reset saat berpindah scene.
4. Di scene AltarJam, pasang ChronosAltar: jika pemain membawa Lunar Resonance Crystal dan waktu telah menunjukkan pukul 23:00 ke atas, tombol interaksi berubah menjadi [E] "Pecahkan Loop", memicu status kemenangan game.
```

##### 4. Prompt Sistem Layar Kemenangan (The First Dawn / Victory Screen):
```markdown
Tolong buatkan sistem Ending Screen (The First Dawn) di script VictoryUI.cs yang terpasang di HUD_Canvas.

TUJUAN:
1. Berlangganan ke event LoopBreakerManager.Instance.OnLoopBroken.
2. Saat loop berhasil dipecahkan:
   - Kunci pergerakan karakter.
   - Munculkan transisi Fade In overlay keemasan fajar (alpha 0 ke 1 selama 2 detik).
   - Tampilkan judul "FAJAR PERTAMA" dan subjudul "Siklus Malam Abadi Terpecahkan — Elian Menyambut Fajar".
   - Sediakan tombol fungsional "Ulangi Siklus" (me-reload scene Kebun dan mereset timer) serta tombol "Keluar Game".
```

---

#### c. Asset Musik & Audio

Untuk perancangan audio, AI (ChatGPT) digunakan untuk merumuskan konsep kurasi audio atmosferik *gothic cosmic horror*. Pencarian audio berfokus pada sumber bebas royalti (*Royalty-Free Assets* di Pixabay & Freesound) dengan panduan kata kunci:
- **Background Music (BGM):** *"Dark gothic ambient, eerie night forest wind, distant slow cello, cosmic space music box"* — menciptakan rasa kesepian dan misteri di bawah langit malam.
- **Sound Effects (SFX):**
  - Ayunan cangkul & tanah gembur: *"Heavy hoe digging dirt thud"*.
  - Menabur benih kosmik: *"Mystical stardust sparkle chime"*.
  - Menyiram air sumur: *"Water pouring into soil splash"*.
  - Detak jarum jam time-loop: *"Antique grandfather clock ticking and echoing bell toll at midnight"*.
  - Resonansi kristal & fajar: *"Harmonic crystal glass chime followed by warm sunrise chord"*.

---

### C. Desain Prototipe Game yang Diharapkan

Prototipe yang dikembangkan pada *Milestone Vertical Slice* ini bertujuan mewujudkan permainan 2D *side-scrolling* dengan satu siklus gameplay penuh (*playable end-to-end cycle*):
1. **Navigasi & Kontrol Responsif:** Pemain dapat menggerakkan karakter Elian (berjalan kiri-kanan, membalikkan arah hadap) secara stabil tanpa *jitter* kamera.
2. **Siklus Bertani Berbasis Waktu (Core Farming Loop):** Pemain dapat memanfaatkan inventori hotbar untuk mencangkul, menanam bibit kosmik di pot gotik, mengambil air dari sumur, dan merawat tanaman.
3. **Mekanik Time-Loop Dramatis (Midnight Collapse):** Permainan dibatasi waktu antara pukul 18:00 hingga 00:00. Saat tengah malam tiba, realitas runtuh melalui transisi layar gelap dan waktu berputar kembali, di mana tanaman yang ditanam mengalami mutasi anomali.
4. **Eksplorasi Multi-Scene:** Pemain dapat menyeberang dari area kebun menuju area reruntuhan altar jam kuno melalui sistem transisi *border portal* yang mulus.
5. **Kondisi Menang (Win Condition):** Pemain dapat memanen kristal resonansi dari tanaman mutasi dan menggunakannya di Altar Jam pada jam kritis (23:00+) untuk memecahkan kutukan malam dan memicu layar *Fajar Pertama*.

---

### D. Langkah Pengerjaan

#### 1. Alur Kerja Kolaborasi Gen AI (Pipeline OpenClaw & Antigravity)
Dalam pengembangan proyek "Moonlit Homestead", proses produksi aset dan implementasi kode dilakukan melalui alur kerja berulang (*closed-loop workflow*) antara Pengembang, OpenClaw (Moka), dan Antigravity/Cursor:

```text
[ Brainstorming Ide & Fitur ] 
         │ (Diskusi konsep, tema gotik, & aturan mekanik)
         ▼
[ Prompting Aset Visual ] ──> [ Generasi Citra via Gemini ]
                                       │ (File RAW masuk)
                                       ▼
[ Auto-Cropping & Meta di OpenClaw ] <─┘
 (Potong background, alpha RGBA, PPU, Pivot {0.5, 0.0})
         │
         ▼
[ Perumusan Prompt Teknis C# di OpenClaw ]
         │ (Arsitektur non-destructive, parameter modular)
         ▼
[ Eksekusi Kode di Antigravity / Cursor ]
         │ (Implementasi script & editor safe setup)
         ▼
[ Setup & Playtest di Unity Engine ]
```

1. **Brainstorming & Game Design di OpenClaw:**
   - Mendiskusikan konsep game, tema visual (*Darkest Dungeon / Bloodborne*), dan aturan mekanik (seperti sistem siklus pot tanaman gotik, transisi waktu 18:00–00:00, dan syarat pecah loop jam 23:00).
2. **Generasi & Pemrosesan Aset Visual:**
   - OpenClaw merumuskan prompt spesifik dengan batasan ketat (sudut ortografis datar, kontur tegas, celah negatif lebar).
   - Setelah gambar digenerate, gambar mentah dilempar ke OpenClaw untuk diproses secara otomatis via script: menghapus background abu-abu menjadi PNG transparan (RGBA), memotong batas objek (*tight crop*), dan membuat metadata Unity `.meta` dengan Pivot tepat di alas `{x: 0.5, y: 0.0}`.
3. **Penyusunan Prompt Teknis untuk Antigravity:**
   - OpenClaw merancang prompt instruksi koding C# yang terisolasi dan non-destructive per modul fitur (misal: sistem kamera `CameraFollow2D`, sistem pot `FarmPlot`, hingga `VictoryUI`).
4. **Eksekusi & Playtest di Unity:**
   - Prompt dilempar ke Antigravity / Cursor untuk diintegrasikan ke codebase Unity.
   - Dilakukan verifikasi visual dan playtest langsung di Unity Editor.

---

#### 2. Link Video Demonstrasi Gameplay & Workflow:
`[Masukkan Link Video YouTube Demonstrasi Kamu di Sini]`  
*(Video mendemonstrasikan alur permainan lengkap: menanam tunas di pot gotik $\rightarrow$ proses time loop jam 00:00 $\rightarrow$ mutasi sulur ungu $\rightarrow$ menyiram & memanen kristal $\rightarrow$ menyeberang ke scene Altar Jam $\rightarrow$ memicu ending Fajar Pertama).*

---

### E. Analisa Hasil dibanding Harapan

Secara keseluruhan, prototipe *Vertical Slice* berhasil dieksekusi dengan sangat baik dan memenuhi target desain yang direncanakan. Seluruh siklus permainan dapat dimainkan dari awal hingga tamat (*playable end-to-end*) tanpa crash. Namun, selama proses pengembangannya, ditemukan beberapa kendala teknis nyata yang menjadi pembelajaran berharga:

1. **Kendala Penataan Petak Ladang vs Grid Tilemap:**
   - *Harapan:* Petak tanah cangkul langsung ditempatkan di atas grid tilemap tanah.
   - *Hasil Awal:* Terjadi ketidakcocokan antara ukuran sel grid ($1.0\text{ unit}$) dan jarak petak ($1.5\text{ unit}$), menyebabkan sambungan sprite tanah tumpang tindih dan terlihat berantakan di atas rumput.
   - *Solusi & Analisa:* Dialihkan ke **Sistem Pot Gotik Modular** (`prop_gothic_planter.png`). Pendekatan ini terbukti jauh lebih unggul karena menjaga lantai kebun tetap bersih dan alami, sekaligus memperkuat narasi botani alkimia gotik.
2. **Kendala Jittering Kamera pada Rigidbody2D:**
   - *Harapan:* Kamera mengikuti karakter dengan halus saat berlari.
   - *Hasil Awal:* Terjadi getaran mikro (*jitter*) yang mengganggu mata saat kamera mengejar pemain.
   - *Solusi & Analisa:* Ditemukan bahwa karakter bergerak di siklus fisika `FixedUpdate` sementara kamera diperbarui di `LateUpdate`. Masalah terselesaikan tuntas setelah mengaktifkan `RigidbodyInterpolation2D.Interpolate` pada Player dan mengganti formula lerp dengan `Vector3.SmoothDamp`.
3. **Kendala Kamera dan UI Hilang Saat Berpindah Scene:**
   - *Harapan:* Kamera dan balon prompt `[E]` langsung berfungsi saat pemain pindah dari scene Kebun ke Altar Jam.
   - *Hasil Awal:* Batas kamera di scene Altar sempat melar memperlihatkan area hampa hitam (*void*), dan balon interaksi `[E]` tidak muncul.
   - *Solusi & Analisa:* Hal ini disebabkan kamera scene awal memegang `DontDestroyOnLoad` dan menimpa kamera scene baru, serta Canvas World-Space pada UI prompt kehilangan referensi kamera aktif. Masalah diselesaikan dengan memisahkan kamera lokal per scene dan menambahkan sistem *auto-rebind world camera* pada script UI prompt.

---

### F. Kesimpulan dan Saran

1. **Kesimpulan Terkait Penggunaan AI untuk Aset Visual:**
   - AI Generatif citra (Gemini) sangat efektif dan memangkas waktu dalam pembuatan aset visual tematik 2D gotik. Namun, AI belum dapat menghasilkan aset yang 100% siap pakai ke dalam engine game secara langsung.
   - Diperlukan standarisasi teknis yang ketat (*prompt engineering* untuk sudut pandang ortografis datar, eliminasi bayangan 3D) serta keterlibatan tangan manusia dalam pemotongan (*slicing*), pengaturan transparansi RGBA, dan penentuan titik tumpu (*pivot point*) di Unity.
2. **Kesimpulan Terkait Penggunaan AI untuk Scripting & Logika Engine:**
   - Pemanfaatan AI coding assistant terbukti mempercepat pembuatan logika matematika kamera, manajemen event time-loop, dan integrasi multi-scene.
   - **Kunci Keberhasilan:** Pengembangan skrip menggunakan AI harus dilakukan secara **bertahap per modul/fitur** (*incremental & modular approach*), bukan meminta pembuatan seluruh game secara instan dalam satu prompt raksasa. Meminta game utuh sekaligus sering kali memicu *code hallucination*, konflik referensi variabel, dan bug arsitektur yang justru memakan waktu perbaikan lebih lama.
3. **Saran untuk Pengembangan Lanjutan:**
   - Untuk rilis berikutnya, disarankan menambahkan aset interior kabin Elian sebagai ruangan awal saat terbangun di jam 18:00.
   - Menambahkan variasi benih anomali dengan pola mutasi yang berbeda-beda untuk memperkaya kedalaman mekanik *farming simulator*.
   - Mengintegrasikan aset audio musik interaktif menggunakan middleware seperti FMOD agar tempo musik dapat berakselerasi secara dinamis saat jam mendekati 00:00.
