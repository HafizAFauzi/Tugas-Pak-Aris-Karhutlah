# Draf Transkrip Naskah Serial Video Tutorial — FLAME HUNT (Karhutla 2D Shooting Gallery)

> **Mata Kuliah:** Generative AI for Game (Project WGAI)
> **Judul Game:** **FLAME HUNT** *(Karhutla 2D Shooting Gallery)*
> **Engine & Platform:** Unity 2022.3.48f1 (URP 2D) — Desktop (Kontrol Mouse)
> **Format Playlist:** 4 Episode (Total Estimasi Durasi: **~29 Menit**, sesuai rentang 25–30 Menit)
> **Gaya Pembawaan:** Devlog tutorial santai, terstruktur, edukatif, mudah direplikasi (sudut pandang *"kita/tim"*, fleksibel dibawakan solo atau bergantian)
> **Cakupan Pilar GenAI (3 dari 4 Pilar Wajib + Ideation LLM):**
> 1. **Ideation & GDD:** LLM (Gemini / ChatGPT) + Excalidraw (`brainstorm-karhutla.excalidraw`)
> 2. **Visual Assets:** Fooocus (`JuggernautXL`) fokus generasi sprite sheet api 10-frame (`fire1.png`) + *remove background* & *sprite slicing* Unity (`fire.anim`), dipadukan dengan base assets **Kenney Shooting Gallery (CC0)**
> 3. **Audio & Atmosphere:** **Suno AI** untuk seluruh aset audio (1 BGM + 5 SFX) + *trimming* & *mastering* audio pendek
> 4. **Code & Debugging Assistant:** **Antigravity** untuk skrip C# Unity modular, VFX partikel prosedural, automasi *scene builder*, dan *debugging*

---

## Ringkasan Struktur Playlist YouTube

| Episode | Judul Episode | Estimasi Durasi | Fokus Utama |
| :--- | :--- | :---: | :--- |
| **Episode 1** | Ideation, GDD, & AI Pipeline Setup | 6 Menit | Konsep *FLAME HUNT*, penyusunan GDD dengan LLM (Initial vs Refined), mindmap Excalidraw, desain panggung berlapis & parallax, serta arsitektur 3 pilar AI |
| **Episode 2** | Asset Generation: Visual Api & Audio Lengkap | 9 Menit | Formulasi prompt Fooocus (`JuggernautXL`) untuk sprite sheet api 10-frame, kurasi & *slicing* di Unity Sprite Editor, generasi 1 BGM + 5 SFX di Suno AI, *trimming* SFX, dan review keselarasan |
| **Episode 3** | Code, VFX Prosedural, & Unity Engine Integration | 9 Menit | Impor aset Unity 2D, automasi panggung, prompt modular Antigravity untuk 6 skrip C# inti (partikel air 2D collision + *dynamic time modifier*), 3 kasus *debugging* nyata, dan perakitan *Sorting Order* |
| **Episode 4** | Final Gameplay & Critical Reflection | 5 Menit | Playthrough demo penuh (*Main Menu* hingga *Time's Up!*), evaluasi limitasi teknis Fooocus/Suno/Antigravity, catatan etika & hak cipta (CC0 + GenAI), serta kesimpulan alur kerja tim |

---

# EPISODE 1: Ideation, GDD, & AI Pipeline Setup

**Judul Video:** `[Ep. 1] Bikin Game Karhutla 2D dengan Generative AI — Ideation, GDD, & Pipeline Setup | FLAME HUNT`
**Estimasi Durasi:** 6 Menit (`00:00 – 06:00`)
**Fokus Utama:** Konsep game *FLAME HUNT*, penyusunan GDD dibantu LLM (perbandingan iterasi prompt), visualisasi mindmap di Excalidraw, perancangan estetika panggung berlapis, dan arsitektur tools AI.

---

### `[00:00 – 01:00]` Segment 1: Pembuka, Hook Demo Singkat, & Brainstorming Ide

* **Visual:**
  * Pembuka *on-cam* (atau intro slide judul **FLAME HUNT — Devlog Tutorial Series**).
  * Potongan *teaser* singkat 5 detik gameplay akhir *FLAME HUNT* (semprotan air memadamkan api kartun, kepulan asap, efek layar bergetar) agar penonton langsung melihat hasil yang akan dibuat.
  * Kembali ke *on-cam* / layar referensi [Kenney Shooting Gallery](https://kenney.nl/assets/shooting-gallery) dan mindmap `brainstorm-karhutla.excalidraw`.
* **Voiceover:**
  > "Halo semuanya, selamat datang di episode pertama serial video tutorial pengembangan game berbasis Generative AI. Di empat episode ke depan, kita bakal membedah langkah demi langkah cara membangun game prototipe berjudul **FLAME HUNT**—sebuah game *2D Shooting Gallery* bertema pemadaman kebakaran hutan dan lahan, atau Karhutla, menggunakan Unity 2D.
  >
  > Ide awalnya terinspirasi dari game arcade klasik bergaya *Duck Hunt* dan paket aset *Shooting Gallery* dari Kenney. Alih-alih menembak bebek dengan senapan, kita mengadaptasi konsepnya ke tema edukasi lingkungan: pemain mengendalikan nozzle selang pemadam kebakaran untuk menyemprot dan memadamkan kobaran api yang terus bergerak di depan barisan pepohonan hutan. Di episode pertama ini, kita fokus membahas proses *ideation*, menyusun Game Design Document singkat bareng LLM, merancang estetika panggung 2.5D berlapis, dan menetapkan arsitektur tools AI yang bakal dipakai di seluruh produksi."

---

### `[01:00 – 02:30]` Segment 2: Penyusunan GDD & Iterasi Mekanik Inti dengan LLM

* **Visual:**
  * Screen record antarmuka LLM (Gemini / ChatGPT) menampilkan perbandingan **Initial Prompt** yang masih generik versus **Final Refined Prompt** yang menghasilkan aturan *vertical slice* ketat (30 detik, partikel semprot air kontinu, *dynamic time modifier*).
  * Beralih ke papan mindmap Excalidraw (`brainstorm-karhutla.excalidraw`) bagian **Konsep & GDD Dasar**.
* **Prompt Box (Untuk Layar & AI Prompt Log Book):**
  * **Initial Prompt (Terlalu Luas / Berisiko Overscoping):**
    > *"Buatkan konsep dan GDD game 2D bertema kebakaran hutan terinspirasi Duck Hunt untuk Unity."*
    *(Catatan hasil awal: AI cenderung menyarankan banyak level, sistem upgrade toko, boss fight, dan bar kesehatan hutan kompleks—terlalu besar untuk prototipe 1 level.)*
  * **Final Refined Prompt (Terkunci Vertical Slice):**
    > *"Rumuskan mini-GDD vertical slice 1 level untuk game Unity 2D Shooting Gallery berjudul FLAME HUNT (durasi main 1 sesi 30 detik, kontrol mouse). Ganti mekanik tembak instan menjadi semprotan partikel air kontinu yang mengecilkan api hingga padam. Tambahkan mekanik risk-reward berupa pengubah waktu dinamis (-1 detik sampai +5 detik) dengan indikator warna pada target api agar pemain harus cermat memilih prioritas target."*
* **Voiceover:**
  > "Salah satu jebakan terbesar saat memakai AI untuk *ideation* adalah *overscoping*. Saat kita melempar *initial prompt* yang terlalu umum ke LLM seperti Gemini atau ChatGPT, responsnya langsung menyarankan sistem banyak level, *upgrade* peralatan, sampai *boss fight*. Padahal untuk prototipe *vertical slice*, kita butuh satu *core gameplay loop* yang ketat dan langsung seru dimainkan.
  >
  > Jadi kita persempit lewat *refined prompt* dengan batasan yang tegas: satu sesi berlangsung tiga puluh detik, kontrol penuh memakai mouse, dan mekanik menembak diubah menjadi semprotan air kontinu. Setiap api harus disemprot terus-menerus sekitar nol koma tujuh lima detik sampai ukurannya mengecil dan padam, lalu memberi sepuluh poin.
  >
  > Biar nggak monoton, kita tambahkan satu mekanik *risk-reward* yang unik: setiap target api punya **Dynamic Time Modifier** acak antara minus satu detik sampai plus lima detik yang berubah setiap tiga detik sekali, ditandai lewat gradasi warna sprite—hijau artinya bonus waktu, putih netral, dan merah artinya penalti waktu. Jadi pemain nggak cuma asal semprot, tapi juga harus membaca warna target sebelum waktu habis dan layar *Time's Up* muncul."

---

### `[02:30 – 04:00]` Segment 3: Perancangan Estetika Visual, Panggung Berlapis, & 2D Parallax

* **Visual:**
  * Zoom ke bagian **Referensi Aset Kenney** dan **Arsitektur 2D Parallax** pada mindmap Excalidraw.
  * Tampilkan *preview* cepat transisi dari `MainMenu.unity` (kursor digerakkan kiri-kanan sehingga panggung ikut bergeser halus secara *parallax*) ke *scene* gameplay `DuckHunt.unity` dengan tumpukan *sorting layer*.
* **Voiceover:**
  > "Sekarang kita bahas gaya estetika visualnya. Meskipun proyek ini dibangun di kanvas 2D menggunakan Unity Universal Render Pipeline, kita ingin panggungnya punya rasa kedalaman seperti panggung teater karnaval 2.5D yang hidup.
  >
  > Strateginya adalah membagi panggung menjadi lapisan hierarkis yang jelas berdasarkan *Sorting Order*. Di lapisan paling belakang ada dinding kayu dan langit awan. Di depannya berdiri deretan pepohonan *oak* dan *pine* sebagai lanskap hutan. Tepat di depan pohon, di situlah arena utama tempat target-target api meluncur bolak-balik di atas stik kayu. Lalu di depan jalur target, kita tumpuk barisan rumput, ombak air, bingkai tirai merah khas panggung karnaval, hingga paling depan ada nozzle selang pemadam yang berputar mengikuti posisi mouse.
  >
  > Khusus di layar **Main Menu FLAME HUNT**, seluruh lapisan panggung ini juga kita beri efek **2D Parallax** yang merespons pergerakan kursor mouse secara halus, sehingga sejak pertama kali game dibuka, kesan kedalaman 2.5D-nya sudah langsung terasa."

---

### `[04:00 – 05:30]` Segment 4: Arsitektur 3 Pilar Tools Generative AI

* **Visual:**
  * Tampilkan diagram **Arsitektur Tools AI** (bisa dari blok 3 Excalidraw yang sudah diperbarui agar akurat dengan proyek aktual):
    1. **LLM (Gemini/ChatGPT) + Excalidraw** → Ideation, Mini-GDD, Struktur Mekanik.
    2. **Fooocus (`JuggernautXL`) + Unity Sprite Editor** → Generasi khusus sprite sheet api kartun 10-frame (`fire1.png`), *remove background*, *slicing*, & animasi `fire.anim` (dipadukan dengan base assets Kenney CC0).
    3. **Suno AI + Audio Trimming** → Generasi seluruh audio game: 1 BGM (`bgm_circus_chase.mp3`) dan 5 SFX (`sfx_fire_loop`, `sfx_water_burst`, `sfx_water_splash`, `sfx_fire_extinguished`, `sfx_victory_ding`).
    4. **Antigravity** → Coding C# Unity modular, automasi *scene builder*, sistem partikel prosedural, *refactoring*, dan *debugging*.
* **Voiceover:**
  > "Agar pengembangan game ini efisien tapi tetap rapi secara teknis, kita membagi alur produksi ke tiga pilar utama Generative AI yang saling melengkapi—ditambah LLM di tahap desain awal.
  >
  > Pilar pertama adalah **Visual Assets**. Kita memanfaatkan paket aset dasar berlisensi CC0 dari Kenney untuk struktur panggung, lalu menggunakan **Fooocus** dengan base model **JuggernautXL** khusus untuk men-generate aset visual kustom utamanya, yaitu *sprite sheet* api kartun sepuluh frame agar nyala apinya serasi dengan gaya vektor *flat* ala Kenney. Setelah itu kita lakukan *finishing* manual berupa penghapusan *background* dan pemotongan frame di Unity Sprite Editor.
  >
  > Pilar kedua adalah **Audio & Atmosphere**. Seluruh kebutuhan audio game—baik satu musik latar utama bergaya *arcade circus chase* maupun lima efek suara mulai dari derau api, semburan air, cipratan, desisan api padam, sampai *victory ding*—semuanya kita hasilkan dengan **Suno AI**, lalu kita kurasi dan potong durasinya secara presisi.
  >
  > Pilar ketiga adalah **Code & Debugging Assistant**. Kita menggunakan **Antigravity** untuk membantu menyusun enam skrip C# modular di Unity, membangun sistem partikel air dan asap secara prosedural lewat kode, sampai membantu proses *debugging* ketika muncul kendala di *Play Mode*."

---

### `[05:30 – 06:00]` Segment 5: Penutup & Teaser Episode 2

* **Visual:**
  * Kembali ke *on-cam* / slide ringkasan Episode 1 dengan checklist: Konsep ✅, Mini-GDD ✅, Estetika Panggung ✅, AI Pipeline ✅.
  * *Preview* sekilas tampilan Fooocus dan Suno AI.
* **Voiceover:**
  > "Fondasi konsep *FLAME HUNT*, aturan main *vertical slice*, tata panggung berlapis, dan pembagian tools AI-nya sekarang sudah kita kunci rapi. Di episode kedua nanti, kita bakal langsung masuk ke dapur produksi aset: mengulik formula prompt di Fooocus untuk menghasilkan *sprite sheet* api sepuluh frame yang bersih, memotongnya jadi animasi di Unity, serta meracik satu BGM dan lima SFX menggunakan Suno AI. Sampai jumpa di episode kedua!"

---
---

# EPISODE 2: Asset Generation — Visual Api (Fooocus) & Audio Lengkap (Suno AI)

**Judul Video:** `[Ep. 2] Generate Sprite Sheet Api di Fooocus & BGM+SFX di Suno AI — Kurasi & Slicing | FLAME HUNT`
**Estimasi Durasi:** 9 Menit (`00:00 – 09:00`)
**Fokus Utama:** Demonstrasi formulasi prompt (*Initial vs Refined*) di Fooocus (`JuggernautXL`) untuk sprite sheet api `fire1.png`, perbandingan iterasi, *remove background*, *sprite slicing* 10-frame menjadi `fire.anim` di Unity, generasi 1 BGM + 5 SFX di Suno AI beserta *trimming/mastering*, dan pengujian keselarasan aset.

---

### `[00:00 – 00:50]` Segment 1: Recap Singkat & Target Produksi Aset

* **Visual:**
  * Cuplikan cepat 10 detik diagram pipeline dari Episode 1.
  * Tampilkan struktur folder Unity: `Assets/Stall/` (untuk sprite api & animasi) dan `Assets/Sound/BGM/` serta `Assets/Sound/SFX/`.
* **Voiceover:**
  > "Kembali lagi di episode kedua serial tutorial pembuatan game **FLAME HUNT**. Setelah di episode pertama kita mengunci GDD dan arsitektur AI-nya, sekarang kita masuk ke tahap produksi aset. Target kita di episode ini ada dua: pertama, menghasilkan *sprite sheet* animasi api kartun yang menyatu dengan gaya aset Kenney memakai **Fooocus**; dan kedua, menghasilkan seluruh koleksi audio—satu BGM dan lima SFX—menggunakan **Suno AI**, lengkap dengan tahap kurasi dan *finishing* manualnya."

---

### `[00:50 – 03:00]` Segment 2: Generasi Sprite Sheet Api di Fooocus (`JuggernautXL`)

* **Visual:**
  * Screen record antarmuka **Fooocus** (Advanced tab terbuka: Base Model `JuggernautXL`, Styles dicentang: *SAI Digital Art* / *Flat 2D Art* / *Vector* sesuai yang dipakai).
  * Tampilkan perbandingan *side-by-side* hasil **Initial Prompt** (api terlalu realistis/bergradasi 3D/tidak teratur letaknya) vs **Final Refined Prompt** (`fire1.png` — grid 2x5 berisi 10 frame api kartun seragam dengan garis tepi hitam tebal di latar putih bersih).
* **Prompt Box Visual (Fooocus — `fire1.png`):**
  * **Initial Prompt (Gagal Konsistensi Gaya):**
    > *"cartoon fire flame sprite sheet for 2D game"*
    *(Masalah yang muncul: pencahayaan terlalu realistis, gradasi api menyatu ke latar gelap, ukuran antar frame tidak seimbang sehingga sulit di-slice.)*
  * **Final Refined Prompt:**
    > `2D cartoon fire flame animation sprite sheet, 10 frames arranged in 2 rows of 5, simple clean vector shapes, bold thick black outline, flat vibrant orange and yellow colors, flat base bar at bottom, Kenney 2D game asset style, isolated on solid pure white background`
  * **Negative Prompt:**
    > `realistic fire, photorealistic, 3D render, smoke background, dark background, complex gradients, blurry, text, watermark, overlapping frames`
* **Voiceover:**
  > "Kita mulai dari aset visual utama yang digenerate AI, yaitu karakter target api. Tantangan terbesar saat memadukan gambar AI dengan paket aset Kenney adalah menjaga konsistensi gaya *flat vector* dengan garis tepi yang tegas.
  >
  > Pada *initial prompt* pertama yang masih singkat, Fooocus dengan model JuggernautXL menghasilkan gambar api yang terlalu realistis, penuh efek *glow*, dan posisinya saling bertumpuk sehingga tidak bisa dipotong jadi animasi.
  >
  > Maka kita perbaiki lewat *refined prompt* yang lebih terstruktur. Kita sebutkan secara eksplisit tata letak *sprite sheet* sepuluh frame dalam dua baris lima kolom, garis tepi hitam tebal, palet warna kuning-oranye datar, dan latar putih polos. Tidak kalah penting, kita kunci *negative prompt* dengan kata kunci seperti *realistic fire*, *3D render*, *complex gradients*, dan *overlapping frames*. Hasil akhirnya jauh lebih bersih: sepuluh variasi bentuk lidah api kartun yang posisinya terpisah rapi dan siap dianimasikan."

---

### `[03:00 – 04:45]` Segment 3: Kurasi, Remove Background, & Sprite Slicing di Unity

* **Visual:**
  * Tampilkan perbandingan 2–3 *seed* hasil generate Fooocus, pilih kandidat terbaik (`fire1.png`).
  * Proses menghapus latar putih (*remove background* via `remove.bg` atau editor grafis sehingga menjadi PNG transparan dengan kanal alpha bersih).
  * Masuk ke **Unity Inspector** untuk `Assets/Stall/fire1.png`:
    * `Texture Type`: `Sprite (2D and UI)`
    * `Sprite Mode`: `Multiple`
    * Buka **Sprite Editor** → **Slice** (Automatic / Grid) hingga terbentuk 10 sub-sprite (`fire1_0` s.d. `fire1_9`), atur *pivot* di bagian bawah (*Bottom*) agar saat api mengecil nanti tidak melayang!
    * Drag ke *Scene* / *Animation Window* untuk membuat clip `Assets/Stall/animation/fire.anim` (Sample Rate **12 FPS**, *Loop Time* aktif) dan `fire1_0.controller`.
* **Voiceover:**
  > "Output mentah dari AI jarang langsung siap masuk game tanpa sentuhan tangan manusia. Setelah mengkurasi beberapa iterasi *seed* dan memilih *sprite sheet* dengan ketebalan garis paling konsisten, kita bawa file gambarnya ke proses penghapusan latar putih agar transparansi *alpha*-nya bersih tanpa sisa piksel putih di pinggiran outline.
  >
  > Setelah jadi file `fire1.png` transparan, kita impor ke folder `Assets/Stall` di Unity. Di Inspector, kita ubah *Texture Type* menjadi *Sprite 2D and UI*, lalu ubah *Sprite Mode* dari *Single* ke **Multiple**. Selanjutnya kita buka **Unity Sprite Editor** untuk melakukan *slicing* menjadi sepuluh frame terpisah. Tips penting: pastikan titik *pivot* setiap frame diletakkan di bagian bawah api, supaya nanti di Episode 3 saat api mengecil terkena semprotan air, pangkal apinya tetap menempel rapi di dudukannya.
  >
  > Terakhir, kesepuluh frame hasil *slice* tadi kita gabungkan menjadi *Animation Clip* bernama `fire.anim` dengan *sample rate* dua belas FPS dan mode *Loop Time* aktif. Sekarang target api kita sudah berkobar hidup dengan gaya kartun yang menyatu dengan pohon dan tirai panggung dari Kenney."

---

### `[04:45 – 07:30]` Segment 4: Generasi BGM & 5 SFX di Suno AI + Teknik Trimming Audio

* **Visual:**
  * Screen record antarmuka **Suno AI** (mode **Custom**, aktifkan toggle **Instrumental** agar tanpa vokal).
  * Tampilkan perbandingan **Initial Prompt vs Refined Prompt** untuk BGM (`bgm_circus_chase.mp3`), lalu putar potongan audionya 8–10 detik.
  * Tampilkan pembuatan prompt untuk **5 SFX** di Suno AI (`sfx_fire_loop`, `sfx_water_burst`, `sfx_water_splash`, `sfx_fire_extinguished`, `sfx_victory_ding`).
  * Tampilkan layar editor audio (mis. Audacity / DAW) yang memperlihatkan cara *trimming* klip pendek (0,3–2 detik), menambahkan *fade-in/fade-out* singkat agar tidak bunyi *klik*, dan mengekspor ke format `.mp3` di `Assets/Sound/BGM/` dan `Assets/Sound/SFX/`.
* **Prompt Box Audio (Suno AI — Mode Custom & Instrumental):**
  * **1. BGM Utama (`bgm_circus_chase.mp3`):**
    * *Initial Prompt:* `upbeat game background music for firefighting arcade` *(Hasil: terlalu generik seperti musik pop/EDM, kurang nuansa panggung karnaval)*
    * *Final Refined Style Prompt:* `fast upbeat 2D arcade circus chase soundtrack, playful brass, bouncy woodwinds, xylophone, energetic cartoon carnival shooting gallery theme, looping rhythm, 132 bpm, instrumental, no vocals`
  * **2. Koleksi 5 SFX (Prompt Suno AI + Ekstraksi Klip Pendek):**
    * `sfx_fire_loop.mp3`: `ambient crackling campfire and steady burning flames sound effect, warm fire loop, no music, no melody, no vocals` *(di-trim jadi loop ambience halus ~10–15 detik)*
    * `sfx_water_burst.mp3`: `pressurized water hose spray whoosh burst sound effect, crisp arcade liquid jet, short punchy sound, no music` *(di-trim ~0.6–0.9 detik)*
    * `sfx_water_splash.mp3`: `short 8-bit cartoon water droplet splash impact sound effect, crisp bubbly pop, no background music` *(di-trim ~0.3–0.5 detik)*
    * `sfx_fire_extinguished.mp3`: `cartoon fire extinguished steam sizzle hissing sound effect, water hitting hot flame pssshhh, short crisp foley, no music` *(di-trim ~0.6–0.8 detik)*
    * `sfx_victory_ding.mp3`: `bright arcade coin chime victory ding sound effect, cheerful retro bell reward jingle, short crisp note, no music` *(di-trim ~0.5–0.8 detik)*
* **Voiceover:**
  > "Sekarang kita pindah ke pilar audio menggunakan **Suno AI**. Seluruh aset suara di *FLAME HUNT*—baik satu musik latar maupun lima efek suaranya—kita generate di sini dengan mode **Custom** dan opsi **Instrumental** menyala supaya tidak muncul vokal.
  >
  > Pertama untuk BGM utama, `bgm_circus_chase.mp3`. Pada *initial prompt* yang terlalu umum, Suno menghasilkan musik elektronik standar yang kurang cocok dengan panggung tirai karnaval kita. Maka di *refined prompt*, kita masukkan kata kunci gaya *arcade circus chase*, instrumen *playful brass*, *xylophone*, dan tempo cepat seratus tiga puluh dua BPM. Hasilnya langsung terasa ceria sekaligus memacu adrenalin seperti wahana tembak target di pasar malam.
  >
  > Nah, bagian yang paling menantang adalah membuat lima efek suara—yaitu derau api (`sfx_fire_loop`), semburan selang air (`sfx_water_burst`), cipratan air (`sfx_water_splash`), desisan api padam (`sfx_fire_extinguished`), dan bunyi skor (`sfx_victory_ding`)—menggunakan Suno AI. Karena Suno pada dasarnya dirancang untuk membuat lagu berdurasi penuh, kita perlu menambahkan kata kunci *no music, no melody, sound effect* dan melakukan beberapa kali iterasi agar muncul bagian suara foley yang bersih.
  >
  > Setelah dapat momen suara yang pas di dalam trek hasil generate, di sinilah tahap *mastering* dan kurasi manual berperan: kita bawa audionya ke editor audio, kita potong atau *trim* tepat di bagian *attack* dan *tail* suaranya agar durasinya sangat responsif di bawah satu detik untuk SFX *one-shot*, tambahkan sedikit *fade-out* supaya tidak memicu bunyi *popping*, dan normalisasi volumenya agar seimbang dengan BGM."

---

### `[07:30 – 08:30]` Segment 5: Review Keselarasan Aset Visual & Audio

* **Visual:**
  * Buka Unity *Scene View* / *Preview* menampilkan panggung lengkap: tirai merah, pohon, rumput, selang pemadam (`Selang air2.png`), langit awan (`awan.png`), dan animasi `fire.anim` yang sedang berkobar.
  * Putar `bgm_circus_chase.mp3` di latar belakang, lalu klik *preview* satu per satu kelima SFX di Inspector Unity untuk menunjukkan harmoni gaya kartun visual dan audionya.
* **Voiceover:**
  > "Sebelum kita menulis satu baris kode pun, penting untuk menguji keselarasan semua aset dalam satu ruang. Bisa kita lihat di *viewport* Unity: animasi api sepuluh frame dari Fooocus berdiri tegas di depan pohon dan rumput Kenney, warna oranye cerahnya kontras dengan latar langit dan dinding kayu, lalu saat kita padukan dengan musik *circus chase* dan lima SFX hasil kurasi Suno AI, atmosfer *arcade*-nya langsung menyatu utuh."

---

### `[08:30 – 09:00]` Segment 6: Outro & Teaser Episode 3

* **Visual:**
  * Transisi membuka jendela **Antigravity** berdampingan dengan proyek Unity `Tugas Pak Aris Karhutlah`.
* **Voiceover:**
  > "Semua aset visual dan audio sudah bersih, terpotong rapi, dan siap masuk dapur pemrograman. Di episode ketiga nanti, kita akan menggandeng **Antigravity** untuk menyusun seluruh logika game di Unity—mulai dari automasi perakitan scene, sistem semprotan partikel air dengan *2D collision*, mekanik pengubah waktu dinamis, sampai sesi *debugging* nyata dari bug-bug yang muncul saat kita tes kode buatan AI. Sampai ketemu di episode ketiga!"

---
---

# EPISODE 3: Code, VFX Prosedural, & Unity Engine Integration

**Judul Video:** `[Ep. 3] Coding C# Unity dengan Antigravity — Particle Water Collision, Audio Dinamis, & Debugging | FLAME HUNT`
**Estimasi Durasi:** 9 Menit (`00:00 – 09:00`)
**Fokus Utama:** Setup impor aset Unity 2D, automasi perakitan scene (`DuckHuntSceneBuilder.cs`), formulasi prompt modular ke Antigravity (*Initial vs Refined*) untuk 6 skrip C# inti + VFX prosedural, **3 kasus debugging nyata** dari pengembangan *FLAME HUNT*, perakitan hierarki *Sorting Order*, dan uji *Play Mode*.

---

### `[00:00 – 01:15]` Segment 1: Struktur Proyek Unity & Automasi Scene Builder

* **Visual:**
  * Tampilkan struktur folder proyek Unity (`Unity 2022.3.48f1` URP 2D): `Assets/Editor/`, `Assets/HUD/`, `Assets/Objects/`, `Assets/Scenes/` (`MainMenu.unity`, `DuckHunt.unity`), `Assets/Scripts/`, `Assets/Sound/`, `Assets/Stall/`.
  * Tunjukkan sekilas skrip editor `DuckHuntSceneBuilder.cs` (menu `DuckHunt > Rebuild Complete Scene`) yang mengonfigurasi *Pixels Per Unit* (`PPM = 64`), `FilterMode.Point`, dan menata objek dasar panggung otomatis.
* **Voiceover:**
  > "Selamat datang di episode ketiga, bagian paling teknis di serial **FLAME HUNT**: integrasi ke Unity Engine dan pemrograman C# berbantuan **Antigravity**.
  >
  > Proyek ini kita bangun di Unity 2022.3 URP 2D. Supaya penataan puluhan sprite panggung—mulai dari kayu latar, awan, pohon, rumput, ombak, hingga tirai karnaval—nggak memakan waktu lama saat ditata manual satu per satu, di tahap awal kita meminta Antigravity membuatkan satu *Editor Script* bernama `DuckHuntSceneBuilder.cs`. Skrip ini otomatis menyetel *Texture Type* ke *Sprite 2D*, menyamakan *Pixels Per Unit* di angka enam puluh empat, mengatur koordinat panggung, hingga menyusun *Sorting Order* dari belakang ke depan hanya dengan satu klik di menu editor Unity."

---

### `[01:15 – 03:45]` Segment 2: Formulasi Prompt Antigravity & Arsitektur 6 Skrip Modular

* **Visual:**
  * Screen record antarmuka **Antigravity** menampilkan evolusi **Initial Prompt** ke **Final Refined Prompt** (bagaimana awalnya berbasis klik *raycast*, lalu kita tingkatkan menjadi sistem **ParticleSystem 2D Collision** yang jauh lebih terasa seperti selang pemadam sungguhan).
  * Tampilkan daftar 6 file skrip di `Assets/Scripts/` sambil menyorot peran masing-masing:
    1. `Player.cs` (+ `WaterParticleCollisionRelay`)
    2. `Target.cs` (+ `CameraShakeEffect`)
    3. `GameManager.cs`
    4. `AudioManager.cs`
    5. `MainMenuManager.cs`
    6. `MainMenuParallax.cs`
* **Prompt Box Coding (Antigravity — Arsitektur Modular C# Unity):**
  * **Initial Prompt (Versi Dasar — Terlalu Sederhana):**
    > *"Buatkan skrip Unity 2D untuk menembak target api pakai klik kiri mouse dan menambah skor."*
    *(Evaluasi: Mekanik klik instan terasa seperti menembak senjata api biasa, kurang meyakinkan sebagai selang pemadam kebakaran dan belum ada VFX semprotan air.)*
  * **Final Refined Prompt (Modular & Prosedural):**
    > *"Refactor mekanik FLAME HUNT ke arsitektur skrip C# Unity yang modular:
    > 1. `Player.cs`: Gerakkan crosshair & rotasi selang pemadam (`rifle`) mengikuti posisi mouse dengan efek sway dan batas sudut rotasi `-80°` sampai `80°`. Matikan hit klik raycast; ganti dengan `ParticleSystem` semprotan air (`WaterSprayParticles`) ber-`Collision2D` dan `WaterSplashParticles` menggunakan tekstur droplet prosedural yang memicu `WaterParticleCollisionRelay`.
    > 2. `Target.cs`: Gerakkan target api bolak-balik memantul di tepi layar. Tangkap `OnParticleCollision`; butuhkan semprotan kontinu `0.75s` agar padam sambil mengecilkan skala api secara progresif hingga `0.15`, lalu picu partikel asap (`ExtinguishSmokeParticles`), `CameraShakeEffect`, dan respawn `3s`. Tambahkan `Dynamic Time Modifier` acak (`-1s` s.d. `+5s`) yang di-reroll tiap `3s` beserta transisi warna indikator (merah/putih/hijau).
    > 3. `GameManager.cs` & `AudioManager.cs`: Kelola timer `30s`, skor `+10`, popup `+X.Xs/-X.Xs`, layar `TIME'S UP!` + restart tombol `R`, serta manajemen 1 BGM & 5 SFX dinamis dengan proteksi cooldown throttling.
    > 4. `MainMenuManager.cs` & `MainMenuParallax.cs`: Navigasi `PLAY/QUIT` dan efek parallax 2D halus berbasis posisi mouse."*
* **Voiceover:**
  > "Di tahap pemrograman inti, kunci mendapatkan kode bersih dari Antigravity adalah meminta arsitektur yang **modular** dan spesifik ke perilaku fisika Unity.
  >
  > Menariknya, di iterasi awal kita sempat memakai logika klik *raycast* biasa. Tapi saat dicoba, rasanya malah seperti menembak pistol, bukan menyemprotkan air pemadam. Jadi kita *refactor* lewat *refined prompt* yang jauh lebih matang.
  >
  > Pertama di `Player.cs`, kita matikan logika tembak klik instan, lalu kita bangun sistem semprotan air menggunakan **Unity Particle System** dengan mode **Collision 2D** yang ujungnya menempel tepat di bibir sprite selang pemadam. Bahkan tekstur tetesan air dan cipratannya (`WaterSprayParticles` dan `WaterSplashParticles`) dibuat secara prosedural lewat kode `Texture2D`, sehingga langsung jalan tanpa perlu aset partikel tambahan.
  >
  > Kedua di `Target.cs`, setiap target bergerak memantul di batas kamera dan mendeteksi semprotan melalui `OnParticleCollision`. Pemain harus menahan semprotan sekitar nol koma tujuh lima detik: makin lama disemprot, apinya makin mengecil, lalu saat padam langsung meledak jadi kepulan asap prosedural disertai efek `CameraShakeEffect`, baru muncul kembali tiga detik kemudian. Di skrip yang sama juga tertanam sistem *Dynamic Time Modifier* yang me-*reroll* bonus atau penalti waktu tiap tiga detik dengan transisi warna halus.
  >
  > Sementara `GameManager.cs` mengurus hitungan mundur tiga puluh detik, skor, dan panel `TIME'S UP!`; `AudioManager.cs` mengatur pemutaran BGM persisten lintas scene serta suara derau api yang otomatis berhenti bila semua api sedang padam; dan di scene pembuka ada `MainMenuManager.cs` serta `MainMenuParallax.cs` untuk menggerakkan tiap layer latar mengikuti kursor mouse."

---

### `[03:45 – 06:45]` Segment 3: Sesi Debugging Nyata — 3 Bug Kode AI & Solusinya

* **Visual:**
  * Tampilkan rekaman *before–after* atau sorotan baris kode spesifik di `Target.cs`, `Player.cs`, dan `AudioManager.cs` untuk **3 kasus bug nyata** yang benar-benar terjadi selama pengembangan:
    1. **Bug 1 — Visual Target & Posisi Y Rusak Saat Mengecil (`Target.cs`)**
    2. **Bug 2 — Deteksi Semprotan Terputus & SFX Cipratan Clipping (`Target.cs` & `AudioManager.cs`)**
    3. **Bug 3 — Rotasi Selang Kebablasan & Persistensi HUD/Audio Lintas Scene (`Player.cs`, `GameManager.cs`, `AudioManager.cs`)**
* **Troubleshooting Notes (Untuk Layar & Prompt Log Book):**
  * **Masalah 1 (Pengecilan Skala & Posisi Turun ke Rumput):**
    * *Penyebab:* Kode awal AI mengecilkan seluruh `transform.localScale` objek `Target`, sehingga batang penyangga ikut menyusut dan posisi api tampak melorot ke bawah rumput.
    * *Solusi:* Pisahkan referensi khusus `fireVisual` agar hanya sprite api yang mengecil (`fireVisual.localScale = initialFireScale * scaleMultiplier`), serta kunci sumbu Y di `initialPositionY`.
  * **Masalah 2 (Partikel Diskrit Putus-Putus & Audio SFX Tumpang-Tindih):**
    * *Penyebab:* Tetesan partikel menabrak collider secara terputus antar-frame sehingga timer semprotan sering ter-reset ke nol, sementara di saat bersamaan puluhan tabrakan partikel per detik memicu `sfx_water_splash` bertumpuk hingga suaranya pecah (*clipping*).
    * *Solusi:* Tambahkan `sprayGracePeriod = 0.15f` di `Target.cs` agar jeda tipis antar tetesan tetap dihitung sebagai semprotan kontinu; lalu di `AudioManager.cs` tambahkan *cooldown throttling* (`waterSplashCooldown = 0.18f`, `waterBurstCooldown = 0.15f`) plus variasi *pitch* acak (`0.95f` – `1.06f`) agar terdengar natural dan tidak pecah.
  * **Masalah 3 (Rotasi Selang Berlebihan & Duplikasi Manager Saat Restart):**
    * *Penyebab:* Mengarahkan mouse ke sudut bawah membuat selang berputar terlalu miring hingga pangkal bawah gambarnya terlihat kosong; selain itu perpindahan scene `MainMenu` ↔ `DuckHunt` berisiko meninggalkan UI HUD di menu atau menduplikasi `AudioManager`.
    * *Solusi:* Batasi sudut putar selang memakai `Mathf.Clamp` antara `-80°` sampai `+80°` di `Player.cs`; serta gunakan pola *Singleton* + hook `SceneManager.sceneLoaded` di `GameManager.cs` dan `AudioManager.cs` agar BGM tetap mulus lintas scene sementara HUD gameplay otomatis bersih saat kembali ke menu.
* **Voiceover:**
  > "Bagian terpenting saat ngoding dibantu AI adalah kita tidak boleh menelan mentah-mentah kode yang dihasilkan. Saat kita uji di *Play Mode*, ada tiga bug nyata yang langsung muncul dan harus kita perbaiki bersama Antigravity.
  >
  > **Bug pertama** terjadi di `Target.cs`. Awalnya, logika pengecilan api saat disemprot mengecilkan skala seluruh objek *Target*. Akibatnya, dudukan penyangganya ikut menyusut dan posisi api malah merosot tenggelam ke balik rumput. Solusinya, kita pisahkan referensi khusus bernama `fireVisual` sehingga yang mengecil murni hanya sprite apinya saja, lalu kita kunci koordinat Y-nya di `initialPositionY`.
  >
  > **Bug kedua** muncul karena sifat alami *Particle System*. Karena air berbentuk ratusan tetesan terpisah, ada jeda sepersekian detik antar tabrakan yang bikin progres pemadaman sering ter-reset ke nol. Sebaliknya, ketika banyak tetesan menabrak bersamaan, efek suara `sfx_water_splash` terpanggil puluhan kali sedetik sampai audionya *clipping* dan pecah. Kita atasi dengan dua langkah: menambahkan `sprayGracePeriod` sebesar nol koma lima belas detik di `Target.cs` agar semprotan tetap dianggap kontinu, lalu memasang *cooldown throttling* nol koma delapan belas detik ditambah variasi *pitch* acak di `AudioManager.cs`. Hasilnya, respons semprotan jauh lebih mulus dan suaranya renyah di telinga.
  >
  > **Bug ketiga** ada pada batas rotasi selang dan perpindahan scene. Kalau kursor ditarik terlalu ke bawah, selang ikut berputar ekstrem sampai bagian bawah sprite-nya terlihat terpotong. Kita perbaiki lewat `Mathf.Clamp` antara minus delapan puluh sampai plus delapan puluh derajat. Selain itu, kita rapikan siklus hidup `GameManager` dan `AudioManager` lewat `SceneManager.sceneLoaded` supaya musik latar tetap mengalir mulus dari Main Menu ke Gameplay tanpa terpotong atau terjadi duplikasi objek."

---

### `[06:45 – 08:15]` Segment 4: Perakitan Hierarki Sorting Order & Wiring Scene

* **Visual:**
  * Tampilkan Hierarchy & Inspector di Unity pada `MainMenu.unity` dan `DuckHunt.unity`:
    * Urutan *Sorting Order* di `DuckHunt.unity`:
      * `-50`: `bg_wood` / latar langit
      * `-40`: `Clouds`
      * `-30`: `Trees` (`tree_oak`, `tree_pine`)
      * `0`: `Targets` (`Target1`, `Target2`, `Target3` + `fire1_0` animasi)
      * `10`: `Grass`
      * `20–25`: `Water` (`water_back`, `water_front`)
      * `30–33`: `Curtains` (tirai kiri, kanan, atas, tali)
      * `49`: `WaterSprayParticles`
      * `50`: `rifle` (`Selang air2.png`)
      * `51`: `WaterSplashParticles`
      * `55`: `ExtinguishSmokeParticles`
      * `100`: `Crosshair`
      * `200`: `GameHUDCanvas` (Timer, Score, Time Modifier Feedback, Panel `TIME'S UP!`)
  * Perlihatkan juga komponen `AudioManager` di Inspector dengan 1 BGM dan 5 SFX Suno AI sudah terpasang pada slot masing-masing.
* **Voiceover:**
  > "Setelah seluruh skrip bebas dari *error*, kita pastikan seluruh perakitan panggung di *Scene View* sudah terhubung dengan rapi. Di *DuckHunt scene*, kita kunci urutan *Sorting Order* secara hierarkis: dinding latar di minus lima puluh, awan minus empat puluh, pepohonan minus tiga puluh, lalu tiga target api aktif di angka nol. Di depannya berjajar rumput di sepuluh, ombak di dua puluh, tirai panggung di tiga puluh, partikel semprotan air di empat puluh sembilan, selang pemadam di lima puluh, cipratan dan kepulan asap di lima puluh satu sampai lima puluh lima, crosshair di seratus, dan seluruh antarmuka HUD di kanvas dua ratus.
  >
  > Di objek `AudioManager`, keenam file audio dari Suno AI—BGM *circus chase* dan lima SFX—sudah terhubung ke masing-masing *AudioSource* terpisah, sehingga volume BGM, ambience api, dan SFX bisa kita atur seimbang."

---

### `[08:15 – 09:00]` Segment 5: Uji Coba Play Mode & Penutup Episode 3

* **Visual:**
  * Tekan tombol **Play** di Unity Editor: uji singkat dari `MainMenu` (gerakkan mouse lihat parallax), klik `PLAY`, arahkan selang menyemprot api hingga mengecil, muncul asap + *camera shake*, skor naik `+10`, teks bonus `+X.Xs` muncul hijau di atas layar.
* **Voiceover:**
  > "Mari kita tekan *Play* untuk memverifikasi integrasi akhirnya. Di Main Menu, *parallax* bergerak halus mengikuti mouse. Masuk ke gameplay, selang pemadam berputar responsif, semprotan partikel air mengenai target api, apinya menyusut lalu padam dengan kepulan asap, *screen shake*, dan bunyi desisan plus *victory ding*, sementara skor dan bonus waktu langsung terbarui di HUD.
  >
  > Tahap integrasi engine dan coding sudah selesai dan stabil. Di episode terakhir nanti, kita akan memainkan demo penuh **FLAME HUNT** tanpa gangguan overlay teknis, sekaligus melakukan refleksi kritis mengenai limitasi teknis AI, etika dan hak cipta, serta evaluasi alur kerja tim kami. Sampai jumpa di episode keempat!"

---
---

# EPISODE 4: Final Gameplay & Critical Reflection

**Judul Video:** `[Ep. 4] Final Gameplay Demo FLAME HUNT & Refleksi Kritis Generative AI (Limitasi, Etika, & Workflow)`
**Estimasi Durasi:** 5 Menit (`00:00 – 05:00`)
**Fokus Utama:** Playthrough demo game utuh (Main Menu → Gameplay penuh 30 detik → Time's Up! & Replay), evaluasi limitasi teknis ketiga model AI (Fooocus, Suno AI, Antigravity), catatan etika & hak cipta (CC0 Kenney + transparansi GenAI), dan kesimpulan alur kerja tim.

---

### `[00:00 – 01:40]` Segment 1: Playthrough Demo Game Penuh (Clean Capture)

* **Visual:**
  * Rekaman layar penuh (*Maximize on Play* / *Playable Build*) **tanpa overlay teks teknis** agar kualitas gameplay, VFX, dan audio benar-benar menonjol:
    * Mulai dari `MainMenu` (**FLAME HUNT**): gerakkan mouse memperlihatkan *2D parallax*, lalu klik tombol **PLAY**.
    * Sesi gameplay utuh selama ~30–45 detik (karena ada bonus waktu!): perlihatkan pemain aktif mengincar target berwarna hijau (`+bonus waktu`), menghindari atau waspada terhadap target berwarna merah (`-penalti waktu`), memadamkan beberapa target berturut-turut dengan efek mengecilnya api, semburan asap, *camera shake*, dan perpaduan BGM + 5 SFX.
    * Timer mencapai `0.0s` (berubah merah di 5 detik terakhir) → muncul layar **TIME'S UP!** dengan **Final Score** dan tombol **PLAY AGAIN (R)**.
* **Voiceover:**
  > "Selamat datang di episode penutup serial tutorial **FLAME HUNT**. Setelah melewati tahap *ideation*, produksi aset visual dan audio, hingga pemrograman dan *debugging* di Unity, sekarang saatnya melihat hasil akhirnya dalam satu sesi *playthrough* utuh.
  >
  > Dari layar Main Menu, efek *2D parallax* langsung memberi nuansa panggung yang hidup. Begitu kita klik *Play*, musik *arcade* dari Suno AI berpadu dengan derau api di arena. Perhatikan bagaimana pemain harus membaca indikator warna pada target api—mengincar api bernuansa hijau untuk memperpanjang napas timer tiga puluh detik, sekaligus tetap menjaga semprotan air fokus selama nol koma tujuh lima detik agar api menyusut dan padam sempurna. Kepulan asap, getaran kamera singkat, desisan uap, hingga layar *Time's Up* berjalan stabil tanpa bug fatal, membuktikan bahwa prototipe *vertical slice* kita sudah utuh dan siap dimainkan."

---

### `[01:40 – 03:00]` Segment 2: Evaluasi Limitasi Teknis Model AI

* **Visual:**
  * Tampilkan *comparison slide* / *split-screen* nyata dari proses produksi:
    * **Fooocus (`JuggernautXL`):** Output mentah awal yang tidak konsisten bentuk/latarnya vs `fire1.png` yang sudah dibersihkan & di-slice manual.
    * **Suno AI:** Waveform lagu panjang hasil generate Suno vs potongan pendek 0,5 detik yang di-trim manual untuk `sfx_water_splash` & `sfx_fire_extinguished`.
    * **Antigravity:** Cuplikan *diff* perbaikan bug `fireVisual` & `AudioManager` throttling.
* **Voiceover:**
  > "Walaupun Generative AI memangkas waktu produksi secara signifikan, proyek ini juga membuka mata kami soal limitasi teknis nyata di tiap model.
  >
  > Pertama di sisi visual, **Fooocus** dengan model JuggernautXL masih kesulitan menjaga keseragaman proporsi dan ketebalan *outline* di kesepuluh frame *sprite sheet* dalam satu kali klik. Output mentahnya tetap membawa latar solid yang tidak transparan, sehingga kurasi manusia, penghapusan *background*, serta penyesuaian *pivot* manual di Unity Sprite Editor tidak bisa digantikan sepenuhnya.
  >
  > Kedua di ranah audio, **Suno AI** sangat luar biasa untuk menciptakan BGM berenergi tinggi, tetapi punya keterbatasan besar saat dipakai membuat efek suara atau SFX. Suno tidak memberi kontrol *stem* instrumen terpisah dan cenderung menyisipkan ritme musik di belakang efek suara, sehingga kami harus melakukan banyak iterasi prompt dan pemotongan audio manual yang teliti agar setiap SFX benar-benar bersih dan responsif.
  >
  > Ketiga di sisi pemrograman, **Antigravity** sangat cepat merancang arsitektur skrip modular, partikel prosedural, hingga *Editor Script*. Namun AI tidak bisa 'melihat' langsung dinamika visual saat game dijalankan—seperti bug batang target yang ikut menyusut atau suara cipratan air yang saling bertumpuk. Pemahaman konteks *scene hierarchy*, pengujian di *Play Mode*, dan keputusan *game feel* tetap sepenuhnya membutuhkan nalar pengembang manusia."

---

### `[03:00 – 04:05]` Segment 3: Catatan Etika, Lisensi, & Hak Cipta

* **Visual:**
  * Tampilkan infografis ringkas 3 poin etika & hak cipta:
    1. **Lisensi Base Assets:** Kenney Shooting Gallery — **CC0 1.0 Universal (Public Domain)**, legal dimodifikasi dan didistribusikan ulang.
    2. **Etika Prompting & Originalitas:** Tidak meniru gaya artis hidup tertentu (*no living artist style mimicry*), fokus pada deskripsi gaya generik (*flat 2D vector, bold outline*), serta *human-in-the-loop* (kurasi, *slicing*, *trimming*, dan integrasi kode).
    3. **Transparansi & Kredit AI:** Seluruh tools AI (LLM, Fooocus, Suno AI, Antigravity) didokumentasikan secara transparan beserta riwayat iterasi prompt di **AI Prompt Log Book** dan repositori GitHub.
* **Voiceover:**
  > "Selain aspek teknis, penggunaan Generative AI dalam pengembangan game wajib memperhatikan etika dan hak cipta.
  >
  > Untuk fondasi panggung, kami memilih paket aset **Shooting Gallery dari Kenney** yang berlisensi **CC0 Public Domain**, sehingga aman secara hukum untuk dimodifikasi dan digabungkan dalam proyek edukasi maupun portofolio.
  >
  > Pada tahap *prompting* di Fooocus dan Suno AI, kami secara sadar menghindari pencantuman nama ilustrator, studio, atau musisi tertentu agar tidak melanggar hak cipta maupun etika peniruan karya. Kami hanya memakai deskripsi teknik visual dan genre musik yang sifatnya umum, lalu menambahkan nilai kreatif manusia lewat kurasi, *retouching*, *sprite slicing*, *audio mastering*, dan perancangan mekanik interaktif.
  >
  > Terakhir, bentuk tanggung jawab paling dasar adalah **transparansi**. Seluruh peran AI, perbandingan *initial prompt* dan *refined prompt*, hingga bagian yang kami modifikasi manual kami catat terbuka di dalam dokumen **AI Prompt Log Book** serta repositori kode proyek ini."

---

### `[04:05 – 05:00]` Segment 4: Kesimpulan Alur Kerja Tim & Penutup

* **Visual:**
  * Tampilkan ringkasan alur kerja tim: **Human-in-the-Loop AI Workflow** (*Ideation LLM → Kurasi Visual Fooocus + Kenney → Kurasi Audio Suno AI → Modular Coding & Playtest Unity via Antigravity*).
  * Tampilkan tautan/info berkas di deskripsi video: Playlist YouTube, Repositori GitHub + Playable Build **FLAME HUNT**, dan dokumen PDF *AI Prompt Log Book*.
  * Kembali ke *on-cam* untuk penutup.
* **Voiceover:**
  > "Sebagai kesimpulan dari alur kerja tim kami: Generative AI bukanlah tombol ajaib yang langsung melahirkan game siap rilis, melainkan **akselerator kolaboratif**. Dengan memosisikan AI sebagai mitra pembuatan draf awal—LLM untuk merapikan GDD, Fooocus untuk *sprite sheet* api, Suno AI untuk BGM dan bahan SFX, serta Antigravity untuk akselerasi skrip C#—tim kami bisa memfokuskan energi lebih banyak pada hal yang paling menentukan kualitas game: kurasi rasa main, *polishing* VFX dan audio, serta stabilitas *gameplay*.
  >
  > Tautan repositori source code, *playable build* **FLAME HUNT**, dan dokumen *AI Prompt Log Book* sudah kami sertakan di kolom deskripsi supaya teman-teman bisa mencoba langsung atau mereplikasi alurnya di proyek kalian masing-masing. Terima kasih sudah mengikuti serial tutorial ini dari episode pertama sampai akhir, sampai jumpa di proyek berikutnya!"

---

## Catatan Produksi & Keselarasan Rubrik Penilaian (Checklist Tim)

* **Durasi Total:** Episode 1 (6m) + Episode 2 (9m) + Episode 3 (9m) + Episode 4 (5m) = **29 Menit** (tepat di rentang syarat **25–30 Menit**).
* **Rubrik Edukasi & Narasi (30%):** Alur runtut dari GDD → Aset → Coding & Debugging → Demo & Refleksi; nama file, komponen Unity, dan parameter (`PPM = 64`, `0.75s`, `30s`, `-1s..+5s`, `Sorting Order`) 100% cocok dengan proyek nyata sehingga mudah direplikasi.
* **Rubrik Kedalaman Integrasi & Iterasi GenAI (25%):** Setiap pilar (LLM GDD, Fooocus, Suno AI, Antigravity) sudah menampilkan **Initial Prompt vs Final Refined Prompt**, kurasi/*finishing* manual (*remove background*, *slicing*, *audio trimming*), dan **3 kasus troubleshooting bug nyata** dari proyek.
* **Sinkronisasi ke AI Prompt Log Book (20%):** Semua blok **Prompt Box** dan **Troubleshooting Notes** di transkrip ini dapat langsung disalin ke laporan PDF *AI Prompt Log Book* (3–5 halaman) agar isi video dan dokumentasi tertulis 100% konsisten.
