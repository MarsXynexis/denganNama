# Sistem Evaluasi Dosen Oleh Mahasiswa (EDOM) Berbasis Logika Fuzzy

Proyek pengembangan perangkat lunak berbasis desktop untuk evaluasi kinerja pengajaran dosen secara objektif, transparan, dan terukur menggunakan metode **Fuzzy Inference System (FIS) Sugeno Ordo Nol** dengan 81 basis aturan pakar (*Rule Base*) dan prinsip pengamanan mutlak (*Weakest-Link Principle*).

---

## 🛠️ Teknologi & Kebutuhan Sistem

- **Bahasa Pemrograman:** Visual Basic .NET (VB .NET) Windows Forms
- **Target Framework:** .NET 7.0 / .NET 8.0 (Windows)
- **Basis Data:** MySQL / MariaDB (Database: `dengannama`)
- **Pustaka Data Access:** `MySqlConnector` / `MySql.Data`
- **IDE:** Visual Studio 2022

---

## 🚀 Panduan Instalasi & Menjalankan Aplikasi

### 1. Persiapan Basis Data (MySQL)
1. Pastikan layanan MySQL (misal melalui XAMPP atau MySQL Server) telah berjalan di port default `3306`.
2. Buat basis data bernama `dengannama`:
   ```sql
   CREATE DATABASE dengannama;
   ```
3. Impor berkas [`schema.sql`](./schema.sql) ke dalam basis data `dengannama` untuk membuat seluruh tabel, relasi, 27 instrumen pertanyaan PNJ, serta data awal (*seed data*).

### 2. Membuka & Menjalankan Solusi
1. Buka berkas solusi [`denganNama.sln`](./denganNama.sln) menggunakan Visual Studio 2022.
2. Pastikan konfigurasi *Startup Project* mengarah ke proyek `denganNama`.
3. Tekan **F5** atau jalankan perintah CLI:
   ```bash
   dotnet run --project denganNama
   ```

---

## 👥 Akun Uji Coba Default

| Peran (*Role*) | ID Pengguna / NIM / NIP | Kata Sandi Default | Hak Akses |
| :--- | :--- | :--- | :--- |
| **Administrator** | `admin` | `admin` | Manajemen Mahasiswa, Dosen, Kelas, Setup Periode, & Rekapitulasi Mutu |
| **Dosen Pengampu** | `197805122005011002` | `admin` | Dashboard Evaluasi Diri, Kartu 4 Kompetensi, Hasil FIS Sugeno, & Rincian Matkul |
| **Mahasiswa** | `2507411052` | `admin` | Evaluasi Dosen Pengampu Kelas dengan 27 Butir Instrumen PNJ |

---

## 🧠 Metodologi Logika Fuzzy Sugeno (EDOM-Fuzzy)

1. **4 Dimensi Kompetensi (Input Skala 1.00 – 5.00):**
   - $X_1$: Kompetensi Pedagogik (9 butir)
   - $X_2$: Kompetensi Profesional (8 butir)
   - $X_3$: Kompetensi Kepribadian (6 butir)
   - $X_4$: Kompetensi Sosial (4 butir)
2. **Fungsi Keanggotaan Simetris (2.0 – 3.0 – 4.0):**
   - Himpunan *Kurang*, *Cukup*, dan *Baik* memenuhi partisi matematis $\sum \mu(x) = 1.0$ (mencegah pembagian nol / $NaN$).
3. **81 Basis Aturan Pakar (*Sugeno Rule Base*):**
   - Kombinasi $3^4 = 81$ aturan memetakan input ke nilai tegas output ($z_i = 95, 75, 60, 40$).
4. **Weakest-Link Principle (*Safety Override*):**
   - Mengeliminasi efek penutupan kelemahan etika (*masking effect*). Jika $\mu_{\text{Kurang}}$ pada aspek Kepribadian atau Sosial $\ge 0.50$, predikat akhir dosen dibatasi otomatis maksimal *"Cukup"* atau *"Perlu Pembinaan"*.
5. **Skala Nilai Akhir & Predikat:**
   - **$Z \ge 85$:** Sangat Baik
   - **$70 \le Z < 85$:** Baik
   - **$55 \le Z < 70$:** Cukup
   - **$Z < 55$:** Perlu Pembinaan
