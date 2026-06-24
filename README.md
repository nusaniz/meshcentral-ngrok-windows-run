# Panduan Menjalankan MeshCentral dan ngrok di Windows

Dokumen ini menjelaskan cara menjalankan MeshCentral dan ngrok secara bersamaan di sistem operasi Windows menggunakan file peluncur `run.exe`. Panduan ini berlaku jika semua dependensi (Node.js, MeshCentral, dan ngrok) sudah terpasang di direktori `D:\server`.

---

## Struktur Direktori

Pastikan struktur folder di `D:\server` sudah sesuai dengan daftar berikut sebelum menjalankan aplikasi:

```text
D:\server
 ├── meshcentral-backups/   # Folder cadangan data MeshCentral
 ├── meshcentral-data/      # Folder konfigurasi (config.json, sertifikat, dll)
 ├── meshcentral-files/     # Folder penyimpanan file MeshCentral
 ├── node_modules/          # Modul Node.js (termasuk package MeshCentral)
 ├── ngrok.exe              # File eksekusi ngrok
 ├── package.json           # Defenisi dependensi Node.js
 ├── package-lock.json      # Kunci versi dependensi
 └── run.exe                # Program peluncur otomatis
```

---

## Prasyarat Sebelum Menjalankan

1. **Node.js**: Pastikan Node.js sudah terinstal di sistem Windows Anda. Anda dapat memverifikasinya melalui Command Prompt dengan perintah:
   ```cmd
   node -v
   ```
2. **Authtoken ngrok**: Jika Anda baru pertama kali menggunakan ngrok di komputer ini, pastikan Anda sudah memasukkan token autentikasi ngrok melalui Command Prompt:
   ```cmd
   d:
   cd D:\server
   ngrok config add-authtoken <TOKEN_ANDA>
   ```

---

## Cara Penggunaan

Untuk menjalankan MeshCentral dan ngrok secara bersamaan:

1. Buka File Explorer dan masuk ke direktori `D:\server`.
2. Klik ganda (double-click) pada file **`run.exe`**.
3. Program akan otomatis membuka terminal dan menjalankan kedua layanan:
   * **ngrok** akan membuat terowongan (tunnel) publik.
   * **MeshCentral** akan aktif dan siap menerima koneksi.
4. Jangan menutup jendela terminal yang terbuka agar layanan tetap berjalan.

---

## Informasi Tambahan

### Konfigurasi Port
Secara umum, file peluncur (`run.exe`) dikonfigurasi untuk menghubungkan ngrok ke port lokal yang digunakan oleh MeshCentral (misalnya port `80`, `443`, atau `4430`). 

Jika Anda perlu menyesuaikan port atau alamat domain ngrok agar sesuai dengan konfigurasi di `meshcentral-data/config.json`, pastikan pengaturan port pada kedua aplikasi tersebut selaras.

### Penghentian Layanan
Untuk menghentikan MeshCentral dan ngrok, Anda cukup menutup jendela Command Prompt/terminal yang dibuka oleh `run.exe`, atau tekan tombol `Ctrl + C` pada keyboard di dalam jendela terminal tersebut.